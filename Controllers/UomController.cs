using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UomController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UomController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Uom
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Uom>>> GetAll()
        {
            return await _context.Uom.ToListAsync();
        }

        // GET: api/Uom/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Uom>> GetById(Guid id)
        {
            var uom = await _context.Uom.FindAsync(id);

            if (uom == null)
            {
                return NotFound();
            }

            return uom;
        }

        // POST: api/Uom
        [HttpPost]
        public async Task<ActionResult<Uom>> Create(Uom uom)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(uom.Uomname))
                return BadRequest("UOM Name is required.");

            // Duplicate Check
            var exists = await _context.Uom
                .AnyAsync(x => x.Uomname == uom.Uomname);

            if (exists)
                return BadRequest("UOM already exists.");

            uom.Uomid = Guid.NewGuid();

            _context.Uom.Add(uom);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = uom.Uomid },
                uom);
        }
    }
}