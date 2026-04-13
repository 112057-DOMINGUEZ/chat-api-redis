using BDII_TP.DTOs;
using BDII_TP.Hubs;
using BDII_TP.Models;
using BDII_TP.Repositories;
using BDII_TP.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace BDII_TP.Services.Implementations;

public class MessageService : IMessageService
{
    private readonly IMessageRepository _repository;
    private readonly IHubContext<ChatHub> _hub;

    public MessageService(IMessageRepository repository, IHubContext<ChatHub> hub)
    {
        _repository = repository;
        _hub = hub;
    }

    public async Task<Message> SendMessageAsync(CreateMessageDto dto)
    {
        var message = new Message
        {
            Id = Guid.NewGuid().ToString(),
            SenderUserId = dto.SenderUserId.Trim(),
            SenderUsername = (dto.SenderUsername ?? "").Trim(),
            RecipientUserId = dto.RecipientUserId.Trim(),
            Content = dto.Content.Trim(),
            Timestamp = DateTime.UtcNow
        };

        await _repository.SaveMessageAsync(message);

        var payload = new MessageDto
        {
            Id = message.Id,
            SenderUserId = message.SenderUserId,
            SenderUsername = message.SenderUsername,
            RecipientUserId = message.RecipientUserId,
            Content = message.Content,
            Timestamp = message.Timestamp
        };

        await _hub.Clients.Group(message.RecipientUserId).SendAsync("ReceiveMessage", payload);

        return message;
    }

    public Task<List<Message>> GetInboxAsync(string userId) =>
        _repository.GetInboxAsync(userId);

    public Task<List<Message>> GetConversationAsync(string userId, string otherUserId) =>
        _repository.GetConversationAsync(userId, otherUserId);
}
