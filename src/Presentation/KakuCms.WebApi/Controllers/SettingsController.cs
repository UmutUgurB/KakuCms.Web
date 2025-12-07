using KakuCms.Application.Features.Settings.Commands.UpsertAdsSettings;
using KakuCms.Application.Features.Settings.Commands.UpsertCommentSettings;
using KakuCms.Application.Features.Settings.Commands.UpsertContactSettings;
using KakuCms.Application.Features.Settings.Commands.UpsertHomeSections;
using KakuCms.Application.Features.Settings.Commands.UpsertThemeSettings;
using KakuCms.Application.Features.Settings.Queries.GetAdsSettings;
using KakuCms.Application.Features.Settings.Queries.GetCommentSettings;
using KakuCms.Application.Features.Settings.Queries.GetContactSettings;
using KakuCms.Application.Features.Settings.Queries.GetHomeSections;
using KakuCms.Application.Features.Settings.Queries.GetThemeSettings;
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
    public class SettingsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SettingsController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet("theme")]
        [AllowAnonymous]
        public async Task<IActionResult> GetTheme()
        {
            var result = await _mediator.Send(new GetThemeSettingsQuery());
            if (!result.Succeeded) return NotFound(result.Errors);
            return Ok(result.Data);
        }


        [HttpPut("theme")]
        public async Task<IActionResult> UpsertTheme([FromBody] UpsertThemeSettingsCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.Succeeded) return BadRequest(result.Errors);
            return NoContent();
        }


        [HttpGet("ads")]
        public async Task<IActionResult> GetAds()
        {
            var result = await _mediator.Send(new GetAdsSettingsQuery());
            if (!result.Succeeded) return NotFound(result.Errors);
            return Ok(result.Data);
        }


        [HttpPut("ads")]
        public async Task<IActionResult> UpsertAds([FromBody] UpsertAdsSettingsCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.Succeeded) return BadRequest(result.Errors);
            return NoContent();
        }
        [HttpGet("home-sections")]
        [AllowAnonymous]
        public async Task<IActionResult> GetHomeSections()
        {
            var result = await _mediator.Send(new GetHomeSectionsQuery());
            if (!result.Succeeded) return NotFound(result.Errors);
            return Ok(result.Data);
        }

        [HttpPut("home-sections")]
        public async Task<IActionResult> UpsertHomeSections(
            [FromBody] UpsertHomeSectionsCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.Succeeded) return BadRequest(result.Errors);
            return NoContent();
        }

        [HttpGet("comments")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [SwaggerOperation(
            Summary = "Get comment settings",
            Description = "Get comment system configuration. Public endpoint.",
            Tags = new[] { "Settings" }
        )]
        public async Task<IActionResult> GetComments()
        {
            var result = await _mediator.Send(new GetCommentSettingsQuery());
            if (!result.Succeeded) return NotFound(result.Errors);
            return Ok(result.Data);
        }

        [HttpPut("comments")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [SwaggerOperation(
            Summary = "Update comment settings",
            Description = "Configure comment system (approval, anonymous, recaptcha, etc). Requires authentication.",
            Tags = new[] { "Settings" }
        )]
        public async Task<IActionResult> UpsertComments([FromBody] UpsertCommentSettingsCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.Succeeded) return BadRequest(result.Errors);
            return NoContent();
        }

        [HttpGet("contact")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [SwaggerOperation(
            Summary = "Get contact settings",
            Description = "Get contact information and social media links. Public endpoint.",
            Tags = new[] { "Settings" }
        )]
        public async Task<IActionResult> GetContact()
        {
            var result = await _mediator.Send(new GetContactSettingsQuery());
            if (!result.Succeeded) return NotFound(result.Errors);
            return Ok(result.Data);
        }

        [HttpPut("contact")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [SwaggerOperation(
            Summary = "Update contact settings",
            Description = "Update contact information, social media links, and working hours. Requires authentication.",
            Tags = new[] { "Settings" }
        )]
        public async Task<IActionResult> UpsertContact([FromBody] UpsertContactSettingsCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.Succeeded) return BadRequest(result.Errors);
            return NoContent();
        }
    }
}

