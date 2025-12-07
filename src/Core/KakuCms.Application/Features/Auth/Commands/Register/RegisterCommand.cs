using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Auth.Commands.Register
{
    public sealed record RegisterCommand(
        string UserName,
        string Email,
        string Password
    ) : IRequest<Result<Guid>>;
}
