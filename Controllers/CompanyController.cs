using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CompanyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Company
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Company>>> GetAll()
        {
            return await _context.Company.ToListAsync();
        }

        // GET: api/Company/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Company>> GetById(Guid id)
        {
            var company = await _context.Company.FindAsync(id);

            if (company == null)
            {
                return NotFound();
            }

            return company;
        }

        // POST: api/Company
        [HttpPost]
        public async Task<ActionResult<Company>> Create(Company company)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            company.Companyid = Guid.NewGuid();

            if (company.Createdat == null)
                company.Createdat = DateTime.UtcNow;

            _context.Company.Add(company);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = company.Companyid },
                company);
        }
    }
}