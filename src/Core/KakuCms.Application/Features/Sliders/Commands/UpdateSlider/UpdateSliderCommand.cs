using KakuCms.Application.Common;
using KakuCms.Application.Features.Sliders.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Sliders.Commands.UpdateSlider
{
    public sealed record UpdateSliderCommand(
        Guid Id,
        string Name,
        SliderOptionsDto Options,
        bool IsActive
    ) : IRequest<Result>;
}
