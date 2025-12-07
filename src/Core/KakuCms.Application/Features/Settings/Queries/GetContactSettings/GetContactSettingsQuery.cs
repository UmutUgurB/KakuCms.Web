using KakuCms.Application.Common;
using KakuCms.Application.Features.Settings.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Settings.Queries.GetContactSettings
{
    public sealed record GetContactSettingsQuery : IRequest<Result<ContactSettingsDto>>;
}






