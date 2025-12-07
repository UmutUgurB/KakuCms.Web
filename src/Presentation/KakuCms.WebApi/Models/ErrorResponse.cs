namespace KakuCms.WebApi.Models
{
    public class ErrorResponse
    {
        public string Message { get; init; } = null!;
        public List<string>? Errors { get; init; }
        public string? TraceId { get; init; }
    }
}
