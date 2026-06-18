using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QualityinspectionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public QualityinspectionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Qualityinspection
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Qualityinspection>>> GetAll()
        {
            return await _context.Qualityinspection.ToListAsync();
        }

        // GET: api/Qualityinspection/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Qualityinspection>> GetById(Guid id)
        {
            var inspection = await _context.Qualityinspection.FindAsync(id);

            if (inspection == null)
            {
                return NotFound();
            }

            return inspection;
        }

        // POST: api/Qualityinspection
        [HttpPost]
        public async Task<ActionResult<Qualityinspection>> Create(Qualityinspection inspection)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(inspection.Inspectionnumber))
                return BadRequest("Inspection Number is required.");

            // Duplicate Inspection Number Check
            var exists = await _context.Qualityinspection
                .AnyAsync(x => x.Inspectionnumber == inspection.Inspectionnumber);

            if (exists)
                return BadRequest("Inspection Number already exists.");

            // Validation
            if ((inspection.Passqty ?? 0) +
                (inspection.Failqty ?? 0) +
                (inspection.Holdqty ?? 0) >
                (inspection.Sampleqty ?? 0))
            {
                return BadRequest(
                    "PassQty + FailQty + HoldQty cannot exceed SampleQty.");
            }

            inspection.Inspectionid = Guid.NewGuid();

            inspection.Createdat ??= DateTime.UtcNow;
            inspection.Updatedat = DateTime.UtcNow;

            _context.Qualityinspection.Add(inspection);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = inspection.Inspectionid },
                inspection);
        }
    }
}