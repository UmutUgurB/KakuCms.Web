using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Content;
using MediatR;

namespace KakuCms.Application.Features.Projects.Commands.CreateProject
{
    public class CreateProjectCommandHandler
        : IRequestHandler<CreateProjectCommand, Result<Guid>>
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateProjectCommandHandler(
            IProjectRepository projectRepository,
            IUnitOfWork unitOfWork)
        {
            _projectRepository = projectRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            CreateProjectCommand request,
            CancellationToken cancellationToken)
        {
            var slugExists = await _projectRepository.SlugExistsAsync(request.Slug, cancellationToken);

            if (slugExists)
                return Result<Guid>.Failure("Bu slug zaten bir proje tarafından kullanılıyor.");

            var project = new Project(
                title: request.Title,
                slug: request.Slug,
                shortDescription: request.ShortDescription,
                fullDescription: request.FullDescription,
                startDate: request.StartDate,
                endDate: request.EndDate,
                coverImageId: request.CoverImageId
            );

            project.SetFeatured(request.IsFeatured);
            project.SetPublished(request.IsPublished);

            await _projectRepository.AddAsync(project, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(project.Id);
        }
    }
}





