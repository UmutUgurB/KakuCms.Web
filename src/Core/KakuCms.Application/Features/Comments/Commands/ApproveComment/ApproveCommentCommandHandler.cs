using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Abstractions.Services;
using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Comments.Commands.ApproveComment
{
    public class ApproveCommentCommandHandler
        : IRequestHandler<ApproveCommentCommand, Result>
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public ApproveCommentCommandHandler(
            ICommentRepository commentRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _commentRepository = commentRepository;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result> Handle(
            ApproveCommentCommand request,
            CancellationToken cancellationToken)
        {
            var comment = await _commentRepository.GetByIdAsync(request.Id, cancellationToken);

            if (comment is null)
                return Result.Failure("Yorum bulunamadı.");

            comment.Approve(_currentUserService.UserId ?? "system", DateTime.UtcNow);
            _commentRepository.Update(comment);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}





