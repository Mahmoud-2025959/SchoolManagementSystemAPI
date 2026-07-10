using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO.AuthDTO
{
    public class JwtOptions
    {
        //public string Issuear { get; set; }
        //public string Audiness { get; set; }
        //public TimeSpan DurationInMinutes { get; set; }
        //public string SiginingKey { get; set; }

        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int DurationInMinutes { get; set; }
        public string SigningKey { get; set; }
    }
}


