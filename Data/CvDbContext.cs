using Microsoft.EntityFrameworkCore;
using CVision.Data.Models;

namespace CVision.Data
{
    public class CvDbContext : DbContext
    {
        public CvDbContext(DbContextOptions<CvDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<HR> HRs { get; set; }
        public DbSet<GoalTracking> Goals { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<CV> CVs { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<ATSResult> ATSResults { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<ApplicationTest> ApplicationTests { get; set; }
        public DbSet<Notification> Notifications { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ATSResult>()
                .Property(a => a.MatchScore)
                .HasPrecision(5, 2); 

            modelBuilder.Entity<ApplicationTest>()
                .Property(a => a.Score)
                .HasPrecision(5, 2);

            modelBuilder.Entity<GoalTracking>()
                .Property(g => g.Progress)
                .HasPrecision(5, 2);
        }

    }
}
