using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class UserSession : BaseEntity
    {
        [ForeignKey("UserId")]
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; }

        public string Token { get; set; }
        public string UserAgent { get; set; }
    }
}
