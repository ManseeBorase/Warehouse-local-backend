using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BarcodeMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BarcodeMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/BarcodeMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BarcodeMaster>>> GetAll()
        {
            return await _context.BarcodeMasters.ToListAsync();
        }

        // GET: api/BarcodeMaster/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<BarcodeMaster>> GetById(Guid id)
        {
            var barcodeMaster = await _context.BarcodeMasters.FindAsync(id);

            if (barcodeMaster == null)
            {
                return NotFound();
            }

            return barcodeMaster;
        }

        // POST: api/BarcodeMaster
        [HttpPost]
        public async Task<ActionResult<BarcodeMaster>> Create(BarcodeMaster barcodeMaster)
        {
            barcodeMaster.barcodeid = Guid.NewGuid();

            _context.BarcodeMasters.Add(barcodeMaster);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = barcodeMaster.barcodeid },
                barcodeMaster);
        }
    }
}