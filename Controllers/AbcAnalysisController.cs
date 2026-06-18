using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
//using WMS.Data;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AbcAnalysisController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AbcAnalysisController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/AbcAnalysis
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AbcAnalysis>>> GetAll()
        {
            return await _context.AbcAnalysis.ToListAsync();
        }

        // GET: api/AbcAnalysis/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AbcAnalysis>> GetById(long id)
        {
            var abcAnalysis = await _context.AbcAnalysis.FindAsync(id);

            if (abcAnalysis == null)
            {
                return NotFound();
            }

            return abcAnalysis;
        }

        // POST: api/AbcAnalysis
        [HttpPost]
        public async Task<ActionResult<AbcAnalysis>> Create(AbcAnalysis abcAnalysis)
        {
            _context.AbcAnalysis.Add(abcAnalysis);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = abcAnalysis.Id },
                abcAnalysis);
        }
    }
}