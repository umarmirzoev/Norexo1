namespace NexusCore.WebApi.DTOs
{
    public class ActivityLogDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Action { get; set; }
        public string EntityName { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class CreateActivityLogDto
    {
        public Guid UserId { get; set; }
        public string Action { get; set; }
        public string EntityName { get; set; }
    }
}
