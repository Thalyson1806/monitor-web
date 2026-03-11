using Microsoft.EntityFrameworkCore;
using MonitorWeb.Domain.Entities;

namespace MonitorWeb.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Server> Servers => Set<Server>();
    public DbSet<Metric> Metrics => Set<Metric>();
    public DbSet<Alert> Alerts => Set<Alert>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Server>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Hostname).IsUnique();
            e.HasIndex(x => x.ApiKey).IsUnique();
            e.Property(x => x.Hostname).IsRequired().HasMaxLength(255);
            e.Property(x => x.Nickname).IsRequired().HasMaxLength(255);
            e.Property(x => x.IpAddress).IsRequired().HasMaxLength(45);
            e.Property(x => x.ApiKey).IsRequired().HasMaxLength(64);
        });

        modelBuilder.Entity<Metric>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.ServerId, x.CollectedAt });
            e.HasOne(x => x.Server).WithMany(s => s.Metrics)
             .HasForeignKey(x => x.ServerId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Alert>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.ServerId, x.Status });
            e.HasOne(x => x.Server).WithMany(s => s.Alerts)
             .HasForeignKey(x => x.ServerId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.Username).IsRequired().HasMaxLength(100);
            e.Property(x => x.PasswordHash).IsRequired();
        });
    }
}
