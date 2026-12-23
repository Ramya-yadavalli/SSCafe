using Microsoft.Extensions.Logging;
using SSCafe.UserManagement.Application.DTOs;
using SSCafe.UserManagement.Application.Interfaces;
using SSCafe.UserManagement.Domain.Entities;

namespace SSCafe.UserManagement.Application.Services
{
    public class RoleService
    {
        private readonly IRole _roleRepository;
        private readonly ILogger<RoleService> _logger;

        public RoleService(IRole roleRepository, ILogger<RoleService> logger)
        {
            _roleRepository = roleRepository;
            _logger = logger;
        }

        public async Task<List<RoleDto>> GetAllRoles()
        {
            var roles = await _roleRepository.GetAllRoles();

            return roles.Select(role => new RoleDto
            {
                Id = role.Id,
                Name = role.Name
            }).ToList();
        }

        public async Task<RoleDto?> GetRoleById(int id)
        {
            var role = await _roleRepository.GetRoleById(id);

            if (role == null)
                return null;

            return new RoleDto
            {
                Id = role.Id,
                Name = role.Name
            };
        }

        public async Task AddRole(RoleDto roleDto)
        {
            var role = new Role
            {
                Name = roleDto.Name
            };

            await _roleRepository.AddRole(role);

            roleDto.Id = role.Id;

            _logger.LogInformation("Role added successfully. RoleId: {RoleId}", role.Id);
        }

        public async Task UpdateRole(RoleDto roleDto)
        {
            var role = new Role
            {
                Id = roleDto.Id,
                Name = roleDto.Name
            };

            await _roleRepository.UpdateRole(role);

            _logger.LogInformation("Role updated successfully. RoleId: {RoleId}", role.Id);
        }

        public async Task DeleteRole(int id)
        {
            await _roleRepository.DeleteRole(id);

            _logger.LogInformation("Role deleted successfully. RoleId: {RoleId}", id);
        }
    }
}
