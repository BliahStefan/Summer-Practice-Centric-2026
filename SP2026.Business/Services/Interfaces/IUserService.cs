using SP2026.Business.Models.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface IUserService
    {
        public Task<User> CreateUserAsync(User user,string passwordHash);
        public Task<List<User>> GetUsersAsync();
        public Task<User> GetUserByIdAsync(Guid userId);
        public Task<User> GetUserByNameAsync(string name);
        public Task<User> GetUserByEmailAsync(string email);
        public Task<bool> DeleteUserAsync(Guid userId);
    }
}
