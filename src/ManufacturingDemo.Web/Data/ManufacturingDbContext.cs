using ManufacturingDemo.Shared;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingDemo.Web.Data;

public class ManufacturingDbContext(DbContextOptions<ManufacturingDbContext> options) : DbContext(options)
{
    public DbSet<Machine> Machines => Set<Machine>();
    public DbSet<TelemetryRecord> TelemetryRecords => Set<TelemetryRecord>();
    public DbSet<DowntimeEvent> DowntimeEvents => Set<DowntimeEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Machine>(m =>
        {
            m.HasIndex(x => x.Code).IsUnique();
            m.Property(x => x.Code).HasMaxLength(20);
            m.Property(x => x.Name).HasMaxLength(100);
            m.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
            m.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

            m.HasData(
                new Machine { Id = 1, Code = "FURN-01", Name = "Melt Furnace 1", Type = MachineType.Furnace },
                new Machine { Id = 2, Code = "BUSH-01", Name = "Bushing Position 1", Type = MachineType.Bushing },
                new Machine { Id = 3, Code = "BUSH-02", Name = "Bushing Position 2", Type = MachineType.Bushing },
                new Machine { Id = 4, Code = "WIND-01", Name = "Winder 1", Type = MachineType.Winder },
                new Machine { Id = 5, Code = "WIND-02", Name = "Winder 2", Type = MachineType.Winder });
        });

        modelBuilder.Entity<TelemetryRecord>(t =>
        {
            t.HasIndex(x => new { x.MachineId, x.Timestamp });
            t.Property(x => x.Metric).HasMaxLength(50);
            t.Property(x => x.Unit).HasMaxLength(20);
        });

        modelBuilder.Entity<DowntimeEvent>(d =>
        {
            d.HasIndex(x => new { x.MachineId, x.StartedAt });
            d.Property(x => x.Reason).HasMaxLength(200);
        });
    }
}
