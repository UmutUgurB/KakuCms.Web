using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Settings;
using MediatR;

namespace KakuCms.Application.Features.Settings.Commands.UpsertHomeSections
{
    public sealed class UpsertHomeSectionsCommandHandler
        : IRequestHandler<UpsertHomeSectionsCommand, Result>
    {
        private readonly IHomeSectionVisibilityRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpsertHomeSectionsCommandHandler(
            IHomeSectionVisibilityRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            UpsertHomeSectionsCommand request,
            CancellationToken cancellationToken)
        {
            var existingList = await _repository.GetAllOrderedAsync(cancellationToken);
            var existingDict = existingList.ToDictionary(x => x.Key, x => x);

            foreach (var item in request.Sections)
            {
                if (existingDict.TryGetValue(item.Key, out var entity))
                {
                    entity.SetVisibility(item.IsVisible);
                    entity.Reorder(item.Order);
                    _repository.Update(entity);
                }
                else
                {
                    var newEntity = new HomeSectionVisibility(
                        key: item.Key,
                        isVisible: item.IsVisible,
                        order: item.Order);

                    await _repository.AddAsync(newEntity, cancellationToken);
                }
            }



            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
