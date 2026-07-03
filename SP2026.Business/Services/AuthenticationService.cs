using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using SP2026.Business.Models.Auth;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Repositories.Interfaces;

namespace SP2026.Business.Services
{
    internal class AuthenticationService : IAuthenticationService
    {
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;

        public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
        {
            throw new NotImplementedException();
        }
        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> LogoutAsync(string username)
        {
            throw new NotImplementedException();
        }

        public async Task<AuthResponse?> RefreshAsync(RefreshRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
