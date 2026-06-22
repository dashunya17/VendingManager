namespace VendingManager.Models
{
    public enum NotificationPriority
    {
        Critical,
        Warning,
        Info
    }
    public class Notification
    {
        public string Message { get; set; }
        public NotificationPriority Priority { get; set; }
        public string Title { get; set; }

        public Notification(string message, NotificationPriority priority, string title = "")
        {
            Message = message;
            Priority = priority;
            Title = title;
        }
    }
}