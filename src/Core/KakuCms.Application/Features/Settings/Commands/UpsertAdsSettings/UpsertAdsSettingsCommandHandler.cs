using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Settings;
using MediatR;

namespace KakuCms.Application.Features.Settings.Commands.UpsertAdsSettings
{
    public sealed class UpsertAdsSettingsCommandHandler
        : IRequestHandler<UpsertAdsSettingsCommand, Result>
    {
        private readonly IAdsSettingsRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpsertAdsSettingsCommandHandler(
            IAdsSettingsRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            UpsertAdsSettingsCommand request,
            CancellationToken cancellationToken)
        {
            var existing = await _repository.GetCurrentAsync(cancellationToken);

            if (existing is null)
            {
                var settings = new AdsSettings(
                    isGoogleAdsEnabled: request.IsGoogleAdsEnabled,
                    googleClientId: request.GoogleAdsClientId,
                    googleAdsScript: request.GoogleAdsScript);

                await _repository.AddAsync(settings, cancellationToken);
            }
            else
            {
                existing.ConfigureGoogleAds(
                    enabled: request.IsGoogleAdsEnabled,
                    clientId: request.GoogleAdsClientId,
                    scriptContent: request.GoogleAdsScript);

                _repository.Update(existing);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
