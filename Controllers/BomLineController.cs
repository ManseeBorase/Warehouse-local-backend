using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BomLineController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BomLineController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/BomLine
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BomLine>>> GetAll()
        {
            return await _context.BomLines.ToListAsync();
        }

        // GET: api/BomLine/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<BomLine>> GetById(Guid id)
        {
            var bomLine = await _context.BomLines.FindAsync(id);

            if (bomLine == null)
            {
                return NotFound();
            }

            return bomLine;
        }

        // POST: api/BomLine
        [HttpPost]
        public async Task<ActionResult<BomLine>> Create(BomLine bomLine)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bomLine.Bomlineid = Guid.NewGuid();

            _context.BomLines.Add(bomLine);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = bomLine.Bomlineid },
                bomLine);
        }
    }
}