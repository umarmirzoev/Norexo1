namespace NexusCore.WebApi.DTOs
{
    public class AuditLogDto
    {
        public Guid Id { get; set; }
        public string Entity { get; set; }
        public Guid EntityId { get; set; }
        public string Action { get; set; }
        public Guid UserId { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class CreateAuditLogDto
    {
        public string Entity { get; set; }
        public Guid EntityId { get; set; }
        public string Action { get; set; }
        public Guid UserId { get; set; }
    }
}
