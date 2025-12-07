using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Posts.Commands.DeletePost
{
    public sealed class DeletePostCommandHandler
        : IRequestHandler<DeletePostCommand, Result>
    {
        private readonly IPostRepository _postRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeletePostCommandHandler(IPostRepository postRepository, IUnitOfWork unitOfWork)
        {
            _postRepository = postRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(DeletePostCommand request, CancellationToken cancellationToken)
        {
            var post = await _postRepository.GetByIdAsync(request.Id, cancellationToken);

            if (post is null)
                return Result.Failure("Post bulunamadı.");

            post.SoftDelete(request.DeletedBy, DateTime.UtcNow);

            _postRepository.Update(post);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
