using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockmovementlogController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StockmovementlogController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Stockmovementlog
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Stockmovementlog>>> GetAll()
        {
            return await _context.Stockmovementlog.ToListAsync();
        }

        // GET: api/Stockmovementlog/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Stockmovementlog>> GetById(Guid id)
        {
            var movement = await _context.Stockmovementlog.FindAsync(id);

            if (movement == null)
            {
                return NotFound();
            }

            return movement;
        }

        // POST: api/Stockmovementlog
        [HttpPost]
        public async Task<ActionResult<Stockmovementlog>> Create(Stockmovementlog movement)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(movement.Transactionnumber))
                return BadRequest("Transaction Number is required.");

            if (string.IsNullOrWhiteSpace(movement.Movementtype))
                return BadRequest("Movement Type is required.");

            if (movement.Qty <= 0)
                return BadRequest("Quantity must be greater than zero.");

            // Duplicate Transaction Number Check
            var exists = await _context.Stockmovementlog
                .AnyAsync(x => x.Transactionnumber == movement.Transactionnumber);

            if (exists)
                return BadRequest("Transaction Number already exists.");

            movement.Movementid = Guid.NewGuid();

            movement.Performedat ??= DateTime.UtcNow;
            movement.Createdat ??= DateTime.UtcNow;

            _context.Stockmovementlog.Add(movement);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = movement.Movementid },
                movement);
        }
    }
}