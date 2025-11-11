using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services;
using Backend.Services.Interfaces;
using FluentAssertions;
using Moq;

namespace Backend.Tests.Services
{
    /// <summary>
    /// Unit tests for NotificationService
    /// Uses mocks from RedisService to test the business logic and isolate it
    /// </summary>
    public class NotificationServiceTests
    {
        /// <summary>
        /// The mock of the RedisService
        /// </summary>
        private readonly Mock<IRedisService> _mockRedisService;

        /// <summary>
        /// The service that supplies the methods to manipulate notifications
        /// </summary>
        private readonly NotificationService _notificationService;

        /// <summary>
        /// Constructor that sets the values and configurations needed for running the tests
        /// </summary>
        public NotificationServiceTests()
        {
            _mockRedisService = new Mock<IRedisService>();
            _notificationService = new NotificationService(_mockRedisService.Object);
        }

        [Fact]
        public async Task TC094_GetUserNotifications_ShouldReturnAllNotifications()
        {
            var userId = 1;
            var redisNotifications = new List<NotifDto>
            {
                new NotifDto(
                    Guid.NewGuid().ToString(),
                    "new_message",
                    "Nova mensagem de João",
                    10,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                    false
                ),
                new NotifDto(
                    Guid.NewGuid().ToString(),
                    "ad_favorited",
                    "Maria favoritou seu anúncio",
                    5,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                    true
                )
            };

            _mockRedisService
                .Setup(x => x.GetNotificationHistoryAsync(
                    userId,
                    It.IsAny<long>(),
                    It.IsAny<long>(),
                    It.IsAny<int>(),
                    It.IsAny<int>()))
                .ReturnsAsync(redisNotifications);

            var result = await _notificationService.GetUserNotifications(userId);

            result.Should().NotBeNull();
            result.Notifications.Should().HaveCount(2);
            result.TotalCount.Should().Be(2);
            result.UnreadCount.Should().Be(1);
            result.HasNotifications.Should().BeTrue();
        }

        [Fact]
        public async Task TC095_GetUserUnreadNotifications_ShouldReturnOnlyUnreadNotifications()
        {
            var userId = 1;
            var redisNotifications = new List<NotifDto>
            {
                new NotifDto(
                    Guid.NewGuid().ToString(),
                    "new_message",
                    "Mensagem não lida",
                    10,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                    false
                ),
                new NotifDto(
                    Guid.NewGuid().ToString(),
                    "ad_favorited",
                    "Mensagem lida",
                    5,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                    true
                )
            };

            _mockRedisService
                .Setup(x => x.GetNotificationHistoryAsync(
                    userId,
                    It.IsAny<long>(),
                    It.IsAny<long>(),
                    It.IsAny<int>(),
                    It.IsAny<int>()))
                .ReturnsAsync(redisNotifications);

            var result = await _notificationService.GetUserNotifications(userId, onlyUnread: true);

            result.Notifications.Should().HaveCount(1);
            result.Notifications.First().Message.Should().Contain("não lida");
        }

        [Fact]
        public async Task TC096_GetUserNotifications_WithPagination_ShouldReturnPagedResults()
        {
            var userId = 1;
            var skip = 10;
            var take = 5;

            var redisNotifications = new List<NotifDto>
            {
                new NotifDto(
                    Guid.NewGuid().ToString(),
                    "new_message",
                    "Notificação 11",
                    null,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                    false
                )
            };

            _mockRedisService
                .Setup(x => x.GetNotificationHistoryAsync(
                    userId,
                    It.IsAny<long>(),
                    It.IsAny<long>(),
                    skip,
                    take))
                .ReturnsAsync(redisNotifications);

            var result = await _notificationService.GetUserNotifications(userId, false, skip, take);

            result.Notifications.Should().HaveCount(1);
            _mockRedisService.Verify(x => x.GetNotificationHistoryAsync(
                userId,
                It.IsAny<long>(),
                It.IsAny<long>(),
                skip,
                take), Times.Once);
        }

        [Fact]
        public async Task TC097_GetUnreadCount_ShouldReturnCorrectCount()
        {
            var userId = 1;
            var redisNotifications = new List<NotifDto>
            {
                new NotifDto(Guid.NewGuid().ToString(), "new_message", "Msg 1", null,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), false),
                new NotifDto(Guid.NewGuid().ToString(), "new_message", "Msg 2", null,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), false),
                new NotifDto(Guid.NewGuid().ToString(), "new_message", "Msg 3", null,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), true)
            };

            _mockRedisService
                .Setup(x => x.GetNotificationHistoryAsync(
                    userId,
                    It.IsAny<long>(),
                    It.IsAny<long>(),
                    It.IsAny<int>(),
                    100))
                .ReturnsAsync(redisNotifications);

            var count = await _notificationService.GetUnreadCount(userId);

            count.Should().Be(2);
        }

        [Fact]
        public async Task TC098_MarkAsRead_ValidNotification_ShouldReturnTrue()
        {
            var userId = 1;
            var notifId = Guid.NewGuid().ToString();

            var redisNotifications = new List<NotifDto>
            {
                new NotifDto(notifId, "new_message", "Msg", null,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), false)
            };

            _mockRedisService
                .Setup(x => x.GetNotificationHistoryAsync(
                    userId,
                    It.IsAny<long>(),
                    It.IsAny<long>(),
                    It.IsAny<int>(),
                    100))
                .ReturnsAsync(redisNotifications);

            _mockRedisService
                .Setup(x => x.MarkNotificationReadAsync(notifId))
                .Returns(Task.CompletedTask);
            var result = await _notificationService.MarkAsRead(notifId, userId);

            result.Should().BeTrue();
            _mockRedisService.Verify(x => x.MarkNotificationReadAsync(notifId), Times.Once);
        }

        [Fact]
        public async Task TC099_MarkAllNotificationsAsRead_ShouldMarkAllUnreadNotificationsAsRead()
        {
            var userId = 1;
            var notif1 = Guid.NewGuid().ToString();
            var notif2 = Guid.NewGuid().ToString();
            var notif3 = Guid.NewGuid().ToString();

            var redisNotifications = new List<NotifDto>
            {
                new NotifDto(notif1, "new_message", "Msg 1", null,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), false),
                new NotifDto(notif2, "new_message", "Msg 2", null,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), false),
                new NotifDto(notif3, "new_message", "Msg 3", null,
                    DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), true)
            };

            _mockRedisService
                .Setup(x => x.GetNotificationHistoryAsync(
                    userId,
                    It.IsAny<long>(),
                    It.IsAny<long>(),
                    It.IsAny<int>(),
                    100))
                .ReturnsAsync(redisNotifications);

            _mockRedisService
                .Setup(x => x.MarkNotificationReadAsync(It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var count = await _notificationService.MarkAllAsRead(userId);

            count.Should().Be(2);
            _mockRedisService.Verify(x => x.MarkNotificationReadAsync(notif1), Times.Once);
            _mockRedisService.Verify(x => x.MarkNotificationReadAsync(notif2), Times.Once);
            _mockRedisService.Verify(x => x.MarkNotificationReadAsync(notif3), Times.Never);
        }

        [Fact]
        public async Task TC100_CreateNotification_WithNewMessage_ShouldReturnNotification()
        {
            var dto = new CreateNotificationDTO
            {
                UserId = 1,
                Title = "Nova Mensagem",
                Message = "Você recebeu uma nova mensagem de João",
                Type = NotificationType.NewMessage,
                RelatedUserId = 2,
            };

            var expectedNotifId = Guid.NewGuid().ToString();

            _mockRedisService
                .Setup(x => x.PushNotificationAsync(
                    It.IsAny<int>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<int?>(),
                    It.IsAny<TimeSpan?>()))
                .ReturnsAsync(expectedNotifId);

            var result = await _notificationService.CreateNotification(dto);

            result.Should().NotBeNull();
            result.NotificationId.Should().Be(expectedNotifId);
            result.UserId.Should().Be(1);
            result.Title.Should().Be("Nova Mensagem");
            result.Message.Should().Be("Você recebeu uma nova mensagem de João");
            result.Type.Should().Be(NotificationType.NewMessage);
            result.IsRead.Should().BeFalse();
            result.RelatedUserId.Should().Be(2);

            _mockRedisService.Verify(x => x.PushNotificationAsync(
                1,
                "new_message",
                "Você recebeu uma nova mensagem de João",
                2,
                It.IsAny<TimeSpan?>()), Times.Once);
        }

        [Fact]
        public async Task TC101_CreateNotification_WhenAdIsFavorited_ShouldReturnNotification()
        {
            var dto = new CreateNotificationDTO
            {
                UserId = 2,
                Title = "Anúncio Favoritado",
                Message = "Maria favoritou o seu anúncio",
                Type = NotificationType.AdFavorited,
                RelatedAdId = 5
            };

            var expectedNotifId = Guid.NewGuid().ToString();

            _mockRedisService
                .Setup(x => x.PushNotificationAsync(
                    It.IsAny<int>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<int?>(),
                    It.IsAny<TimeSpan?>()))
                .ReturnsAsync(expectedNotifId);

            var result = await _notificationService.CreateNotification(dto);

            result.Type.Should().Be(NotificationType.AdFavorited);
            _mockRedisService.Verify(x => x.PushNotificationAsync(
                2,
                "ad_favorited",
                It.IsAny<string>(),
                5,
                It.IsAny<TimeSpan?>()), Times.Once);
        }

        [Fact]
        public async Task TC103_CreateNotification_OrderStatusChanged_ShouldReturnNotification()
        {
            var dto = new CreateNotificationDTO
            {
                UserId = 3,
                Title = "Encomenda Enviada",
                Message = "A sua encomenda foi enviada",
                Type = NotificationType.OrderStatusChanged,
                RelatedTransactionId = 15
            };

            _mockRedisService
                .Setup(x => x.PushNotificationAsync(
                    It.IsAny<int>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<int?>(),
                    It.IsAny<TimeSpan?>()))
                .ReturnsAsync(Guid.NewGuid().ToString());

            var result = await _notificationService.CreateNotification(dto);

            result.Type.Should().Be(NotificationType.OrderStatusChanged);
            result.RelatedTransactionId.Should().Be(15);
            _mockRedisService.Verify(x => x.PushNotificationAsync(
                3,
                "order_status_changed",
                It.IsAny<string>(),
                15,
                It.IsAny<TimeSpan?>()), Times.Once);
        }

        [Fact]
        public async Task TC104_CreateNotification_ReportResult_ShouldReturnNotification()
        {
            var dto = new CreateNotificationDTO
            {
                UserId = 4,
                Title = "Denúncia Processada",
                Message = "A sua denúncia foi analisada",
                Type = NotificationType.ReportResult,
                RelatedReportId = 20
            };

            _mockRedisService
                .Setup(x => x.PushNotificationAsync(
                    It.IsAny<int>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<int?>(),
                    It.IsAny<TimeSpan?>()))
                .ReturnsAsync(Guid.NewGuid().ToString());

            var result = await _notificationService.CreateNotification(dto);

            result.Type.Should().Be(NotificationType.ReportResult);
            result.RelatedReportId.Should().Be(20);
        }
    }
}