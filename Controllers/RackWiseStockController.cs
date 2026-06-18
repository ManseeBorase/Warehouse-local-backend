using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RackWiseStockController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RackWiseStockController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/RackWiseStock
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RackWiseStock>>> GetAll()
        {
            return await _context.RackWiseStock.ToListAsync();
        }

        // GET: api/RackWiseStock/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<RackWiseStock>> GetById(long id)
        {
            var rackWiseStock = await _context.RackWiseStock.FindAsync(id);

            if (rackWiseStock == null)
            {
                return NotFound();
            }

            return rackWiseStock;
        }

        // POST: api/RackWiseStock
        [HttpPost]
        public async Task<ActionResult<RackWiseStock>> Create(RackWiseStock rackWiseStock)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            rackWiseStock.CreatedAt ??= DateTime.UtcNow;

            _context.RackWiseStock.Add(rackWiseStock);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = rackWiseStock.Id },
                rackWiseStock);
        }
    }
}