using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class Conversation : BaseEntity
    {
        [ForeignKey(nameof(CreatedBy))]
        public Guid CreatedById { get; set; }
        public string Title { get; set; }
        public ApplicationUser CreatedBy { get; set; }

        [ForeignKey(nameof(UserOne))]
        public Guid UserOneId { get; set; }
        public ApplicationUser UserOne { get; set; }

        [ForeignKey(nameof(UserTwo))]
        public Guid UserTwoId { get; set; }
        public ApplicationUser UserTwo { get; set; }

        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
