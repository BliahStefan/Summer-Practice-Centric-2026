using Mapster;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Models.Auth;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System.Security.Claims;


namespace SP2026.Business.Services
{
    public class UserService : IUserService,IUserInfoService
    {
        private readonly IUserRepository _userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(IUserRepository userRepository,IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<User> CreateUserAsync(User user,string passwordHash)
        {
            var userEntity = user.Adapt<UserEntity>();
            userEntity.PasswordHash = passwordHash;

            userEntity = await _userRepository.AddAsync(userEntity);

            if (userEntity is null) throw new Exception("Could not create user");

            var createdUser = userEntity.Adapt<User>();
            return createdUser;
        }

        public async Task<List<User>> GetUsersAsync()
        {
            var userEntities =  await _userRepository.GetAllAsync();
            var users = userEntities.Adapt<List<User>>();
            return users;
        }

        public async Task<bool> DeleteUserAsync(Guid userId)
        {
            if (userId != GetCurrentUserId() && !IsAdmin()) throw new Exception("You can't delete users other than your own");
            return await _userRepository.DeleteAsync(userId);
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            var userEntity = await _userRepository.GetByEmailAsync(email);

            if (userEntity is null) throw new Exception($"User with email '{email}' was not found.");

            return userEntity.Adapt<User>();
        }

        public async Task<User> GetUserByIdAsync(Guid id)
        {
            var userEntity = await _userRepository.GetByIdAsync(id);

            if (userEntity is null) throw new Exception($"User with id '{id}' was not found.");

            return userEntity.Adapt<User>();

        }

        public async Task<User> GetUserByNameAsync(string name)
        {
            var userEntity = await _userRepository.GetByUsernameAsync(name);

            if (userEntity is null) throw new Exception($"User with name '{name}' was not found.");

            return userEntity.Adapt<User>();
        }

        public Guid GetCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                throw new UnauthorizedAccessException("Invalid user id");
            }

            return Guid.Parse(userId);

        }

        private string GetCurrentUserRole()
        {
            var user = _httpContextAccessor?.HttpContext?.User;
            var userRole = user?.FindFirst(ClaimTypes.Role)?.Value;
            Console.WriteLine($"Current user role {userRole}");

            if (string.IsNullOrEmpty(userRole)) 
            {
                throw new UnauthorizedAccessException("Invalid user role");
            }
            return userRole;
        }

        public bool IsAdmin()
        {
            return GetCurrentUserRole() == "Admin";
        }
    }
}
