using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Comments
{
    public class EditCommentRequest
    {
        public Guid CommentId { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
