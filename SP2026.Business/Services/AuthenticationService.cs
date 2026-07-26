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
using FluentValidation;
using SP2026.Business.Exceptions;
using SP2026.Business.Validations;

namespace SP2026.Business.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private const string RefreshTokenCookieName = "refreshToken";

        private readonly IResetPasswordTokenRepository _resetPasswordTokenRepository;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IValidator<RegisterRequest> _registerValidator;
        private readonly IValidator<LoginRequest> _loginValidator;
        private readonly IValidator<ResetPasswordRequest> _resetPasswordValidator;
        private readonly IValidator<ForgotPasswordRequest> _forgotPasswordValidator;



        public AuthenticationService(IConfiguration configuration, IUserRepository userRepo, 
            IRefreshTokenRepository refreshTokenRepository, IHttpContextAccessor httpContextAccessor,
            IResetPasswordTokenRepository resetPasswordTokenRepository, IEmailService emailService,
            IValidator<RegisterRequest> registerValidator, IValidator<LoginRequest> loginValidator,
            IValidator<ResetPasswordRequest> resetPasswordValidator, IValidator<ForgotPasswordRequest> forgotPasswordValidator)
        {
            _configuration = configuration;
            _userRepository = userRepo;
            _httpContextAccessor = httpContextAccessor;
            _refreshTokenRepository = refreshTokenRepository;
            _resetPasswordTokenRepository = resetPasswordTokenRepository;
            _emailService = emailService;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
            _forgotPasswordValidator = forgotPasswordValidator;
            _resetPasswordValidator = resetPasswordValidator;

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


        public async Task ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            _forgotPasswordValidator.ValidateAndThrow(request);

            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
                return;

            await _resetPasswordTokenRepository.DeleteByUserIdAsync(user.Id);

            var tokenValue = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
            var tokenHash = GetHash(tokenValue);

            var resetToken = new ResetPasswordTokenEntity
            {
                UserId = user.Id,
                Hash = tokenHash,
                TokenExpiry = DateTime.UtcNow.AddMinutes(30),
            };

            await _resetPasswordTokenRepository.AddAsync(resetToken);

            var frontendUrl = _configuration["Frontend:BaseUrl"]; 
            var resetLink = $"{frontendUrl}/reset-password?token={Uri.EscapeDataString(tokenValue)}";

            await _emailService.SendPasswordResetEmailAsync(user.Email, resetLink);
        }

        public async Task ResetPasswordAsync(ResetPasswordRequest request)
        {
            _resetPasswordValidator.ValidateAndThrow(request);

            var tokenHash = GetHash(request.ResetToken);
            var resetToken = await _resetPasswordTokenRepository.GetByHashAsync(tokenHash);

            if (resetToken == null || resetToken.TokenExpiry < DateTime.UtcNow)
                throw new UnauthorizedException("Invalid or expired reset token");

            var user = await _userRepository.GetByIdAsync(resetToken.UserId);
            if (user == null)
                throw new UnauthorizedException("User not found");

            user.PasswordHash = GetHash(request.NewPassword);
            await _userRepository.UpdateAsync(user);

            await _resetPasswordTokenRepository.DeleteByUserIdAsync(user.Id);
            
            //delogare dupa ce resetezi parola
            await _refreshTokenRepository.DeleteByUserIdAsync(user.Id);
        }

    }
}
