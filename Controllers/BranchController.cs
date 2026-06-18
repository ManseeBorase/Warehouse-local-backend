using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BranchController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Branch
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Branch>>> GetAll()
        {
            return await _context.Branch.ToListAsync();
        }

        // GET: api/Branch/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Branch>> GetById(Guid id)
        {
            var branch = await _context.Branch.FindAsync(id);

            if (branch == null)
            {
                return NotFound();
            }

            return branch;
        }

        // POST: api/Branch
        [HttpPost]
        public async Task<ActionResult<Branch>> Create(Branch branch)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            branch.Branchid = Guid.NewGuid();

            _context.Branch.Add(branch);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = branch.Branchid },
                branch);
        }
    }
}