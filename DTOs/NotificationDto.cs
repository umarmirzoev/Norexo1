namespace NexusCore.WebApi.DTOs
{
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateNotificationDto
    {
        public Guid UserId { get; set; }
        public string Message { get; set; }
    }

    public class UpdateNotificationDto
    {
        public string Message { get; set; }
        public bool IsRead { get; set; }
    }
}
