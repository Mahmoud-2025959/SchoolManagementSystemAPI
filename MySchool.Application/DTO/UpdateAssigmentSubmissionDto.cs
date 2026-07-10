using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class UpdateAssigmentSubmissionDto
    {
        public string? FileUrl { get; set; }
        public double? Grade { get; set; }
        public string? Feedback { get; set; }
    }
}
