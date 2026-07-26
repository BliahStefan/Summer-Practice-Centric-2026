using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendPasswordResetEmailAsync(string Email, string resetLink);
    }
}
