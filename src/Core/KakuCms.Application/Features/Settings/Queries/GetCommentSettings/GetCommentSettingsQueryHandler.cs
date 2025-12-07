using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Application.Features.Settings.Dtos;
using KakuCms.Domain.Entities.Settings;
using MediatR;

namespace KakuCms.Application.Features.Settings.Queries.GetCommentSettings
{
    public class GetCommentSettingsQueryHandler
        : IRequestHandler<GetCommentSettingsQuery, Result<CommentSettingsDto>>
    {
        private readonly IGenericRepository<CommentSettings> _repository;

        public GetCommentSettingsQueryHandler(IGenericRepository<CommentSettings> repository)
        {
            _repository = repository;
        }

        public async Task<Result<CommentSettingsDto>> Handle(
            GetCommentSettingsQuery request,
            CancellationToken cancellationToken)
        {
            var settings = (await _repository.ListAsync(cancellationToken: cancellationToken))
                .FirstOrDefault();

            if (settings is null)
            {
                var defaultSettings = new CommentSettings(
                    isEnabled: true,
                    requireApproval: true,
                    allowAnonymous: false,
                    requireEmail: true,
                    allowReplies: true,
                    maxDepth: 3
                );

                return Result<CommentSettingsDto>.Success(new CommentSettingsDto
                {
                    Id = defaultSettings.Id,
                    IsEnabled = defaultSettings.IsEnabled,
                    RequireApproval = defaultSettings.RequireApproval,
                    AllowAnonymous = defaultSettings.AllowAnonymous,
                    RequireEmail = defaultSettings.RequireEmail,
                    AllowReplies = defaultSettings.AllowReplies,
                    MaxDepth = defaultSettings.MaxDepth,
                    EnableRecaptcha = defaultSettings.EnableRecaptcha,
                    RecaptchaSiteKey = defaultSettings.RecaptchaSiteKey
                });
            }

            var dto = new CommentSettingsDto
            {
                Id = settings.Id,
                IsEnabled = settings.IsEnabled,
                RequireApproval = settings.RequireApproval,
                AllowAnonymous = settings.AllowAnonymous,
                RequireEmail = settings.RequireEmail,
                AllowReplies = settings.AllowReplies,
                MaxDepth = settings.MaxDepth,
                EnableRecaptcha = settings.EnableRecaptcha,
                RecaptchaSiteKey = settings.RecaptchaSiteKey
            };

            return Result<CommentSettingsDto>.Success(dto);
        }
    }
}


