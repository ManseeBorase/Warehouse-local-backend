using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZoneController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ZoneController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Zone
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Zone>>> GetAll()
        {
            return await _context.Zone.ToListAsync();
        }

        // GET: api/Zone/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Zone>> GetById(Guid id)
        {
            var zone = await _context.Zone.FindAsync(id);

            if (zone == null)
            {
                return NotFound();
            }

            return zone;
        }

        // POST: api/Zone
        [HttpPost]
        public async Task<ActionResult<Zone>> Create(Zone zone)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(zone.Zonecode))
                return BadRequest("Zone Code is required.");

            if (string.IsNullOrWhiteSpace(zone.Zonename))
                return BadRequest("Zone Name is required.");

            // Duplicate Zone Code Check
            var zoneCodeExists = await _context.Zone
                .AnyAsync(x => x.Zonecode == zone.Zonecode);

            if (zoneCodeExists)
                return BadRequest("Zone Code already exists.");

            // Duplicate Zone Name Check
            var zoneNameExists = await _context.Zone
                .AnyAsync(x => x.Zonename == zone.Zonename);

            if (zoneNameExists)
                return BadRequest("Zone Name already exists.");

            zone.Zoneid = Guid.NewGuid();

            _context.Zone.Add(zone);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = zone.Zoneid },
                zone);
        }
    }
}