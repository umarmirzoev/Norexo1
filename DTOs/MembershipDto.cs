namespace NexusCore.WebApi.DTOs
{
    public class MembershipDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid OrganizationId { get; set; }
        public string Role { get; set; }
    }

    public class CreateMembershipDto
    {
        public Guid UserId { get; set; }
        public Guid OrganizationId { get; set; }
        public string Role { get; set; } = "Member";
    }

    public class UpdateMembershipDto
    {
        public string Role { get; set; }
    }
}
