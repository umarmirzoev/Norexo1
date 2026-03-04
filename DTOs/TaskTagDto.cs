namespace NexusCore.WebApi.DTOs
{
    public class TaskTagDto
    {
        public Guid TaskItemId { get; set; }
        public Guid TagId { get; set; }
    }

    public class CreateTaskTagDto
    {
        public Guid TaskItemId { get; set; }
        public Guid TagId { get; set; }
    }
}
