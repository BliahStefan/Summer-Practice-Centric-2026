using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SP2026.Business.Models.Auth;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace SP2026.Business.Services
{
    internal class AuthenticationService : IAuthenticationService
    {
        private const string RefreshTokenCookieName = "refreshToken";

        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthenticationService(IConfiguration configuration, IUserRepository userRepo, IRefreshTokenRepository refreshTokenRepository, IHttpContextAccessor httpContextAccessor)
        {
            _configuration = configuration;
            _userRepository = userRepo;
            _httpContextAccessor = httpContextAccessor;
            _refreshTokenRepository = refreshTokenRepository;
        }

        private static string GetHash(string password)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }

        public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
        {
            var user = await _userRepository.GetByUsernameAsync(request.Username);
            if (user != null)
                //user already exists
                return null;
            user = new UserEntity
            {
                Username = request.Username,
                PasswordHash = GetHash(request.Password),
                Role = "User",
                Email = request.Email
            };

            _userRepository.CreateUserAsync(user);
            return GenerateResponse(user);
        }
        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if(user == null)
                return null;
            
            var hash = GetHash(request.Password);
            if(user.PasswordHash != hash)
                return null;
            
            return GenerateResponse(user);
        }

        private void DeleteRefreshTokenCookie()
        {
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete(RefreshTokenCookieName);
        }

        public async Task<bool> LogoutAsync(string username)
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            if (user == null)
                return false;

            this._refreshTokenRepository.DeleteByUserId(user.Id);
            DeleteRefreshTokenCookie();
            return true;
        }

        public async Task<AuthResponse?> RefreshAsync(RefreshRequest request)
        {
            var refreshTokenValue = _httpContextAccessor.HttpContext?.Request.Cookies[RefreshTokenCookieName];
            if(string.IsNullOrEmpty(refreshTokenValue))
                return null;

            var refreshTokenHash = GetHash(refreshTokenValue);
            var refreshToken = await _refreshTokenRepository.GetByHashAsync(refreshTokenHash);
            if (refreshToken == null || refreshToken.TokenExpiry < DateTime.UtcNow)
                return null;

            var user = _userRepository.GetByIdAsync(refreshToken.UserId);
            if (user == null)
                return null;

            return GenerateResponse(user);

        }

        private void SetRefreshTokenCookie(string value, DateTime expiry)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expiry
            };

            _httpContextAccessor.HttpContext?.Response.Cookies.Append(RefreshTokenCookieName, value, cookieOptions);
        }

        private AuthResponse GenerateResponse(UserEntity user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var expirationMinutes = int.Parse(_configuration["Jwt:AccessTokenExpirationMinutes"]);
            
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: credentials);

            var refreshTokenValue = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var refreshTokenExpirationDays = int.Parse(_configuration["Jwt:RefreshTokenExpirationDays"]);
            var refreshTokenExpiry = DateTime.UtcNow.AddDays(refreshTokenExpirationDays);
            var refreshToken = new RefreshToken
            {
                Hash = GetHash(refreshTokenValue),
                TokenExpiry = refreshTokenExpiry,
                UserId = user.Id
            };
            _refreshTokenRepository.DeleteByUserId(user.Id);
            _refreshTokenRepository.Create(refreshToken);

            SetRefreshTokenCookie(refreshTokenValue, refreshTokenExpiry);

            return new AuthResponse
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            };
        }

    }
}
