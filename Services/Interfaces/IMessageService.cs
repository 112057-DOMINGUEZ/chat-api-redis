using BDII_TP.DTOs;
using BDII_TP.Models;

namespace BDII_TP.Services.Interfaces;

public interface IMessageService
{
    Task<Message> SendMessageAsync(CreateMessageDto dto);
    Task<List<Message>> GetInboxAsync(string userId);
    Task<List<Message>> GetConversationAsync(string userId, string otherUserId);
}
