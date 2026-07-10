using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class CreateAnnouncementDto
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string? TargetType { get; set; }
        public int? TargetId { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? ExpirationDate { get; set; }
        public string? AttachmentUrl { get; set; }
        public string? AudienceType { get; set; }
        //public Guid CreatedById { get; set; }
    }
}
