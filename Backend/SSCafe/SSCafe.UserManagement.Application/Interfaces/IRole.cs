
using SSCafe.UserManagement.Domain.Entities;

namespace SSCafe.UserManagement.Application.Interfaces
{
    public interface IRole
    {
        Task<Role?> GetRoleById(int id);
        Task<List<Role>> GetAllRoles();
        Task AddRole(Role role);
        Task UpdateRole(Role role);
        Task DeleteRole(int id);
    }
}
