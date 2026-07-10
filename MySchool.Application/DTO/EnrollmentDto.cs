using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{


    public class CreateEnrollmentDto
    {
        [Required(ErrorMessage = "Classroom ID is required")]
        public Guid ClassRoomId { get; set; }

        [Required(ErrorMessage = "Student ID is required")]
        public Guid StudentId { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UpdateEnrollmentDto
    {
        [Required(ErrorMessage = "Classroom ID is required")]
        public Guid ClassRoomId { get; set; }

        [Required(ErrorMessage = "Student ID is required")]
        public Guid StudentId { get; set; }

        [Required(ErrorMessage = "IsActive status is required")]
        public bool IsActive { get; set; }
    }

    public class EnrollmentDto
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid ClassRoomId { get; set; }
        public string ClassRoomName { get; set; }
        public Guid StudentId { get; set; }
        public string StudentName { get; set; }
        public bool IsActive { get; set; }
    }
}
