using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CleanCity.Data
{
    public class ApplicationDbContext : DbContext 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<WasteReport> WasteReports { get; set; }
        public DbSet<CollectionPoint> CollectionPoints { get; set; }
        public DbSet<CollectionSchedule> CollectionSchedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder ) 
        {
            modelBuilder.
                Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });
            base.OnModelCreating(modelBuilder);
        }
    }
}
