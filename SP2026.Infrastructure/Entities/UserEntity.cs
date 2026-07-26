using System;
using System.Collections.Generic;

namespace SP2026.Infrastructure.Entities
{
    public class UserEntity
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public ICollection<RecipePhotoEntity> RecipePhotos { get; set; } = new List<RecipePhotoEntity>();
        public ICollection<RecipeEntity> Recipes { get; set; } = new List<RecipeEntity>();
        public ICollection<RecipeCommentEntity> Comments { get; set; } = new List<RecipeCommentEntity>();
        public ICollection<RefreshTokenEntity> RefreshTokens { get; set; } = new List<RefreshTokenEntity>();

        public ResetPasswordTokenEntity ResetPasswordToken { get; set; } = new ResetPasswordTokenEntity();
    }
}