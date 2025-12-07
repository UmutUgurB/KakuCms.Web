using KakuCms.Application.Common;
using KakuCms.Application.Features.Sliders.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Sliders.Queries.ListSliders
{
    public sealed record ListSlidersQuery
        : IRequest<Result<IReadOnlyList<SliderDto>>>;
}
