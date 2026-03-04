namespace NexusCore.WebApi.DTOs
{
    public class OrganizationDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid OwnerId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateOrganizationDto
    {
        public string Name { get; set; }
        public Guid OwnerId { get; set; }
    }

    public class UpdateOrganizationDto
    {
        public string Name { get; set; }
        public Guid OwnerId { get; set; }
    }
}
