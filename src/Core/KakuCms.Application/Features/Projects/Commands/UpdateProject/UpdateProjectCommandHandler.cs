using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Content;
using MediatR;

namespace KakuCms.Application.Features.Projects.Commands.UpdateProject
{
    public class UpdateProjectCommandHandler
        : IRequestHandler<UpdateProjectCommand, Result>
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateProjectCommandHandler(
            IProjectRepository projectRepository,
            IUnitOfWork unitOfWork)
        {
            _projectRepository = projectRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            UpdateProjectCommand request,
            CancellationToken cancellationToken)
        {
            var project = await _projectRepository.GetByIdAsync(request.Id, cancellationToken);

            if (project is null)
                return Result.Failure("Proje bulunamadı.");

            var slugExists = await _projectRepository.SlugExistsAsync(request.Slug, cancellationToken);

            if (slugExists && project.Slug != request.Slug)
                return Result.Failure("Bu slug başka bir proje tarafından kullanılıyor.");

            typeof(Project).GetProperty(nameof(Project.Title))?.SetValue(project, request.Title);
            typeof(Project).GetProperty(nameof(Project.Slug))?.SetValue(project, request.Slug);
            typeof(Project).GetProperty(nameof(Project.ShortDescription))?.SetValue(project, request.ShortDescription);
            typeof(Project).GetProperty(nameof(Project.FullDescription))?.SetValue(project, request.FullDescription);
            typeof(Project).GetProperty(nameof(Project.StartDate))?.SetValue(project, request.StartDate);
            typeof(Project).GetProperty(nameof(Project.EndDate))?.SetValue(project, request.EndDate);
            typeof(Project).GetProperty(nameof(Project.CoverImageId))?.SetValue(project, request.CoverImageId);

            project.SetFeatured(request.IsFeatured);
            project.SetPublished(request.IsPublished);

            _projectRepository.Update(project);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}





