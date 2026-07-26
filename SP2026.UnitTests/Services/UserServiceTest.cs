using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Moq;
using Shouldly;
using SP2026.Business.Exceptions;
using SP2026.Business.Models.Auth;
using SP2026.Business.Services;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace SP2026.UnitTest.Services
{
    public class UserServiceTest
    {
        private readonly Mock<IUserRepository> _userRepositoryMock = new();
        private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock = new();
        private readonly Mock<IValidator<UpdateUserRequest>> _updateUserValidatorMock = new();
        private readonly UserService _sut;

        public UserServiceTest()
        {
            _sut = new UserService(
                _userRepositoryMock.Object,
                _httpContextAccessorMock.Object,
                _updateUserValidatorMock.Object);
        }

        private void SetupHttpContext(string? userId, string? role)
        {
            var claims = new List<Claim>();
            if (userId != null) claims.Add(new Claim(ClaimTypes.NameIdentifier, userId));
            if (role != null) claims.Add(new Claim(ClaimTypes.Role, role));

            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var principal = new ClaimsPrincipal(identity);

            var httpContextMock = new Mock<HttpContext>();
            httpContextMock.Setup(c => c.User).Returns(principal);

            _httpContextAccessorMock.Setup(a => a.HttpContext).Returns(httpContextMock.Object);
        }

        [Fact]
        public async Task When_CreateUserAsync_AndRepositoryFails_Then_ThrowsDBUpdateException()
        {
            var user = new User { Id = Guid.NewGuid(), Username = "test" };
            var passwordHash = "hash123";

            _userRepositoryMock.Setup(r => r.AddAsync(It.IsAny<UserEntity>())).ReturnsAsync((UserEntity?)null);

            await Should.ThrowAsync<DBUpdateException>(async () => await _sut.CreateUserAsync(user, passwordHash));
        }

        [Fact]
        public async Task When_CreateUserAsync_WithValidData_Then_ReturnsCreatedUser()
        {
            var user = new User { Id = Guid.NewGuid(), Username = "test" };
            var passwordHash = "hash123";
            var createdEntity = new UserEntity { Id = user.Id, Username = "test", PasswordHash = passwordHash };

            _userRepositoryMock.Setup(r => r.AddAsync(It.IsAny<UserEntity>())).ReturnsAsync(createdEntity);

            var result = await _sut.CreateUserAsync(user, passwordHash);

            result.ShouldNotBeNull();
            result.Id.ShouldBe(user.Id);
            result.Username.ShouldBe(user.Username);
        }

        [Fact]
        public async Task When_UpdateUserAsync_AndUserDoesNotExist_Then_ThrowsElementNotFoundException()
        {
            var request = new UpdateUserRequest { UserId = Guid.NewGuid(), Username = "newTest" };

            _updateUserValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userRepositoryMock.Setup(r => r.GetByIdAsync(request.UserId)).ReturnsAsync((UserEntity?)null);

            await Should.ThrowAsync<ElementNotFoundException>(async () => await _sut.UpdateUserAsync(request));
        }

        [Fact]
        public async Task When_UpdateUserAsync_AndUserIsNotOwnerOrAdmin_Then_ThrowsUnauthorizedException()
        {
            var targetUserId = Guid.NewGuid();
            var currentUserId = Guid.NewGuid();
            var request = new UpdateUserRequest { UserId = targetUserId, Username = "newTest" };
            var existingUser = new UserEntity { Id = targetUserId, Username = "oldTest" };

            SetupHttpContext(currentUserId.ToString(), "User");
            _updateUserValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userRepositoryMock.Setup(r => r.GetByIdAsync(targetUserId)).ReturnsAsync(existingUser);

            await Should.ThrowAsync<UnauthorizedException>(async () => await _sut.UpdateUserAsync(request));
        }

        [Fact]
        public async Task When_UpdateUserAsync_AndUpdateFails_Then_ThrowsDBUpdateException()
        {
            var userId = Guid.NewGuid();
            var request = new UpdateUserRequest { UserId = userId, Username = "newTest" };
            var existingUser = new UserEntity { Id = userId, Username = "oldTest" };

            SetupHttpContext(userId.ToString(), "User");
            _updateUserValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(existingUser);
            _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<UserEntity>())).ReturnsAsync((UserEntity?)null);

            await Should.ThrowAsync<DBUpdateException>(async () => await _sut.UpdateUserAsync(request));
        }

        [Fact]
        public async Task When_UpdateUserAsync_WithValidDataAsOwner_Then_ReturnsUpdatedUser()
        {
            var userId = Guid.NewGuid();
            var request = new UpdateUserRequest { UserId = userId, Username = "newTest" };
            var existingUser = new UserEntity { Id = userId, Username = "oldTest" };
            var updatedEntity = new UserEntity { Id = userId, Username = "newTest" };

            SetupHttpContext(userId.ToString(), "User");
            _updateUserValidatorMock.Setup(v => v.Validate(It.IsAny<IValidationContext>())).Returns(new ValidationResult());
            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(existingUser);
            _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<UserEntity>())).ReturnsAsync(updatedEntity);

            var result = await _sut.UpdateUserAsync(request);

            result.ShouldNotBeNull();
            result.Username.ShouldBe("newTest");
        }

        [Fact]
        public async Task When_DeleteUserAsync_AndUserIsNotOwnerOrAdmin_Then_ThrowsUnauthorizedException()
        {
            var targetUserId = Guid.NewGuid();
            var currentUserId = Guid.NewGuid();

            SetupHttpContext(currentUserId.ToString(), "User");

            await Should.ThrowAsync<UnauthorizedException>(async () => await _sut.DeleteUserAsync(targetUserId));
        }

        [Fact]
        public async Task When_DeleteUserAsync_WithValidUser_Then_ReturnsTrue()
        {
            var userId = Guid.NewGuid();
            SetupHttpContext(userId.ToString(), "User");
            _userRepositoryMock.Setup(r => r.DeleteAsync(userId)).ReturnsAsync(true);

            var result = await _sut.DeleteUserAsync(userId);

            result.ShouldBeTrue();
            _userRepositoryMock.Verify(r => r.DeleteAsync(userId), Times.Once);
        }

        [Fact]
        public void When_GetCurrentUserId_AndClaimIsMissing_Then_ThrowsUnauthorizedException()
        {
            SetupHttpContext(null, "User");

            Should.Throw<UnauthorizedException>(() => _sut.GetCurrentUserId());
        }

        [Fact]
        public void When_GetCurrentUserId_AndClaimExists_Then_ReturnsUserId()
        {
            var userId = Guid.NewGuid();
            SetupHttpContext(userId.ToString(), "User");

            var result = _sut.GetCurrentUserId();

            result.ShouldBe(userId);
        }

        [Fact]
        public void When_IsAdmin_AndRoleClaimIsMissing_Then_ThrowsUnauthorizedException()
        {
            var userId = Guid.NewGuid();
            SetupHttpContext(userId.ToString(), null);

            Should.Throw<UnauthorizedException>(() => _sut.IsAdmin());
        }

        [Fact]
        public void When_IsAdmin_AndRoleIsUser_Then_ReturnsFalse()
        {
            var userId = Guid.NewGuid();
            SetupHttpContext(userId.ToString(), "User");

            var result = _sut.IsAdmin();

            result.ShouldBeFalse();
        }

        [Fact]
        public void When_IsAdmin_AndRoleIsAdmin_Then_ReturnsTrue()
        {
            var userId = Guid.NewGuid();
            SetupHttpContext(userId.ToString(), "Admin");

            var result = _sut.IsAdmin();

            result.ShouldBeTrue();
        }
    }
}