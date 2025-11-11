namespace Backend.Services.Interfaces
{
    using StackExchange.Redis;

    /// <summary>
    /// Interface for Redis service operations
    /// </summary>
    public interface IRedisService : IDisposable
    {
        // Chat methods
        Task<string> SendMessageAsync(int senderId, int receiverId, string message, TimeSpan? retention = null);
        Task<List<ChatMessageDto>> GetChatHistoryAsync(
        int userA,
        int userB,
        long startTimestamp = long.MinValue,
        long endTimestamp = long.MaxValue,
        int skip = 0,
        int take = 100);
        Task MarkMessageReadAsync(string messageId);
        Task<List<(int userA, int userB)>> GetUserChatPairsAsync(int userId);

        // Notification methods
        Task<string> PushNotificationAsync(int userId, string type, string message, int? refId = null, TimeSpan? retention = null);
        Task<List<NotifDto>> GetNotificationHistoryAsync(int userId, long startTimestamp = long.MinValue, long endTimestamp = long.MaxValue, int skip = 0, int take = 50);
        Task MarkNotificationReadAsync(string notifId);
        void SubscribeToNotificationsRealtime(int userId, Action<NotifDto> onNotif);
        string getNotifStreamKey(int a);

        // Consumer group methods
        Task CreateConsumerGroupIfNotExistsAsync(string streamKey, string groupName);
        Task<List<StreamEntry>> ReadGroupAsync(string streamKey, string groupName, string consumerName, int count = 10, int blockMs = 1000);
        Task AcknowledgeAsync(string streamKey, string groupName, string messageId);
        void SubscribeToChatRealtime(int userA, int userB, Action<ChatMessageDto> onMessage);
    }
}