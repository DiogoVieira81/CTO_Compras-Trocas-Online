using Backend.Data;
using Backend.Models;
using Backend.Services;
using Backend.Services.Interfaces;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;

namespace Backend
{
    public class Program
    {
        public static void Main(string[ ] args)
        {
            if (File.Exists(".env"))
            {
                Env.Load();
                Console.WriteLine("[Config] Loaded .env file");
            }
            else
            {
                Console.WriteLine("[Config] No .env file found, using environment variables");
            }

            var builder = WebApplication.CreateBuilder(args);
            var config = builder.Configuration;

            builder.Services.AddControllers()
                    .AddJsonOptions(options =>
                        {
                            options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                            options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
                        });

            builder.Services.AddScoped<IReportService, ReportService>();

            #region SQL and Redis databases configuration

            var rawConnection = config.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(rawConnection))
            {
                rawConnection = "placeholder-rawConnection-please-change-1234567890123456";
                Console.WriteLine("[DB] rawConnection not not found in appsettings. Using development fallback connection string.");
            }

            var dbPassword = config["DB_PASSWORD"];
            var redisPassword = config["REDIS_DF_USER_PASSWORD"];

            string connectionString;
            if (rawConnection.Contains("{PASSWORD}"))
            {
                if (string.IsNullOrWhiteSpace(dbPassword))
                {
                    dbPassword = "placeholder-dbPassword-please-change-1234567890123456";
                    Console.WriteLine("[DB] DB_PASSWORD not set. Using development fallback database password.");
                }
                connectionString = rawConnection.Replace("{PASSWORD}", dbPassword);
            }
            else
            {
                connectionString = rawConnection;
            }

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                    options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
                    options.JsonSerializerOptions.UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Skip;
                });

            builder.Services.AddScoped<IAdService, AdService>();

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseLazyLoadingProxies().UseSqlServer(connectionString));

            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            if (redisPassword != null && !builder.Environment.IsEnvironment("Test"))
            {
                builder.Services.AddSingleton<IRedisService>(sp =>
                    new RedisService(redisPassword)
                );
            }
            else
            {
                Console.WriteLine("Skipping RedisService registration (no password or running in Test env).");
            }

            #endregion

            #region authentication and authorization - jwt configuration

            var jwtSecretKey = config["JWT_SECRET_KEY"];
            if (string.IsNullOrWhiteSpace(jwtSecretKey))
            {

                jwtSecretKey = "placeholder-secret-please-change-1234567890123456";
                Console.WriteLine("[JWT] JWT_SECRET_KEY not set. Using development fallback secret.");
            }
            else
            {
                Console.WriteLine("[JWT Config] JWT_SECRET_KEY loaded from the settings.");
            }

            var jwtSettings = new JwtSettings
            {
                SecretKey = jwtSecretKey,
                Issuer = config["JwtSettings:Issuer"] ?? "LDS_G08_Backend",
                Audience = config["JwtSettings:Audience"] ?? "LDS_G08_Clients",
                ExpirationInMinutes = int.Parse(config["JwtSettings:ExpirationInMinutes"] ?? "60"),
                RefreshTokenExpirationInDays = int.Parse(config["JwtSettings:RefreshTokenExpirationInDays"] ?? "7")
            };

            builder.Services.AddSingleton(Options.Create(jwtSettings));

            Console.WriteLine($"[JWT Config] SecretKey length: {jwtSettings.SecretKey.Length} chars");
            Console.WriteLine($"[JWT Config] Issuer: {jwtSettings.Issuer}");
            Console.WriteLine($"[JWT Config] Audience: {jwtSettings.Audience}");

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });

            builder.Services.AddAuthorization();

            #endregion

            #region service configuration

            builder.Services.AddScoped<AuthService>();

            builder.Services.AddScoped<IAdService, AdService>();

            builder.Services.AddScoped<INotificationService, NotificationService>();

            builder.Services.AddScoped<IFavoriteService, FavoriteService>();

            builder.Services.AddScoped<IChatService, ChatService>();
            builder.Services.AddSingleton<IChatRealTimeService, ChatRealTimeService>();

            builder.Services.AddScoped<IUserService, UserService>();

            builder.Services.AddScoped<ITransactionService, TransactionService>();

            builder.Services.AddScoped<IReviewService, ReviewService>();

            builder.Services.AddScoped<IAdminService, AdminService>();

            builder.Services.AddHostedService<Services.Background.AdCleanupService>();

            #endregion

            #region swagger and local storage configuration

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "LDS G08 API",
                    Version = "v1",
                    Description = "Backend API of CTO"
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Insira o token JWT no formato: Bearer {seu token}"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddScoped<ICartService, CartService>();

            var app = builder.Build();


            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "LDS G08 API v1");
                c.RoutePrefix = "swagger";
            });

            #endregion

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseSession();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

            app.Run();
        }
    }
}