using AutoMapper;
using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Projects.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Projects.Queries.GetAllProjects
{
    public class GetAllProjectsQueryHandler
        : IRequestHandler<GetAllProjectsQuery, Result<PagedResult<ProjectDto>>>
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IMapper _mapper;

        public GetAllProjectsQueryHandler(
            IProjectRepository projectRepository,
            IMapper mapper)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
        }

        public async Task<Result<PagedResult<ProjectDto>>> Handle(
            GetAllProjectsQuery request,
            CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _projectRepository.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                request.IsPublished,
                request.IsFeatured,
                cancellationToken);

            var dtos = _mapper.Map<List<ProjectDto>>(items);

            var pagedResult = new PagedResult<ProjectDto>
            {
                Items = dtos,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize)
            };

            return Result<PagedResult<ProjectDto>>.Success(pagedResult);
        }
    }
}





