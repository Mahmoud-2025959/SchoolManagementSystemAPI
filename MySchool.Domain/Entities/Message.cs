using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MySchool.Domain.Common;

namespace MySchool.Domain.Entities
{
    public class Message : BaseEntity
    {
        [Required, MaxLength(2000)]
        public string Content { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;

        [Required]
        [ForeignKey(nameof(Sender))]
        public Guid SenderId { get; set; }
        public ApplicationUser Sender { get; set; }

        [Required]
        [ForeignKey(nameof(Receiver))]
        public Guid ReceiverId { get; set; }
        public ApplicationUser Receiver { get; set; }

        [Required]
        [ForeignKey(nameof(Conversation))]
        public Guid ConversationId { get; set; }
        public Conversation Conversation { get; set; }

        public DateTime? ReadAt { get; set; }
    }
}
