using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StocktransferController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StocktransferController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Stocktransfer
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Stocktransfer>>> GetAll()
        {
            return await _context.Stocktransfer.ToListAsync();
        }

        // GET: api/Stocktransfer/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Stocktransfer>> GetById(Guid id)
        {
            var stocktransfer = await _context.Stocktransfer.FindAsync(id);

            if (stocktransfer == null)
            {
                return NotFound();
            }

            return stocktransfer;
        }

        // POST: api/Stocktransfer
        [HttpPost]
        public async Task<ActionResult<Stocktransfer>> Create(Stocktransfer stocktransfer)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(stocktransfer.Transfernumber))
                return BadRequest("Transfer Number is required.");

            if (stocktransfer.Sourcewarehouseid == stocktransfer.Destwarehouseid)
                return BadRequest(
                    "Source Warehouse and Destination Warehouse cannot be the same.");

            // Duplicate Transfer Number Check
            var exists = await _context.Stocktransfer
                .AnyAsync(x => x.Transfernumber == stocktransfer.Transfernumber);

            if (exists)
                return BadRequest("Transfer Number already exists.");

            stocktransfer.Transferid = Guid.NewGuid();

            stocktransfer.Createdat ??= DateTime.UtcNow;
            stocktransfer.Updatedat = DateTime.UtcNow;

            _context.Stocktransfer.Add(stocktransfer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = stocktransfer.Transferid },
                stocktransfer);
        }
    }
}