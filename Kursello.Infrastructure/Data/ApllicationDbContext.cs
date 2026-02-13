using Microsoft.EntityFrameworkCore;
using Kursello.Domain.Entities;

namespace Kursello.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Master> Masters { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderResponse> OrderResponses { get; set; }
        public DbSet<MasterPortfolio> MasterPortfolios { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
                entity.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.LastName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.Phone).HasMaxLength(20);
                entity.Property(u => u.AvatarUrl).HasMaxLength(500);
                entity.Property(u => u.CreatedAt).IsRequired();
                entity.Property(u => u.UpdatedAt).IsRequired();

                // Relationships - убираем каскадное удаление для избежания циклов
                entity.HasMany(u => u.Orders)
                    .WithOne(o => o.Customer)
                    .HasForeignKey(o => o.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict); // Изменено с Cascade на Restrict

                entity.HasMany(u => u.SentMessages)
                    .WithOne(m => m.Sender)
                    .HasForeignKey(m => m.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.ReceivedMessages)
                    .WithOne(m => m.Receiver)
                    .HasForeignKey(m => m.ReceiverId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.RefreshTokens)
                    .WithOne(rt => rt.User)
                    .HasForeignKey(rt => rt.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Master configuration (inherits from User)
            modelBuilder.Entity<Master>(entity =>
            {
                entity.HasBaseType<User>();
                entity.Property(m => m.Specialization).HasMaxLength(200);
                entity.Property(m => m.Description).HasMaxLength(1000);
                entity.Property(m => m.Rating).HasPrecision(3, 2).HasDefaultValue(0);
                entity.Property(m => m.CompletedOrders).HasDefaultValue(0);
                entity.Property(m => m.ExperienceYears).HasDefaultValue(0);

                // Relationships - убираем каскадное удаление
                entity.HasMany(m => m.Portfolio)
                    .WithOne(p => p.Master)
                    .HasForeignKey(p => p.MasterId)
                    .OnDelete(DeleteBehavior.Restrict); // Изменено с Cascade на Restrict

                entity.HasMany(m => m.OrderResponses)
                    .WithOne(r => r.Master)
                    .HasForeignKey(r => r.MasterId)
                    .OnDelete(DeleteBehavior.Restrict); // Изменено с Cascade на Restrict
            });

            // Order configuration
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.Id);
                entity.Property(o => o.Title).IsRequired().HasMaxLength(200);
                entity.Property(o => o.Description).IsRequired();
                entity.Property(o => o.Budget).HasPrecision(18, 2);
                entity.Property(o => o.ImageUrl).HasMaxLength(500);
                entity.Property(o => o.Status)
                    .IsRequired()
                    .HasConversion<string>()
                    .HasMaxLength(20);
                entity.Property(o => o.CreatedAt).IsRequired();
                entity.Property(o => o.UpdatedAt).IsRequired();

                // Relationships
                entity.HasOne(o => o.Customer)
                    .WithMany(u => u.Orders)
                    .HasForeignKey(o => o.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict); // Согласовано с User конфигурацией

                entity.HasOne(o => o.AcceptedMaster)
                    .WithMany()
                    .HasForeignKey(o => o.AcceptedMasterId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(o => o.Responses)
                    .WithOne(r => r.Order)
                    .HasForeignKey(r => r.OrderId)
                    .OnDelete(DeleteBehavior.Restrict); // Изменено с Cascade на Restrict
            });

            // OrderResponse configuration
            modelBuilder.Entity<OrderResponse>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Message).IsRequired();
                entity.Property(r => r.ProposedPrice).HasPrecision(18, 2).IsRequired();
                entity.Property(r => r.CreatedAt).IsRequired();

                // Relationships - убираем каскадное удаление
                entity.HasOne(r => r.Order)
                    .WithMany(o => o.Responses)
                    .HasForeignKey(r => r.OrderId)
                    .OnDelete(DeleteBehavior.Restrict); // Изменено с Cascade на Restrict

                entity.HasOne(r => r.Master)
                    .WithMany(m => m.OrderResponses)
                    .HasForeignKey(r => r.MasterId)
                    .OnDelete(DeleteBehavior.Restrict); // Изменено с Cascade на Restrict

                // Ensure one response per master per order
                entity.HasIndex(r => new { r.OrderId, r.MasterId }).IsUnique();
            });

            // MasterPortfolio configuration
            modelBuilder.Entity<MasterPortfolio>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Title).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Description).IsRequired();
                entity.Property(p => p.ImageUrl).IsRequired().HasMaxLength(500);
                entity.Property(p => p.CreatedAt).IsRequired();

                // Relationships
                entity.HasOne(p => p.Master)
                    .WithMany(m => m.Portfolio)
                    .HasForeignKey(p => p.MasterId)
                    .OnDelete(DeleteBehavior.Restrict); // Согласовано с Master конфигурацией
            });

            // Message configuration
            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Content).IsRequired();
                entity.Property(m => m.SentAt).IsRequired();
                entity.Property(m => m.IsRead).IsRequired().HasDefaultValue(false);

                // Relationships
                entity.HasOne(m => m.Sender)
                    .WithMany(u => u.SentMessages)
                    .HasForeignKey(m => m.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(m => m.Receiver)
                    .WithMany(u => u.ReceivedMessages)
                    .HasForeignKey(m => m.ReceiverId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Index for better query performance
                entity.HasIndex(m => new { m.SenderId, m.ReceiverId });
                entity.HasIndex(m => new { m.ReceiverId, m.SenderId });
                entity.HasIndex(m => m.SentAt);
            });

            // RefreshToken configuration
            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(rt => rt.Id);
                entity.Property(rt => rt.Token).IsRequired().HasMaxLength(500);
                entity.Property(rt => rt.Expires).IsRequired();
                entity.Property(rt => rt.Created).IsRequired();
                entity.Property(rt => rt.CreatedByIp).IsRequired().HasMaxLength(50);
                entity.Property(rt => rt.RevokedByIp).HasMaxLength(50);
                entity.Property(rt => rt.ReplacedByToken).HasMaxLength(500);

                // Relationships
                entity.HasOne(rt => rt.User)
                    .WithMany(u => u.RefreshTokens)
                    .HasForeignKey(rt => rt.UserId)
                    .OnDelete(DeleteBehavior.Cascade); // Оставляем каскад только для RefreshTokens

                // Index for better performance
                entity.HasIndex(rt => rt.Token);
                entity.HasIndex(rt => rt.UserId);
            });
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is User && (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entityEntry in entries)
            {
                if (entityEntry.State == EntityState.Added)
                {
                    ((User)entityEntry.Entity).CreatedAt = DateTime.UtcNow;
                }

                ((User)entityEntry.Entity).UpdatedAt = DateTime.UtcNow;
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}