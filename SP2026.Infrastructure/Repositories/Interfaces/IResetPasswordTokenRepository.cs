using SP2026.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface IResetPasswordTokenRepository : IRepositoryBase<ResetPasswordTokenEntity>
    {
        Task<ResetPasswordTokenEntity?> GetByHashAsync(string hash);

        Task<bool> DeleteByUserIdAsync(Guid userId);
    }
}
