using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Comments
{
    public class CreateCommentRequest
    {
        public Guid RecipeId { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
