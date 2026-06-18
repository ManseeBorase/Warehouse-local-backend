using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockledgerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StockledgerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Stockledger
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Stockledger>>> GetAll()
        {
            return await _context.Stockledger.ToListAsync();
        }

        // GET: api/Stockledger/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Stockledger>> GetById(Guid id)
        {
            var stockledger = await _context.Stockledger.FindAsync(id);

            if (stockledger == null)
            {
                return NotFound();
            }

            return stockledger;
        }

        // POST: api/Stockledger
        [HttpPost]
        public async Task<ActionResult<Stockledger>> Create(Stockledger stockledger)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validate Quantities
            if ((stockledger.Onhandqty ?? 0) < 0)
                return BadRequest("On Hand Quantity cannot be negative.");

            if ((stockledger.Reservedqty ?? 0) < 0)
                return BadRequest("Reserved Quantity cannot be negative.");

            if ((stockledger.Damagedqty ?? 0) < 0)
                return BadRequest("Damaged Quantity cannot be negative.");

            if ((stockledger.Blockedqty ?? 0) < 0)
                return BadRequest("Blocked Quantity cannot be negative.");

            if ((stockledger.Intransitqty ?? 0) < 0)
                return BadRequest("In Transit Quantity cannot be negative.");

            stockledger.Stockid = Guid.NewGuid();

            stockledger.Createdat ??= DateTime.UtcNow;
            stockledger.Updatedat = DateTime.UtcNow;

            _context.Stockledger.Add(stockledger);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = stockledger.Stockid },
                stockledger);
        }
    }
}