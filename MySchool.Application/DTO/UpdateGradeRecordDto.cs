using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{

    public class UpdateGradeRecordDto
    {
        //public Guid Id { get; set; }
        public float Mark { get; set; }
        public bool IsPass { get; set; }
        public int TermNumber { get; set; }
        public Guid GradeId { get; set; }
    }
}
