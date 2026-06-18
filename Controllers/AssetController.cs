using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AssetController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Asset
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Asset>>> GetAll()
        {
            return await _context.Assets.ToListAsync();
        }

        // GET: api/Asset/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Asset>> GetById(Guid id)
        {
            var asset = await _context.Assets.FindAsync(id);

            if (asset == null)
            {
                return NotFound();
            }

            return asset;
        }

        // POST: api/Asset
        [HttpPost]
        public async Task<ActionResult<Asset>> Create(Asset asset)
        {
            asset.Assetid = Guid.NewGuid();

            _context.Assets.Add(asset);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = asset.Assetid },
                asset);
        }
    }
}