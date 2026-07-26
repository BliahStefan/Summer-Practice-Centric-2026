using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Entities
{
    public class RecipeCommentEntity
    {
        public Guid Id { get; set; }
        public Guid RecipeId { get; set; }
        public Guid UserId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public RecipeEntity Recipe { get; set; } = null!;
        public UserEntity User { get; set; } = null!;
    }
}
