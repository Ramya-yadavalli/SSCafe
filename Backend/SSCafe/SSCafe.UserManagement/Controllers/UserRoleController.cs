
using Microsoft.AspNetCore.Mvc;
using SSCafe.UserManagement.Application.DTOs;
using SSCafe.UserManagement.Application.Services;

namespace SSCafe.UserManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRoleController : ControllerBase
    {
        private readonly UserRoleService _userRoleService;

        public UserRoleController(UserRoleService userRoleService)
        {
            _userRoleService = userRoleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUserRoles()
        {
            var userRoles = await _userRoleService.GetAllUserRoles();
            return Ok(userRoles);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserRoleById(int id)
        {
            var userRole = await _userRoleService.GetUserRoleById(id);

            if (userRole == null)
                return NotFound();

            return Ok(userRole);
        }

        [HttpPost]
        public async Task<IActionResult> AddUserRole(UserRoleDto userRoleDto)
        {
            await _userRoleService.AddUserRole(userRoleDto);

            return CreatedAtAction(
                nameof(GetUserRoleById),
                new { id = userRoleDto.Id },
                userRoleDto
            );
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUserRole(UserRoleDto userRoleDto)
        {
            await _userRoleService.UpdateUserRole(userRoleDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserRole(int id)
        {
            await _userRoleService.DeleteUserRole(id);
            return NoContent();
        }
    }
}
