using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Content;
using MediatR;

namespace KakuCms.Application.Features.Comments.Commands.CreateComment
{
    public class CreateCommentCommandHandler
        : IRequestHandler<CreateCommentCommand, Result<Guid>>
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateCommentCommandHandler(
            ICommentRepository commentRepository,
            IUnitOfWork unitOfWork)
        {
            _commentRepository = commentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            CreateCommentCommand request,
            CancellationToken cancellationToken)
        {
            if (!request.PostId.HasValue && !request.PageId.HasValue)
                return Result<Guid>.Failure("Post veya Page ID'si gereklidir.");

            var comment = new Comment(
                content: request.Content,
                authorName: request.AuthorName,
                authorEmail: request.AuthorEmail,
                postId: request.PostId,
                pageId: request.PageId,
                parentId: request.ParentId
            );

            if (!string.IsNullOrEmpty(request.AuthorWebsite))
                typeof(Comment).GetProperty(nameof(Comment.AuthorWebsite))?.SetValue(comment, request.AuthorWebsite);

            comment.SetMetadata(request.IpAddress, request.UserAgent);

            await _commentRepository.AddAsync(comment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(comment.Id);
        }
    }
}





