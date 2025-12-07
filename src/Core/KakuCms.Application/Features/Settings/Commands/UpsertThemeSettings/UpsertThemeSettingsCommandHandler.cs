using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Settings;
using KakuCms.Domain.ValueObjects;
using MediatR;
namespace KakuCms.Application.Features.Settings.Commands.UpsertThemeSettings
{
    public sealed class UpsertThemeSettingsCommandHandler
        : IRequestHandler<UpsertThemeSettingsCommand, Result>
    {
        private readonly IThemeSettingsRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpsertThemeSettingsCommandHandler(
            IThemeSettingsRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            UpsertThemeSettingsCommand request,
            CancellationToken cancellationToken)
        {

            var primary = Color.FromHex(request.PrimaryColor);
            var secondary = Color.FromHex(request.SecondaryColor);
            var background = Color.FromHex(request.BackgroundColor);
            var text = Color.FromHex(request.TextColor);

            var existing = await _repository.GetCurrentAsync(cancellationToken);

            if (existing is null)
            {
                var settings = new ThemeSettings(
                    primary: primary,
                    secondary: secondary,
                    background: background,
                    text: text);

                await _repository.AddAsync(settings, cancellationToken);
            }
            else
            {
                existing.UpdateColors(primary, secondary, background, text);
                _repository.Update(existing);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
