using System.ComponentModel.DataAnnotations;

namespace ChatApp
{
    public class Message
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid SenderId { get; set; }

        [Required]
        public Guid ReceiverId { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; }

        public string? FileName { get; set; }
        public string? FileUrl { get; set; }
    }
}
