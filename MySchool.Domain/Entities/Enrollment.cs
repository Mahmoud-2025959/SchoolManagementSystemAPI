using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.Entities
{
    public class Enrollment
    {
        public Guid Id { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [Required]
        [ForeignKey("ClassRoomId")]
        [Display(Name = "ClassRoom")]
        public Guid ClassRoomId { get; set; }
        public ClassRoom ClassRoom { get; set; }
        [Required]
        [ForeignKey("StudentId")]
        [Display(Name = "Student")]
        public Guid StudentId { get; set; }
        public Student Student { get; set; }
        public bool IsActive { get; set; } = true;

    }
}

