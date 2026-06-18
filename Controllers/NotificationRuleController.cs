using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationRuleController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public NotificationRuleController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/NotificationRule
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotificationRule>>> GetAll()
        {
            return await _context.NotificationRule.ToListAsync();
        }

        // GET: api/NotificationRule/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<NotificationRule>> GetById(Guid id)
        {
            var notificationRule = await _context.NotificationRule.FindAsync(id);

            if (notificationRule == null)
            {
                return NotFound();
            }

            return notificationRule;
        }

        // POST: api/NotificationRule
        [HttpPost]
        public async Task<ActionResult<NotificationRule>> Create(NotificationRule notificationRule)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(notificationRule.Alerttype))
                return BadRequest("Alert Type is required.");

            if (string.IsNullOrWhiteSpace(notificationRule.Channel))
                return BadRequest("Channel is required.");

            notificationRule.Ruleid = Guid.NewGuid();

            notificationRule.Createdat ??= DateTime.UtcNow;
            notificationRule.Updatedat = DateTime.UtcNow;

            _context.NotificationRule.Add(notificationRule);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = notificationRule.Ruleid },
                notificationRule);
        }
    }
}