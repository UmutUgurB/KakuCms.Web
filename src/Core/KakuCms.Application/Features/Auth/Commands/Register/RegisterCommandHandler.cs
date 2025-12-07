using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Abstractions.Security;
using KakuCms.Application.Common;
using KakuCms.Domain.Entities.Identity;
using MediatR;

namespace KakuCms.Application.Features.Auth.Commands.Register
{
    public sealed class RegisterCommandHandler
        : IRequestHandler<RegisterCommand, Result<Guid>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterCommandHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            RegisterCommand request,
            CancellationToken cancellationToken)
        {

            var existing = await _userRepository
                .GetByUserNameAsync(request.UserName, cancellationToken);

            if (existing is not null)
                return Result<Guid>.Failure("Bu kullanıcı adı zaten kayıtlı.");

            

            var hash = _passwordHasher.Hash(request.Password);

            var user = new User(
                userName: request.UserName,
                email: request.Email,
                passwordHash: hash);

            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(user.Id);
        }
    }
}
