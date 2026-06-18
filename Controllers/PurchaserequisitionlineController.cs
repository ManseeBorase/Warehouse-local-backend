using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaserequisitionlineController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PurchaserequisitionlineController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Purchaserequisitionline
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Purchaserequisitionline>>> GetAll()
        {
            return await _context.Purchaserequisitionline.ToListAsync();
        }

        // GET: api/Purchaserequisitionline/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Purchaserequisitionline>> GetById(Guid id)
        {
            var requisitionLine = await _context.Purchaserequisitionline.FindAsync(id);

            if (requisitionLine == null)
            {
                return NotFound();
            }

            return requisitionLine;
        }

        // POST: api/Purchaserequisitionline
        [HttpPost]
        public async Task<ActionResult<Purchaserequisitionline>> Create(Purchaserequisitionline requisitionLine)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (requisitionLine.Requiredqty <= 0)
                return BadRequest("Required Quantity must be greater than zero.");

            if ((requisitionLine.Approvedqty ?? 0) > requisitionLine.Requiredqty)
                return BadRequest("Approved Quantity cannot be greater than Required Quantity.");

            requisitionLine.Prlineid = Guid.NewGuid();

            requisitionLine.Createdat ??= DateTime.UtcNow;

            _context.Purchaserequisitionline.Add(requisitionLine);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = requisitionLine.Prlineid },
                requisitionLine);
        }
    }
}