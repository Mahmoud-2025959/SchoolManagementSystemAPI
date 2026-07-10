using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.Entities
{
    public class Assigment
    {
        [Key]
        public Guid Id { get; set; }

        public DateTime Created_at { get; set; } = DateTime.Now;
        public DateTime Updated_at { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;
        public DateTime Deadline { get; set; }
        public bool IsActive { get; set; } = true;

        // 🔹 Teacher (User)
        [ForeignKey("CreatedById")]
        public Guid CreatedById { get; set; }
        public ApplicationUser CreatedBy { get; set; }

        // 🔹 Subject
        [ForeignKey("SubjectId")]
        public Guid SubjectId { get; set; }
        public Subject Subject { get; set; }

        // 🔹 ClassRoom (مهم جداً للعلاقة)
        [ForeignKey("ClassRoomId")]
        public Guid ClassRoomId { get; set; }
        public ClassRoom ClassRoom { get; set; } 

        // 🔹 Submissions
        public ICollection<AssigmentSubmission> Submissions { get; set; } = new List<AssigmentSubmission>();
    }

}
