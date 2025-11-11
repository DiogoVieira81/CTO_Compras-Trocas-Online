using Backend.Data;
using Backend.Models.DTOs;
using Backend.Services;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Backend.Tests.Controllers
{
    /// <summary>
    /// Integration tests to the methods in AuthController.
    /// </summary>
    public class AuthControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        /// <summary>
        /// The object that allows the sending and recieving of HTTP requests and responses
        /// </summary>
        private readonly HttpClient _client;

        /// <summary>
        /// The object that creates the environment for the execution of integration tests
        /// </summary>
        private readonly WebApplicationFactory<Program> _factory;

        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

        /// <summary>
        /// Constructor method to inicialize de variables needed for the propper execution of the tests
        /// </summary>
        /// <remarks>
        /// Clears the existing DBContext associated with the SQL database and inicializes an InMemory database for the tests
        /// </remarks>
        /// <param name="factory">Allows the execution of end to end integration tests</param>
        public AuthControllerTests(WebApplicationFactory<Program> factory)
        {
            var inMemoryDbName = $"TestDb_{Guid.NewGuid()}";

            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll(typeof(DbContextOptions<ApplicationDbContext>));
                    services.RemoveAll(typeof(IRedisService));
                    services.RemoveAll(typeof(IChatRealTimeService));
                    services.RemoveAll(typeof(IChatService));
                    services.RemoveAll(typeof(INotificationService));
                    services.RemoveAll(typeof(IReviewService));

                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseInMemoryDatabase(inMemoryDbName);
                    });

                    services.RemoveAll<RedisService>();
                    services.RemoveAll<IRedisService>();
                    services.RemoveAll<ChatRealTimeService>();
                    services.RemoveAll<IChatService>();
                });
            });

            if (_factory != null)
            {
                using (var scope = _factory.Services.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    db.Database.EnsureCreated();
                }
            }
            else
            {
                throw new Exception("The _factory wasn't inicialized");
            }

            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task ITC026_CompleteAuthLifecycle_RegisterLoginRefreshAndLogout_ShouldWorkEndToEnd()
        {
            var registerDto = new RegisterRequestDto
            {
                Name = "Test User",
                Email = "MarcoAntonio@gmail.com",
                Password = "Password456",
                BirthDate = new DateTime(1995, 5, 15),
                Phone = "+351 912345678",
                Location = "Porto, Portugal",
                ProfileImage = "https://example.com/profile.jpg"
            };

            var registerContent = JsonContent.Create(registerDto);
            var registerResponse = await _client.PostAsync("/api/auth/register", registerContent);

            Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);

            var registerResult = await registerResponse.Content.ReadFromJsonAsync<AuthResponseDto>();

            Assert.NotNull(registerResult);
            Assert.Equal(registerDto.Email, registerResult.Email);

            var accessToken = registerResult.AccessToken;
            var refreshToken = registerResult.RefreshToken;

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var meResponse1 = await _client.GetAsync("/api/auth/me");

            Assert.Equal(HttpStatusCode.OK, meResponse1.StatusCode);

            var logoutResponse = await _client.PostAsync("/api/auth/logout", null);

            Assert.Equal(HttpStatusCode.OK, logoutResponse.StatusCode);

            var refreshDto = new RefreshTokenRequestDto { RefreshToken = refreshToken };
            var refreshResponse = await _client.PostAsJsonAsync("/api/auth/refresh", refreshDto);

            Assert.Equal(HttpStatusCode.Unauthorized, refreshResponse.StatusCode);

            var duplicateRegisterResponse = await _client.PostAsJsonAsync("/api/auth/register", registerDto);

            Assert.Equal(HttpStatusCode.BadRequest, duplicateRegisterResponse.StatusCode);

            var invalidLoginDto = new LoginRequestDto { Email = registerDto.Email, Password = "WrongPass1" };
            var invalidLoginResponse = await _client.PostAsJsonAsync("/api/auth/login", invalidLoginDto);

            Assert.Equal(HttpStatusCode.Unauthorized, invalidLoginResponse.StatusCode);

            var loginRequestDTO = new LoginRequestDto
            {
                Email = registerDto.Email,
                Password = registerDto.Password,
            };

            var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginRequestDTO);

            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        }
    }
}