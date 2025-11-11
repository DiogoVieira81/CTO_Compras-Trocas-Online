using Backend.Services.Interfaces;

namespace Backend.Services
{
    /// <summary>
    /// Service responsible for handling real time chat operations
    /// </summary>
    public class ChatRealTimeService : IChatRealTimeService
    {
        /// <summary>
        /// The redis service
        /// </summary>
        private readonly IRedisService _redis;

        /// <summary>
        /// The subscriptions that exist
        /// </summary>
        private readonly HashSet<string> _activeSubscriptions = new();

        /// <summary>
        /// Constructor methor for the real time chat service
        /// </summary>
        /// <param name="redis">The redis service</param>
        public ChatRealTimeService(IRedisService redis)
        {
            _redis = redis;
        }

        /// <summary>
        /// Method to subscribe two users on a specific channel
        /// </summary>
        /// <param name="userA">The first user ID</param>
        /// <param name="userB">The second user ID</param>
        /// <param name="onMessage">Message sent to the channel</param>
        public void SubscribeToChat(int userA, int userB, Action<ChatMessageDto> onMessage)
        {
            string channel = $"chat_stream:{userA}:{userB}";

            if (_activeSubscriptions.Contains(channel))
            {
                Console.WriteLine($"[ChatService] Já subscrito no canal {channel}, ignorado.");
                return;
            }

            _activeSubscriptions.Add(channel);

            _redis.SubscribeToChatRealtime(userA, userB, async (msg) =>
            {
                if (msg.ReceiverId == userA && !msg.Read)
                {
                    await _redis.MarkMessageReadAsync(msg.MessageId);
                }

                onMessage?.Invoke(msg);
            });
        }
    }
}