using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProjectController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Project
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Project>>> GetAll()
        {
            return await _context.Project.ToListAsync();
        }

        // GET: api/Project/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Project>> GetById(Guid id)
        {
            var project = await _context.Project.FindAsync(id);

            if (project == null)
            {
                return NotFound();
            }

            return project;
        }

        // POST: api/Project
        [HttpPost]
        public async Task<ActionResult<Project>> Create(Project project)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(project.Projectcode))
                return BadRequest("Project Code is required.");

            if (string.IsNullOrWhiteSpace(project.Projectname))
                return BadRequest("Project Name is required.");

            // Duplicate Project Code Check
            var projectExists = await _context.Project
                .AnyAsync(x => x.Projectcode == project.Projectcode);

            if (projectExists)
                return BadRequest("Project Code already exists.");

            // Date Validation
            if (project.Startdate.HasValue &&
                project.Enddate.HasValue &&
                project.Startdate > project.Enddate)
            {
                return BadRequest("Start Date cannot be greater than End Date.");
            }

            // Completion Percentage Validation
            if (project.Completionpct < 0 || project.Completionpct > 100)
            {
                return BadRequest("Completion Percentage must be between 0 and 100.");
            }

            project.Projectid = Guid.NewGuid();

            project.Createdat ??= DateTime.UtcNow;
            project.Updatedat = DateTime.UtcNow;

            _context.Project.Add(project);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = project.Projectid },
                project);
        }
    }
}