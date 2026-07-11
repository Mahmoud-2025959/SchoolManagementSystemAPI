using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class Announcement : BaseEntity
    {
        public string Updated_By { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string TargetType { get; set; }
        public int? TargetId { get; set; }
        public bool IsActive { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? AttachmentUrl { get; set; }
        public string AudienceType { get; set; }

        [ForeignKey("CreatedById")]
        public Guid CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; }
    }
}
