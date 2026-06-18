using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeadStockController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DeadStockController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/DeadStock
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DeadStock>>> GetAll()
        {
            return await _context.DeadStock.ToListAsync();
        }

        // GET: api/DeadStock/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<DeadStock>> GetById(long id)
        {
            var deadStock = await _context.DeadStock.FindAsync(id);

            if (deadStock == null)
            {
                return NotFound();
            }

            return deadStock;
        }

        // POST: api/DeadStock
        [HttpPost]
        public async Task<ActionResult<DeadStock>> Create(DeadStock deadStock)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            deadStock.CreatedAt ??= DateTime.UtcNow;

            _context.DeadStock.Add(deadStock);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = deadStock.Id },
                deadStock);
        }
    }
}