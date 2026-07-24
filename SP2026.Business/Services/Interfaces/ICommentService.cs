using SP2026.Business.Models.Comments;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface ICommentService
    {
        Task<Comment> PostCommentAsync(CreateCommentRequest createComment);
        Task<Comment> EditCommentAsync(EditCommentRequest commentRequest);
        Task DeleteCommentAsync(Guid commentId);
    }
}
