using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PackageLineController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PackageLineController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/PackageLine
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PackageLine>>> GetAll()
        {
            return await _context.PackageLine.ToListAsync();
        }

        // GET: api/PackageLine/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<PackageLine>> GetById(Guid id)
        {
            var packageLine = await _context.PackageLine.FindAsync(id);

            if (packageLine == null)
            {
                return NotFound();
            }

            return packageLine;
        }

        // POST: api/PackageLine
        [HttpPost]
        public async Task<ActionResult<PackageLine>> Create(PackageLine packageLine)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (packageLine.Packedqty <= 0)
                return BadRequest("Packed Quantity must be greater than zero.");

            packageLine.Packagelineid = Guid.NewGuid();

            packageLine.Createdat ??= DateTime.UtcNow;

            _context.PackageLine.Add(packageLine);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = packageLine.Packagelineid },
                packageLine);
        }
    }
}