using KakuCms.Application.Common;
using MediatR;

namespace KakuCms.Application.Features.Sliders.Commands.DeleteSlider
{
    public sealed record DeleteSliderCommand(
       Guid Id,
       string DeletedBy
   ) : IRequest<Result>;
}
