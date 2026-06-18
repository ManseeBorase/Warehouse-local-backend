using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BomController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BomController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Bom
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bom>>> GetAll()
        {
            return await _context.Boms.ToListAsync();
        }

        // GET: api/Bom/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Bom>> GetById(Guid id)
        {
            var bom = await _context.Boms.FindAsync(id);

            if (bom == null)
            {
                return NotFound();
            }

            return bom;
        }

        // POST: api/Bom
        [HttpPost]
        public async Task<ActionResult<Bom>> Create(Bom bom)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bom.Bomid = Guid.NewGuid();

            _context.Boms.Add(bom);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = bom.Bomid },
                bom);
        }
    }
}