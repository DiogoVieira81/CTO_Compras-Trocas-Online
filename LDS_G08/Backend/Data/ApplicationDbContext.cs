using Backend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;

namespace Backend.Data
{
    /// <summary>
    /// DbContext da aplicação — consiste no mapeamento EF Core entre as classes e a base de dados.
    /// </summary>
    /// <remarks>
    /// Contém os DbSets e configurações via Fluent API.
    /// </remarks>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// Cria uma nova instância do contexto com as opções fornecidas.
        /// </summary>
        /// <param name="options">Opções utilizadas pelo DbContext.</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public ApplicationDbContext()
        {
        }

        /// <summary>
        ///  Método responsável opr configurar a base de dados a ser usada neste contexto.
        /// </summary>
        /// <param name="optionsBuilder">Construtor utilizado para configurar o contexto.</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false)
                    .AddUserSecrets<ApplicationDbContext>(optional: true)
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

        /// <summary>DbSet de utilizadores.</summary>
        public DbSet<User> Users { get; set; }

        /// <summary>DbSet de anúncios.</summary>
        public DbSet<Ad> Ads { get; set; }

        /// <summary>DbSet de avaliações a utilizadores.</summary>
        public DbSet<UserRating> UserRatings { get; set; }

        /// <summary>DbSet de avaliações a anúncios.</summary>
        public DbSet<AdRating> AdRatings { get; set; }

        /// <summary>DbSet de denúncias.</summary>
        public DbSet<Report> Reports { get; set; }

        /// <summary>DbSet de imagens de anúncios.</summary>
        public DbSet<ImageAd> ImageAds { get; set; }

        /// <summary>DbSet de categorias.</summary>
        public DbSet<Category> Categories { get; set; }

        /// <summary>DbSet de favoritos.</summary>
        public DbSet<Favorite> Favorites { get; set; }

        /// <summary>DbSet de transacções.</summary>
        public DbSet<Transaction> Transactions { get; set; }

        /// <summary>
        /// Configura o modelo (tabelas, chaves, relacionamentos e constraints).
        /// </summary>
        /// <param name="modelBuilder">Construtor do modelo do EF Core.</param>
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
            modelBuilder.Entity<Favorite>()
                .HasKey(f => new { f.UserId, f.AdId });

            // Relations: Ad -> Category (many-to-one)
            modelBuilder.Entity<Ad>()
                .HasOne(a => a.Category)
                .WithMany(c => c.Ads)
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ad -> Seller (User)
            modelBuilder.Entity<Ad>()
                .HasOne(a => a.Seller)
                .WithMany(u => u.Ads)
                .HasForeignKey(a => a.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Images -> Ad
            modelBuilder.Entity<ImageAd>()
                .HasOne(i => i.Ad)
                .WithMany(a => a.Images)
                .HasForeignKey(i => i.AdId)
                .OnDelete(DeleteBehavior.Cascade);

            // Report -> Ad, Report -> Author(User)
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

            // Favorites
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

            // UserRating: two relations to User (Rater and Rated)
            modelBuilder.Entity<UserRating>()
                .HasOne(ur => ur.Rater)
                .WithMany(u => u.UserRatingsPublished)
                .HasForeignKey(ur => ur.RaterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserRating>()
                .HasOne(ur => ur.Rated)
                .WithMany(u => u.RatingsReceived)
                .HasForeignKey(ur => ur.RatedId)
                .OnDelete(DeleteBehavior.Restrict);

            // AdRating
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

            // Transaction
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

            // Property tuning (optional): precision for decimals
            modelBuilder.Entity<Ad>()
                .Property(a => a.Price).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Ad>()
                .Property(a => a.SendingCost).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Ad>()
                .Property(a => a.AvgRating).HasColumnType("decimal(3,2)");

            modelBuilder.Entity<User>()
                .Property(u => u.AvgRating).HasColumnType("decimal(3,2)");

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Value).HasColumnType("decimal(18,2)");
        }
    }
}
