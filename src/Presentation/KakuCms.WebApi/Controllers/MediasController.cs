using KakuCms.Application.Features.MediaFiles.Commands.CreateMediaFile;
using KakuCms.Application.Features.MediaFiles.Commands.DeleteMediaFile;
using KakuCms.Application.Features.MediaFiles.Queries.ListMediaFiles;
using KakuCms.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace KakuCms.WebApi.Controllers
{

    [ApiVersion("1.0")]
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class MediaController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IWebHostEnvironment _env;

        public MediaController(IMediator mediator, IWebHostEnvironment env)
        {
            _mediator = mediator;
            _env = env;
        }



        [HttpPost("upload")]
        [RequestSizeLimit(50_000_000)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [SwaggerOperation(
            Summary = "Upload file",
            Description = "Upload media file (image, video, audio). Maximum size 50MB. Requires authentication.",
            Tags = new[] { "Media" }
        )]
        public async Task<IActionResult> Upload(
            IFormFile file,
            CancellationToken cancellationToken)
        {
            if (file is null || file.Length == 0)
                return BadRequest("Dosya gönderilmedi.");


            var mediaType = InferMediaType(file);


            var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var folder = Path.Combine("uploads",
                DateTime.UtcNow.Year.ToString(),
                DateTime.UtcNow.Month.ToString("00"));

            var physicalFolder = Path.Combine(webRoot, folder);
            Directory.CreateDirectory(physicalFolder);

            var extension = Path.GetExtension(file.FileName);
            var newFileName = $"{Guid.NewGuid()}{extension}";
            var physicalPath = Path.Combine(physicalFolder, newFileName);

            await using (var stream = new FileStream(physicalPath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            var url = "/" + Path.Combine(folder, newFileName).Replace("\\", "/");

            var command = new CreateMediaFileCommand(
                FileName: file.FileName,
                Url: url,
                MediaType: mediaType,
                SizeBytes: file.Length,
                ContentType: file.ContentType ?? "application/octet-stream"
            );

            var result = await _mediator.Send(command, cancellationToken);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new
            {
                id = result.Data,
                url,
                mediaType = mediaType.ToString()
            });
        }


        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _mediator.Send(new ListMediaFilesQuery(page, pageSize));
            if (!result.Succeeded) return BadRequest(result.Errors);
            return Ok(result.Data);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            Guid id,
            [FromQuery] string deletedBy = "system",
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(
                new DeleteMediaFileCommand(id, deletedBy),
                cancellationToken);

            if (!result.Succeeded) return NotFound(result.Errors);
            return NoContent();
        }

        private static MediaType InferMediaType(IFormFile file)
        {
            var contentType = file.ContentType?.ToLowerInvariant() ?? string.Empty;
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (contentType.StartsWith("image/") ||
                new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext))
                return MediaType.Image;

            if (contentType.StartsWith("video/") ||
                new[] { ".mp4", ".mov", ".avi", ".mkv" }.Contains(ext))
                return MediaType.Video;

            if (contentType.StartsWith("audio/") ||
                new[] { ".mp3", ".wav", ".ogg" }.Contains(ext))
                return MediaType.Audio;

            return MediaType.Other;
        }
    }
}
