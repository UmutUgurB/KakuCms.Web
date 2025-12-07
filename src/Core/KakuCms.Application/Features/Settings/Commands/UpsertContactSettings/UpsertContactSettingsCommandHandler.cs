using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Settings;
using MediatR;

namespace KakuCms.Application.Features.Settings.Commands.UpsertContactSettings
{
    public class UpsertContactSettingsCommandHandler
        : IRequestHandler<UpsertContactSettingsCommand, Result>
    {
        private readonly IGenericRepository<ContactSettings> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpsertContactSettingsCommandHandler(
            IGenericRepository<ContactSettings> repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            UpsertContactSettingsCommand request,
            CancellationToken cancellationToken)
        {
            var existing = (await _repository.ListAsync(cancellationToken: cancellationToken))
                .FirstOrDefault();

            if (existing is null)
            {
                var newSettings = new ContactSettings(
                    email: request.Email,
                    phone: request.Phone,
                    address: request.Address,
                    workingHours: request.WorkingHours
                );

                newSettings.UpdateSocialMedia(
                    request.FacebookUrl,
                    request.TwitterUrl,
                    request.InstagramUrl,
                    request.LinkedInUrl,
                    request.YouTubeUrl
                );

                newSettings.SetGoogleMaps(request.GoogleMapsUrl);
                newSettings.SetContactFormVisibility(request.ShowContactForm);

                await _repository.AddAsync(newSettings, cancellationToken);
            }
            else
            {
                existing.UpdateContactInfo(
                    request.Email,
                    request.Phone,
                    request.Address,
                    request.WorkingHours
                );

                existing.UpdateSocialMedia(
                    request.FacebookUrl,
                    request.TwitterUrl,
                    request.InstagramUrl,
                    request.LinkedInUrl,
                    request.YouTubeUrl
                );

                existing.SetGoogleMaps(request.GoogleMapsUrl);
                existing.SetContactFormVisibility(request.ShowContactForm);

                _repository.Update(existing);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}






