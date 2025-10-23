using Microsoft.EntityFrameworkCore;

namespace ChatApp
{
    public class ChatDbContext : DbContext
    {
        public ChatDbContext(DbContextOptions<ChatDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<ActionLog> ActionLogs => Set<ActionLog>();
        public DbSet<FileTransfer> FileTransfers => Set<FileTransfer>();
    }
}
