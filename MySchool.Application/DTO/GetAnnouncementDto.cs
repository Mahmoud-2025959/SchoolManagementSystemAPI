using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class GetAnnouncementDto
    {
        public Guid  Id { get; set; }
        public string? Title { get; set; } 
        public string? Content { get; set; }
        public string? TargetType { get; set; }
        public int? TargetId { get; set; }
        public bool IsActive { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? AttachmentUrl { get; set; }
        public string? AudienceType { get; set; }
        public Guid CreatedById { get; set; }
        public string CreatedByName { get; set; } 
        public DateTime Created_at { get; set; }
        public Guid UpdatedById { get; internal set; }
        public string UpdatedByName { get; internal set; }
        public DateTime Updated_at { get; internal set; }
    }
}
