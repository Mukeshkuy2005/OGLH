using Microsoft.EntityFrameworkCore;
using OGLH.Domain.Entities;

namespace OGLH.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(b =>
            {
                b.HasKey(u => u.Id);
                b.Property(u => u.Username).IsRequired().HasMaxLength(100);
                b.Property(u => u.Email).IsRequired().HasMaxLength(200);
                b.HasIndex(u => u.Email).IsUnique();
                b.Property(u => u.PasswordHash).IsRequired();
                b.Property(u => u.PasswordSalt).IsRequired();
                b.Property(u => u.CreatedAt).IsRequired();
            });
        }
    }
}
