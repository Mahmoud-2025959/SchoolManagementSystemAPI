using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class GetAllUsersDTO
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Role { get; set; }        
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? LastActiveTime { get; set; }
    }
}
