using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Infrastructure.Repositories
{
    public class ResetPasswordTokenRepository : RepositoryBase<ResetPasswordTokenEntity>, IResetPasswordTokenRepository
    {
        public ResetPasswordTokenRepository(MyDbContext context) : base(context)
        {
        }

        public async Task<ResetPasswordTokenEntity?> GetByHashAsync(string hash)
        {
            return await _context.ResetPasswordTokens.FirstOrDefaultAsync(h => h.Hash == hash);
        }

        public async Task<bool> DeleteByUserIdAsync(Guid userId)
        {
            var rowsAffected = await _context.ResetPasswordTokens
                .Where(rt => rt.UserId == userId)
                .ExecuteDeleteAsync();

            return rowsAffected > 0;
        }
    }
}
