using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Abstractions.Services;
using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Projects.Commands.DeleteProject
{
    public class DeleteProjectCommandHandler
        : IRequestHandler<DeleteProjectCommand, Result>
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public DeleteProjectCommandHandler(
            IProjectRepository projectRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _projectRepository = projectRepository;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result> Handle(
            DeleteProjectCommand request,
            CancellationToken cancellationToken)
        {
            var project = await _projectRepository.GetByIdAsync(request.Id, cancellationToken);

            if (project is null)
                return Result.Failure("Proje bulunamadı.");

            project.SoftDelete(_currentUserService.UserId ?? "system", DateTime.UtcNow);
            _projectRepository.Update(project);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}





