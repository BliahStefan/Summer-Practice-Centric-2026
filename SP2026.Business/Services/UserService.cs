using Mapster;
using SP2026.Business.Models.Auth;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;


namespace SP2026.Business.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> CreateUserAsync(User user,string passwordHash)
        {
            var userEntity = user.Adapt<UserEntity>();
            //add password hash to userEntity
            var res = await _userRepository.CreateUserAsync(userEntity);
            if (!res) throw new Exception("Could not create user");
            return user;
        }

        public async Task<List<User>> GetUsersAsync()
        {
            var userEntities =  await _userRepository.GetAllAsync();
            var users = userEntities.Adapt<List<User>>();
            return users;
        }

        public async Task<bool> DeleteUserAsync(Guid userId)
        {
            return await _userRepository.DeleteUserAsync(userId);
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            var userEntity = await _userRepository.GetByEmailAsync(email);

            if (userEntity is null)
            {
                throw new Exception($"User with email '{email}' was not found.");
            }

            return userEntity.Adapt<User>();
        }

        public async Task<User> GetUserByIdAsync(Guid id)
        {
            var userEntity = await _userRepository.GetByIdAsync(id);

            if (userEntity is null)
            {
                throw new Exception($"User with id '{id}' was not found.");
            }

            return userEntity.Adapt<User>();

        }

        public async Task<User> GetUserByNameAsync(string name)
        {
            var userEntity = await _userRepository.GetByUsernameAsync(name);

            if (userEntity is null)
            {
                throw new Exception($"User with name '{name}' was not found.");
            }

            return userEntity.Adapt<User>();
        }

        
    }
}
