using Backend.Data;
using Backend.Services;
using Backend.Services.Interfaces;
using Moq;

namespace Backend.Tests.Services
{
    /// <summary>
    /// Unitary tests of the methods in ChatService.
    /// </summary>
    public class ChatServiceTests
    {
        /// <summary>
        /// The mock of the RedisService
        /// </summary>
        private readonly Mock<IRedisService> _mockRedis;

        /// <summary>
        /// The mock of the Database
        /// </summary>
        private readonly Mock<ApplicationDbContext> _mockDb;

        /// <summary>
        /// Constructor that sets the values and configurations needed for running the tests
        /// </summary>
        public ChatServiceTests()
        {
            _mockRedis = new Mock<IRedisService>();
            _mockDb = new Mock<ApplicationDbContext>();
        }

        [Fact]
        public async Task TC084_SendMessageAsync_ShouldSendMessageSuccessfully()
        {
            _mockRedis.Setup(r => r.SendMessageAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<TimeSpan?>())).ReturnsAsync("123");

            var service = new ChatService(_mockRedis.Object, _mockDb.Object);

            var messageId = await service.SendMessageAsync(2, 3, "Olá, tudo bem?");

            Assert.Equal("123", messageId);
            _mockRedis.Verify(r => r.SendMessageAsync(2, 3, "Olá, tudo bem?", It.IsAny<TimeSpan?>()), Times.Once());
        }

        [Fact]
        public async Task TC086_GetChatHistoryAsync_ShouldReturnOrderedMessages()
        {
            var messages = new List<ChatMessageDto>
            {
                new ChatMessageDto("1", 2, 3, "Olá", 1000, true),
                new ChatMessageDto("2", 3, 2, "Tudo bem?", 2000, false)
            };

            _mockRedis.Setup(r => r.GetChatHistoryAsync(2, 3, It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(messages);

            var service = new ChatService(_mockRedis.Object, _mockDb.Object);

            var result = await service.GetChatHistoryAsync(2, 3);

            Assert.Equal(2, result.Count);
            Assert.Equal("1", result[0].MessageId);
            Assert.Equal("2", result[1].MessageId);
        }

        [Fact]
        public async Task TC091_MarkReceivedMessagesReadAsync_ShouldMarkNotReadMessages_AsRead()
        {
            var messages = new List<ChatMessageDto>
            {
                new ChatMessageDto("1", 5, 7, "Olá", 1000, false),
                new ChatMessageDto("2", 7, 5, "Tudo bem?", 2000, true),
                new ChatMessageDto("3", 5, 7, "Oi", 3000, false)
            };

            _mockRedis.Setup(r => r.GetChatHistoryAsync(7, 5, It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(messages);

            var service = new ChatService(_mockRedis.Object, _mockDb.Object);

            await service.MarkReceivedMessagesReadAsync(7, 5);

            _mockRedis.Verify(r => r.MarkMessageReadAsync("1"), Times.Once);
            _mockRedis.Verify(r => r.MarkMessageReadAsync("3"), Times.Once);
            _mockRedis.Verify(r => r.MarkMessageReadAsync(It.IsAny<string>()), Times.Exactly(2));
        }
    }
}