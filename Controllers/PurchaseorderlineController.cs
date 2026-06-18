using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseorderlineController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PurchaseorderlineController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Purchaseorderline
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Purchaseorderline>>> GetAll()
        {
            return await _context.Purchaseorderline.ToListAsync();
        }

        // GET: api/Purchaseorderline/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Purchaseorderline>> GetById(Guid id)
        {
            var purchaseorderline = await _context.Purchaseorderline.FindAsync(id);

            if (purchaseorderline == null)
            {
                return NotFound();
            }

            return purchaseorderline;
        }

        // POST: api/Purchaseorderline
        [HttpPost]
        public async Task<ActionResult<Purchaseorderline>> Create(Purchaseorderline purchaseorderline)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (purchaseorderline.Orderedqty <= 0)
                return BadRequest("Ordered Quantity must be greater than zero.");

            if (purchaseorderline.Unitprice <= 0)
                return BadRequest("Unit Price must be greater than zero.");

            if ((purchaseorderline.Receivedqty ?? 0) > purchaseorderline.Orderedqty)
                return BadRequest("Received Quantity cannot be greater than Ordered Quantity.");

            purchaseorderline.Polineid = Guid.NewGuid();

            // Auto Calculate Line Total
            decimal discount = purchaseorderline.Discountpct ?? 0;
            decimal tax = purchaseorderline.Taxpct ?? 0;

            decimal baseAmount = purchaseorderline.Orderedqty * purchaseorderline.Unitprice;
            decimal discountAmount = (baseAmount * discount) / 100;
            decimal taxableAmount = baseAmount - discountAmount;
            decimal taxAmount = (taxableAmount * tax) / 100;

            purchaseorderline.Linetotal = taxableAmount + taxAmount;

            purchaseorderline.Createdat ??= DateTime.UtcNow;

            _context.Purchaseorderline.Add(purchaseorderline);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = purchaseorderline.Polineid },
                purchaseorderline);
        }
    }
}