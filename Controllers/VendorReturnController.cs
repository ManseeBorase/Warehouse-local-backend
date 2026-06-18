using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorReturnController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VendorReturnController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/VendorReturn
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VendorReturn>>> GetAll()
        {
            return await _context.VendorReturn.ToListAsync();
        }

        // GET: api/VendorReturn/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<VendorReturn>> GetById(Guid id)
        {
            var vendorReturn = await _context.VendorReturn.FindAsync(id);

            if (vendorReturn == null)
            {
                return NotFound();
            }

            return vendorReturn;
        }

        // POST: api/VendorReturn
        [HttpPost]
        public async Task<ActionResult<VendorReturn>> Create(VendorReturn vendorReturn)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(vendorReturn.Vrnnumber))
                return BadRequest("VRN Number is required.");

            if (string.IsNullOrWhiteSpace(vendorReturn.Returnreason))
                return BadRequest("Return Reason is required.");

            // Duplicate VRN Number Check
            var exists = await _context.VendorReturn
                .AnyAsync(x => x.Vrnnumber == vendorReturn.Vrnnumber);

            if (exists)
                return BadRequest("VRN Number already exists.");

            // Return Date Validation
            if (vendorReturn.Returndate > DateTime.UtcNow.AddDays(1))
                return BadRequest("Return Date cannot be in the future.");

            vendorReturn.Vrnid = Guid.NewGuid();

            vendorReturn.Createdat ??= DateTime.UtcNow;
            vendorReturn.Updatedat = DateTime.UtcNow;

            _context.VendorReturn.Add(vendorReturn);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = vendorReturn.Vrnid },
                vendorReturn);
        }
    }
}