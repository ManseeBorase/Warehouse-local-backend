using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NearExpiryStockController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public NearExpiryStockController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/NearExpiryStock
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NearExpiryStock>>> GetAll()
        {
            return await _context.NearExpiryStock.ToListAsync();
        }

        // GET: api/NearExpiryStock/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<NearExpiryStock>> GetById(long id)
        {
            var nearExpiryStock = await _context.NearExpiryStock.FindAsync(id);

            if (nearExpiryStock == null)
            {
                return NotFound();
            }

            return nearExpiryStock;
        }

        // POST: api/NearExpiryStock
        [HttpPost]
        public async Task<ActionResult<NearExpiryStock>> Create(NearExpiryStock nearExpiryStock)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            nearExpiryStock.CreatedAt ??= DateTime.UtcNow;

            _context.NearExpiryStock.Add(nearExpiryStock);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = nearExpiryStock.Id },
                nearExpiryStock);
        }
    }
}