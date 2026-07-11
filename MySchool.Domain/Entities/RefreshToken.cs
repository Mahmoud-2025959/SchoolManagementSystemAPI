using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class RefreshToken : BaseEntity
    {
        public string CreatedBy { get; set; } = string.Empty;
        public string? UpdatedBy { get; set; }

        public string Token { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }

        public bool IsActive { get; set; }
        public bool IsRevoked { get; set; }
        public string DeviceId { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string UserAgent { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;

        [ForeignKey("User")]
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}
