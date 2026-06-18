using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RackController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RackController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Rack
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Rack>>> GetAll()
        {
            return await _context.Rack.ToListAsync();
        }

        // GET: api/Rack/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Rack>> GetById(Guid id)
        {
            var rack = await _context.Rack.FindAsync(id);

            if (rack == null)
            {
                return NotFound();
            }

            return rack;
        }

        // POST: api/Rack
        [HttpPost]
        public async Task<ActionResult<Rack>> Create(Rack rack)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(rack.Rackcode))
                return BadRequest("Rack Code is required.");

            if (rack.Length <= 0)
                return BadRequest("Length must be greater than zero.");

            if (rack.Width <= 0)
                return BadRequest("Width must be greater than zero.");

            if (rack.Height <= 0)
                return BadRequest("Height must be greater than zero.");

            if (rack.Levelcount <= 0)
                return BadRequest("Level Count must be greater than zero.");

            // Duplicate Rack Code Check
            var exists = await _context.Rack
                .AnyAsync(x => x.Rackcode == rack.Rackcode);

            if (exists)
                return BadRequest("Rack Code already exists.");

            rack.Rackid = Guid.NewGuid();

            _context.Rack.Add(rack);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = rack.Rackid },
                rack);
        }
    }
}