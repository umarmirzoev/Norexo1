namespace NexusCore.WebApi.DTOs
{
    public class AttachmentDto
    {
        public Guid Id { get; set; }
        public Guid TaskItemId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public DateTime UploadedAt { get; set; }
    }

    public class CreateAttachmentDto
    {
        public Guid TaskItemId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }

    public class UpdateAttachmentDto
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }
}
