using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.Entities
{
    public class Conversation
    {
        public Guid Id { get; set; }

        public DateTime Created_at { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(CreatedBy))]
        public Guid CreatedById { get; set; }
        public string Title { get; set; }
        public ApplicationUser CreatedBy { get; set; }

        [ForeignKey(nameof(UserOne))]
        [Display(Name = "User One")]
        public Guid UserOneId { get; set; }
        public ApplicationUser UserOne { get; set; }

        [ForeignKey(nameof(UserTwo))]
        [Display(Name = "User Two")]
        public Guid UserTwoId { get; set; }
        public ApplicationUser UserTwo { get; set; }

        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
