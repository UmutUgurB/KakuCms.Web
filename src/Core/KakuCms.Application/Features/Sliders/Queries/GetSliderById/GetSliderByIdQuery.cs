using KakuCms.Application.Common;
using KakuCms.Application.Features.Sliders.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Sliders.Queries.GetSliderById
{
    public sealed record GetSliderByIdQuery(Guid Id)
        : IRequest<Result<SliderDto>>;
}
