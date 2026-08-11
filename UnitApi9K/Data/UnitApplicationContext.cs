using Microsoft.EntityFrameworkCore;
using UnitApi9K.Models;

namespace UnitApi9K.Data
{
    public class UnitApplicationContext : DbContext
    {
        public UnitApplicationContext(DbContextOptions<UnitApplicationContext> options)
            : base(options)
        {
        }

        public DbSet<Handler> hendlers => Set<Handler>();

        public DbSet<Dog> dogs => Set<Dog>();

        public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Dog>()
                .HasOne(d => d.Handler)
                .WithOne(h => h.Dog)
                .HasForeignKey<Dog>(d => d.HandlerId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<TrainingSession>()
                
                .HasOne(t => t.dog)
                .WithMany(d => d.TrainingSessions)
                .HasForeignKey(t => t.dogId)
                .OnDelete(DeleteBehavior.Cascade);



        }
    }
}
