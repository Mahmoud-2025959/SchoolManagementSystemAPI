using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.Entities
{
    public class UserSession
    {
        public Guid Id { get; set; }
        public DateTime Created_at { get; set; }
        public DateTime Updated_at { get; set; }
        [ForeignKey("UserId")]
        [Display(Name = "User")]
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; }

        public string Token { get; set; }
        public string UserAgent { get; set; }
    }
}
