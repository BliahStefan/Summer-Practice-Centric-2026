using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Models.Auth
{
    public class ResetPasswordRequest
    {
        public string ResetToken { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}
