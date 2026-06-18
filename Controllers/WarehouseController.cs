using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WarehouseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Warehouse
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Warehouse>>> GetAll()
        {
            return await _context.Warehouse.ToListAsync();
        }

        // GET: api/Warehouse/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Warehouse>> GetById(Guid id)
        {
            var warehouse = await _context.Warehouse.FindAsync(id);

            if (warehouse == null)
            {
                return NotFound();
            }

            return warehouse;
        }

        // POST: api/Warehouse
        [HttpPost]
        public async Task<ActionResult<Warehouse>> Create(Warehouse warehouse)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(warehouse.Warehousecode))
                return BadRequest("Warehouse Code is required.");

            if (string.IsNullOrWhiteSpace(warehouse.Warehousename))
                return BadRequest("Warehouse Name is required.");

            // Duplicate Warehouse Code Check
            var warehouseCodeExists = await _context.Warehouse
                .AnyAsync(x => x.Warehousecode == warehouse.Warehousecode);

            if (warehouseCodeExists)
                return BadRequest("Warehouse Code already exists.");

            // Duplicate Warehouse Name Check
            var warehouseNameExists = await _context.Warehouse
                .AnyAsync(x => x.Warehousename == warehouse.Warehousename);

            if (warehouseNameExists)
                return BadRequest("Warehouse Name already exists.");

            // Latitude Validation
            if (warehouse.Latitude.HasValue &&
                (warehouse.Latitude < -90 || warehouse.Latitude > 90))
            {
                return BadRequest("Latitude must be between -90 and 90.");
            }

            // Longitude Validation
            if (warehouse.Longitude.HasValue &&
                (warehouse.Longitude < -180 || warehouse.Longitude > 180))
            {
                return BadRequest("Longitude must be between -180 and 180.");
            }

            // Area Validation
            if ((warehouse.Totalareasqft ?? 0) < 0)
            {
                return BadRequest("Total Area cannot be negative.");
            }

            warehouse.Warehouseid = Guid.NewGuid();
            warehouse.Isactive ??= true;

            _context.Warehouse.Add(warehouse);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = warehouse.Warehouseid },
                warehouse);
        }
    }
}