using AuthAPI.Models;
using AuthAPI.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthAPI.Controllers
{
    [Route("userrole")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {
        private readonly AuthuserContext _context;

        public UserRoleController(AuthuserContext context)
        {
            _context = context;
        }

        [HttpPost("addRoleToUser")]
        public async Task<IActionResult> AddRoleToUser([FromBody] NewUserRoleDTO newUserRoleDTO)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == newUserRoleDTO.UserId);
                var role = await _context.Roles.FindAsync(newUserRoleDTO.RoleId);

                if (user == null || role == null)
                {
                    return NotFound(new { message = "User vagy Role nem található." });
                }

                user.Roles.Add(role);
                await _context.SaveChangesAsync();

                return Ok(new { message = $"Role '{role.Name}' hozzáadva a '{user.Name}' felhasználóhoz ." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("removeRoleFromUser")]
        public async Task<IActionResult> RemoveRoleFromUser([FromBody] DeleteUserRoleDTO deleteUserRoleDTO)
        {
            try
            {
                var user = await _context.Users.Include(u => u.Roles).FirstOrDefaultAsync(u => u.Id == deleteUserRoleDTO.UserId);
                var role = await _context.Roles.FindAsync(deleteUserRoleDTO.RoleId);

                if (user == null || role == null)
                {
                    return NotFound(new { message = "User vagy Role nem található." });
                }
                user.Roles.Remove(role);
                await _context.SaveChangesAsync();

                return Ok(new { message = "User role törölve." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("userAllRoles")]
        public async Task<IActionResult> GetUserRoles([FromQuery] Guid userId)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.Roles)
                    .Select(u => new
                    {
                        Identity = u.Id,
                        Username = u.Name,
                        Roles = u.Roles.Select(r => new { r.Id, r.Name })
                    })
                    .FirstOrDefaultAsync(u => u.Identity == userId);

                if (user == null)
                {
                    return NotFound(new { message = "User nem található." });
                }
                return Ok(user.Roles);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}