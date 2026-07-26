using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models.Auth;
using SP2026.Business.Services.Interfaces;
namespace SP2026.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
       
        public AuthController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
            
        }
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> RegisterAsync(RegisterRequest request)
        {
            var result = await _authenticationService.RegisterAsync(request);
            return Ok(result);
        }
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> LoginAsync(LoginRequest request)
        {
    
            var result = await _authenticationService.LoginAsync(request);
            return Ok(result);
        }

        [HttpPost("refreshToken")]
        public async Task<ActionResult<AuthResponse>> ResfreshAsync()
        {
            var result = await _authenticationService.RefreshAsync();
            return Ok(result);
        }
        [HttpPost("logout")]
        public async Task<ActionResult<bool>> LogoutAsync(string username)
        {
            var result = await _authenticationService.LogoutAsync(username);
            if (!result)
            {
                return Conflict("Failed to logout.");
            }
            return Ok(result);
        }
        [HttpPost("forgot-password")]
        public async Task<ActionResult> ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            await _authenticationService.ForgotPasswordAsync(request);
            return Ok(new { message = "If that email exists, a reset link has been sent." });
        }

        [HttpPost("reset-password")]
        public async Task<ActionResult> ResetPasswordAsync(ResetPasswordRequest request)
        {
            await _authenticationService.ResetPasswordAsync(request);
            return Ok(new { message = "Password has been reset successfully." });
        }
    }
}
