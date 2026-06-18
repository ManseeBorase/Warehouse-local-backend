using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BinController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BinController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Bin
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bin>>> GetAll()
        {
            return await _context.Bin.ToListAsync();
        }

        // GET: api/Bin/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Bin>> GetById(Guid id)
        {
            var bin = await _context.Bin.FindAsync(id);

            if (bin == null)
            {
                return NotFound();
            }

            return bin;
        }

        // POST: api/Bin
        [HttpPost]
        public async Task<ActionResult<Bin>> Create(Bin bin)
        {
            bin.binid = Guid.NewGuid();

            _context.Bin.Add(bin);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = bin.binid },
                bin);
        }
    }
}