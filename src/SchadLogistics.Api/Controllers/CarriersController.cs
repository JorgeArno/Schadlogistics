using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchadLogistics.Domain.Entities;
using SchadLogistics.Infrastructure.Data;

namespace SchadLogistics.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarriersController : ControllerBase
{
    private readonly SchadLogisticsDbContext _context;

    public CarriersController(SchadLogisticsDbContext context)
    {
        _context = context;
    }

    // INTENTIONAL ISSUE: No error handling in this endpoint
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Carrier>>> GetCarriers()
    {
        var carriers = await _context.Carriers.ToListAsync();
        return Ok(carriers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Carrier>> GetCarrier(int id)
    {
        try
        {
            var carrier = await _context.Carriers.FirstOrDefaultAsync(c => c.Id == id);

            if (carrier == null)
            {
                return NotFound();
            }

            return Ok(carrier);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal error: {ex.Message}");
        }
    }

    [HttpPost]
    public async Task<ActionResult<Carrier>> CreateCarrier([FromBody] CreateCarrierRequest request)
    {
        var carrier = new Carrier
        {
            Name = request.Name,
            Code = request.Code,
            IsActive = true,
            ContactEmail = request.ContactEmail,
            CreatedAt = DateTime.UtcNow
        };

        _context.Carriers.Add(carrier);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCarrier), new { id = carrier.Id }, carrier);
    }
}

public class CreateCarrierRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
}
