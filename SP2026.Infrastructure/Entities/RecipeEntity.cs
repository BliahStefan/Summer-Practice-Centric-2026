using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Entities
{
    public class RecipeEntity
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string RecipeName { get; set; } = string.Empty;
        public int PrepTime { get; set; }
        public string Difficulty { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;
        public int Servings { get; set; }
        public int CookTime { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public UserEntity User { get; set; } = null!;
        public ICollection<RecipeIngredientEntity> RecipeIngredients { get; set; } = new List<RecipeIngredientEntity>();
        public ICollection<RecipePhotoEntity> Photos { get; set; } = new List<RecipePhotoEntity>();
    }
}