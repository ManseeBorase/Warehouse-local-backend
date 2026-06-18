using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZoneWiseStockController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ZoneWiseStockController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ZoneWiseStock
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ZoneWiseStock>>> GetAll()
        {
            return await _context.ZoneWiseStock.ToListAsync();
        }

        // GET: api/ZoneWiseStock/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ZoneWiseStock>> GetById(long id)
        {
            var zoneWiseStock = await _context.ZoneWiseStock.FindAsync(id);

            if (zoneWiseStock == null)
            {
                return NotFound();
            }

            return zoneWiseStock;
        }

        // POST: api/ZoneWiseStock
        [HttpPost]
        public async Task<ActionResult<ZoneWiseStock>> Create(ZoneWiseStock zoneWiseStock)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            zoneWiseStock.CreatedAt ??= DateTime.UtcNow;

            _context.ZoneWiseStock.Add(zoneWiseStock);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = zoneWiseStock.Id },
                zoneWiseStock);
        }
    }
}