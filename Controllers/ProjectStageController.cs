using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectStageController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProjectStageController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ProjectStage
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectStage>>> GetAll()
        {
            return await _context.ProjectStage.ToListAsync();
        }

        // GET: api/ProjectStage/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectStage>> GetById(Guid id)
        {
            var projectStage = await _context.ProjectStage.FindAsync(id);

            if (projectStage == null)
            {
                return NotFound();
            }

            return projectStage;
        }

        // POST: api/ProjectStage
        [HttpPost]
        public async Task<ActionResult<ProjectStage>> Create(ProjectStage projectStage)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(projectStage.Stagecode))
                return BadRequest("Stage Code is required.");

            if (string.IsNullOrWhiteSpace(projectStage.Stagename))
                return BadRequest("Stage Name is required.");

            // Planned Date Validation
            if (projectStage.Plannedstartdate.HasValue &&
                projectStage.Plannedenddate.HasValue &&
                projectStage.Plannedstartdate > projectStage.Plannedenddate)
            {
                return BadRequest("Planned Start Date cannot be greater than Planned End Date.");
            }

            // Actual Date Validation
            if (projectStage.Actualstartdate.HasValue &&
                projectStage.Actualenddate.HasValue &&
                projectStage.Actualstartdate > projectStage.Actualenddate)
            {
                return BadRequest("Actual Start Date cannot be greater than Actual End Date.");
            }

            // Completion Percentage Validation
            if (projectStage.Completionpct < 0 || projectStage.Completionpct > 100)
            {
                return BadRequest("Completion Percentage must be between 0 and 100.");
            }

            projectStage.Stageid = Guid.NewGuid();

            projectStage.Createdat ??= DateTime.UtcNow;
            projectStage.Updatedat = DateTime.UtcNow;

            _context.ProjectStage.Add(projectStage);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = projectStage.Stageid },
                projectStage);
        }
    }
}