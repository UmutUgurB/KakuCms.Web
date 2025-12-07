using KakuCms.Application.Common;
using KakuCms.Application.Features.Sliders.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Sliders.Commands.CreateSlider
{
    public sealed record CreateSliderCommand(
       string Name,
       SliderOptionsDto Options,
       bool IsActive
   ) : IRequest<Result<Guid>>;
}
