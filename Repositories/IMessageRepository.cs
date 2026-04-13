using BDII_TP.Models;

namespace BDII_TP.Repositories;

public interface IMessageRepository
{
    Task SaveMessageAsync(Message message);
    Task<List<Message>> GetInboxAsync(string userId);
    Task<List<Message>> GetConversationAsync(string userId, string otherUserId);
}
