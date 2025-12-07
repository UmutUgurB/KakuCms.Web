using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Settings.Dtos;
using KakuCms.Domain.Entities.Settings;
using MediatR;

namespace KakuCms.Application.Features.Settings.Queries.GetContactSettings
{
    public class GetContactSettingsQueryHandler
        : IRequestHandler<GetContactSettingsQuery, Result<ContactSettingsDto>>
    {
        private readonly IGenericRepository<ContactSettings> _repository;

        public GetContactSettingsQueryHandler(IGenericRepository<ContactSettings> repository)
        {
            _repository = repository;
        }

        public async Task<Result<ContactSettingsDto>> Handle(
            GetContactSettingsQuery request,
            CancellationToken cancellationToken)
        {
            var settings = (await _repository.ListAsync(cancellationToken: cancellationToken))
                .FirstOrDefault();

            if (settings is null)
            {
                var defaultSettings = new ContactSettings(
                    email: "contact@example.com",
                    phone: null,
                    address: null,
                    workingHours: null
                );

                return Result<ContactSettingsDto>.Success(new ContactSettingsDto
                {
                    Id = defaultSettings.Id,
                    Email = defaultSettings.Email,
                    Phone = defaultSettings.Phone,
                    Address = defaultSettings.Address,
                    WorkingHours = defaultSettings.WorkingHours,
                    GoogleMapsUrl = defaultSettings.GoogleMapsUrl,
                    FacebookUrl = defaultSettings.FacebookUrl,
                    TwitterUrl = defaultSettings.TwitterUrl,
                    InstagramUrl = defaultSettings.InstagramUrl,
                    LinkedInUrl = defaultSettings.LinkedInUrl,
                    YouTubeUrl = defaultSettings.YouTubeUrl,
                    ShowContactForm = defaultSettings.ShowContactForm
                });
            }

            var dto = new ContactSettingsDto
            {
                Id = settings.Id,
                Email = settings.Email,
                Phone = settings.Phone,
                Address = settings.Address,
                WorkingHours = settings.WorkingHours,
                GoogleMapsUrl = settings.GoogleMapsUrl,
                FacebookUrl = settings.FacebookUrl,
                TwitterUrl = settings.TwitterUrl,
                InstagramUrl = settings.InstagramUrl,
                LinkedInUrl = settings.LinkedInUrl,
                YouTubeUrl = settings.YouTubeUrl,
                ShowContactForm = settings.ShowContactForm
            };

            return Result<ContactSettingsDto>.Success(dto);
        }
    }
}






