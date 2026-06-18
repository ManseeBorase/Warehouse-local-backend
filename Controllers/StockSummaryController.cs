using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockSummaryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StockSummaryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/StockSummary
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StockSummary>>> GetAll()
        {
            return await _context.StockSummary.ToListAsync();
        }

        // GET: api/StockSummary/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<StockSummary>> GetById(long id)
        {
            var stockSummary = await _context.StockSummary.FindAsync(id);

            if (stockSummary == null)
            {
                return NotFound();
            }

            return stockSummary;
        }

        // POST: api/StockSummary
        [HttpPost]
        public async Task<ActionResult<StockSummary>> Create(StockSummary stockSummary)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            stockSummary.CreatedAt ??= DateTime.UtcNow;

            _context.StockSummary.Add(stockSummary);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = stockSummary.Id },
                stockSummary);
        }
    }
}