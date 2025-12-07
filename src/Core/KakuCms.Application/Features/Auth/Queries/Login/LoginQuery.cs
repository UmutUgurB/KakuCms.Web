using KakuCms.Application.Common;
using KakuCms.Application.Features.Auth.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Auth.Queries.Login
{
    public sealed record LoginQuery(string UserName, string Password)
       : IRequest<Result<AuthResponseDto>>;
}
