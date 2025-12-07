using KakuCms.Application.Features.Tags.Commands.CreateTag;
using KakuCms.Application.Features.Tags.Commands.DeleteTag;
using KakuCms.Application.Features.Tags.Commands.UpdateTag;
using KakuCms.Application.Features.Tags.Queries.GetTagById;
using KakuCms.Application.Features.Tags.Queries.ListTag;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KakuCms.WebApi.Controllers
{
    [ApiVersion("1.0")]
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class TagsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TagsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new ListTagsQuery());
            if (!result.Succeeded) return BadRequest(result.Errors);
            return Ok(result.Data);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetTagByIdQuery(id));
            if (!result.Succeeded || result.Data is null) return NotFound(result.Errors);
            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTagCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.Succeeded) return BadRequest(result.Errors);

            return CreatedAtAction(nameof(GetById), new { id = result.Data }, result.Data);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateTagCommand command)
        {
            if (id != command.Id) return BadRequest("Route Id ile body Id uyuşmuyor.");

            var result = await _mediator.Send(command);
            if (!result.Succeeded) return BadRequest(result.Errors);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteTagCommand(id, "system"));
            if (!result.Succeeded) return NotFound(result.Errors);

            return NoContent();
        }
    }
}
