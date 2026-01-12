using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Habify.Api.Models;
using Habify.Api.Auth;

namespace Habify.Api.Data
{
    public class HabifyDbContext : IdentityDbContext<ApplicationUser>
    {
        public HabifyDbContext(DbContextOptions<HabifyDbContext> options) : base(options) { }

        // DbSets for your entities
        public DbSet<Habit> Habits { get; set; } = null!;
        public DbSet<DailyCheckin> DailyCheckins { get; set; } = null!;
        public DbSet<Group> Groups { get; set; } = null!;
        public DbSet<UserGroup> UserGroups { get; set; } = null!;

        // Optional entities
        // public DbSet<Badge> Badges { get; set; } = null!;
        // public DbSet<UserBadge> UserBadges { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // UserGroup composite key + relationship
            modelBuilder.Entity<UserGroup>()
                .HasKey(x => new { x.UserId, x.GroupId });

            modelBuilder.Entity<UserGroup>()
                .HasOne(x => x.Group)
                .WithMany(g => g.Members)
                .HasForeignKey(x => x.GroupId);

            // Explicit Habit → DailyCheckins relationship
            modelBuilder.Entity<DailyCheckin>()
                .HasOne(dc => dc.Habit)
                .WithMany(h => h.DailyCheckins)
                .HasForeignKey(dc => dc.HabitId);

            // One check-in per habit per day
            modelBuilder.Entity<DailyCheckin>()
                .HasIndex(x => new { x.HabitId, x.Date })
                .IsUnique();

            // Unique invite codes for groups
            modelBuilder.Entity<Group>()
                .HasIndex(g => g.InviteCode)
                .IsUnique();

            // Property constraints for robustness
            modelBuilder.Entity<Habit>()
                .Property(h => h.Name)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<Habit>()
                .Property(h => h.Category)
                .HasMaxLength(50);

            modelBuilder.Entity<Habit>()
                .Property(h => h.FrequencyType)
                .HasMaxLength(20);

            modelBuilder.Entity<Group>()
                .Property(g => g.Name)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<Group>()
                .Property(g => g.InviteCode)
                .HasMaxLength(10)
                .IsRequired();

            modelBuilder.Entity<DailyCheckin>()
                .Property(dc => dc.Notes)
                .HasMaxLength(500);

            modelBuilder.Entity<DailyCheckin>()
                .Property(dc => dc.PhotoPath)
                .HasMaxLength(255);

            // Optional: enforce uniqueness on habit name per user
            modelBuilder.Entity<Habit>()
                .HasIndex(h => new { h.UserId, h.Name })
                .IsUnique();
        }
    }
}