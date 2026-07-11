using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class Assigment : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;
        public DateTime Deadline { get; set; }
        public bool IsActive { get; set; } = true;

        [ForeignKey("CreatedById")]
        public Guid CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; }

        [ForeignKey("SubjectId")]
        public Guid SubjectId { get; set; }
        public Subject Subject { get; set; }

        [ForeignKey("ClassRoomId")]
        public Guid ClassRoomId { get; set; }
        public ClassRoom ClassRoom { get; set; }

        public ICollection<AssigmentSubmission> Submissions { get; set; } = new List<AssigmentSubmission>();
    }
}
