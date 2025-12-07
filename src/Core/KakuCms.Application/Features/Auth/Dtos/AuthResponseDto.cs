namespace KakuCms.Application.Features.Auth.Dtos
{
    public sealed class AuthResponseDto
    {
        public string Token { get; init; } = null!;
        public DateTime ExpiresAt { get; init; }
        public string UserName { get; init; } = null!;
    }
}
