using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PickTaskController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PickTaskController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/PickTask
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PickTask>>> GetAll()
        {
            return await _context.PickTask.ToListAsync();
        }

        // GET: api/PickTask/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<PickTask>> GetById(Guid id)
        {
            var pickTask = await _context.PickTask.FindAsync(id);

            if (pickTask == null)
            {
                return NotFound();
            }

            return pickTask;
        }

        // POST: api/PickTask
        [HttpPost]
        public async Task<ActionResult<PickTask>> Create(PickTask pickTask)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (pickTask.Requestedqty <= 0)
                return BadRequest("Requested Quantity must be greater than zero.");

            if (pickTask.Pickedqty > pickTask.Requestedqty)
                return BadRequest("Picked Quantity cannot be greater than Requested Quantity.");

            pickTask.Picktaskid = Guid.NewGuid();

            pickTask.Createdat ??= DateTime.UtcNow;
            pickTask.Updatedat = DateTime.UtcNow;

            _context.PickTask.Add(pickTask);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = pickTask.Picktaskid },
                pickTask);
        }
    }
}