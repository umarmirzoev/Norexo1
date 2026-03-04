namespace NexusCore.WebApi.DTOs
{
    public class OrganizationSettingDto
    {
        public Guid Id { get; set; }
        public Guid OrganizationId { get; set; }
        public bool AllowGuestAccess { get; set; }
        public string DefaultProjectStatus { get; set; }
    }

    public class CreateOrganizationSettingDto
    {
        public Guid OrganizationId { get; set; }
        public bool AllowGuestAccess { get; set; }
        public string DefaultProjectStatus { get; set; } = "Open";
    }

    public class UpdateOrganizationSettingDto
    {
        public bool AllowGuestAccess { get; set; }
        public string DefaultProjectStatus { get; set; }
    }
}
