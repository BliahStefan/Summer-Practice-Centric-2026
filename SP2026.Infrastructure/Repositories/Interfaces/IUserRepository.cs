using SP2026.Infrastructure.Entities;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface IUserRepository : IRepositoryBase<UserEntity>
    {
        Task<UserEntity?> GetByUsernameAsync(string username);
        Task<UserEntity?> GetByEmailAsync(string email);
    }
}