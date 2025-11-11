namespace Backend.Services
{
    using Backend.Data;
    using Backend.Services.Interfaces;
    using StackExchange.Redis;
    using System.IO;
    using System.Text.Json;

    /// <summary>
    /// A Data Transfer Object to transport the fields of a chat message
    /// </summary>
    /// <param name="MessageId">The id of the message</param>
    /// <param name="SenderId">The id of the sender</param>
    /// <param name="ReceiverId">The id of the receiver</param>
    /// <param name="Content">What was written in the message</param>
    /// <param name="Timestamp">The time at which the message was sent</param>
    /// <param name="Read">A boolean that indicates if the message was read by the receiver or not</param>
    public record ChatMessageDto(string MessageId, int SenderId, int ReceiverId, string Content, long Timestamp, bool Read);

    /// <summary>
    /// A Data Transfer Object to transport the fields of a notification
    /// </summary>
    /// <param name="NotifId">The id of the notification</param>
    /// <param name="Type">The type of the notification (new message, ad update, etc.)</param>
    /// <param name="Message">The text that is shown in the notification</param>
    /// <param name="RefId">The id of the object that the notification refers to</param>
    /// <param name="Timestamp">The time at which the notification was sent</param>
    /// <param name="Read">A boolean that indicates if the notification was read by the receiver or not</param>
    public record NotifDto(string NotifId, string Type, string Message, int? RefId, long Timestamp, bool Read);

    /// <summary>
    /// Redis service class that uses Redis Streams paired with a Pub/Sub pattern for ingestion and real time comunication
    /// and SortedSets + Hash for storing history.
    /// </summary>
    public class RedisService : IRedisService
    {
        /// <summary>
        /// Connection groups to the Redis servers
        /// </summary>
        private readonly ConnectionMultiplexer _redisConnection;

        /// <summary>
        /// A reference to the Redis database
        /// </summary>
        private readonly IDatabase _db;

        /// <summary>
        /// Subscriber to be used in a Pub/Sub scenario
        /// </summary>
        private readonly ISubscriber _sub;

        /// <summary>
        /// Constructor for the redis service, that establishes the connection to the database
        /// </summary>
        /// <param name="redisPassword">The password of the default user of the database</param>
        public RedisService(string redisPassword)
        {
            try
            {
                var configurationOptions = new ConfigurationOptions
                {
                    EndPoints = { "redis-19784.c251.east-us-mz.azure.redns.redis-cloud.com:19784" },
                    Password = redisPassword,
                    Ssl = false,
                    AbortOnConnectFail = false,
                    ConnectTimeout = 15000,
                    SyncTimeout = 10000,
                    ConnectRetry = 2
                };

                _redisConnection = ConnectionMultiplexer.Connect(configurationOptions);
                _db = _redisConnection.GetDatabase();
                _sub = _redisConnection.GetSubscriber();

                Console.WriteLine("Redis Service inicializado");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao inicializar Redis: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Helper method to guarantee that the keys for the chat are always builded the same way, avoiding errors
        /// </summary>
        /// <param name="a">The id of the first user</param>
        /// <param name="b">The id of the second user</param>
        /// <returns>The ordered pair consisting of the two parameters, in ascending order</returns>
        private static (string min, string max) PairOrdered(int a, int b)
            => (Math.Min(a, b).ToString(), Math.Max(a, b).ToString());

        /// <summary>
        /// Method to build the chat stream key with the given user id's
        /// </summary>
        /// <param name="a">The id of the first user</param>
        /// <param name="b">The id of the second user</param>
        /// <returns>The formated chat stream key for the given users</returns>
        private static string ChatStreamKey(int a, int b)
        {
            var (min, max) = PairOrdered(a, b);
            return $"chat_stream:{min}:{max}";
        }

        /// <summary>
        /// Method to build the chat history key with the given user id's
        /// </summary>
        /// <param name="a">The id of the first user</param>
        /// <param name="b">The id of the second user</param>
        /// <returns>The formated chat history key for the given users</returns>
        private static string ChatHistoryKey(int a, int b)
        {
            var (min, max) = PairOrdered(a, b);
            return $"chat_history:{min}:{max}";
        }

        /// <summary>
        /// Method to build the chat message key with the given message id, for usage in Pub/Sub scenarios
        /// </summary>
        /// <param name="messageId">The id of the message</param>
        /// <returns>The formated chat message key for the given message id</returns>
        private static string ChatMessageKey(string messageId) => $"chat_message:{messageId}";

        /// <summary>
        /// Method to build the notification stream key with the given user id
        /// </summary>
        /// <param name="userId">The id of the user</param>
        /// <returns>The formated notification stream key for the given user</returns>
        private static string NotifStreamKey(int userId) => $"notif_stream:{userId}";

        /// <summary>
        /// Method to build the notification history key with the given user id
        /// </summary>
        /// <param name="userId">The id of the user</param>
        /// <returns>The formated notification history key for the given user</returns>
        private static string NotifHistoryKey(int userId) => $"notif_history:{userId}";

        /// <summary>
        /// Method to build the notification key with the given notification id
        /// </summary>
        /// <param name="notifId">The id of the notification</param>
        /// <returns>The formated notification key for the given notification id</returns>
        private static string NotifKey(string notifId) => $"notif:{notifId}";

        /// <summary>
        /// Getter for a chat stream key between two users
        /// </summary>
        /// <param name="a">The id of the first user</param>
        /// <param name="b">The id of the second user</param>
        /// <returns>The chat stream key for the given user id's</returns>
        public string getChatStreamKey(int a, int b)
        {
            return ChatStreamKey(a, b);
        }

        /// <summary>
        /// Getter for a notification stream key of a user
        /// </summary>
        /// <param name="a">The id of the user</param>
        /// <returns>The notification stream key for the given user id</returns>
        public string getNotifStreamKey(int a)
        {
            return NotifStreamKey(a);
        }

        /// <summary>
        /// Async method to send a message, adding it to the corresponding chat stream and publishing it
        /// </summary>
        /// <param name="senderId">The id of the sender</param>
        /// <param name="receiverId">The id of the receiver</param>
        /// <param name="content">The text written in the message</param>
        /// <param name="retention">Optional expiration time of the message in the database</param>
        /// <returns></returns>
        public async Task<string> SendMessageAsync(int senderId, int receiverId, string content, TimeSpan? retention = null)
        {
            var ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var messageId = Guid.NewGuid().ToString("D");

            var dto = new ChatMessageDto(messageId, senderId, receiverId, content, ts, false);

            var hashKey = ChatMessageKey(messageId);
            var hashEntries = new HashEntry[ ]
            {
                new("MessageId", dto.MessageId),
                new("SenderId", dto.SenderId),
                new("ReceiverId", dto.ReceiverId),
                new("Content", dto.Content),
                new("Timestamp", dto.Timestamp),
                new("Read", dto.Read ? 1 : 0)
            };
            await _db.HashSetAsync(hashKey, hashEntries).ConfigureAwait(false);

            if (retention.HasValue)
                await _db.KeyExpireAsync(hashKey, retention).ConfigureAwait(false);

            var historyKey = ChatHistoryKey(senderId, receiverId);
            await _db.SortedSetAddAsync(historyKey, dto.MessageId, dto.Timestamp).ConfigureAwait(false);

            var streamKey = ChatStreamKey(senderId, receiverId);
            var payload = JsonSerializer.Serialize(dto);
            var nameValues = new NameValueEntry[ ] { new("messageId", dto.MessageId), new("payload", payload) };
            await _db.StreamAddAsync(streamKey, nameValues).ConfigureAwait(false);

            var channel = new RedisChannel(streamKey, RedisChannel.PatternMode.Literal);
            await _sub.PublishAsync(channel, payload).ConfigureAwait(false);

            return messageId;
        }

        /// <summary>
        /// Async method that gets the chat history (message DTOs), ordered by timestamp ascending
        /// </summary>
        /// <param name="userA">The id of the first user</param>
        /// <param name="userB">The id of the second user</param>
        /// <param name="startTimestamp">The left limit of the time interval</param>
        /// <param name="endTimestamp">The right limit of the time interval</param>
        /// <param name="skip">The amount of messages to skip before starting to read</param>
        /// <param name="take">The amount of messages to read</param>
        /// <returns></returns>
        public async Task<List<ChatMessageDto>> GetChatHistoryAsync(int userA, int userB, long startTimestamp = long.MinValue, long endTimestamp = long.MaxValue, int skip = 0, int take = 100)
        {
            var historyKey = ChatHistoryKey(userA, userB);

            var redisIds = await _db.SortedSetRangeByScoreAsync(historyKey, startTimestamp, endTimestamp, Exclude.None, Order.Ascending, skip, take);

            var result = new List<ChatMessageDto>(redisIds.Length);
            foreach (var id in redisIds)
            {
                if (id.IsNull || id.IsNullOrEmpty)
                    continue;

                var idStr = id.ToString();

                var hashKey = ChatMessageKey(idStr);
                var hash = await _db.HashGetAllAsync(hashKey).ConfigureAwait(false);

                if (hash.Length == 0) continue;

                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var h in hash)
                {
                    if (h.Name.IsNullOrEmpty || h.Value.IsNullOrEmpty)
                        continue;

                    var name = h.Name.ToString();
                    var value = h.Value.ToString();

                    dict[name] = value;
                }

                var messageDto = new ChatMessageDto(
                    dict.GetValueOrDefault("MessageId") ?? idStr,
                    int.Parse(dict.GetValueOrDefault("SenderId") ?? "0"),
                    int.Parse(dict.GetValueOrDefault("ReceiverId") ?? "0"),
                    dict.GetValueOrDefault("Content") ?? "",
                    long.Parse(dict.GetValueOrDefault("Timestamp") ?? "0"),
                    (dict.GetValueOrDefault("Read") ?? "0") == "1"
                );

                result.Add(messageDto);
            }

            return result;
        }

        /// <summary>
        /// Async method to push a notification into the notification stream, while also publishing it. 
        /// It stores a hashed entry with the notification fields and stores the notification in the history.
        /// </summary>
        /// <param name="userId">The id of the user that is receiving the notification</param>
        /// <param name="type">The type of the notification (new message, ad update, etc.)</param>
        /// <param name="message">The text that is shown in the notification</param>
        /// <param name="refId">The id of the object that the notification refers to</param>
        /// <param name="retention">Optional expiration time of the notification in the database</param>
        /// <returns></returns>
        public async Task<string> PushNotificationAsync(int userId, string type, string message, int? refId = null, TimeSpan? retention = null)
        {
            var ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var notifId = Guid.NewGuid().ToString("D");

            var dto = new NotifDto(notifId, type, message, refId, ts, false);

            var hashEntries = new HashEntry[ ]
            {
                new("NotifId", dto.NotifId),
                new("Type", dto.Type),
                new("Message", dto.Message),
                new("RefId", dto.RefId.HasValue ? dto.RefId.Value.ToString() : string.Empty),
                new("Timestamp", dto.Timestamp),
                new("Read", dto.Read ? 1 : 0)
            };
            await _db.HashSetAsync(NotifKey(notifId), hashEntries).ConfigureAwait(false);

            if (retention.HasValue)
                await _db.KeyExpireAsync(NotifKey(notifId), retention).ConfigureAwait(false);

            var historyKey = NotifHistoryKey(userId);
            await _db.SortedSetAddAsync(historyKey, notifId, dto.Timestamp).ConfigureAwait(false);

            var streamKey = NotifStreamKey(userId);
            var payload = JsonSerializer.Serialize(dto);
            var nameValues = new NameValueEntry[ ] { new("notifId", dto.NotifId), new("payload", payload) };
            await _db.StreamAddAsync(streamKey, nameValues).ConfigureAwait(false);

            var channel = new RedisChannel(streamKey, RedisChannel.PatternMode.Literal);
            await _sub.PublishAsync(channel, payload).ConfigureAwait(false);

            return notifId;
        }

        /// <summary>
        /// Async method to get the notification history (notification DTOs), ordered by timestamp ascending
        /// </summary>
        /// <param name="userId">The id of the user to get the notification history for</param>
        /// <param name="startTimestamp">The left limit of the time interval</param>
        /// <param name="endTimestamp">The right limit of the time interval</param>
        /// <param name="skip">The amount of notifications to skip before starting to read</param>
        /// <param name="take">The amount of notifications to read</param>
        /// <returns></returns>
        public async Task<List<NotifDto>> GetNotificationHistoryAsync(int userId, long startTimestamp = long.MinValue, long endTimestamp = long.MaxValue, int skip = 0, int take = 50)
        {
            var historyKey = NotifHistoryKey(userId);
            var ids = await _db.SortedSetRangeByScoreAsync(historyKey, startTimestamp, endTimestamp, Exclude.None, Order.Descending, skip, take);

            var result = new List<NotifDto>(ids.Length);
            foreach (var id in ids)
            {
                if (id.IsNull || id.IsNullOrEmpty)
                    continue;

                var idStr = id.ToString();

                var hash = await _db.HashGetAllAsync(NotifKey(idStr)).ConfigureAwait(false);
                if (hash.Length == 0) continue;
                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var h in hash)
                {
                    if (h.Name.IsNullOrEmpty || h.Value.IsNullOrEmpty)
                        continue;

                    var name = h.Name.ToString();
                    var value = h.Value.ToString();

                    dict[name] = value;
                }

                int? refId = null;
                var refIdStr = dict.GetValueOrDefault("RefId");

                if (!string.IsNullOrEmpty(refIdStr) && int.TryParse(refIdStr, out var parsed))
                    refId = parsed;

                var dto = new NotifDto(
                    dict.GetValueOrDefault("NotifId") ?? idStr,
                    dict.GetValueOrDefault("Type") ?? "",
                    dict.GetValueOrDefault("Message") ?? "",
                    refId,
                    long.Parse(dict.GetValueOrDefault("Timestamp") ?? "0"),
                    (dict.GetValueOrDefault("Read") ?? "0") == "1"
                );

                result.Add(dto);
            }

            return result;
        }

        /// <summary>
        /// Async method to create a consumer group for a stream, if it does not exist
        /// <param name="streamKey">The key of the stream to assing to the group</param>
        /// <param name="groupName">The name of the group</param>
        /// </summary>
        public async Task CreateConsumerGroupIfNotExistsAsync(string streamKey, string groupName)
        {
            try
            {
                await _db.ExecuteAsync("XGROUP", "CREATE", streamKey, groupName, "$", "MKSTREAM").ConfigureAwait(false);
            }
            catch (RedisServerException ex) when (ex.Message?.Contains("BUSYGROUP") == true)
            {
                Console.WriteLine("WRNG: There was an attempt to create a consumer group for an already existing group");
            }
        }

        /// <summary>
        /// Async method to read messages trough the consumer group and ack the messages after processing
        /// </summary>
        /// <param name="streamKey">The key of the stream in the group to be read</param>
        /// <param name="groupName">The name of the group</param>
        /// <param name="consumerName">The name of the consumer</param>
        /// <param name="count">The amount of messages to get</param>
        /// <param name="blockMs">The time, in miliseconds, to block the reading for after a message is read</param>
        /// <returns>All the new entries in the stream</returns>
        public async Task<List<StreamEntry>> ReadGroupAsync(string streamKey, string groupName, string consumerName, int count = 10, int blockMs = 1000)
        {
            var entries = await _db.StreamReadGroupAsync(streamKey, groupName, consumerName, ">", count).ConfigureAwait(false);

            return entries?.ToList() ?? new List<StreamEntry>();
        }

        /// <summary>
        /// Async method to acknowledge a message through its id for a consumer group
        /// </summary>
        /// <param name="streamKey">The key of the stream where the message is</param>
        /// <param name="groupName">The name of the group</param>
        /// <param name="messageId">The id of the message to acknowledge</param>
        public async Task AcknowledgeAsync(string streamKey, string groupName, string messageId)
        {
            try
            {
                await _db.StreamAcknowledgeAsync(streamKey, groupName, new RedisValue[ ] { messageId }).ConfigureAwait(false);
            }
            catch (StackExchange.Redis.RedisServerException rse)
            {
                Console.WriteLine("Error:" + rse.Message);
            }

        }

        /// <summary>
        /// Async method to mark a notification as read
        /// </summary>
        /// <param name="notifId">The id of the notification to mark as read</param>
        public async Task MarkNotificationReadAsync(string notifId)
        {
            await _db.HashSetAsync(NotifKey(notifId), "Read", 1).ConfigureAwait(false);
        }

        /// <summary>
        /// Async method to mark a message as read
        /// </summary>
        /// <param name="messageId">The id of the message to mark as read</param>
        public async Task MarkMessageReadAsync(string messageId)
        {
            await _db.HashSetAsync(ChatMessageKey(messageId), "Read", 1).ConfigureAwait(false);
        }

        /// <summary>
        /// Method that allows the subscription of a message channel for receiving them in real time
        /// </summary>
        /// <param name="userA">The id of the first user</param>
        /// <param name="userB">The id of the second user</param>
        /// <param name="onMessage">The event to trigger when a message arrives</param>
        public void SubscribeToChatRealtime(int userA, int userB, Action<ChatMessageDto> onMessage)
        {
            var stream = ChatStreamKey(userA, userB);
            var channel = new RedisChannel(stream, RedisChannel.PatternMode.Literal);
            _sub.Subscribe(channel, (ch, val) =>
            {
                try
                {
                    var dto = JsonSerializer.Deserialize<ChatMessageDto>(val!);
                    if (dto != null) onMessage(dto);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            });
        }

        /// <summary>
        /// Method that allows the subscription of a notification channel for receiving them in real time
        /// </summary>
        /// <param name="userId">The id of the user</param>
        /// <param name="onNotif">The event to trigger when a notification arrives</param>
        public void SubscribeToNotificationsRealtime(int userId, Action<NotifDto> onNotif)
        {
            var stream = NotifStreamKey(userId);
            var channel = new RedisChannel(stream, RedisChannel.PatternMode.Literal);
            _sub.Subscribe(channel, (ch, val) =>
            {
                try
                {
                    var dto = JsonSerializer.Deserialize<NotifDto>(val!);
                    if (dto != null) onNotif(dto);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            });
        }

        public Task<List<(int userA, int userB)>> GetUserChatPairsAsync(int userId)
        {
            var server = _redisConnection.GetServer(_redisConnection.GetEndPoints().First());

            var keys = server.Keys(pattern: "chat_history:*");

            var result = new List<(int userA, int userB)>();

            foreach (var key in keys)
            {
                var parts = key.ToString().Split(":");
                if (parts.Length != 3) continue;

                if (int.TryParse(parts[1], out int user1) && int.TryParse(parts[2], out int user2))
                {
                    if (user1 == userId || user2 == userId)
                    {
                        result.Add((user1, user2));
                    }
                }
            }

            return Task.FromResult(result);
        }

        /// <summary>
        /// Method to dispose of the service, as obligated by the IDisposable extension
        /// </summary>
        public void Dispose() => _redisConnection?.Dispose();
    }
}