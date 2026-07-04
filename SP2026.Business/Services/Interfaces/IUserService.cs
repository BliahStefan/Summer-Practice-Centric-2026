using SP2026.Business.Models.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface IUserService
    {
        public Task<List<User>> GetUsersAsync();
        public Task<User?> GetUserByIdAsync(Guid id);
        public Task<User?> GetUserByNameAsync(string name);
    }
}
