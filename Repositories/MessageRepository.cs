using System.Text.Json;
using BDII_TP.Models;
using StackExchange.Redis;

namespace BDII_TP.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly IDatabase _database;

    public MessageRepository(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }

    public async Task SaveMessageAsync(Message message)
    {
        var json = JsonSerializer.Serialize(message);
        var threadKey = ThreadRedisKey(message.SenderUserId, message.RecipientUserId);
        var inboxKey = InboxRedisKey(message.RecipientUserId);

        await _database.ListRightPushAsync(threadKey, json);
        await _database.ListRightPushAsync(inboxKey, json);
    }

    public Task<List<Message>> GetInboxAsync(string userId) =>
        ReadListAsync(InboxRedisKey(userId));

    public Task<List<Message>> GetConversationAsync(string userId, string otherUserId) =>
        ReadListAsync(ThreadRedisKey(userId, otherUserId));

    private static string InboxRedisKey(string userId) => $"chat:inbox:{userId}";

    private static string ThreadRedisKey(string userId, string otherUserId)
    {
        if (string.CompareOrdinal(userId, otherUserId) <= 0)
            return $"chat:thread:{userId}:{otherUserId}";
        return $"chat:thread:{otherUserId}:{userId}";
    }

    private async Task<List<Message>> ReadListAsync(string key)
    {
        var values = await _database.ListRangeAsync(key);
        return values
            .Select(v => JsonSerializer.Deserialize<Message>(v.ToString()))
            .Where(m => m != null)
            .Select(m => m!)
            .ToList();
    }
}
