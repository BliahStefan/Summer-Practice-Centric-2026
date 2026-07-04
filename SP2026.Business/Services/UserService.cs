using Mapster;
using SP2026.Business.Models.Auth;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            var userEntity =  await _userRepository.GetByIdAsync(id);
            return userEntity.Adapt<User>();

        }

        public async Task<User?> GetUserByNameAsync(string name)
        {
            var userEntity = await _userRepository.GetByUsernameAsync(name);
            return userEntity.Adapt<User>();
        }

        Task<List<User>> IUserService.GetUsersAsync()
        {
            throw new NotImplementedException();
        }
    }
}
