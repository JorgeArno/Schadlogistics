using SchadLogistics.Domain.Entities;
using SchadLogistics.Domain.Enums;

namespace SchadLogistics.Infrastructure.Data;

public class DataSeeder
{
    public static void Seed(SchadLogisticsDbContext context)
    {
        if (context.Carriers.Any() || context.Clients.Any())
        {
            return; // Database already seeded
        }

        // Create carriers
        var carriers = new[]
        {
            new Carrier
            {
                Name = "TransCaribe Express",
                Code = "TCE",
                IsActive = true,
                ContactEmail = "contacto@transcaribe.com",
                CreatedAt = DateTime.UtcNow
            },
            new Carrier
            {
                Name = "Logística Dominicana S.A.",
                Code = "LOGDOM",
                IsActive = true,
                ContactEmail = "info@logdominicaná.com",
                CreatedAt = DateTime.UtcNow
            },
            new Carrier
            {
                Name = "Caribbean Freight Lines",
                Code = "CFL",
                IsActive = true,
                ContactEmail = "support@cflcarib.com",
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Carriers.AddRange(carriers);
        context.SaveChanges();

        // Create clients
        var clients = new[]
        {
            new Client
            {
                CompanyName = "Solar Turbines LATAM",
                ContactName = "Juan García",
                Email = "juan.garcia@solarturbines.com",
                Phone = "+1-809-555-0101",
                CreatedAt = DateTime.UtcNow
            },
            new Client
            {
                CompanyName = "Importaciones Generales S.A.",
                ContactName = "María Rodríguez",
                Email = "maria@impgenerales.com",
                Phone = "+1-809-555-0102",
                CreatedAt = DateTime.UtcNow
            },
            new Client
            {
                CompanyName = "Industrial Equipment Co.",
                ContactName = "Carlos López",
                Email = "carlos@indequip.com",
                Phone = "+1-809-555-0103",
                CreatedAt = DateTime.UtcNow
            },
            new Client
            {
                CompanyName = "Distribuidora Caribeña",
                ContactName = "Ana Martínez",
                Email = "ana@distcaribena.com",
                Phone = "+1-809-555-0104",
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Clients.AddRange(clients);
        context.SaveChanges();

        // Create shipments
        var shipments = new[]
        {
            new Shipment
            {
                TrackingNumber = "SHP-2024-001",
                Origin = "Santo Domingo",
                Destination = "Santiago",
                Status = ShipmentStatus.Delivered,
                Weight = 250.50m,
                CarrierId = carriers[0].Id,
                ClientId = clients[0].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-7),
                EstimatedDelivery = DateTime.UtcNow.AddDays(-3),
                ActualDelivery = DateTime.UtcNow.AddDays(-3)
            },
            new Shipment
            {
                TrackingNumber = "SHP-2024-002",
                Origin = "Port of Santo Domingo",
                Destination = "Puerto Plata",
                Status = ShipmentStatus.InTransit,
                Weight = 1500.75m,
                CarrierId = carriers[1].Id,
                ClientId = clients[1].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                EstimatedDelivery = DateTime.UtcNow.AddDays(2)
            },
            new Shipment
            {
                TrackingNumber = "SHP-2024-003",
                Origin = "Santo Domingo",
                Destination = "La Romana",
                Status = ShipmentStatus.Pending,
                Weight = 500.00m,
                CarrierId = carriers[2].Id,
                ClientId = clients[2].Id,
                CreatedAt = DateTime.UtcNow.AddHours(-6),
                EstimatedDelivery = DateTime.UtcNow.AddDays(5)
            },
            new Shipment
            {
                TrackingNumber = "SHP-2024-004",
                Origin = "Santiago",
                Destination = "Santo Domingo",
                Status = ShipmentStatus.Delayed,
                Weight = 800.25m,
                CarrierId = carriers[0].Id,
                ClientId = clients[3].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                EstimatedDelivery = DateTime.UtcNow.AddDays(-1)
            },
            new Shipment
            {
                TrackingNumber = "SHP-2024-005",
                Origin = "Port of Santo Domingo",
                Destination = "Sosúa",
                Status = ShipmentStatus.InTransit,
                Weight = 2100.50m,
                CarrierId = carriers[1].Id,
                ClientId = clients[0].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                EstimatedDelivery = DateTime.UtcNow.AddDays(1)
            },
            new Shipment
            {
                TrackingNumber = "SHP-2024-006",
                Origin = "Santo Domingo",
                Destination = "San Felipe",
                Status = ShipmentStatus.Delivered,
                Weight = 350.00m,
                CarrierId = carriers[2].Id,
                ClientId = clients[1].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                EstimatedDelivery = DateTime.UtcNow.AddDays(-6),
                ActualDelivery = DateTime.UtcNow.AddDays(-6)
            },
            new Shipment
            {
                TrackingNumber = "SHP-2024-007",
                Origin = "La Vega",
                Destination = "Santo Domingo",
                Status = ShipmentStatus.Pending,
                Weight = 675.75m,
                CarrierId = carriers[0].Id,
                ClientId = clients[2].Id,
                CreatedAt = DateTime.UtcNow.AddHours(-12),
                EstimatedDelivery = DateTime.UtcNow.AddDays(3)
            },
            new Shipment
            {
                TrackingNumber = "SHP-2024-008",
                Origin = "Port of Santo Domingo",
                Destination = "San Cristóbal",
                Status = ShipmentStatus.Delivered,
                Weight = 1200.00m,
                CarrierId = carriers[1].Id,
                ClientId = clients[3].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-8),
                EstimatedDelivery = DateTime.UtcNow.AddDays(-4),
                ActualDelivery = DateTime.UtcNow.AddDays(-4)
            },
            new Shipment
            {
                TrackingNumber = "SHP-2024-009",
                Origin = "Santo Domingo",
                Destination = "Barahona",
                Status = ShipmentStatus.Delayed,
                Weight = 450.50m,
                CarrierId = carriers[2].Id,
                ClientId = clients[0].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-4),
                EstimatedDelivery = DateTime.UtcNow.AddDays(-2)
            },
            new Shipment
            {
                TrackingNumber = "SHP-2024-010",
                Origin = "Santiago",
                Destination = "Puerto Plata",
                Status = ShipmentStatus.InTransit,
                Weight = 950.25m,
                CarrierId = carriers[0].Id,
                ClientId = clients[1].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                EstimatedDelivery = DateTime.UtcNow.AddDays(4)
            }
        };

        context.Shipments.AddRange(shipments);
        context.SaveChanges();
    }
}
