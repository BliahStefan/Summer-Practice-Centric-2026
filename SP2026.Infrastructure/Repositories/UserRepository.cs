using System;
using System.Collections.Generic;
using System.Text;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace SP2026.Infrastructure.Repositories
{
    public class UserRepository : RepositoryBase<UserEntity>, IUserRepository
    {
        public UserRepository(MyDbContext context) : base(context)
        {
        }

        public async Task<UserEntity?> GetByUsernameAsync(string username)
        {
            return await _context.Set<UserEntity>()
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<UserEntity?> GetByEmailAsync(string email)
        {
            return await _context.Set<UserEntity>()
                .FirstOrDefaultAsync(e => e.Email == email);
        }
    }
}
