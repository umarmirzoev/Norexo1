namespace NexusCore.WebApi.DTOs
{
    public class CommentAttachmentDto
    {
        public Guid Id { get; set; }
        public Guid CommentId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public DateTime UploadedAt { get; set; }
    }

    public class CreateCommentAttachmentDto
    {
        public Guid CommentId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }

    public class UpdateCommentAttachmentDto
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }
}
