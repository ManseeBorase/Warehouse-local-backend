using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VendorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Vendor
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Vendor>>> GetAll()
        {
            return await _context.Vendor.ToListAsync();
        }

        // GET: api/Vendor/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Vendor>> GetById(Guid id)
        {
            var vendor = await _context.Vendor.FindAsync(id);

            if (vendor == null)
            {
                return NotFound();
            }

            return vendor;
        }

        // POST: api/Vendor
        [HttpPost]
        public async Task<ActionResult<Vendor>> Create(Vendor vendor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(vendor.Vendorcode))
                return BadRequest("Vendor Code is required.");

            if (string.IsNullOrWhiteSpace(vendor.Vendorname))
                return BadRequest("Vendor Name is required.");

            // Duplicate Vendor Code Check
            var vendorCodeExists = await _context.Vendor
                .AnyAsync(x => x.Vendorcode == vendor.Vendorcode);

            if (vendorCodeExists)
                return BadRequest("Vendor Code already exists.");

            // Duplicate Email Check
            if (!string.IsNullOrWhiteSpace(vendor.Email))
            {
                var emailExists = await _context.Vendor
                    .AnyAsync(x => x.Email == vendor.Email);

                if (emailExists)
                    return BadRequest("Email already exists.");
            }

            // Rating Validation
            if (vendor.Rating.HasValue &&
                (vendor.Rating < 1 || vendor.Rating > 5))
            {
                return BadRequest("Rating must be between 1 and 5.");
            }

            // Credit Limit Validation
            if ((vendor.Creditlimit ?? 0) < 0)
            {
                return BadRequest("Credit Limit cannot be negative.");
            }

            vendor.Vendorid = Guid.NewGuid();

            vendor.Createdat ??= DateTime.UtcNow;
            vendor.Updatedat = DateTime.UtcNow;
            vendor.Isapproved ??= false;

            _context.Vendor.Add(vendor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = vendor.Vendorid },
                vendor);
        }
    }
}