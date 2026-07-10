using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO.AuthDTO
{
    public class AuthresultDto
    {
        public bool IsAuthenticaticed { get; set; }
        public string Token { get; set; } = string.Empty;
        public string fullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public IEnumerable<string> Roles { get; set; } = new List<string>();
        public string? RefreshToken { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
