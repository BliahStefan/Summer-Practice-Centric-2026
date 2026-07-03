using SP2026.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Interfaces
{
    internal interface IAuthenticationService
    {
        public Task<AuthResponse?> RegisterAsync(RegisterRequest request);
        public Task<AuthResponse?> LoginAsync(LoginRequest request);
        public Task<AuthResponse?> RefreshAsync(RefreshRequest request);
        public Task<bool> LogoutAsync(string username);
    }
}
