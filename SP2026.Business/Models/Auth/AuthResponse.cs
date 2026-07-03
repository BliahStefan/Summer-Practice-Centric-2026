using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Auth
{
    public class AuthResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
