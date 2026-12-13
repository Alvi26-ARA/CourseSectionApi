using Course.EF;
using Course.Model;
using CourseSectionApi.Model;
using Microsoft.AspNetCore.Mvc;

namespace Course.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public IActionResult Register([FromBody] User newUser)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Email == newUser.Email);
            if (existingUser != null)
            {
                return StatusCode(409, new { message = "User with this email already exists" });
            }

            newUser.Id = Guid.NewGuid();
            _context.Users.Add(newUser);
            _context.SaveChanges();

            return StatusCode(201, new { message = "User registered successfully", email = newUser.Email });
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] User credentials)
        {
            var user = _context.Users.FirstOrDefault(u =>
                u.Email == credentials.Email && u.Password == credentials.Password);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            HttpContext.Session.SetString("email", user.Email);
            return Ok(new { message = "Login successful", email = user.Email });
        }

        // POST: api/auth/logout
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { message = "Logged out successfully" });
        }
    }
}