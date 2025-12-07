using AutoMapper;
using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Comments.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Comments.Queries.GetAllComments
{
    public class GetAllCommentsQueryHandler
        : IRequestHandler<GetAllCommentsQuery, Result<PagedResult<CommentDto>>>
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IMapper _mapper;

        public GetAllCommentsQueryHandler(
            ICommentRepository commentRepository,
            IMapper mapper)
        {
            _commentRepository = commentRepository;
            _mapper = mapper;
        }

        public async Task<Result<PagedResult<CommentDto>>> Handle(
            GetAllCommentsQuery request,
            CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _commentRepository.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                request.IsApproved,
                request.PostId,
                request.PageId,
                cancellationToken);

            var dtos = _mapper.Map<List<CommentDto>>(items);

            var pagedResult = new PagedResult<CommentDto>
            {
                Items = dtos,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize)
            };

            return Result<PagedResult<CommentDto>>.Success(pagedResult);
        }
    }
}





