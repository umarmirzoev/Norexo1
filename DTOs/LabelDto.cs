namespace NexusCore.WebApi.DTOs
{
    public class LabelDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

    public class CreateLabelDto
    {
        public string Name { get; set; }
    }

    public class UpdateLabelDto
    {
        public string Name { get; set; }
    }
}
