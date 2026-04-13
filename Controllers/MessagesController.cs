using BDII_TP.DTOs;
using BDII_TP.Models;
using BDII_TP.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BDII_TP.Controllers;

[ApiController]
[Route("api/messages")]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _service;

    public MessagesController(IMessageService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Send([FromBody] CreateMessageDto? dto)
    {
        if (dto is null)
            return BadRequest(new { error = "Cuerpo JSON inválido o vacío." });

        if (!TryValidateSend(dto, out var error))
            return BadRequest(new { error });

        var message = await _service.SendMessageAsync(dto);
        return Ok(ToDto(message));
    }

    [HttpGet("users/{userId}/inbox")]
    public async Task<IActionResult> GetInbox([FromRoute] string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return BadRequest(new { error = "userId es obligatorio." });

        var messages = await _service.GetInboxAsync(userId.Trim());
        return Ok(messages.Select(ToDto).ToList());
    }

    [HttpGet("users/{userId}/conversation/{otherUserId}")]
    public async Task<IActionResult> GetConversation([FromRoute] string userId, [FromRoute] string otherUserId)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(otherUserId))
            return BadRequest(new { error = "userId y otherUserId son obligatorios." });

        var messages = await _service.GetConversationAsync(userId.Trim(), otherUserId.Trim());
        return Ok(messages.Select(ToDto).ToList());
    }

    private static bool TryValidateSend(CreateMessageDto dto, out string error)
    {
        error = "";
        if (string.IsNullOrWhiteSpace(dto.SenderUserId))
        {
            error = "SenderUserId es obligatorio.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(dto.RecipientUserId))
        {
            error = "RecipientUserId es obligatorio.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(dto.Content))
        {
            error = "Content es obligatorio.";
            return false;
        }

        if (string.Equals(dto.SenderUserId.Trim(), dto.RecipientUserId.Trim(), StringComparison.Ordinal))
        {
            error = "No puedes enviarte un mensaje a ti mismo.";
            return false;
        }

        return true;
    }

    private static MessageDto ToDto(Message m) => new()
    {
        Id = m.Id,
        SenderUserId = m.SenderUserId,
        SenderUsername = m.SenderUsername,
        RecipientUserId = m.RecipientUserId,
        Content = m.Content,
        Timestamp = m.Timestamp
    };
}
