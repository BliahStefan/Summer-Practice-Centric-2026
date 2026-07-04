using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Auth
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Role { get; set; }
    }
}
