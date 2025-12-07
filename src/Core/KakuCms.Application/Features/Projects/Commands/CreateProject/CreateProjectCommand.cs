using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Projects.Commands.CreateProject
{
    public sealed record CreateProjectCommand(
        string Title,
        string Slug,
        string ShortDescription,
        string? FullDescription,
        DateTime? StartDate,
        DateTime? EndDate,
        Guid? CoverImageId,
        bool IsFeatured,
        bool IsPublished
    ) : IRequest<Result<Guid>>;
}





