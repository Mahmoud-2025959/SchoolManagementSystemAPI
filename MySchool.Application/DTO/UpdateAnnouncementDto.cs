using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class UpdateAnnouncementDto
    {
        public string? Title { get; set; }
        public string? Content { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? AttachmentUrl { get; set; }
    }
}
