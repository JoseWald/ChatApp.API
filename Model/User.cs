using System.ComponentModel.DataAnnotations;

namespace ChatApp
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public bool IsOnline { get; set; } = false;

        public DateTime? LastSeen { get; set; }
    }
}
