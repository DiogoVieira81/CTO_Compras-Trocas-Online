using Backend.Data;
using Backend.Models.DTOs;
using Backend.Models.Enums;
using Backend.Services;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Backend.Tests.Controllers
{
    /// <summary>
    /// Integration tests for the notification system
    /// Uses Redis Mock so it doesn't depend on external conexion
    /// </summary>
    public class NotificationControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly WebApplicationFactory<Program> _factory;
        private readonly Mock<IRedisService> _mockRedisService;
        private int _testUserId;

        private readonly Dictionary<string, (string data, long timestamp, int userId)> _inMemoryNotifications;

        public NotificationControllerTests(WebApplicationFactory<Program> factory)
        {
            _inMemoryNotifications = new Dictionary<string, (string, long, int)>();
            _mockRedisService = new Mock<IRedisService>();

            SetupMockRedis();

            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

                    if (descriptor != null)
                        services.Remove(descriptor);

                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseInMemoryDatabase($"IntegrationTestDb_{Guid.NewGuid()}");
                    });

                    services.RemoveAll(typeof(IRedisService));
                    services.RemoveAll(typeof(IChatRealTimeService));
                    services.RemoveAll(typeof(IChatService));
                    services.RemoveAll(typeof(IReviewService));

                    services.AddSingleton<IRedisService>(_mockRedisService.Object);
                });
            });

            _client = _factory.CreateClient();

            AuthenticateTestUserAsync().GetAwaiter().GetResult();
        }
        private async Task AuthenticateTestUserAsync()
        {
            var registerDto = new RegisterRequestDto
            {
                Name = "TestUser",
                Email = "testuser2@example.com",
                Password = "password123",
                BirthDate = new DateTime(1990, 1, 1),
                Phone = "+351 911111111",
                Location = "Lisboa, Portugal",
                ProfileImage = "https://img.com/profile.png"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/register", registerDto);
            response.EnsureSuccessStatusCode();

            var authResult = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            Assert.NotNull(authResult);
            Assert.False(string.IsNullOrEmpty(authResult.AccessToken));

            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", authResult.AccessToken);

            _testUserId = authResult.UserId;
        }

        private void SetupMockRedis()
        {
            _mockRedisService
                .Setup(x => x.PushNotificationAsync(
                    It.IsAny<int>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<int?>(),
                    It.IsAny<TimeSpan?>()))
                .ReturnsAsync((int userId, string type, string message, int? refId, TimeSpan? retention) =>
                {
                    var notificationId = Guid.NewGuid().ToString();
                    var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

                    var notifDto = new NotifDto(
                        NotifId: notificationId,
                        Type: type,
                        Message: message,
                        RefId: refId,
                        Timestamp: timestamp,
                        Read: false
                    );

                    var data = JsonSerializer.Serialize(notifDto);
                    _inMemoryNotifications[notificationId] = (data, timestamp, userId);

                    return notificationId;
                });

            _mockRedisService
                .Setup(x => x.GetNotificationHistoryAsync(
                    It.IsAny<int>(),
                    It.IsAny<long>(),
                    It.IsAny<long>(),
                    It.IsAny<int>(),
                    It.IsAny<int>()))
                .ReturnsAsync((int userId, long startTs, long endTs, int skip, int take) =>
                {
                    var userNotifications = _inMemoryNotifications
                        .Where(n => n.Value.userId == userId)
                        .OrderByDescending(n => n.Value.timestamp)
                        .Skip(skip)
                        .Take(take)
                        .Select(n =>
                        {
                            var notifDto = JsonSerializer.Deserialize<NotifDto>(n.Value.data);
                            return notifDto ?? new NotifDto(
                                NotifId: n.Key,
                                Type: "Unknown",
                                Message: "",
                                RefId: null,
                                Timestamp: n.Value.timestamp,
                                Read: false
                            );
                        })
                        .ToList();

                    return userNotifications;
                });

            _mockRedisService
                .Setup(x => x.MarkNotificationReadAsync(It.IsAny<string>()))
                .Returns((string notifId) =>
                {
                    if (_inMemoryNotifications.ContainsKey(notifId))
                    {
                        var existing = _inMemoryNotifications[notifId];

                        var notifDto = JsonSerializer.Deserialize<NotifDto>(existing.data);
                        if (notifDto != null)
                        {
                            var updatedNotif = notifDto with { Read = true };
                            var updatedData = JsonSerializer.Serialize(updatedNotif);
                            _inMemoryNotifications[notifId] = (updatedData, existing.timestamp, existing.userId);
                        }
                    }

                    return Task.CompletedTask;
                });
        }

        [Fact]
        public async Task ITC025_CompleteNotificationLifecycle_CreateRetrieveMarkReadAndMarkAll_ShouldWorkEndToEnd()
        {
            var newMessageDto = new CreateNotificationDTO
            {
                UserId = _testUserId,
                Title = "Nova Mensagem",
                Message = "Conteúdo da nova mensagem",
                Type = NotificationType.NewMessage,
                RelatedAdId = 100
            };

            var json1 = JsonSerializer.Serialize(newMessageDto, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content1 = new StringContent(json1, Encoding.UTF8, "application/json");
            var response1 = await _client.PostAsync("/api/notification", content1);

            Assert.Equal(HttpStatusCode.Created, response1.StatusCode);

            var responseContent1 = await response1.Content.ReadAsStringAsync();
            var notification1 = JsonSerializer.Deserialize<NotificationResponseDTO>(responseContent1, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Assert.NotNull(notification1);
            Assert.NotEmpty(notification1.NotificationId);
            Assert.Equal(_testUserId, notification1.UserId);
            Assert.Equal(NotificationType.NewMessage, notification1.Type);
            Assert.False(notification1.IsRead);

            var orderStatusDto = new CreateNotificationDTO
            {
                UserId = _testUserId,
                Title = "Encomenda Enviada",
                Message = "Encomenda enviada para armazém",
                Type = NotificationType.OrderStatusChanged,
                RelatedTransactionId = 123
            };

            var json2 = JsonSerializer.Serialize(orderStatusDto, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var content2 = new StringContent(json2, Encoding.UTF8, "application/json");
            var response2 = await _client.PostAsync("/api/notification", content2);

            Assert.Equal(HttpStatusCode.Created, response2.StatusCode);

            var getResponse = await _client.GetAsync($"/api/notification/user/{_testUserId}");

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var getResponseContent = await getResponse.Content.ReadAsStringAsync();
            var notificationList = JsonSerializer.Deserialize<NotificationListDTO>(getResponseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Assert.NotNull(notificationList);
            Assert.Equal(2, notificationList.TotalCount);
            Assert.True(notificationList.HasNotifications);

            var unreadCountResponse1 = await _client.GetAsync($"/api/notification/user/{_testUserId}/unread-count");

            Assert.Equal(HttpStatusCode.OK, unreadCountResponse1.StatusCode);

            var unreadContent1 = await unreadCountResponse1.Content.ReadAsStringAsync();
            var unreadResult1 = JsonSerializer.Deserialize<Dictionary<string, int>>(unreadContent1, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Assert.NotNull(unreadResult1);
            Assert.Equal(2, unreadResult1["count"]);

            var markReadResponse = await _client.PutAsync(
                $"/api/notification/{notification1.NotificationId}/mark-read?userId={_testUserId}",
                null);

            Assert.Equal(HttpStatusCode.OK, markReadResponse.StatusCode);

            var markReadContent = await markReadResponse.Content.ReadAsStringAsync();

            Assert.Contains("marcada como lida", markReadContent);

            var unreadCountResponse2 = await _client.GetAsync($"/api/notification/user/{_testUserId}/unread-count");

            Assert.Equal(HttpStatusCode.OK, unreadCountResponse2.StatusCode);

            var unreadContent2 = await unreadCountResponse2.Content.ReadAsStringAsync();
            var unreadResult2 = JsonSerializer.Deserialize<Dictionary<string, int>>(unreadContent2, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Assert.NotNull(unreadResult2);
            Assert.Equal(1, unreadResult2["count"]);

            var markAllReadResponse = await _client.PutAsync(
                $"/api/notification/user/{_testUserId}/mark-all-read",
                null);

            Assert.Equal(HttpStatusCode.OK, markAllReadResponse.StatusCode);

            var markAllReadContent = await markAllReadResponse.Content.ReadAsStringAsync();

            Assert.Contains("notificações marcadas como lidas", markAllReadContent);

            var unreadCountResponse3 = await _client.GetAsync($"/api/notification/user/{_testUserId}/unread-count");

            Assert.Equal(HttpStatusCode.OK, unreadCountResponse3.StatusCode);

            var unreadContent3 = await unreadCountResponse3.Content.ReadAsStringAsync();
            var unreadResult3 = JsonSerializer.Deserialize<Dictionary<string, int>>(unreadContent3, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            Assert.NotNull(unreadResult3);
            Assert.Equal(0, unreadResult3["count"]);

            var onlyUnreadResponse = await _client.GetAsync($"/api/notification/user/{_testUserId}?onlyUnread=true");

            Assert.Equal(HttpStatusCode.OK, onlyUnreadResponse.StatusCode);
        }
    }
}