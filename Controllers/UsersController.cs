using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using warehouse.DB_Context;
using WMS.Models;

namespace WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Users>>> GetAll()
        {
            return await _context.Users.ToListAsync();
        }

        // GET: api/Users/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Users>> GetById(Guid id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            return user;
        }

        // POST: api/Users
        [HttpPost]
        public async Task<ActionResult<Users>> Create(Users user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(user.Usercode))
                return BadRequest("User Code is required.");

            if (string.IsNullOrWhiteSpace(user.Username))
                return BadRequest("User Name is required.");

            if (string.IsNullOrWhiteSpace(user.Email))
                return BadRequest("Email is required.");

            if (string.IsNullOrWhiteSpace(user.Passwordhash))
                return BadRequest("Password is required.");

            // Duplicate User Code
            var userCodeExists = await _context.Users
                .AnyAsync(x => x.Usercode == user.Usercode);

            if (userCodeExists)
                return BadRequest("User Code already exists.");

            // Duplicate Email
            var emailExists = await _context.Users
                .AnyAsync(x => x.Email == user.Email);

            if (emailExists)
                return BadRequest("Email already exists.");

            user.Userid = Guid.NewGuid();

            user.Createdat ??= DateTime.UtcNow;
            user.Updatedat = DateTime.UtcNow;
            user.Isactive ??= true;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = user.Userid },
                user);
        }
    }
}