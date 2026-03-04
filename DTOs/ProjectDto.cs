namespace NexusCore.WebApi.DTOs
{
    public class ProjectDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid OrganizationId { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class CreateProjectDto
    {
        public string Name { get; set; }
        public Guid OrganizationId { get; set; }
    }

    public class UpdateProjectDto
    {
        public string Name { get; set; }
        public bool IsCompleted { get; set; }
    }
}
