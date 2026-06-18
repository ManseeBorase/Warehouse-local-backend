using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentPackageController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ShipmentPackageController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ShipmentPackage
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShipmentPackage>>> GetAll()
        {
            return await _context.ShipmentPackage.ToListAsync();
        }

        // GET: api/ShipmentPackage/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ShipmentPackage>> GetById(Guid id)
        {
            var shipmentPackage = await _context.ShipmentPackage.FindAsync(id);

            if (shipmentPackage == null)
            {
                return NotFound();
            }

            return shipmentPackage;
        }

        // POST: api/ShipmentPackage
        [HttpPost]
        public async Task<ActionResult<ShipmentPackage>> Create(ShipmentPackage shipmentPackage)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check Shipment Exists
            var shipmentExists = await _context.ShipmentPackage
                .AnyAsync(x => x.Shipmentid == shipmentPackage.Shipmentid);

            if (!shipmentExists)
                return BadRequest("Shipment does not exist.");

            // Check Package Exists
            var packageExists = await _context.ShipmentPackage
                .AnyAsync(x => x.Packageid == shipmentPackage.Packageid);

            if (!packageExists)
                return BadRequest("Package does not exist.");

            shipmentPackage.Shipmentpackageid = Guid.NewGuid();

            shipmentPackage.Createdat ??= DateTime.UtcNow;

            _context.ShipmentPackage.Add(shipmentPackage);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = shipmentPackage.Shipmentpackageid },
                shipmentPackage);
        }
    }
}