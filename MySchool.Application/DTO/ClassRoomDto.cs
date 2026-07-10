using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class ClassRoomDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Grade { get; set; }
        public Guid? ClassTeacherId { get; set; }
        public string? ClassTeacherName { get; set; }
        public DateTime Created_at { get; set; }
        public DateTime Updated_at { get; set; }

        public IEnumerable<StudentDto>? Students { get; set; }

    }
}
