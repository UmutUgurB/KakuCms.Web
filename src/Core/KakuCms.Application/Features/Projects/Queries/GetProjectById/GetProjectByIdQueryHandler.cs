using AutoMapper;
using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Projects.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Projects.Queries.GetProjectById
{
    public class GetProjectByIdQueryHandler
        : IRequestHandler<GetProjectByIdQuery, Result<ProjectDto>>
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IMapper _mapper;

        public GetProjectByIdQueryHandler(
            IProjectRepository projectRepository,
            IMapper mapper)
        {
            _projectRepository = projectRepository;
            _mapper = mapper;
        }

        public async Task<Result<ProjectDto>> Handle(
            GetProjectByIdQuery request,
            CancellationToken cancellationToken)
        {
            var project = await _projectRepository.GetByIdWithIncludesAsync(request.Id, cancellationToken);

            if (project is null)
                return Result<ProjectDto>.Failure("Project not found.");

            return Result<ProjectDto>.Success(_mapper.Map<ProjectDto>(project));
        }
    }
}





