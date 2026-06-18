using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubcategoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SubcategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Subcategory
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Subcategory>>> GetAll()
        {
            return await _context.Subcategory.ToListAsync();
        }

        // GET: api/Subcategory/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Subcategory>> GetById(Guid id)
        {
            var subcategory = await _context.Subcategory.FindAsync(id);

            if (subcategory == null)
            {
                return NotFound();
            }

            return subcategory;
        }

        // POST: api/Subcategory
        [HttpPost]
        public async Task<ActionResult<Subcategory>> Create(Subcategory subcategory)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(subcategory.Subcategoryname))
                return BadRequest("Subcategory Name is required.");

            // Duplicate Check
            var exists = await _context.Subcategory
                .AnyAsync(x => x.Subcategoryname == subcategory.Subcategoryname);

            if (exists)
                return BadRequest("Subcategory already exists.");

            subcategory.Subcategoryid = Guid.NewGuid();

            _context.Subcategory.Add(subcategory);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = subcategory.Subcategoryid },
                subcategory);
        }
    }
}