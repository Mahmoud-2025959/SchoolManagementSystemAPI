using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO.AuthDTO
{
    public class LoginDto
    {
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; }
    }
}
