using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Content;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Application.Features.Tags.Commands.UpdateTag
{
    public sealed class UpdateTagCommandHandler
        : IRequestHandler<UpdateTagCommand, Result>
    {
        private readonly ITagRepository _tagRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTagCommandHandler(
            ITagRepository tagRepository,
            IUnitOfWork unitOfWork)
        {
            _tagRepository = tagRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            UpdateTagCommand request,
            CancellationToken cancellationToken)
        {
            var tag = await _tagRepository
                .GetByIdAsync(request.Id, cancellationToken);

            if (tag is null)
                return Result.Failure("Etiket bulunamadı.");

            var slugExists = await _tagRepository
                .SlugExistsAsync(request.Slug, cancellationToken);

            if (slugExists && tag.Slug != request.Slug)
                return Result.Failure("Bu slug başka bir etiket tarafından kullanılıyor.");


            typeof(Tag).GetProperty("Name")?.SetValue(tag, request.Name);
            typeof(Tag).GetProperty("Slug")?.SetValue(tag, request.Slug);
            typeof(Tag).GetProperty("Description")?.SetValue(tag, request.Description);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
