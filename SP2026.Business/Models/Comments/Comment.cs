using SP2026.Business.Models.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Comments
{
    public class Comment
    {
        public Guid Id { get; set; } 
        public UserDTO User { get; set; } = new UserDTO();
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
