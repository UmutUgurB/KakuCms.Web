using KakuCms.Application.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Application.Features.Posts.Commands.DeletePost
{
    public sealed record DeletePostCommand(
        Guid Id,
        string DeletedBy
    ) : IRequest<Result>;
}
