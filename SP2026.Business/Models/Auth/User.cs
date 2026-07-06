using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Auth
{
    public class User
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Role { get; set; }
    }
}
