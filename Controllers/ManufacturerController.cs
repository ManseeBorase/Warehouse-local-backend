using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManufacturerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ManufacturerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Manufacturer
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Manufacturer>>> GetAll()
        {
            return await _context.Manufacturer.ToListAsync();
        }

        // GET: api/Manufacturer/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Manufacturer>> GetById(Guid id)
        {
            var manufacturer = await _context.Manufacturer.FindAsync(id);

            if (manufacturer == null)
            {
                return NotFound();
            }

            return manufacturer;
        }

        // POST: api/Manufacturer
        [HttpPost]
        public async Task<ActionResult<Manufacturer>> Create(Manufacturer manufacturer)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(manufacturer.Manufacturername))
                return BadRequest("Manufacturer Name is required.");

            // Check Duplicate Manufacturer
            var exists = await _context.Manufacturer
                .AnyAsync(x => x.Manufacturername == manufacturer.Manufacturername);

            if (exists)
                return BadRequest("Manufacturer already exists.");

            manufacturer.Manufacturerid = Guid.NewGuid();

            _context.Manufacturer.Add(manufacturer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = manufacturer.Manufacturerid },
                manufacturer);
        }
    }
}