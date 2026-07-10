using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO
{
    public class GetAllFeesDTO
    {
        public Guid Id { get; set; }
        public DateTime? Created_at { get; set; }
        public DateTime? Updated_at { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; }

        public DateTime? PaidDate { get; set; }
        public string Description { get; set; }

        public Guid StudentId { get; set; }

       
        public string? StudentName { get; set; }

        public Guid CreatedById { get; set; }

        public string? CreatedByUserName { get; set; }
        public bool IsPaid { get; internal set; }
    }
}
