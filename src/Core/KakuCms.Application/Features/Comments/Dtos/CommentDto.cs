namespace KakuCms.Application.Features.Comments.Dtos
{
    public sealed class CommentDto
    {
        public Guid Id { get; init; }
        public string Content { get; init; } = null!;
        public string AuthorName { get; init; } = null!;
        public string? AuthorEmail { get; init; }
        public string? AuthorWebsite { get; init; }
        public Guid? PostId { get; init; }
        public string? PostTitle { get; init; }
        public Guid? PageId { get; init; }
        public string? PageTitle { get; init; }
        public Guid? ParentId { get; init; }
        public bool IsApproved { get; init; }
        public DateTime? ApprovedAt { get; init; }
        public DateTime CreatedAt { get; init; }
        public List<CommentDto> Replies { get; init; } = new();
    }
}





