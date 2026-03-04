namespace NexusCore.WebApi.DTOs
{
    public class ProjectLabelDto
    {
        public Guid ProjectId { get; set; }
        public Guid LabelId { get; set; }
    }

    public class CreateProjectLabelDto
    {
        public Guid ProjectId { get; set; }
        public Guid LabelId { get; set; }
    }
}
