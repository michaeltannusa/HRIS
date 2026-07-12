using HRIS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRIS.Infrastructure.Context
{
    internal class HRISContext : DbContext
    {
        public HRISContext(DbContextOptions<HRISContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");

                entity.HasKey(u => u.Id);

                entity.Property(u => u.Id)
                      .HasColumnType("uuid")
                      .HasDefaultValueSql("gen_random_uuid()")
                      .ValueGeneratedOnAdd();

                entity.HasIndex(u => u.Username).IsUnique();
                entity.Property(u => u.Username)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(u => u.PasswordHash)
                      .IsRequired();

                entity.Property(u => u.IsActive)
                      .HasDefaultValue(true);

                entity.Property(u => u.CreatedAt)
                      .HasDefaultValueSql("NOW()");

                var adminId = Guid.Parse("00000000-0000-0000-0000-000000000001");

                entity.HasData(new User
                {
                    Id = adminId,
                    Username = "admin",
                    FirstName = "Admin",
                    Email = "admin@hris.com",
                    PasswordHash = "$2a$11$JFBD4SHTGJFfrBTlAtudOuZJ9QSV9Oifktpo7439oSM96jTRNiB4W", //AdminHris123
                    IsActive = true,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    RefreshToken = string.Empty,
                    RefreshTokenExpiry = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                });
            });
        }
    }
}
