using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BinWiseStockController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BinWiseStockController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/BinWiseStock
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BinWiseStock>>> GetAll()
        {
            return await _context.BinWiseStocks.ToListAsync();
        }

        // GET: api/BinWiseStock/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<BinWiseStock>> GetById(long id)
        {
            var binWiseStock = await _context.BinWiseStocks.FindAsync(id);

            if (binWiseStock == null)
            {
                return NotFound();
            }

            return binWiseStock;
        }

        // POST: api/BinWiseStock
        [HttpPost]
        public async Task<ActionResult<BinWiseStock>> Create(BinWiseStock binWiseStock)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.BinWiseStocks.Add(binWiseStock);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = binWiseStock.Id },
                binWiseStock);
        }
    }
}