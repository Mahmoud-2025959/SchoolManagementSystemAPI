using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class GetGradeRecordDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public Guid SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public double Mark { get; set; }
        public bool IsPass { get; set; }
        public int TermNumber { get; set; }
        public Guid CreatedById { get; set; }
        public string? CreatedByName { get; set; }
    }
}
