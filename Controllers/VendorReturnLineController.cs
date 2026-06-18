using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorReturnLineController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VendorReturnLineController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/VendorReturnLine
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VendorReturnLine>>> GetAll()
        {
            return await _context.VendorReturnLine.ToListAsync();
        }

        // GET: api/VendorReturnLine/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<VendorReturnLine>> GetById(Guid id)
        {
            var vendorReturnLine = await _context.VendorReturnLine.FindAsync(id);

            if (vendorReturnLine == null)
            {
                return NotFound();
            }

            return vendorReturnLine;
        }

        // POST: api/VendorReturnLine
        [HttpPost]
        public async Task<ActionResult<VendorReturnLine>> Create(VendorReturnLine vendorReturnLine)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (vendorReturnLine.Returnqty <= 0)
                return BadRequest("Return Quantity must be greater than zero.");

            if (string.IsNullOrWhiteSpace(vendorReturnLine.Returnreason))
                return BadRequest("Return Reason is required.");

            // Check Vendor Return Exists
            var vrnExists = await _context.VendorReturnLine
                .AnyAsync(x => x.Vrnid == vendorReturnLine.Vrnid);

            if (!vrnExists)
                return BadRequest("Vendor Return does not exist.");

            // Check Item Exists
            var itemExists = await _context.VendorReturnLine
                .AnyAsync(x => x.Itemid == vendorReturnLine.Itemid);

            if (!itemExists)
                return BadRequest("Item does not exist.");

            vendorReturnLine.Vrnlineid = Guid.NewGuid();

            vendorReturnLine.Createdat ??= DateTime.UtcNow;

            _context.VendorReturnLine.Add(vendorReturnLine);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = vendorReturnLine.Vrnlineid },
                vendorReturnLine);
        }
    }
}