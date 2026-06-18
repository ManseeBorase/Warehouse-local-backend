using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PackageController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PackageController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Package
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Package>>> GetAll()
        {
            return await _context.Package.ToListAsync();
        }

        // GET: api/Package/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Package>> GetById(Guid id)
        {
            var package = await _context.Package.FindAsync(id);

            if (package == null)
            {
                return NotFound();
            }

            return package;
        }

        // POST: api/Package
        [HttpPost]
        public async Task<ActionResult<Package>> Create(Package package)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(package.Packagenumber))
                return BadRequest("Package Number is required.");

            package.Packageid = Guid.NewGuid();

            package.Createdat ??= DateTime.UtcNow;
            package.Updatedat = DateTime.UtcNow;

            _context.Package.Add(package);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = package.Packageid },
                package);
        }
    }
}