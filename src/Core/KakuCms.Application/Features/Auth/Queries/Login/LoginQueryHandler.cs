using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using KakuCms.Application.Abstractions.Persistence;
using KakuCms.Application.Abstractions.Security; 
using KakuCms.Application.Common;
using KakuCms.Application.Features.Auth.Dtos;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace KakuCms.Application.Features.Auth.Queries.Login
{
    public sealed class LoginQueryHandler
        : IRequestHandler<LoginQuery, Result<AuthResponseDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher _passwordHasher;

        public LoginQueryHandler(
            IUserRepository userRepository,
            IConfiguration configuration,
            IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _configuration = configuration;
            _passwordHasher = passwordHasher;
        }

        public async Task<Result<AuthResponseDto>> Handle(
            LoginQuery request,
            CancellationToken cancellationToken)
        {
            var user = await _userRepository
                .GetByUserNameAsync(request.UserName, cancellationToken);

            if (user is null)
                return Result<AuthResponseDto>.Failure("Kullanıcı adı veya şifre hatalı.");

            // 🔐 BCrypt ile şifre doğrulama
            if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
                return Result<AuthResponseDto>.Failure("Kullanıcı adı veya şifre hatalı.");

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!);
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            var expiresMinutes = int.Parse(_configuration["Jwt:ExpiresMinutes"] ?? "60");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("role", "admin")
            };

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(expiresMinutes),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(descriptor);
            var tokenString = tokenHandler.WriteToken(token);

            var dto = new AuthResponseDto
            {
                Token = tokenString,
                ExpiresAt = descriptor.Expires!.Value,
                UserName = user.UserName
            };

            return Result<AuthResponseDto>.Success(dto);
        }
    }
}
