namespace KakuCms.Application.Abstractions.Services
{
    public interface ICurrentUserService
    {
        string? UserId { get; }
    }
}
