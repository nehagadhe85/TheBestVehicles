using Microsoft.EntityFrameworkCore;
using Vehicles.Domain;

namespace Vehicles.Infrastructure.Persistence;

public sealed class VehicleDbContext(DbContextOptions<VehicleDbContext> options) : DbContext(options)
{
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var vehicle = modelBuilder.Entity<Vehicle>();
        vehicle.HasKey(item => item.Id);
        vehicle.Property(item => item.Make).HasMaxLength(60).IsRequired();
        vehicle.Property(item => item.Model).HasMaxLength(60).IsRequired();
        vehicle.Property(item => item.Trim).HasMaxLength(60).IsRequired();
        vehicle.Property(item => item.BodyStyle).HasMaxLength(40).IsRequired();
        vehicle.Property(item => item.FuelType).HasMaxLength(40).IsRequired();
        vehicle.Property(item => item.Price).HasPrecision(12, 2);
        vehicle.Property(item => item.Status).HasConversion<string>().HasMaxLength(20);
        vehicle.Property(item => item.ImageUrl).HasMaxLength(500).IsRequired();
    }
}