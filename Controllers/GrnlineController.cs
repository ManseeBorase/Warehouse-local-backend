using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GrnlineController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GrnlineController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Grnline
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Grnline>>> GetAll()
        {
            return await _context.Grnline.ToListAsync();
        }

        // GET: api/Grnline/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Grnline>> GetById(Guid id)
        {
            var grnline = await _context.Grnline.FindAsync(id);

            if (grnline == null)
            {
                return NotFound();
            }

            return grnline;
        }

        // POST: api/Grnline
        [HttpPost]
        public async Task<ActionResult<Grnline>> Create(Grnline grnline)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            grnline.Grnlineid = Guid.NewGuid();

            grnline.Createdat ??= DateTime.UtcNow;

            _context.Grnline.Add(grnline);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = grnline.Grnlineid },
                grnline);
        }
    }
}