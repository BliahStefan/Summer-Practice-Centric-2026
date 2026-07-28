using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Http;
using SP2026.Business.Exceptions;
using SP2026.Business.Models.Auth;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure.Entities;
using SP2026.Infrastructure.Repositories.Interfaces;
using System.Security.Claims;


namespace SP2026.Business.Services
{
    public class UserService : IUserService,IUserInfoService
    {
        private readonly IUserRepository _userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IValidator<UpdateUserRequest> _updateUserValidator;

        public UserService(IUserRepository userRepository,IHttpContextAccessor httpContextAccessor, IValidator<UpdateUserRequest> updateUserValidator)
        {
            _userRepository = userRepository;
            _httpContextAccessor = httpContextAccessor;
            _updateUserValidator = updateUserValidator;
        }

        public async Task<User> CreateUserAsync(User user,string passwordHash)
        {
            var userEntity = user.Adapt<UserEntity>();
            userEntity.PasswordHash = passwordHash;

            userEntity = await _userRepository.AddAsync(userEntity);

            if (userEntity is null) throw new DBUpdateException("Could not create user");

            var createdUser = userEntity.Adapt<User>();
            return createdUser;
        }

        public async Task<User> UpdateUserAsync(UpdateUserRequest updateUser)
        {
            _updateUserValidator.ValidateAndThrow(updateUser);

            var userEntity = await _userRepository.GetByIdAsync(updateUser.UserId);

            if (userEntity is null) throw new ElementNotFoundException("User does not exist");

            var currentUserId = GetCurrentUserId();
            if (!(userEntity.Id == currentUserId || IsAdmin())) throw new UnauthorizedException("You can not change this user");

            var existingUser = await _userRepository.GetByUsernameAsync(updateUser.Username);
            if (existingUser != null && existingUser.Id != updateUser.UserId)
                throw new ConflictException("Username already exists");

            userEntity.Username = updateUser.Username;
            var updatedUser = await _userRepository.UpdateAsync(userEntity);

            if (updatedUser is null) throw new DBUpdateException("Could not update user");
            return updatedUser.Adapt<User>();
        }
        public IQueryable<User> GetUsersQueryable()
        {
            return _userRepository.GetAllQueryable().ProjectToType<User>();
        }

        public async Task<bool> DeleteUserAsync(Guid userId)
        {
            if (userId != GetCurrentUserId() && !IsAdmin()) throw new UnauthorizedException("You can't delete users other than your own");
            return await _userRepository.DeleteAsync(userId);
        }

        public Guid GetCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                throw new UnauthorizedException("Invalid user id");
            }

            return Guid.Parse(userId);

        }

        private string GetCurrentUserRole()
        {
            var user = _httpContextAccessor?.HttpContext?.User;
            var userRole = user?.FindFirst(ClaimTypes.Role)?.Value;
            Console.WriteLine($"Current user role {userRole}");

            if (string.IsNullOrEmpty(userRole)) 
            {
                throw new UnauthorizedException("Invalid user role");
            }
            return userRole;
        }

        public bool IsAdmin()
        {
            return GetCurrentUserRole() == "Admin";
        }

       
    }
}
