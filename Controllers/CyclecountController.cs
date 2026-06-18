using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CyclecountController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CyclecountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Cyclecount
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cyclecount>>> GetAll()
        {
            return await _context.Cyclecount.ToListAsync();
        }

        // GET: api/Cyclecount/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Cyclecount>> GetById(Guid id)
        {
            var cyclecount = await _context.Cyclecount.FindAsync(id);

            if (cyclecount == null)
            {
                return NotFound();
            }

            return cyclecount;
        }

        // POST: api/Cyclecount
        [HttpPost]
        public async Task<ActionResult<Cyclecount>> Create(Cyclecount cyclecount)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            cyclecount.Cyclecountid = Guid.NewGuid();

            cyclecount.Createdat ??= DateTime.UtcNow;
            cyclecount.Updatedat = DateTime.UtcNow;

            _context.Cyclecount.Add(cyclecount);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = cyclecount.Cyclecountid },
                cyclecount);
        }
    }
}