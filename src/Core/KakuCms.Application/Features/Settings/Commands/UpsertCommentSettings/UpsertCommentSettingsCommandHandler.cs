using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Settings;
using MediatR;

namespace KakuCms.Application.Features.Settings.Commands.UpsertCommentSettings
{
    public class UpsertCommentSettingsCommandHandler
        : IRequestHandler<UpsertCommentSettingsCommand, Result>
    {
        private readonly IGenericRepository<CommentSettings> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpsertCommentSettingsCommandHandler(
            IGenericRepository<CommentSettings> repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(
            UpsertCommentSettingsCommand request,
            CancellationToken cancellationToken)
        {
            var existing = (await _repository.ListAsync(cancellationToken: cancellationToken))
                .FirstOrDefault();

            if (existing is null)
            {
                var newSettings = new CommentSettings(
                    isEnabled: request.IsEnabled,
                    requireApproval: request.RequireApproval,
                    allowAnonymous: request.AllowAnonymous,
                    requireEmail: request.RequireEmail,
                    allowReplies: request.AllowReplies,
                    maxDepth: request.MaxDepth
                );

                if (request.EnableRecaptcha)
                {
                    newSettings.ConfigureRecaptcha(
                        request.EnableRecaptcha,
                        request.RecaptchaSiteKey,
                        request.RecaptchaSecretKey
                    );
                }

                await _repository.AddAsync(newSettings, cancellationToken);
            }
            else
            {
                existing.UpdateSettings(
                    request.IsEnabled,
                    request.RequireApproval,
                    request.AllowAnonymous,
                    request.RequireEmail,
                    request.AllowReplies,
                    request.MaxDepth
                );

                existing.ConfigureRecaptcha(
                    request.EnableRecaptcha,
                    request.RecaptchaSiteKey,
                    request.RecaptchaSecretKey
                );

                _repository.Update(existing);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}






