using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CyclecountlineController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CyclecountlineController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Cyclecountline
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cyclecountline>>> GetAll()
        {
            return await _context.Cyclecountline.ToListAsync();
        }

        // GET: api/Cyclecountline/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Cyclecountline>> GetById(Guid id)
        {
            var cyclecountline = await _context.Cyclecountline.FindAsync(id);

            if (cyclecountline == null)
            {
                return NotFound();
            }

            return cyclecountline;
        }

        // POST: api/Cyclecountline
        [HttpPost]
        public async Task<ActionResult<Cyclecountline>> Create(Cyclecountline cyclecountline)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            cyclecountline.Countlineid = Guid.NewGuid();

            cyclecountline.Createdat ??= DateTime.UtcNow;

            _context.Cyclecountline.Add(cyclecountline);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = cyclecountline.Countlineid },
                cyclecountline);
        }
    }
}