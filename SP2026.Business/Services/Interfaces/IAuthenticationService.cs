using SP2026.Business.Models.Auth;
using System;
using System.Collections.Generic;
using System.Text;


namespace SP2026.Business.Services.Interfaces
{
    public interface IAuthenticationService
    {
        public Task<AuthResponse?> RegisterAsync(RegisterRequest request);
        public Task<AuthResponse?> LoginAsync(LoginRequest request);
        public Task<AuthResponse?> RefreshAsync();
        public Task<bool> LogoutAsync(string username);

        Task ForgotPasswordAsync(ForgotPasswordRequest request);
        Task ResetPasswordAsync(ResetPasswordRequest request);
    }
}
