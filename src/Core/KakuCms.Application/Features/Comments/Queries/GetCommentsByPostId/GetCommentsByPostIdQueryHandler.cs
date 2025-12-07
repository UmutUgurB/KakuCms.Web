using AutoMapper;
using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Comments.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Comments.Queries.GetCommentsByPostId
{
    public class GetCommentsByPostIdQueryHandler
        : IRequestHandler<GetCommentsByPostIdQuery, Result<List<CommentDto>>>
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IMapper _mapper;

        public GetCommentsByPostIdQueryHandler(
            ICommentRepository commentRepository,
            IMapper mapper)
        {
            _commentRepository = commentRepository;
            _mapper = mapper;
        }

        public async Task<Result<List<CommentDto>>> Handle(
            GetCommentsByPostIdQuery request,
            CancellationToken cancellationToken)
        {
            var comments = await _commentRepository.GetByPostIdAsync(
                request.PostId,
                request.OnlyApproved,
                cancellationToken);

            return Result<List<CommentDto>>.Success(_mapper.Map<List<CommentDto>>(comments));
        }
    }
}





