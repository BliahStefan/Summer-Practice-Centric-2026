using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SP2026.Business.Models.Auth;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Mapster;
using SP2026.WebApi.Validations;
using FluentValidation;
using SP2026.Business.Exceptions;

namespace SP2026.Business.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private const string RefreshTokenCookieName = "refreshToken";

        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IValidator<RegisterRequest> _registerValidator;
        private readonly IValidator<LoginRequest> _loginValidator;

        public AuthenticationService(IConfiguration configuration, IUserRepository userRepo, 
            IRefreshTokenRepository refreshTokenRepository, IHttpContextAccessor httpContextAccessor,
            IValidator<RegisterRequest> registerValidator, IValidator<LoginRequest> loginValidator)
        {
            _configuration = configuration;
            _userRepository = userRepo;
            _httpContextAccessor = httpContextAccessor;
            _refreshTokenRepository = refreshTokenRepository;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
        }

        private static string GetHash(string password)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }

        public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
        {
            _registerValidator.ValidateAndThrow(request);

            var userEntity = await _userRepository.GetByUsernameAsync(request.Username);
            if (userEntity != null)
                throw new ConflictException("Username already exists");
            userEntity = await _userRepository.GetByEmailAsync(request.Email);
            if(userEntity != null)
                throw new ConflictException("Email already exists");
            userEntity = new UserEntity
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                PasswordHash = GetHash(request.Password),
                Role = UserRole.User
            };

            await _userRepository.AddAsync(userEntity);
            return await GenerateResponseAsync(userEntity.Adapt<User>());
        }
        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            _loginValidator.ValidateAndThrow(request);

            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
                throw new UnauthorizedException("Invalid email or password");

            var hash = GetHash(request.Password);
            if (user.PasswordHash != hash)
                throw new UnauthorizedException("Invalid email or password");

            return await GenerateResponseAsync(user.Adapt<User>());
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

            await this._refreshTokenRepository.DeleteByUserIdAsync(user.Id);
            DeleteRefreshTokenCookie();
            return true;
        }

        public async Task<AuthResponse?> RefreshAsync()
        {
            var refreshTokenValue = _httpContextAccessor.HttpContext?.Request.Cookies[RefreshTokenCookieName];
            if (string.IsNullOrEmpty(refreshTokenValue))
                throw new UnauthorizedException("refresh token not found");

            var refreshTokenHash = GetHash(refreshTokenValue);
            var refreshToken = await _refreshTokenRepository.GetByHashAsync(refreshTokenHash);
            if (refreshToken == null || refreshToken.TokenExpiry < DateTime.UtcNow)
                throw new UnauthorizedException("invalid or expired refresh token");

            var user = await _userRepository.GetByIdAsync(refreshToken.UserId);
            if (user == null)
                throw new UnauthorizedException("user not found");

            var accessToken = GenerateNewAccessToken(user.Adapt<User>());
            return new AuthResponse { AccessToken = accessToken };

        }

        private void SetRefreshTokenCookie(string value, DateTime expiry)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = expiry
            };

            _httpContextAccessor.HttpContext?.Response.Cookies.Append(RefreshTokenCookieName, value, cookieOptions);
        }

        private string GenerateNewAccessToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, ((UserRole)user.Role).ToString()),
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

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<AuthResponse> GenerateResponseAsync(User user)
        {

            var refreshTokenValue = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var refreshTokenExpirationDays = int.Parse(_configuration["Jwt:RefreshTokenExpirationDays"]);
            var refreshTokenExpiry = DateTime.UtcNow.AddDays(refreshTokenExpirationDays);
            var refreshToken = new RefreshTokenEntity
            {
                Hash = GetHash(refreshTokenValue),
                TokenExpiry = refreshTokenExpiry,
                UserId = user.Id
            };
            await _refreshTokenRepository.DeleteByUserIdAsync(user.Id);
            await _refreshTokenRepository.AddAsync(refreshToken);

            SetRefreshTokenCookie(refreshTokenValue, refreshTokenExpiry);

            return new AuthResponse
            {
                AccessToken = GenerateNewAccessToken(user)
            };
        }

    }
}
