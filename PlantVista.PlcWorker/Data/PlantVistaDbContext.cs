using Microsoft.EntityFrameworkCore;
using PlantVista.PlcWorker.Models;

namespace PlantVista.PlcWorker.Data
{
    public class PlantVistaDbContext : DbContext
    {
        public PlantVistaDbContext(DbContextOptions<PlantVistaDbContext> options)
            : base(options)
        {
        }

        public DbSet<PlcConnection> PlcConnections { get; set; }
        public DbSet<PlcTag> PlcTags { get; set; }
        public DbSet<PlcTagLog> PlcTagLogs { get; set; }
        public DbSet<PlcHealthLog> PlcHealthLogs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PlcTag>()
                .HasOne(t => t.PlcConnection)
                .WithMany()
                .HasForeignKey(t => t.PlcId);
        }
    }
}
