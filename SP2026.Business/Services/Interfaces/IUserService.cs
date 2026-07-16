using SP2026.Business.Models.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface IUserService
    {
        public Task<User> CreateUserAsync(User user,string passwordHash);
        public Task<User> UpdateUserAsync(UpdateUserRequest updateUser);
        public IQueryable<User> GetUsersQueryable();
        public Task<bool> DeleteUserAsync(Guid userId);
    }
}
