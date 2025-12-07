using KakuCms.Application.Features.Pages.Commands.CreatePage;
using KakuCms.Application.Features.Pages.Commands.UpdatePage;
using KakuCms.Application.Features.Pages.Commands.DeletePage;
using KakuCms.Application.Features.Pages.Commands.PublishPage;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KakuCms.Application.Features.Pages.Queries.GetById;
using KakuCms.Application.Features.Pages.Queries.GetBySlug;
using KakuCms.Application.Features.Pages.Queries.PageList;

namespace KakuCms.WebApi.Controllers
{
    [ApiVersion("1.0")]
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class PagesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PagesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new ListPagesQuery());
            if (!result.Succeeded) return BadRequest(result.Errors);
            return Ok(result.Data);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous] 
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetPageByIdQuery(id));
            if (!result.Succeeded || result.Data is null) return NotFound(result.Errors);
            return Ok(result.Data);
        }

        [HttpGet("by-slug/{slug}")]
        [AllowAnonymous] 
        public async Task<IActionResult> GetBySlug(string slug)
        {
            var result = await _mediator.Send(new GetPageBySlugQuery(slug));
            if (!result.Succeeded || result.Data is null) return NotFound(result.Errors);
            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePageCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.Succeeded) return BadRequest(result.Errors);

            return CreatedAtAction(nameof(GetById), new { id = result.Data }, result.Data);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdatePageCommand command)
        {
            if (id != command.Id) return BadRequest("Route Id ile body Id uyuşmuyor.");

            var result = await _mediator.Send(command);
            if (!result.Succeeded) return BadRequest(result.Errors);

            return NoContent();
        }

        [HttpPost("{id:guid}/publish")]
        public async Task<IActionResult> Publish(Guid id)
        {
            var result = await _mediator.Send(new PublishPageCommand(id));
            if (!result.Succeeded) return BadRequest(result.Errors);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeletePageCommand(id, "system"));
            if (!result.Succeeded) return NotFound(result.Errors);
            return NoContent();
        }
    }
}
