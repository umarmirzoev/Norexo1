namespace NexusCore.WebApi.DTOs
{
    public class MilestoneDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid ProjectId { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class CreateMilestoneDto
    {
        public string Name { get; set; }
        public Guid ProjectId { get; set; }
        public DateTime DueDate { get; set; }
    }

    public class UpdateMilestoneDto
    {
        public string Name { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
    }
}
