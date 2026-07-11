using System.ComponentModel.DataAnnotations;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class AcademicYear : BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsCurrent { get; set; }

        public ICollection<Semester> Semesters { get; set; } = new List<Semester>();
    }
}
