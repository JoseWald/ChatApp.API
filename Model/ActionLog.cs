using System.ComponentModel.DataAnnotations;

namespace ChatApp
{
    public class ActionLog
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        public string ActionType { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; }
    }
}
