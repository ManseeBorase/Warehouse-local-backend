using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PickWaveController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PickWaveController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/PickWave
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PickWave>>> GetAll()
        {
            return await _context.PickWave.ToListAsync();
        }

        // GET: api/PickWave/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<PickWave>> GetById(Guid id)
        {
            var pickWave = await _context.PickWave.FindAsync(id);

            if (pickWave == null)
            {
                return NotFound();
            }

            return pickWave;
        }

        // POST: api/PickWave
        [HttpPost]
        public async Task<ActionResult<PickWave>> Create(PickWave pickWave)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(pickWave.Wavenumber))
                return BadRequest("Wave Number is required.");

            if (string.IsNullOrWhiteSpace(pickWave.Wavetype))
                return BadRequest("Wave Type is required.");

            pickWave.Waveid = Guid.NewGuid();

            pickWave.Createdat ??= DateTime.UtcNow;
            pickWave.Updatedat = DateTime.UtcNow;

            _context.PickWave.Add(pickWave);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = pickWave.Waveid },
                pickWave);
        }
    }
}