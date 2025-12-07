using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Settings.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Settings.Queries.GetAdsSettings
{
    public sealed class GetAdsSettingsQueryHandler
       : IRequestHandler<GetAdsSettingsQuery, Result<AdsSettingsDto>>
    {
        private readonly IAdsSettingsRepository _repository;

        public GetAdsSettingsQueryHandler(IAdsSettingsRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<AdsSettingsDto>> Handle(
            GetAdsSettingsQuery request,
            CancellationToken cancellationToken)
        {
            var settings = await _repository.GetCurrentAsync(cancellationToken);
            if (settings is null)
                return Result<AdsSettingsDto>.Failure("Reklam ayarları henüz yapılandırılmamış.");

            var snippet = settings.Scripts
                .FirstOrDefault(s => s.Key == "google_ads_global");

            var dto = new AdsSettingsDto
            {
                Id = settings.Id,
                IsGoogleAdsEnabled = settings.IsGoogleAdsEnabled,
                GoogleAdsClientId = settings.GoogleAdsClientId,
                GoogleAdsScript = snippet?.Content
            };

            return Result<AdsSettingsDto>.Success(dto);
        }
    }
}
