using Healthcare.AuditService.Models;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.AuditService.Data
{
    public class AuditDbContext : DbContext
    {
        public AuditDbContext(DbContextOptions<AuditDbContext> options) : base(options)
        {
        }

        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("aud");

            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("AuditLogs");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserEmail).HasMaxLength(200);
                entity.Property(e => e.Action).IsRequired().HasMaxLength(200);
                entity.Property(e => e.IPAddress).HasMaxLength(50);
                entity.Property(e => e.Details).HasMaxLength(2000);
            });
        }
    }
}
