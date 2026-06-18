using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ApprovalController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Approvals>>> GetAll()
        {
            return await _context.Approvals.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Approvals>> GetById(Guid id)
        {
            var approval = await _context.Approvals.FindAsync(id);

            if (approval == null)
                return NotFound();

            return approval;
        }

        [HttpPost]
        public async Task<ActionResult<Approvals>> Create(Approvals approval)
        {
            _context.Approvals.Add(approval);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = approval.Approverid },
                approval);
        }
    }
}