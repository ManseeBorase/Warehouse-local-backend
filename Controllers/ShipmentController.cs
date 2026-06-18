using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ShipmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Shipment
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Shipment>>> GetAll()
        {
            return await _context.Shipment.ToListAsync();
        }

        // GET: api/Shipment/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Shipment>> GetById(Guid id)
        {
            var shipment = await _context.Shipment.FindAsync(id);

            if (shipment == null)
            {
                return NotFound();
            }

            return shipment;
        }

        // POST: api/Shipment
        [HttpPost]
        public async Task<ActionResult<Shipment>> Create(Shipment shipment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(shipment.Shipmentnumber))
                return BadRequest("Shipment Number is required.");

            if (string.IsNullOrWhiteSpace(shipment.Shipmenttype))
                return BadRequest("Shipment Type is required.");

            // Duplicate Shipment Number Check
            var exists = await _context.Shipment
                .AnyAsync(x => x.Shipmentnumber == shipment.Shipmentnumber);

            if (exists)
                return BadRequest("Shipment Number already exists.");

            // Delivery Date Validation
            if (shipment.Shipmentdate.HasValue &&
                shipment.Deliverydate.HasValue &&
                shipment.Deliverydate < shipment.Shipmentdate)
            {
                return BadRequest(
                    "Delivery Date cannot be earlier than Shipment Date.");
            }

            // Weight Validation
            if (shipment.Totalweightkg < 0)
            {
                return BadRequest(
                    "Total Weight cannot be negative.");
            }

            shipment.Shipmentid = Guid.NewGuid();

            shipment.Createdat ??= DateTime.UtcNow;
            shipment.Updatedat = DateTime.UtcNow;

            _context.Shipment.Add(shipment);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = shipment.Shipmentid },
                shipment);
        }
    }
}