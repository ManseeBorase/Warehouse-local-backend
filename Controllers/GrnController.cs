using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GrnController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GrnController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Grn
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Grn>>> GetAll()
        {
            return await _context.Grn.ToListAsync();
        }

        // GET: api/Grn/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Grn>> GetById(Guid id)
        {
            var grn = await _context.Grn.FindAsync(id);

            if (grn == null)
            {
                return NotFound();
            }

            return grn;
        }

        // POST: api/Grn
        [HttpPost]
        public async Task<ActionResult<Grn>> Create(Grn grn)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            grn.Grnid = Guid.NewGuid();

            grn.Createdat ??= DateTime.UtcNow;
            grn.Updatedat = DateTime.UtcNow;

            _context.Grn.Add(grn);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = grn.Grnid },
                grn);
        }
    }
}