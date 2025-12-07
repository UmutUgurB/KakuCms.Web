using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Settings.Dtos;
using MediatR;

namespace KakuCms.Application.Features.Settings.Queries.GetThemeSettings
{
    public sealed class GetThemeSettingsQueryHandler
        : IRequestHandler<GetThemeSettingsQuery, Result<ThemeSettingsDto>>
    {
        private readonly IThemeSettingsRepository _repository;

        public GetThemeSettingsQueryHandler(IThemeSettingsRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<ThemeSettingsDto>> Handle(
            GetThemeSettingsQuery request,
            CancellationToken cancellationToken)
        {
            var settings = await _repository.GetCurrentAsync(cancellationToken);
            if (settings is null)
                return Result<ThemeSettingsDto>.Failure("Tema ayarları henüz yapılandırılmamış.");

            var dto = new ThemeSettingsDto
            {
                Id = settings.Id,
                PrimaryColor = settings.PrimaryColor.Value,
                SecondaryColor = settings.SecondaryColor.Value,
                BackgroundColor = settings.BackgroundColor.Value,
                TextColor = settings.TextColor.Value
            };

            return Result<ThemeSettingsDto>.Success(dto);
        }
    }
}
