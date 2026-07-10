using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class UpdateClassRoomDto
    {
        //public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Grade { get; set; }
        public Guid? ClassTeacherId { get; set; }
    }
}
