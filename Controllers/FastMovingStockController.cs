using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FastMovingStockController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FastMovingStockController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/FastMovingStock
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FastMovingStock>>> GetAll()
        {
            return await _context.FastMovingStock.ToListAsync();
        }

        // GET: api/FastMovingStock/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<FastMovingStock>> GetById(long id)
        {
            var fastMovingStock = await _context.FastMovingStock.FindAsync(id);

            if (fastMovingStock == null)
            {
                return NotFound();
            }

            return fastMovingStock;
        }

        // POST: api/FastMovingStock
        [HttpPost]
        public async Task<ActionResult<FastMovingStock>> Create(FastMovingStock fastMovingStock)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            fastMovingStock.CreatedAt ??= DateTime.UtcNow;

            _context.FastMovingStock.Add(fastMovingStock);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = fastMovingStock.Id },
                fastMovingStock);
        }
    }
}