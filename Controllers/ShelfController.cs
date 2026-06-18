using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShelfController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ShelfController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Shelf
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Shelf>>> GetAll()
        {
            return await _context.Shelf.ToListAsync();
        }

        // GET: api/Shelf/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Shelf>> GetById(Guid id)
        {
            var shelf = await _context.Shelf.FindAsync(id);

            if (shelf == null)
            {
                return NotFound();
            }

            return shelf;
        }

        // POST: api/Shelf
        [HttpPost]
        public async Task<ActionResult<Shelf>> Create(Shelf shelf)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(shelf.Shelfcode))
                return BadRequest("Shelf Code is required.");

            if (shelf.Levelindex < 0)
                return BadRequest("Level Index cannot be negative.");

            // Check Duplicate Shelf Code
            var exists = await _context.Shelf
                .AnyAsync(x => x.Shelfcode == shelf.Shelfcode);

            if (exists)
                return BadRequest("Shelf Code already exists.");

            shelf.Shelfid = Guid.NewGuid();

            _context.Shelf.Add(shelf);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = shelf.Shelfid },
                shelf);
        }
    }
}