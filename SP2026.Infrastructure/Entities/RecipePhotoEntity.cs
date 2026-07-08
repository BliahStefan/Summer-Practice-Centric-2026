using System;

namespace SP2026.Infrastructure.Entities
{
    public class RecipePhotoEntity
    {
        public Guid Id { get; set; }
        public Guid RecipeId { get; set; }
        public Guid UserId { get; set; }
        public string ImgPath { get; set; } = string.Empty;

        public RecipeEntity Recipe { get; set; } = null!;
        public UserEntity User { get; set; } = null!;
    }
}