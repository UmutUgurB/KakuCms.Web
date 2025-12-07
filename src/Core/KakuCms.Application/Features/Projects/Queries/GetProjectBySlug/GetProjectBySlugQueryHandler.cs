using AutoMapper;
using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Projects.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Projects.Queries.GetProjectBySlug
{
    public class GetProjectBySlugQueryHandler
        : IRequestHandler<GetProjectBySlugQuery, Result<ProjectDto>>
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IMapper _mapper;

        public GetProjectBySlugQueryHandler(
            IProjectRepository projectRepository,
            IMapper mapper)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
        }

        public async Task<Result<ProjectDto>> Handle(
            GetProjectBySlugQuery request,
            CancellationToken cancellationToken)
        {
            var project = await _projectRepository.GetBySlugAsync(request.Slug, cancellationToken);

            if (project is null)
                return Result<ProjectDto>.Failure("Project not found.");

            return Result<ProjectDto>.Success(_mapper.Map<ProjectDto>(project));
        }
    }
}





