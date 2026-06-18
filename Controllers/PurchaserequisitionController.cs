using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaserequisitionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PurchaserequisitionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Purchaserequisition
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Purchaserequisition>>> GetAll()
        {
            return await _context.Purchaserequisition.ToListAsync();
        }

        // GET: api/Purchaserequisition/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Purchaserequisition>> GetById(Guid id)
        {
            var requisition = await _context.Purchaserequisition.FindAsync(id);

            if (requisition == null)
            {
                return NotFound();
            }

            return requisition;
        }

        // POST: api/Purchaserequisition
        [HttpPost]
        public async Task<ActionResult<Purchaserequisition>> Create(Purchaserequisition requisition)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(requisition.Prnumber))
                return BadRequest("PR Number is required.");

            if (string.IsNullOrWhiteSpace(requisition.Priority))
                return BadRequest("Priority is required.");

            // Duplicate PR Number Check
            var exists = await _context.Purchaserequisition
                .AnyAsync(x => x.Prnumber == requisition.Prnumber);

            if (exists)
                return BadRequest("PR Number already exists.");

            requisition.Prid = Guid.NewGuid();

            requisition.Createdat ??= DateTime.UtcNow;
            requisition.Updatedat = DateTime.UtcNow;

            _context.Purchaserequisition.Add(requisition);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = requisition.Prid },
                requisition);
        }
    }
}