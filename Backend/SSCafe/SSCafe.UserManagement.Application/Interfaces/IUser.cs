
using SSCafe.UserManagement.Domain.Entities;

namespace SSCafe.UserManagement.Application.Interfaces
{
    public interface IUser
    {
        Task<User?> GetUserById(int id);
        Task<List<User>> GetAllUsers();
        Task AddUser(User user);
        Task UpdateUser(User user);
        Task DeleteUser(int id);
    }
}
