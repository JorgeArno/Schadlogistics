using Microsoft.EntityFrameworkCore;
using SchadLogistics.Domain.Entities;

namespace SchadLogistics.Infrastructure.Data;

public class SchadLogisticsDbContext : DbContext
{
    public SchadLogisticsDbContext(DbContextOptions<SchadLogisticsDbContext> options) : base(options)
    {
    }

    public DbSet<Shipment> Shipments { get; set; }
    public DbSet<Carrier> Carriers { get; set; }
    public DbSet<Client> Clients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Shipment configuration
        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TrackingNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Origin).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Destination).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Weight).HasPrecision(10, 2);
            entity.HasOne(e => e.Carrier).WithMany(c => c.Shipments).HasForeignKey(e => e.CarrierId);
            entity.HasOne(e => e.Client).WithMany(c => c.Shipments).HasForeignKey(e => e.ClientId);
        });

        // Carrier configuration
        modelBuilder.Entity<Carrier>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(20);
            entity.Property(e => e.ContactEmail).HasMaxLength(150);
        });

        // Client configuration
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CompanyName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ContactName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });
    }
}
