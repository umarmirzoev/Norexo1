namespace NexusCore.WebApi.DTOs
{
    public class TaskItemDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Guid ProjectId { get; set; }
        public Guid? AssignedToId { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class CreateTaskItemDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Guid ProjectId { get; set; }
        public Guid? AssignedToId { get; set; }
    }

    public class UpdateTaskItemDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Guid? AssignedToId { get; set; }
        public string Status { get; set; }
        public bool IsCompleted { get; set; }
    }
}
