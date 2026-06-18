using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovalRuleController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ApprovalRuleController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ApprovalRule
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ApprovalRule>>> GetAll()
        {
            return await _context.ApprovalRule.ToListAsync();
        }

        // GET: api/ApprovalRule/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<
            
            
            ApprovalRule>> GetById(Guid id)
        {
            var approvalRule = await _context.ApprovalRule.FindAsync(id);

            if (approvalRule == null)
            {
                return NotFound();
            }

            return approvalRule;
        }

        // POST: api/ApprovalRule
        [HttpPost]
        public async Task<ActionResult<ApprovalRule>> Create(ApprovalRule approvalRule)
        {
            approvalRule.Ruleid = Guid.NewGuid();

            _context.ApprovalRule.Add(approvalRule);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = approvalRule.Ruleid },
                approvalRule);
        }
    }
}