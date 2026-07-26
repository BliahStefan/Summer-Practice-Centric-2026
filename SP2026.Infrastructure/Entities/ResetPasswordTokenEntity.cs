using System;
using System.Collections.Generic;
using System.Text;

namespace SP2026.Infrastructure.Entities
{
    public class ResetPasswordTokenEntity
    {
        public Guid Id { get; set; }
        public string Hash { get; set; } = string.Empty;
        public DateTime TokenExpiry { get; set; }
        public Guid UserId { get; set; }

        public UserEntity User { get; set; } = null!;
    }
}
