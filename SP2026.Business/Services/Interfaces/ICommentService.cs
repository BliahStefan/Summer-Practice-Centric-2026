using SP2026.Business.Models.Comments;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface ICommentService
    {
        Task<List<Comment>> GetRecipeCommentsAsync(Guid recipeId);
        Task<Comment> PostCommentAsync(CreateCommentRequest createComment);
        Task<Comment> EditCommentAsync(EditCommentRequest commentRequest);
        Task DeleteCommentAsync(Guid commentId);
    }
}
