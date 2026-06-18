using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AgingReportsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AgingReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/AgingReports
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AgingReports>>> GetAll()
        {
            return await _context.AgingReports.ToListAsync();
        }

        // GET: api/AgingReports/1
        [HttpGet("{Id}")]
        public async Task<ActionResult<AgingReports>> GetById(long id)
        {
            var agingReport = await _context.AgingReports.FindAsync(id);

            if (agingReport == null)
            {
                return NotFound();
            }

            return agingReport;
        }

        // POST: api/AgingReports
        [HttpPost]
        public async Task<ActionResult<AgingReports>> Create(AgingReports agingReport)
        {
            _context.AgingReports.Add(agingReport);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = agingReport.Id },
                agingReport);
        }

        // PUT: api/AgingReports/1
        [HttpPut("{Id}")]
        public async Task<IActionResult> Update(long id, AgingReports agingReport)
        {
            if (id != agingReport.Id)
            {
                return BadRequest("ID mismatch.");
            }

            _context.Entry(agingReport).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.AgingReports.AnyAsync(x => x.Id == id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }

        // DELETE: api/AgingReports/1
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var agingReport = await _context.AgingReports.FindAsync(id);

            if (agingReport == null)
            {
                return NotFound();
            }

            _context.AgingReports.Remove(agingReport);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
