using SP2026.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> CreateUserAsync(UserEntity user);
        Task<UserEntity?> GetByIdAsync(Guid id);
        Task<UserEntity?> GetByUsernameAsync(string username);
        Task<bool> DeleteUserAsync(Guid id);
        Task<List<UserEntity>> GetAllAsync();
    }
}
