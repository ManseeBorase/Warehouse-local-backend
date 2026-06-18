using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetMovementController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AssetMovementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/AssetMovement
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AssetMovement>>> GetAll()
        {
            return await _context.AssetMovement.ToListAsync();
        }

        // GET: api/AssetMovement/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<AssetMovement>> GetById(Guid id)
        {
            var assetMovement = await _context.AssetMovement.FindAsync(id);

            if (assetMovement == null)
            {
                return NotFound();
            }

            return assetMovement;
        }

        // POST: api/AssetMovement
        [HttpPost]
        public async Task<ActionResult<AssetMovement>> Create(AssetMovement assetMovement)
        {
            assetMovement.Assetmovementid = Guid.NewGuid();

            _context.AssetMovement.Add(assetMovement);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = assetMovement.Assetmovementid },
                assetMovement);
        }
    }
}