using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Tags.Commands.DeleteTag
{
    public sealed record DeleteTagCommand(
        Guid Id,
        string DeletedBy
    ) : IRequest<Result>;
}
