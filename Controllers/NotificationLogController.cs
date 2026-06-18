using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationLogController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public NotificationLogController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/NotificationLog
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotificationLog>>> GetAll()
        {
            return await _context.NotificationLog.ToListAsync();
        }

        // GET: api/NotificationLog/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<NotificationLog>> GetById(Guid id)
        {
            var notificationLog = await _context.NotificationLog.FindAsync(id);

            if (notificationLog == null)
            {
                return NotFound();
            }

            return notificationLog;
        }

        // POST: api/NotificationLog
        [HttpPost]
        public async Task<ActionResult<NotificationLog>> Create(NotificationLog notificationLog)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            notificationLog.Notificationid = Guid.NewGuid();
            notificationLog.Createdat ??= DateTime.UtcNow;

            _context.NotificationLog.Add(notificationLog);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = notificationLog.Notificationid },
                notificationLog);
        }
    }
}