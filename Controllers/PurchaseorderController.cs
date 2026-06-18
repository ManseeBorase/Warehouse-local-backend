using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseorderController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PurchaseorderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Purchaseorder
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Purchaseorder>>> GetAll()
        {
            return await _context.Purchaseorder.ToListAsync();
        }

        // GET: api/Purchaseorder/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Purchaseorder>> GetById(Guid id)
        {
            var purchaseorder = await _context.Purchaseorder.FindAsync(id);

            if (purchaseorder == null)
            {
                return NotFound();
            }

            return purchaseorder;
        }

        // POST: api/Purchaseorder
        [HttpPost]
        public async Task<ActionResult<Purchaseorder>> Create(Purchaseorder purchaseorder)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(purchaseorder.Ponumber))
                return BadRequest("PO Number is required.");

            // Duplicate PO Number Check
            var poExists = await _context.Purchaseorder
                .AnyAsync(x => x.Ponumber == purchaseorder.Ponumber);

            if (poExists)
                return BadRequest("PO Number already exists.");

            // Delivery Date Validation
            if (purchaseorder.Expecteddeliverydate.HasValue &&
                purchaseorder.Expecteddeliverydate < purchaseorder.Podate)
            {
                return BadRequest("Expected Delivery Date cannot be before PO Date.");
            }

            // Amount Validation
            if ((purchaseorder.Subtotal ?? 0) < 0 ||
                (purchaseorder.Taxamount ?? 0) < 0 ||
                (purchaseorder.Totalamount ?? 0) < 0)
            {
                return BadRequest("Amounts cannot be negative.");
            }

            purchaseorder.Poid = Guid.NewGuid();

            purchaseorder.Createdat ??= DateTime.UtcNow;
            purchaseorder.Updatedat = DateTime.UtcNow;

            _context.Purchaseorder.Add(purchaseorder);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = purchaseorder.Poid },
                purchaseorder);
        }
    }
}