using Microsoft.EntityFrameworkCore;
using HobbyStat.Models;

namespace HobbyStat.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        
        public DbSet<HobbyModel> Hobbies { get; set; }
        public DbSet<UnitModel> Units { get; set; }
        public DbSet<HobbyUnitModel> HobbyUnits { get; set; }
        public DbSet<StatisticEntryModel> StatisticEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StatisticEntryModel>()
                .HasOne(e => e.Hobby)
                .WithMany(h => h.StatisticEntries)
                .HasForeignKey(s => s.HobbyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StatisticEntryModel>()
                .HasOne(e => e.Unit)
                .WithMany(u => u.StatisticEntries)
                .HasForeignKey(s => s.UnitId);

            modelBuilder.Entity<HobbyUnitModel>()
                .HasOne(hu => hu.Hobby)
                .WithMany(h => h.HobbyUnits)
                .HasForeignKey(hu => hu.HobbyId);

            modelBuilder.Entity<HobbyUnitModel>()
                .HasOne(hu => hu.Unit)
                .WithMany(u => u.HobbyUnits)
                .HasForeignKey(hu => hu.UnitId);

            modelBuilder.Entity<HobbyUnitModel>()
                .HasIndex(hu => new { hu.UnitId, hu.HobbyId })
                .IsUnique();
            
            base.OnModelCreating(modelBuilder);
        }
    }
}