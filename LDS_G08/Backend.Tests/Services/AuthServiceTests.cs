using Backend.Data;
using Backend.Models;
using Backend.Models.DTOs;
using Backend.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Backend.Tests.Services
{
    /// <summary>
    /// Unitary tests of the methods in AuthService.
    /// </summary>
    public class AuthServiceTests : IDisposable
    {
        /// <summary>
        /// The context of the application
        /// </summary>
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// The authentication service instance to be used in the tests
        /// </summary>
        private readonly AuthService _authService;

        /// <summary>
        /// The setting to use on the configuration of the JWT
        /// </summary>
        private readonly JwtSettings _jwtSettings;

        /// <summary>
        /// Constructor that sets the values and configurations needed for running the tests
        /// </summary>
        public AuthServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);

            _jwtSettings = new JwtSettings
            {
                SecretKey = "TEST_KEY_1234567891011121314151617181920212223242526272829303132333435363738394041424344454647484950",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationInMinutes = 60,
                RefreshTokenExpirationInDays = 7
            };

            var jwtOptions = Options.Create(_jwtSettings);
            _authService = new AuthService(_context, jwtOptions);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Fact]
        public async Task TC049_RegisterWithValidData_ShouldCreateNewUser()
        {
            var request = new RegisterRequestDto
            {
                Name = "João Silva",
                Email = "joaosilva@gmail.com",
                Password = "passforte",
                BirthDate = new DateTime(1998, 6, 15),
                Phone = "+351 912345678",
                Location = "Lisboa",
                ProfileImage = "https://via.placeholder.com/151"
            };

            var result = await _authService.RegisterAsync(request);

            result.Should().NotBeNull();
            result.UserId.Should().BeGreaterThan(0);
            result.Name.Should().Be("João Silva");
            result.Email.Should().Be("joaosilva@gmail.com");
            result.IsAdmin.Should().BeFalse();
            result.AccessToken.Should().NotBeNullOrEmpty();
            result.RefreshToken.Should().NotBeNullOrEmpty();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == "joaosilva@gmail.com");
            user.Should().NotBeNull();
            user!.Name.Should().Be("João Silva");
            user.Phone.Should().Be("+351 912345678");
            user.Location.Should().Be("Lisboa");
            user.Password.Should().NotBe("passforte");
        }

        [Fact]
        public async Task TC051_RegisterWithAnEmailAlreadyUsed_MustNotBePossible()
        {
            var existingUser = new User
            {
                Name = "Utilizador Existente",
                Email = "joaosilva@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("password123"),
                BirthDate = new DateTime(1990, 1, 1),
                Phone = "+351 911111111",
                Location = "Porto",
                ProfileImage = "https://via.placeholder.com/151",
                IsAdmin = false,
                IsDeleted = false,
                Ads = [ ],
                RatingsReceived = [ ],
                UserRatingsPublished = [ ],
                AdRatingsPublished = [ ],
                ReportsAuthored = [ ],
                Favorites = [ ],
                TransactionsAsBuyer = [ ],
                RefreshTokens = [ ]
            };

            _context.Users.Add(existingUser);
            await _context.SaveChangesAsync();

            var request = new RegisterRequestDto
            {
                Name = "João Silva",
                Email = "joaosilva@gmail.com",
                Password = "Novapass",
                BirthDate = new DateTime(1995, 2, 2),
                Phone = "+351 922222222",
                Location = "Lisboa",
                ProfileImage = "https://via.placeholder.com/151"
            };

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _authService.RegisterAsync(request)
            );

            exception.Message.Should().Contain("This email is already associated to another account");
        }

        [Fact]
        public async Task TC052_RegisterWithAPhoneNumberInUse_MustNotBePossible()
        {
            var existingUser = new User
            {
                Name = "Utilizador Existente",
                Email = "existente@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("password123"),
                BirthDate = new DateTime(1990, 1, 1),
                Phone = "+351 912345678",
                Location = "Porto",
                ProfileImage = "https://via.placeholder.com/151",
                IsAdmin = false,
                IsDeleted = false,
                Ads = [ ],
                RatingsReceived = [ ],
                UserRatingsPublished = [ ],
                AdRatingsPublished = [ ],
                ReportsAuthored = [ ],
                Favorites = [ ],
                TransactionsAsBuyer = [ ],
                RefreshTokens = [ ]
            };

            _context.Users.Add(existingUser);
            await _context.SaveChangesAsync();

            var request = new RegisterRequestDto
            {
                Name = "João Silveu",
                Email = "novo@gmail.com",
                Password = "Novapass",
                BirthDate = new DateTime(1995, 2, 2),
                Phone = "+351 912345678",
                Location = "Lisboa",
                ProfileImage = "https://via.placeholder.com/151"
            };

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _authService.RegisterAsync(request)
            );

            exception.Message.Should().Contain("This phone number is already associated to another account");
        }

        [Fact]
        public async Task TC054_LoginWithValidCredentials_ShouldAuthenticateTheUser()
        {
            var password = "passforte";
            var user = new User
            {
                Name = "João Silva",
                Email = "joaosilva@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword(password),
                BirthDate = new DateTime(1998, 6, 15),
                Phone = "+351 912345678",
                Location = "Lisboa",
                ProfileImage = "https://via.placeholder.com/151",
                IsAdmin = false,
                IsDeleted = false,
                Ads = [ ],
                RatingsReceived = [ ],
                UserRatingsPublished = [ ],
                AdRatingsPublished = [ ],
                ReportsAuthored = [ ],
                Favorites = [ ],
                TransactionsAsBuyer = [ ],
                RefreshTokens = [ ]
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request = new LoginRequestDto
            {
                Email = "joaosilva@gmail.com",
                Password = "passforte"
            };

            var result = await _authService.LoginAsync(request);

            result.Should().NotBeNull();
            result.Email.Should().Be("joaosilva@gmail.com");
            result.Name.Should().Be("João Silva");
            result.AccessToken.Should().NotBeNullOrEmpty();
            result.RefreshToken.Should().NotBeNullOrEmpty();
            result.UserId.Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task TC055_LoginWithWrongPassword_MustNotAllowAndInform()
        {
            var user = new User
            {
                Name = "João Silva",
                Email = "joaosilva@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("passforte"),
                BirthDate = new DateTime(1998, 6, 15),
                Phone = "912345678",
                Location = "Lisboa",
                ProfileImage = "https://via.placeholder.com/151",
                IsAdmin = false,
                IsDeleted = false,
                Ads = [ ],
                RatingsReceived = [ ],
                UserRatingsPublished = [ ],
                AdRatingsPublished = [ ],
                ReportsAuthored = [ ],
                Favorites = [ ],
                TransactionsAsBuyer = [ ],
                RefreshTokens = [ ]
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request = new LoginRequestDto
            {
                Email = "joaosilva@gmail.com",
                Password = "passerrada"
            };

            var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _authService.LoginAsync(request)
            );

            exception.Message.Should().Contain("The email or the password are incorrect");
        }

        [Fact]
        public async Task TC056_LoginWithWrongPassword5Times_MustBlockAccountFor30Minutes()
        {
            var user = new User
            {
                Name = "João Silva",
                Email = "joaosilva@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("passforte"),
                BirthDate = new DateTime(1998, 6, 15),
                Phone = "912345678",
                Location = "Lisboa",
                ProfileImage = "https://via.placeholder.com/151",
                IsAdmin = false,
                IsDeleted = false,
                Ads = [ ],
                RatingsReceived = [ ],
                UserRatingsPublished = [ ],
                AdRatingsPublished = [ ],
                ReportsAuthored = [ ],
                Favorites = [ ],
                TransactionsAsBuyer = [ ],
                RefreshTokens = [ ]
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var request = new LoginRequestDto
            {
                Email = "joaosilva@gmail.com",
                Password = "passerrada"
            };

            for (int i = 0; i < 4; i++)
            {
                await Assert.ThrowsAsync<UnauthorizedAccessException>(
                    async () => await _authService.LoginAsync(request)
                );
            }

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _authService.LoginAsync(request)
            );

            exception.Message.Should().Contain("blocked for 30 minutes");

            var updatedUser = await _context.Users.FindAsync(user.UserId);
            updatedUser!.FailedLoginAttempts.Should().Be(5);
            updatedUser.LockedUntil.Should().NotBeNull();
            updatedUser.LockedUntil.Should().BeAfter(DateTime.UtcNow);
        }
    }
}