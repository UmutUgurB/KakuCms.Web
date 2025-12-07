using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Sliders.Commands.AddSliderItem
{
    public sealed record AddSliderItemCommand(
        Guid SliderId,
        string Title,
        string? SubTitle,
        string? ButtonText,
        string? ButtonUrl,
        Guid? MediaFileId,
        int Order
    ) : IRequest<Result<Guid>>;
}
