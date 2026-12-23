using SSCafe.UserManagement.Application.DTOs;
using SSCafe.UserManagement.Application.Interfaces;
using SSCafe.UserManagement.Domain.Entities;

namespace SSCafe.UserManagement.Application.Services
{
    public class UserService
    {
        private readonly IUser _userRepository;

        public UserService(IUser userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<UserDto>> GetAllUsers()
        {
            var users = await _userRepository.GetAllUsers();

            return users.Select(user => new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Password = string.Empty
            }).ToList();
        }

        public async Task<UserDto?> GetUserById(int id)
        {
            var user = await _userRepository.GetUserById(id);

            if (user == null)
                return null;

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Password = string.Empty
            };
        }

        public async Task AddUser(UserDto userDto)
        {
            var user = new User
            {
                Name = userDto.Name,
                Email = userDto.Email,
                Password = userDto.Password
            };

            await _userRepository.AddUser(user);

            // The repository generates the ID.
            userDto.Id = user.Id;
        }

        public async Task UpdateUser(UserDto userDto)
        {
            var existingUser = await _userRepository.GetUserById(userDto.Id);

            if (existingUser == null)
                throw new KeyNotFoundException(
                    $"User with ID {userDto.Id} was not found.");

            existingUser.Name = userDto.Name;
            existingUser.Email = userDto.Email;

            // Do not overwrite the saved password with an empty value.
            if (!string.IsNullOrWhiteSpace(userDto.Password))
            {
                existingUser.Password = userDto.Password;
            }

            await _userRepository.UpdateUser(existingUser);
        }

        public async Task DeleteUser(int id)
        {
            await _userRepository.DeleteUser(id);
        }
    }
}