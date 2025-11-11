using Backend.Data;
using Backend.Models.DTOs;
using Backend.Services;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System.Net;
using System.Net.Http.Json;

namespace Backend.Tests.Controllers
{
    public class ChatControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly Mock<IRedisService> _redisMock;
        private readonly List<ChatMessageDto> _mockMessages;


        public ChatControllerTests(WebApplicationFactory<Program> factory)
        {
            _redisMock = new Mock<IRedisService>();
            _mockMessages = new List<ChatMessageDto>();

            _redisMock.Setup(r => r.SendMessageAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<TimeSpan?>()))
                  .ReturnsAsync((int sender, int receiver, string msg, TimeSpan? retention) =>
                  {
                      var message = new ChatMessageDto(
                          MessageId: Guid.NewGuid().ToString(),
                          SenderId: sender,
                          ReceiverId: receiver,
                          Content: msg,
                          Timestamp: DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                          Read: false
                      );
                      _mockMessages.Add(message);
                      return message.MessageId;
                  });

            _redisMock.Setup(r => r.GetChatHistoryAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>()))
                      .ReturnsAsync((int userA, int userB, long start, long end, int skip, int take) =>
                      {
                          return _mockMessages.Where(m =>
                              (m.SenderId == userA && m.ReceiverId == userB) ||
                              (m.SenderId == userB && m.ReceiverId == userA))
                              .OrderBy(m => m.Timestamp)
                              .Skip(skip)
                              .Take(take)
                              .ToList();
                      });

            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var dbDescriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                    if (dbDescriptor != null)
                        services.Remove(dbDescriptor);

                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseInMemoryDatabase($"TestDb_Chat_{Guid.NewGuid()}");
                    });

                    var redisDescriptors = services.Where(d => d.ServiceType == typeof(IRedisService)).ToList();
                    foreach (var d in redisDescriptors)
                    {
                        services.Remove(d);
                    }

                    services.AddSingleton<IRedisService>(_redisMock.Object);
                });
            });
        }

        [Fact]
        public async Task ITC015_SendMessage_And_GetHistory_ShouldWorkEndToEnd()
        {
            var client = _factory.CreateClient();

            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var registerUser1 = new RegisterRequestDto
            {
                Name = "User1",
                Email = "user1@example.com",
                Password = "passeteste1",
                BirthDate = new DateTime(1998, 6, 15),
                Phone = "+351 913000001",
                Location = "Lisboa, Portugal",
                ProfileImage = "https://img.com/alice.png"
            };

            var registerUser2 = new RegisterRequestDto
            {
                Name = "User2",
                Email = "user2@example.com",
                Password = "passeteste2",
                BirthDate = new DateTime(1998, 6, 15),
                Phone = "+351 913000002",
                Location = "Porto, Portugal",
                ProfileImage = "https://img.com/bob.png"
            };

            var user1Response = await client.PostAsJsonAsync("/api/auth/register", registerUser1);
            var user2Response = await client.PostAsJsonAsync("/api/auth/register", registerUser2);

            Assert.Equal(HttpStatusCode.Created, user1Response.StatusCode);
            Assert.Equal(HttpStatusCode.Created, user2Response.StatusCode);

            var user1Auth = await user1Response.Content.ReadFromJsonAsync<AuthResponseDto>();
            var user2Auth = await user2Response.Content.ReadFromJsonAsync<AuthResponseDto>();

            Assert.NotNull(user1Auth);
            Assert.NotNull(user2Auth);

            var user1Id = user1Auth.UserId;
            var user2Id = user2Auth.UserId;

            client.DefaultRequestHeaders.Authorization =
    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", user1Auth!.AccessToken);

            var messageDto = new
            {
                SenderId = user1Id,
                ReceiverId = user2Id,
                Message = "Olá, tudo bem?"
            };

            var sendResponse = await client.PostAsJsonAsync("/api/chat/send", messageDto);
            Assert.Equal(HttpStatusCode.OK, sendResponse.StatusCode);

            var messageId = await sendResponse.Content.ReadAsStringAsync();
            Assert.False(string.IsNullOrEmpty(messageId));

            var historyResponse = await client.GetAsync($"/api/chat/{user1Id}/{user2Id}");
            Assert.Equal(HttpStatusCode.OK, historyResponse.StatusCode);

            var history = await historyResponse.Content.ReadFromJsonAsync<List<ChatMessageDto>>();
            Assert.NotNull(history);
            Assert.NotEmpty(history);

            var msg = history.Last();

            Assert.Equal("Olá, tudo bem?", msg.Content);
            Assert.Equal(user1Id, msg.SenderId);
            Assert.Equal(user2Id, msg.ReceiverId);
            Assert.False(msg.Read);
        }
    }
}