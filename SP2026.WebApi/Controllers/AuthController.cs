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
            if(result is null)
            {
                return Conflict("User already exists.");
            }
            return Ok(result);
        }
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> LoginAsync(LoginRequest request)
        {
    
            var result = await _authenticationService.LoginAsync(request);
            if(result is null)
            {
                return Conflict("Invalid email or password.");
            }
            return Ok(result);
        }
        [HttpPost("refreshToken")]
        public async Task<ActionResult<AuthResponse>> ResfreshAsync()
        {
            var result = await _authenticationService.RefreshAsync();
            if (result is null)
            {
                return Conflict("Invalid refresh token.");
            }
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
    }
}
