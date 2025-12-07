using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Tags.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Application.Features.Tags.Queries.GetTagById
{
    public sealed class GetTagByIdQueryHandler
        : IRequestHandler<GetTagByIdQuery, Result<TagDto>>
    {
        private readonly ITagRepository _tagRepository;

        public GetTagByIdQueryHandler(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<Result<TagDto>> Handle(
            GetTagByIdQuery request,
            CancellationToken cancellationToken)
        {
            var tag = await _tagRepository
                .GetByIdAsync(request.Id, cancellationToken);

            if (tag is null)
                return Result<TagDto>.Failure("Etiket bulunamadı.");

            var dto = new TagDto
            {
                Id = tag.Id,
                Name = tag.Name,
                Slug = tag.Slug,
            };

            return Result<TagDto>.Success(dto);
        }
    }
}
