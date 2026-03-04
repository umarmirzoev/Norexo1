namespace NexusCore.WebApi.DTOs
{
    public class TaskLabelDto
    {
        public Guid TaskItemId { get; set; }
        public Guid LabelId { get; set; }
    }

    public class CreateTaskLabelDto
    {
        public Guid TaskItemId { get; set; }
        public Guid LabelId { get; set; }
    }
}
