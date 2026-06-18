using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerReturnController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CustomerReturnController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/CustomerReturn
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerReturn>>> GetAll()
        {
            return await _context.CustomerReturn .ToListAsync();
        }

        // GET: api/CustomerReturn/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerReturn>> GetById(Guid id)
        {
            var customerReturn = await _context.CustomerReturn.FindAsync(id);

            if (customerReturn == null)
            {
                return NotFound();
            }

            return customerReturn;
        }

        // POST: api/CustomerReturn
        [HttpPost]
        public async Task<ActionResult<CustomerReturn>> Create(CustomerReturn customerReturn)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            customerReturn.Crnid = Guid.NewGuid();

            customerReturn.Createdat ??= DateTime.UtcNow;
            customerReturn.Updatedat = DateTime.UtcNow;

            _context.CustomerReturn.Add(customerReturn);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = customerReturn.Crnid },
                customerReturn);
        }
    }
}