using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Pages.Commands.DeletePage
{
    public sealed record DeletePageCommand(
        Guid Id,
        string DeletedBy
    ) : IRequest<Result>;
}
