using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchadLogistics.Domain.Entities;
using SchadLogistics.Domain.Enums;
using SchadLogistics.Infrastructure.Data;

namespace SchadLogistics.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShipmentsController : ControllerBase
{
    private readonly SchadLogisticsDbContext _context;

    public ShipmentsController(SchadLogisticsDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Shipment>>> GetShipments(
        [FromQuery] ShipmentStatus? status = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null,
        [FromQuery] int? carrierId = null)
    {
        var query = _context.Shipments.AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(s => s.Status == status);
        }

        if (dateFrom.HasValue)
        {
            query = query.Where(s => s.CreatedAt >= dateFrom);
        }

        if (dateTo.HasValue)
        {
            query = query.Where(s => s.CreatedAt <= dateTo);
        }

        if (carrierId.HasValue)
        {
            query = query.Where(s => s.CarrierId == carrierId);
        }

        return await query.Include(s => s.Carrier).Include(s => s.Client).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Shipment>> GetShipment(int id)
    {
        var shipment = await _context.Shipments
            .Include(s => s.Carrier)
            .Include(s => s.Client)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (shipment == null)
        {
            return NotFound();
        }

        return shipment;
    }

    [HttpPost]
    public async Task<ActionResult<Shipment>> CreateShipment(CreateShipmentRequest request)
    {
        // INTENTIONAL ISSUE: Missing input validation
        // Should validate: TrackingNumber uniqueness, required fields, weights > 0, etc.

        var shipment = new Shipment
        {
            TrackingNumber = request.TrackingNumber,
            Origin = request.Origin,
            Destination = request.Destination,
            Status = ShipmentStatus.Pending,
            Weight = request.Weight,
            CarrierId = request.CarrierId,
            ClientId = request.ClientId,
            CreatedAt = DateTime.UtcNow,
            EstimatedDelivery = request.EstimatedDelivery
        };

        _context.Shipments.Add(shipment);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetShipment), new { id = shipment.Id }, shipment);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateShipmentStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        var shipment = await _context.Shipments.FindAsync(id);

        if (shipment == null)
        {
            return NotFound();
        }

        shipment.Status = request.NewStatus;

        if (request.NewStatus == ShipmentStatus.Delivered)
        {
            shipment.ActualDelivery = DateTime.UtcNow;
        }

        _context.Shipments.Update(shipment);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShipment(int id)
    {
        var shipment = await _context.Shipments.FindAsync(id);
        if (shipment == null)
        {
            return NotFound();
        }

        _context.Shipments.Remove(shipment);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

public class CreateShipmentRequest
{
    public string TrackingNumber { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public int CarrierId { get; set; }
    public int ClientId { get; set; }
    public DateTime? EstimatedDelivery { get; set; }
}

public class UpdateStatusRequest
{
    public ShipmentStatus NewStatus { get; set; }
}
