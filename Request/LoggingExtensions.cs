using ChatApp;
using Microsoft.EntityFrameworkCore;

public static class LoggingExtensions
{
    public static void LogAction(this ChatDbContext db, Guid userId, string actionType, string description)
    {
        db.ActionLogs.Add(new ActionLog
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ActionType = actionType,
            Description = description,
            Timestamp = DateTime.UtcNow
        });
    }
}
