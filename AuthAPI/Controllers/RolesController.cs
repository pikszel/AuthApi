using AuthAPI.Models;
using AuthAPI.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthAPI.Controllers
{
    [Route("roles")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly AuthuserContext _context;

        public RolesController(AuthuserContext context)
        {
            _context = context;
        }

        [HttpPost("newRole")]
        public async Task<IActionResult> CreateRole([FromBody] NewRoleDTO newRoleDTO)
        {
            try
            {
                var role = new Role
                {
                    Id = Guid.NewGuid(),
                    Name = newRoleDTO.Name,
                    RegTime = DateTime.UtcNow
                };

                if (role is null)
                {
                    return NotFound("Nincs role.");
                }
                await _context.Roles.AddAsync(role);
                await _context.SaveChangesAsync();
                return Ok(new { message = $"{role.Name} felvéve." });
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }


        }
    }
}
