using SP2026.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Business.Services.Interfaces
{
    public interface IUserInfoService
    {
        Guid GetCurrentUserId();
        bool IsAdmin();
    }
}
