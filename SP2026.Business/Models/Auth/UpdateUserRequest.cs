using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Auth
{
    public class UpdateUserRequest
    {
        public Guid UserId { get; set; }
        public string Username { get; set; } = string.Empty;
    }
}
