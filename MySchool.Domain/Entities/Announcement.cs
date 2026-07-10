using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.Entities
{
    public class Announcement
    {
        public Guid Id { get; set; }
        public DateTime Created_at { get; set; }
        public DateTime Updated_at { get; set; }
        public string Updated_By { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string TargetType { get; set; } // مثلا: "School", "ClassRoom", "Student"
        public int? TargetId { get; set; } // null لو الإعلان عام
        public bool IsActive { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? AttachmentUrl { get; set; }
        public string AudienceType { get; set; } // "Students", "Teachers", "All"

        [ForeignKey("CreatedById")]
        [Display(Name = "CreatedBy")]
        public Guid CreatedById { get; set; }
        public ApplicationUser  CreatedBy { get; set; }
    }
}

