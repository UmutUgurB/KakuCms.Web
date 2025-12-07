using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Content;
using MediatR;

namespace KakuCms.Application.Features.Posts.Commands.CreatePost
{
    public class CreatePostCommandHandler
    : IRequestHandler<CreatePostCommand, Result<Guid>>
    {
        private readonly IPostRepository _postRepository;
        private readonly IGenericRepository<Domain.Entities.Content.Category> _categoryRepository;
        private readonly IGenericRepository<Tag> _tagRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreatePostCommandHandler(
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

        public async Task<Result<Guid>> Handle(CreatePostCommand request, CancellationToken cancellationToken)
        {

            if (await _postRepository.SlugExistsAsync(request.Slug, cancellationToken))
                return Result<Guid>.Failure("Bu slug ile zaten bir yazı mevcut.");


            var post = new Post(
                title: request.Title,
                slug: request.Slug,
                content: request.Content,
                authorId: request.AuthorId
            );

            if (!string.IsNullOrWhiteSpace(request.Summary))
            {
                post.Update(
                    title: post.Title,
                    slug: post.Slug,
                    content: post.Content,
                    summary: request.Summary
                );
            }


            if (request.CategoryIds is { Count: > 0 })
            {
                var categories = await _categoryRepository.ListAsync(
                    c => request.CategoryIds.Contains(c.Id),
                    cancellationToken);

                foreach (var category in categories)
                    post.Categories.Add(category);
            }


            if (request.TagIds is { Count: > 0 })
            {
                var tags = await _tagRepository.ListAsync(
                    t => request.TagIds.Contains(t.Id),
                    cancellationToken);

                foreach (var tag in tags)
                    post.Tags.Add(tag);
            }

            await _postRepository.AddAsync(post, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(post.Id);
        }
    }
}
