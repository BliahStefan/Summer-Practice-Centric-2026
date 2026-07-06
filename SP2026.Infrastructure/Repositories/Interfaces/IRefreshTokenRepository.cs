using System;
using System.Collections.Generic;
using System.Text;
using SP2026.Infrastructure.Entities;

namespace SP2026.Infrastructure.Repositories.Interfaces
{
    public interface IRefreshTokenRepository : IRepositoryBase<RefreshTokenEntity>
    {
        Task<RefreshTokenEntity?> GetByHashAsync(string hash);

        Task<bool> DeleteByUserIdAsync(Guid userId);


    }


}
