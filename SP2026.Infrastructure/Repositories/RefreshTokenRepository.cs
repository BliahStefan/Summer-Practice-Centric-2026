using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Infrastructure.Repositories
{
    public class RefreshTokenRepository : RepositoryBase<RefreshTokenEntity>, IRefreshTokenRepository
    {
        public RefreshTokenRepository(MyDbContext context) : base(context)
        {
        }

        public async Task<RefreshTokenEntity?> GetByHashAsync(string hash) {
            return await _context.RefreshTokens.FirstOrDefaultAsync(h => h.Hash == hash);
        }

        public async Task<bool> DeleteByUserIdAsync(Guid userId)
        {
            var rowsAffected = await _context.RefreshTokens
                .Where(rt => rt.UserId == userId)
                .ExecuteDeleteAsync();

            return rowsAffected > 0;
        }


    }



    }
}
