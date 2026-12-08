using AuthAPI.Models;
using AuthAPI.Models.DTOs;
using AuthAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthAPI.Controllers
{
    [Route("users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AuthuserContext _context;
        private readonly PasswordHasher _passwordHasher;
        private readonly GenerateToken _generateToken;

        public UsersController(AuthuserContext context, PasswordHasher passwordHasher, GenerateToken generateToken)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _generateToken = generateToken;
        }

        [HttpPost("newUser")]
        public async Task<IActionResult> CreateUser([FromBody] NewUserDTO newUserDTO)
        {
            (var hash, var salt) = _passwordHasher.HashPassword(newUserDTO.Password!);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = newUserDTO.Name,
                Email = newUserDTO.Email,
                Password = hash,
                Salt = salt,
                RegTime = DateTime.UtcNow
            };

            if (user is null)
            {
                return NotFound("Nincs user.");
            }

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return Ok(new { message = $"{user.Name} felvéve." });
        }

        [Authorize (Roles = "admin")]
        [HttpGet("alllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users.ToListAsync();

            if (users is null)
            {
                return NotFound("Nincs user.");
            }
            return Ok(users);
        }

        [HttpGet("byId")]
        public async Task<IActionResult> GetUserById([FromQuery] Guid id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user is null)
            {
                return NotFound("Nincs user.");
            }
            return Ok(user);
        }

        [HttpPut("updateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDTO updateUserDTO)
        {
            var existingUser = await _context.Users.SingleOrDefaultAsync(u => u.Id == updateUserDTO.Id);

            if (existingUser == null)
            {
                return NotFound("Nincs user.");
            }
            existingUser.Name = updateUserDTO.Name;
            existingUser.Email = updateUserDTO.Email;
            existingUser.Password = updateUserDTO.Password;

            _context.Users.Update(existingUser);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"{existingUser.Name} frissítve." });
        }

        [HttpDelete("deleteUser")]
        public async Task<IActionResult> DeleteUser([FromQuery] Guid id)
        {
            var user = await _context.Users.SingleOrDefaultAsync(u => u.Id == id);

            if (user is null)
            {
                return NotFound(new { message = "Nincs találat." });
            }
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"{user.Name} törölve." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDTO loginUserDTo)
        {
            try
            {
                var user = await _context.Users.Include(u => u.Roles).SingleOrDefaultAsync(u => u.Email == loginUserDTo.Email);

                if (user is null)
                {
                    return NotFound(new { message = "Nincs találat." });
                }

                var isValid = _passwordHasher.VerifyPassword(loginUserDTo.Password!, user.Password!, user.Salt!);

                if (isValid)
                {
                    var newToken = _generateToken.Token(user.Id, user.Email!, user.Roles);
                    return StatusCode(200, new { message = $"{user.Name} bejelentkezve.", token = newToken });
                }

                return StatusCode(401, new { message = "Hibás jelszó." });

            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message });
            }
        }
    }
}