using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Moq;
using Shouldly;
using SP2026.Business.Exceptions;
using SP2026.Business.Models.Auth;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace SP2026.UnitTest.Services
{
    public class AuthenticationServiceTest
    {
        private readonly Mock<IConfiguration> _configurationMock = new();
        private readonly Mock<IUserRepository> _userRepositoryMock = new();
        private readonly Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock = new();
        private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock = new();
        private readonly Mock<IResetPasswordTokenRepository> _resetPasswordTokenRepositoryMock = new(); // Renamed slightly for clarity
        private readonly Mock<IEmailService> _emailServiceMock = new();
        private readonly Mock<IValidator<RegisterRequest>> _registerValidatorMock = new();
        private readonly Mock<IValidator<LoginRequest>> _loginValidatorMock = new();
        private readonly Mock<IValidator<ResetPasswordRequest>> _resetPasswordValidatorMock = new();
        private readonly Mock<IValidator<ForgotPasswordRequest>> _forgotPasswordValidatorMock = new(); // Added this missing mock

        private readonly Mock<HttpContext> _httpContextMock = new();
        private readonly Mock<HttpResponse> _httpResponseMock = new();
        private readonly Mock<HttpRequest> _httpRequestMock = new();
        private readonly Mock<IResponseCookies> _responseCookiesMock = new();
        private readonly Mock<IRequestCookieCollection> _requestCookiesMock = new();

        private readonly AuthenticationService _sut;

        public AuthenticationServiceTest()
        {
            _configurationMock.Setup(c => c["Jwt:Key"]).Returns("SuperSecretKeyThatIsAtLeast32BytesLong123!@#");
            _configurationMock.Setup(c => c["Jwt:Issuer"]).Returns("TestIssuer");
            _configurationMock.Setup(c => c["Jwt:Audience"]).Returns("TestAudience");
            _configurationMock.Setup(c => c["Jwt:AccessTokenExpirationMinutes"]).Returns("60");
            _configurationMock.Setup(c => c["Jwt:RefreshTokenExpirationDays"]).Returns("7");

            _httpResponseMock.Setup(r => r.Cookies).Returns(_responseCookiesMock.Object);
            _httpRequestMock.Setup(r => r.Cookies).Returns(_requestCookiesMock.Object);
            _httpContextMock.Setup(c => c.Response).Returns(_httpResponseMock.Object);
            _httpContextMock.Setup(c => c.Request).Returns(_httpRequestMock.Object);
            _httpContextAccessorMock.Setup(h => h.HttpContext).Returns(_httpContextMock.Object);

            _sut = new AuthenticationService(
                _configurationMock.Object,
                _userRepositoryMock.Object,
                _refreshTokenRepositoryMock.Object,
                _httpContextAccessorMock.Object,
                _resetPasswordTokenRepositoryMock.Object,
                _emailServiceMock.Object,
                _registerValidatorMock.Object,
                _loginValidatorMock.Object,
                _resetPasswordValidatorMock.Object,
                _forgotPasswordValidatorMock.Object
            );
        }

        private static string GenerateTestHash(string input)
        {
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(hash);
        }

        [Fact]
        public async Task When_RegisterAsync_AndUsernameExists_Then_ThrowsConflictException()
        {
            var request = new RegisterRequest { Username = "testuser", Email = "test@test.com", Password = "Password123!" };
            var existingUser = new UserEntity { Id = Guid.NewGuid() };

            _registerValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userRepositoryMock.Setup(r => r.GetByUsernameAsync(request.Username)).ReturnsAsync(existingUser);

            await Should.ThrowAsync<ConflictException>(async () => await _sut.RegisterAsync(request));
        }

        [Fact]
        public async Task When_RegisterAsync_AndEmailExists_Then_ThrowsConflictException()
        {
            var request = new RegisterRequest { Username = "testuser", Email = "test@test.com", Password = "Password123!" };
            var existingUser = new UserEntity { Id = Guid.NewGuid() };

            _registerValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userRepositoryMock.Setup(r => r.GetByUsernameAsync(request.Username)).ReturnsAsync((UserEntity?)null);
            _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync(existingUser);

            await Should.ThrowAsync<ConflictException>(async () => await _sut.RegisterAsync(request));
        }

        [Fact]
        public async Task When_RegisterAsync_WithValidRequest_Then_ReturnsAuthResponse()
        {
            var request = new RegisterRequest { Username = "testuser", Email = "test@test.com", Password = "Password123!" };

            _registerValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userRepositoryMock.Setup(r => r.GetByUsernameAsync(request.Username)).ReturnsAsync((UserEntity?)null);
            _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync((UserEntity?)null);

            var result = await _sut.RegisterAsync(request);

            result.ShouldNotBeNull();
            result.AccessToken.ShouldNotBeNullOrWhiteSpace();
            _userRepositoryMock.Verify(r => r.AddAsync(It.IsAny<UserEntity>()), Times.Once);
            _refreshTokenRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RefreshTokenEntity>()), Times.Once);
            _responseCookiesMock.Verify(c => c.Append("refreshToken", It.IsAny<string>(), It.IsAny<CookieOptions>()), Times.Once);
        }

        [Fact]
        public async Task When_LoginAsync_AndEmailNotFound_Then_ThrowsUnauthorizedException()
        {
            var request = new LoginRequest { Email = "test@test.com", Password = "Password123!" };

            _loginValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync((UserEntity?)null);

            await Should.ThrowAsync<UnauthorizedException>(async () => await _sut.LoginAsync(request));
        }

        [Fact]
        public async Task When_LoginAsync_AndInvalidPassword_Then_ThrowsUnauthorizedException()
        {
            var request = new LoginRequest { Email = "test@test.com", Password = "Password123!" };
            var existingUser = new UserEntity { Id = Guid.NewGuid(), Email = request.Email, PasswordHash = "wrongHash" };

            _loginValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync(existingUser);

            await Should.ThrowAsync<UnauthorizedException>(async () => await _sut.LoginAsync(request));
        }

        [Fact]
        public async Task When_LoginAsync_WithValidCredentials_Then_ReturnsAuthResponse()
        {
            var request = new LoginRequest { Email = "test@test.com", Password = "Password123!" };
            var existingUser = new UserEntity { Id = Guid.NewGuid(), Email = request.Email, Username = "testuser", PasswordHash = GenerateTestHash(request.Password) };

            _loginValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email)).ReturnsAsync(existingUser);

            var result = await _sut.LoginAsync(request);

            result.ShouldNotBeNull();
            result.AccessToken.ShouldNotBeNullOrWhiteSpace();
            _refreshTokenRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RefreshTokenEntity>()), Times.Once);
            _responseCookiesMock.Verify(c => c.Append("refreshToken", It.IsAny<string>(), It.IsAny<CookieOptions>()), Times.Once);
        }

        [Fact]
        public async Task When_LogoutAsync_AndUserNotFound_Then_ReturnsFalse()
        {
            var username = "testuser";
            _userRepositoryMock.Setup(r => r.GetByUsernameAsync(username)).ReturnsAsync((UserEntity?)null);

            var result = await _sut.LogoutAsync(username);

            result.ShouldBeFalse();
        }

        [Fact]
        public async Task When_LogoutAsync_AndUserExists_Then_ReturnsTrue()
        {
            var username = "testuser";
            var existingUser = new UserEntity { Id = Guid.NewGuid(), Username = username };

            _userRepositoryMock.Setup(r => r.GetByUsernameAsync(username)).ReturnsAsync(existingUser);

            var result = await _sut.LogoutAsync(username);

            result.ShouldBeTrue();
            _refreshTokenRepositoryMock.Verify(r => r.DeleteByUserIdAsync(existingUser.Id), Times.Once);
            _responseCookiesMock.Verify(c => c.Delete("refreshToken"), Times.Once);
        }

        [Fact]
        public async Task When_RefreshAsync_AndCookieMissing_Then_ThrowsUnauthorizedException()
        {
            _requestCookiesMock.Setup(c => c["refreshToken"]).Returns((string?)null);

            await Should.ThrowAsync<UnauthorizedException>(async () => await _sut.RefreshAsync());
        }

        [Fact]
        public async Task When_RefreshAsync_AndTokenNotFoundOrExpired_Then_ThrowsUnauthorizedException()
        {
            var token = "someTokenValue";
            _requestCookiesMock.Setup(c => c["refreshToken"]).Returns(token);
            _refreshTokenRepositoryMock.Setup(r => r.GetByHashAsync(GenerateTestHash(token))).ReturnsAsync((RefreshTokenEntity?)null);

            await Should.ThrowAsync<UnauthorizedException>(async () => await _sut.RefreshAsync());
        }

        [Fact]
        public async Task When_RefreshAsync_AndUserNotFound_Then_ThrowsUnauthorizedException()
        {
            var token = "someTokenValue";
            var refreshTokenEntity = new RefreshTokenEntity { UserId = Guid.NewGuid(), TokenExpiry = DateTime.UtcNow.AddDays(1) };

            _requestCookiesMock.Setup(c => c["refreshToken"]).Returns(token);
            _refreshTokenRepositoryMock.Setup(r => r.GetByHashAsync(GenerateTestHash(token))).ReturnsAsync(refreshTokenEntity);
            _userRepositoryMock.Setup(r => r.GetByIdAsync(refreshTokenEntity.UserId)).ReturnsAsync((UserEntity?)null);

            await Should.ThrowAsync<UnauthorizedException>(async () => await _sut.RefreshAsync());
        }

        [Fact]
        public async Task When_RefreshAsync_WithValidToken_Then_ReturnsAuthResponse()
        {
            var token = "someTokenValue";
            var userId = Guid.NewGuid();
            var refreshTokenEntity = new RefreshTokenEntity { UserId = userId, TokenExpiry = DateTime.UtcNow.AddDays(1) };
            var existingUser = new UserEntity { Id = userId, Username = "testuser", Email = "test@test.com" };

            _requestCookiesMock.Setup(c => c["refreshToken"]).Returns(token);
            _refreshTokenRepositoryMock.Setup(r => r.GetByHashAsync(GenerateTestHash(token))).ReturnsAsync(refreshTokenEntity);
            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(existingUser);

            var result = await _sut.RefreshAsync();

            result.ShouldNotBeNull();
            result.AccessToken.ShouldNotBeNullOrWhiteSpace();
        }
    }
}