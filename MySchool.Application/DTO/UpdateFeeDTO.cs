    using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class UpdateFeeDTO
    {
        //[Required]
       // public Guid Id { get; set; } // لتحديد الرسم اللي هيتم تحديثه

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal PaidAmount { get; set; }

        [Required]
        public DateTime PaidDate { get; set; }
        [MaxLength(500)]

        public string? Description { get; set; }

        [Required]
        public Guid StudentId { get; set; }

        [Required]
        public Guid CreatedById { get; set; } // ممكن تسميه UpdatedById لو هتسجّل مين عمل التعديل

            
    }
}
