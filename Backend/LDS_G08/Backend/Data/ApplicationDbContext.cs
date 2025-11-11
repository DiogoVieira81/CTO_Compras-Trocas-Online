using Backend.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Backend.Data
{
    /// <summary>
    /// The applications DbContext — consists in the EF Core mapping between the classes and the database.
    /// </summary>
    /// <remarks>
    /// Contains the DbSets and configurations via Fluent API.
    /// </remarks>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// Creates a new instance of the context with the given options.
        /// </summary>
        /// <param name="options">The options used by the DbContext.</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public ApplicationDbContext() { }

        /// <summary>
        /// Mehtod responsible for configuring the database to be used in this context.
        /// </summary>
        /// <param name="optionsBuilder">The builder used to configure the context.</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false)
                    .AddEnvironmentVariables()
                    .Build();

                var rawConnection = config.GetConnectionString("DefaultConnection");
                var dbPassword = config["DB_PASSWORD"];
                var connectionString = "";

                try
                {
                    if (string.IsNullOrWhiteSpace(rawConnection))
                        throw new InvalidOperationException("Connection string 'DefaultConnection' não encontrada em appsettings.json.");

                    if (string.IsNullOrWhiteSpace(dbPassword))
                        throw new InvalidOperationException("DB_PASSWORD não configurada (user-secrets/env).");

                    connectionString = rawConnection.Replace("{PASSWORD}", dbPassword ?? string.Empty);
                    var masked = connectionString;
                    if (!string.IsNullOrEmpty(dbPassword))
                        masked = masked.Replace(dbPassword, "***");
                    Console.WriteLine($"[Debug] Using connection: {masked}");

                    optionsBuilder
                    .UseLazyLoadingProxies()
                    .UseSqlServer(connectionString);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }
        }

        /// <summary>The users DbSet.</summary>
        public DbSet<User> Users { get; set; } = null!;

        /// <summary>The ads DbSet.</summary>
        public DbSet<Ad> Ads { get; set; } = null!;

        /// <summary>DbSet of the reviews to users.</summary>
        public DbSet<UserRating> UserRatings { get; set; } = null!;

        /// <summary>DbSet of the ads ratings.</summary>
        public DbSet<AdRating> AdRatings { get; set; } = null!;

        /// <summary>DbSet of reports.</summary>
        public DbSet<Report> Reports { get; set; } = null!;

        /// <summary>DbSet of the ads images.</summary>
        public DbSet<ImageAd> ImageAds { get; set; } = null!;

        /// <summary>DbSet of categories.</summary>
        public DbSet<Category> Categories { get; set; } = null!;

        /// <summary>DbSet of favorites.</summary>
        public DbSet<Favorite> Favorites { get; set; } = null!;

        /// <summary>DbSet of transactions.</summary>
        public DbSet<Transaction> Transactions { get; set; } = null!;

        /// <summary>DbSet of the refresh tokens.</summary>
        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

        /// <summary>
        /// Configures the model (tables, keys, relationships and constraints).
        /// </summary>
        /// <param name="modelBuilder">The model builder of EF Core.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<User>().HasKey(u => u.UserId);
            modelBuilder.Entity<Ad>().HasKey(a => a.AdId);
            modelBuilder.Entity<UserRating>().HasKey(ur => ur.UserRatingId);
            modelBuilder.Entity<AdRating>().HasKey(ar => ar.AdRatingId);
            modelBuilder.Entity<Report>().HasKey(r => r.ReportId);
            modelBuilder.Entity<ImageAd>().HasKey(i => i.ImageId);
            modelBuilder.Entity<Category>().HasKey(c => c.CategoryId);
            modelBuilder.Entity<Transaction>().HasKey(t => t.TransactionId);
            modelBuilder.Entity<RefreshToken>().HasKey(rt => rt.RefreshTokenId);
            modelBuilder.Entity<Favorite>()
                .HasKey(f => new { f.UserId, f.AdId });

            modelBuilder.Entity<Ad>()
                .HasOne(a => a.Category)
                .WithMany(c => c.Ads)
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ad>()
                .HasOne(a => a.Seller)
                .WithMany(u => u.Ads)
                .HasForeignKey(a => a.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ImageAd>()
                .HasOne(i => i.Ad)
                .WithMany(a => a.Images)
                .HasForeignKey(i => i.AdId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Report>()
                .HasOne(r => r.Ad)
                .WithMany(a => a.Reports)
                .HasForeignKey(r => r.AdId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Report>()
                .HasOne(r => r.Author)
                .WithMany(u => u.ReportsAuthored)
                .HasForeignKey(r => r.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Favorite>().HasKey(f => new { f.UserId, f.AdId });

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Ad)
                .WithMany(a => a.FavoritedBy)
                .HasForeignKey(f => f.AdId)
                .OnDelete(DeleteBehavior.Cascade);



            modelBuilder.Entity<UserRating>()
                .HasOne(ur => ur.Rater)
                .WithMany(u => u.UserRatingsPublished)
                .HasForeignKey(ur => ur.RaterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserRating>()
                .HasOne(ur => ur.Rated)
                .WithMany(u => u.RatingsReceived)
                .HasForeignKey(ur => ur.RatedId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AdRating>()
                .HasOne(ar => ar.Ad)
                .WithMany(a => a.AdRatings)
                .HasForeignKey(ar => ar.AdId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AdRating>()
                .HasOne(ar => ar.Rater)
                .WithMany(u => u.AdRatingsPublished)
                .HasForeignKey(ar => ar.RaterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Buyer)
                .WithMany(u => u.TransactionsAsBuyer)
                .HasForeignKey(t => t.BuyerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Ad)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AdId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_User_Avg_Rating_Value",
                    "[AvgRating] >= 1 AND [AvgRating] <= 5"));

                entity.Property(u => u.AvgRating).HasPrecision(3, 2);

                entity.Property(u => u.Name).HasMaxLength(50);

                entity.Property(u => u.Email).HasMaxLength(50);

                entity.HasIndex(u => u.Email).IsUnique();

                entity.Property(u => u.Phone).HasMaxLength(14);

                entity.HasIndex(u => u.Phone).IsUnique();

                entity.Property(u => u.Password).HasMaxLength(200);

                entity.Property(u => u.Location).HasMaxLength(50);

                entity.Property(u => u.ProfileImage).HasMaxLength(200);

                entity.Property(u => u.FailedLoginAttempts).HasDefaultValue(0);
            });


            modelBuilder.Entity<Ad>(entity =>
            {
                entity.Property(a => a.Price).HasPrecision(18, 2);

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_Price_Higher_That_0_Or_Null",
                    "[Price] > 0 OR [Price] IS NULL"));

                entity.Property(a => a.AvgRating).HasPrecision(3, 2);

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_User_Avg_Rating_Value",
                    "[AvgRating] >= 1 AND [AvgRating] <= 5"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_Category_Id_Higher_That_0",
                    "[CategoryId] > 0"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_Seller_Id_Higher_That_0",
                    "[SellerId] > 0"));

                entity.Property(u => u.Title).HasMaxLength(60);

                entity.Property(u => u.Description).HasMaxLength(300);

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_State_Allowed_Values",
                    "[State] IN ('Novo', 'Em bom estado', 'Usado')"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_Quantity_Allowed_Value",
                    "[Quantity] BETWEEN 0 AND 1000"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_Sending_Cost_Value",
                    "[SendingCost] >= 0 OR [SendingCost] IS NULL"));

                entity.Property(a => a.SendingCost).HasPrecision(18, 2);
            });

            modelBuilder.Entity<UserRating>(entity =>
            {
                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_Rater_Id_Higher_That_0",
                    "[RaterId] > 0"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_Rated_Id_Higher_That_0",
                    "[RatedId] > 0"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_Rating_Value_Range",
                    "[Rating] BETWEEN 1 AND 5"));

                entity.Property(u => u.Comment).HasMaxLength(100);

                entity.Property(u => u.ImageURL).HasMaxLength(200);
            });

            modelBuilder.Entity<Report>(entity =>
            {
                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_Author_Id_Higher_That_0",
                    "[AuthorId] > 0"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_Ad_Id_Higher_That_0",
                    "[AdId] > 0"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_Reason_Allowed_Values",
                    "[Reason] IN ('Dados de vendedor errados', " +
                    "'Problemas com o artigo/serviço', " +
                    "'Anúncio enganoso (não fraudulento)', " +
                    "'Fraude', 'Conteúdo ofensivo ou de mau gosto')"));

                entity.Property(u => u.Description).HasMaxLength(300);

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_State_Allowed_Values",
                    "[State] IN ('Aprovada', 'Negada', 'Em análise')"));
            });

            modelBuilder.Entity<AdRating>(entity =>
            {
                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_(Ad)_Ad_Id_Higher_That_0",
                    "[AdId] > 0"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_(Ad)_Rater_Id_Higher_That_0",
                    "[RaterId] > 0"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_(Ad)_Rating_Value_Range",
                    "[Rating] BETWEEN 1 AND 5"));

                entity.Property(u => u.Comment).HasMaxLength(100);

                entity.Property(u => u.ImageURL).HasMaxLength(200);
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.Property(t => t.Value).HasPrecision(18, 2);

                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_(Transaction)_Value_Higher_That_0",
                    "[Value] > 0"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_(Transaction)_Ad_Id_Higher_That_0",
                    "[AdId] > 0"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_Buyer_Id_Higher_That_0",
                    "[BuyerId] > 0"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_(Transaction)_Quantity_Higher_That_0",
                    "[Quantity] > 0"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_(Transaction)_State_Allowed_Values",
                    "[State] IN ('Pendente', 'Enviado para o armazém', 'Recebido')"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_Paymment Method_Allowed_Values",
                    "[PaymentMethod] IN ('MBWay', 'Cartão Bancário')"));
            });

            modelBuilder.Entity<ImageAd>(entity =>
            {
                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_(Image)_Ad_Id_Higher_That_0",
                    "[AdId] > 0"));

                entity.Property(u => u.ImageURL).HasMaxLength(200);
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(u => u.Name).IsUnique();
            });

            modelBuilder.Entity<Favorite>(entity =>
            {
                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_(Favourite)_User_Id_Higher_That_0",
                    "[UserId] > 0"));

                entity.ToTable(t => t.HasCheckConstraint(
                    "RI_(Favourite)_Ad_Id_Higher_That_0",
                    "[AdId] > 0"));
            });

            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.Property(rt => rt.Token).HasMaxLength(200);
                entity.HasIndex(rt => rt.Token).IsUnique();
            });
        }
    }
}