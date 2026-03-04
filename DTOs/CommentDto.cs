namespace NexusCore.WebApi.DTOs
{
    public class CommentDto
    {
        public Guid Id { get; set; }
        public Guid TaskItemId { get; set; }
        public Guid UserId { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateCommentDto
    {
        public Guid TaskItemId { get; set; }
        public Guid UserId { get; set; }
        public string Content { get; set; }
    }

    public class UpdateCommentDto
    {
        public string Content { get; set; }
    }
}
