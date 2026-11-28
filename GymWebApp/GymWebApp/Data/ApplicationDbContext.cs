using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GymWebApp.Models;

namespace GymWebApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<AppUser>(options)
    {
        public DbSet<MembershipPlan> MembershipPlans { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<FitnessClass> FitnessClasses { get; set; }
        public DbSet<ClassSession> ClassSessions { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<ClassSessionBooking> ClassSessionBookings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ClassSessionBooking>()
                .HasIndex(b => new { b.UserId, b.ClassSessionId , b.Date})
                .IsUnique();
        }
    }
}
