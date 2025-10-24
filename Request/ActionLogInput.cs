namespace ChatApp
{
    public class ActionLogInput
    {
        public Guid UserId { get; set; }
        public string ActionType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
