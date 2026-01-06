using UserActMonitoringApi.Entities;

namespace UserActMonitoringApi.Data;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserActivity> UserActivities { get; set; } = null!;
    public DbSet<ActivityType> ActivityTypes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

      
        modelBuilder.Entity<UserActivity>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Description)
                .HasMaxLength(500);

            entity.Property(x => x.CreatedAt)
                .IsRequired();

            entity.HasOne(x => x.ActivityType)
                .WithMany(x => x.UserActivities)
                .HasForeignKey(x => x.ActivityTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

   
        modelBuilder.Entity<ActivityType>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(x => x.Name)
                .IsUnique();
        });
    }
}
