using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ItemController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Item
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Item>>> GetAll()
        {
            return await _context.Item.ToListAsync();
        }

        // GET: api/Item/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Item>> GetById(Guid id)
        {
            var item = await _context.Item.FindAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            return item;
        }

        // POST: api/Item
        [HttpPost]
        public async Task<ActionResult<Item>> Create(Item item)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Business Validations
            if (string.IsNullOrWhiteSpace(item.Skucode))
                return BadRequest("SKU Code is required.");

            if (string.IsNullOrWhiteSpace(item.Itemname))
                return BadRequest("Item Name is required.");

            // Check Duplicate SKU
            var skuExists = await _context.Item
                .AnyAsync(x => x.Skucode == item.Skucode);

            if (skuExists)
                return BadRequest("SKU Code already exists.");

            item.Itemid = Guid.NewGuid();
            item.Createdat ??= DateTime.UtcNow;

            _context.Item.Add(item);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = item.Itemid },
                item);
        }
    }
}