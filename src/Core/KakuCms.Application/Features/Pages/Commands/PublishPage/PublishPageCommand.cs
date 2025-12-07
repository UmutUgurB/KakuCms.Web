using KakuCms.Application.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Application.Features.Pages.Commands.PublishPage
{
    public sealed record PublishPageCommand(Guid Id) : IRequest<Result>;

}
