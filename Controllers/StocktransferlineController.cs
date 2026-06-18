using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StocktransferlineController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StocktransferlineController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Stocktransferline
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Stocktransferline>>> GetAll()
        {
            return await _context.Stocktransferline.ToListAsync();
        }

        // GET: api/Stocktransferline/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Stocktransferline>> GetById(Guid id)
        {
            var stocktransferline = await _context.Stocktransferline.FindAsync(id);

            if (stocktransferline == null)
            {
                return NotFound();
            }

            return stocktransferline;
        }

        // POST: api/Stocktransferline
        [HttpPost]
        public async Task<ActionResult<Stocktransferline>> Create(Stocktransferline stocktransferline)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (stocktransferline.Requestedqty <= 0)
                return BadRequest("Requested Quantity must be greater than zero.");

            if ((stocktransferline.Shippedqty ?? 0) > stocktransferline.Requestedqty)
                return BadRequest("Shipped Quantity cannot be greater than Requested Quantity.");

            if ((stocktransferline.Receivedqty ?? 0) > (stocktransferline.Shippedqty ?? 0))
                return BadRequest("Received Quantity cannot be greater than Shipped Quantity.");

            stocktransferline.Transferlineid = Guid.NewGuid();

            stocktransferline.Createdat ??= DateTime.UtcNow;

            _context.Stocktransferline.Add(stocktransferline);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = stocktransferline.Transferlineid },
                stocktransferline);
        }
    }
}