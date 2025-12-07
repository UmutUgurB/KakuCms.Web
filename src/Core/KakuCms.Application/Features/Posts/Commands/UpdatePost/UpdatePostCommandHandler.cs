using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Content;
using MediatR;

namespace KakuCms.Application.Features.Posts.Commands.UpdatePost
{
    public sealed class UpdatePostCommandHandler
        : IRequestHandler<UpdatePostCommand, Result>
    {
        private readonly IPostRepository _postRepository;
        private readonly IGenericRepository<Domain.Entities.Content.Category> _categoryRepository;
        private readonly IGenericRepository<Tag> _tagRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdatePostCommandHandler(
            IPostRepository postRepository,
            IGenericRepository<Domain.Entities.Content.Category> categoryRepository,
            IGenericRepository<Tag> tagRepository,
            IUnitOfWork unitOfWork)
        {
            _postRepository = postRepository;
            _categoryRepository = categoryRepository;
            _tagRepository = tagRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdatePostCommand request, CancellationToken cancellationToken)
        {
            var post = await _postRepository.GetByIdAsync(request.Id, cancellationToken);

            if (post is null)
                return Result.Failure("Post bulunamadı.");


            var slugExists = await _postRepository.SlugExistsAsync(request.Slug, cancellationToken);
            if (slugExists && post.Slug != request.Slug)
                return Result.Failure("Bu slug başka bir yazı tarafından kullanılıyor.");


            post.Update(
                title: request.Title,
                slug: request.Slug,
                content: request.Content,
                summary: request.Summary
            );


            post.Categories.Clear();
            if (request.CategoryIds is { Count: > 0 })
            {
                var categories = await _categoryRepository.ListAsync(
                    c => request.CategoryIds.Contains(c.Id),
                    cancellationToken);

                foreach (var category in categories)
                    post.Categories.Add(category);
            }

            post.Tags.Clear();
            if (request.TagIds is { Count: > 0 })
            {
                var tags = await _tagRepository.ListAsync(
                    t => request.TagIds.Contains(t.Id),
                    cancellationToken);

                foreach (var tag in tags)
                    post.Tags.Add(tag);
            }

            _postRepository.Update(post);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
