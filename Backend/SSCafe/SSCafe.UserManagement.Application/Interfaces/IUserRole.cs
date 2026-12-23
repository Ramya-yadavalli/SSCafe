
using SSCafe.UserManagement.Domain.Entities;

namespace SSCafe.UserManagement.Application.Interfaces
{
    public interface IUserRole
    {
        Task<UserRole?> GetUserRoleById(int id);
        Task<List<UserRole>> GetAllUserRoles();
        Task AddUserRole(UserRole userRole);
        Task UpdateUserRole(UserRole userRole);
        Task DeleteUserRole(int id);
    }
}
