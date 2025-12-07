using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Tags.Dtos;
using KakuCms.Application.Features.Tags.Queries.ListTag;
using MediatR;

namespace KakuCms.Application.Features.Tags.Queries.ListTags
{
    public sealed class ListTagsQueryHandler
        : IRequestHandler<ListTagsQuery, Result<IReadOnlyList<TagDto>>>
    {
        private readonly ITagRepository _tagRepository;

        public ListTagsQueryHandler(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<Result<IReadOnlyList<TagDto>>> Handle(
            ListTagsQuery request,
            CancellationToken cancellationToken)
        {
            var tags = await _tagRepository.GetAllAsync(cancellationToken);

            var dtoList = tags
                .Select(t => new TagDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Slug = t.Slug
                })
                .ToList()
                .AsReadOnly();

            return Result<IReadOnlyList<TagDto>>.Success(dtoList);
        }
    }
}
