using SSCafe.UserManagement.Application.DTOs;
using SSCafe.UserManagement.Application.Interfaces;
using SSCafe.UserManagement.Domain.Entities;

namespace SSCafe.UserManagement.Application.Services
{
    public class UserRoleService
    {
        private readonly IUserRole _userRoleRepository;

        public UserRoleService(IUserRole userRoleRepository)
        {
            _userRoleRepository = userRoleRepository;
        }

        public async Task<List<UserRoleDto>> GetAllUserRoles()
        {
            var userRoles = await _userRoleRepository.GetAllUserRoles();

            return userRoles.Select(userRole => new UserRoleDto
            {
                Id = userRole.Id,
                UserId = userRole.UserId,
                RoleId = userRole.RoleId
            }).ToList();
        }

        public async Task<UserRoleDto?> GetUserRoleById(int id)
        {
            var userRole = await _userRoleRepository.GetUserRoleById(id);

            if (userRole == null)
                return null;

            return new UserRoleDto
            {
                Id = userRole.Id,
                UserId = userRole.UserId,
                RoleId = userRole.RoleId
            };
        }

        public async Task AddUserRole(UserRoleDto userRoleDto)
        {
            var userRole = new UserRole
            {
                UserId = userRoleDto.UserId,
                RoleId = userRoleDto.RoleId
            };

            await _userRoleRepository.AddUserRole(userRole);

            // The repository generates the ID.
            userRoleDto.Id = userRole.Id;
        }

        public async Task UpdateUserRole(UserRoleDto userRoleDto)
        {
            var existingUserRole =
                await _userRoleRepository.GetUserRoleById(userRoleDto.Id);

            if (existingUserRole == null)
                throw new KeyNotFoundException(
                    $"UserRole with ID {userRoleDto.Id} was not found.");

            existingUserRole.UserId = userRoleDto.UserId;
            existingUserRole.RoleId = userRoleDto.RoleId;

            await _userRoleRepository.UpdateUserRole(existingUserRole);
        }

        public async Task DeleteUserRole(int id)
        {
            await _userRoleRepository.DeleteUserRole(id);
        }
    }
}