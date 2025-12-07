using KakuCms.Application.Features.Sliders.Commands.AddSliderItem;
using KakuCms.Application.Features.Sliders.Commands.CreateSlider;
using KakuCms.Application.Features.Sliders.Commands.DeleteSlider;
using KakuCms.Application.Features.Sliders.Commands.UpdateSlider;
using KakuCms.Application.Features.Sliders.Queries.GetSliderById;
using KakuCms.Application.Features.Sliders.Queries.ListSliders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KakuCms.WebApi.Controllers
{
    [ApiVersion("1.0")]
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class SlidersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SlidersController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new ListSlidersQuery());
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(result.Data);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetSliderByIdQuery(id));
            if (!result.Succeeded || result.Data is null)
                return NotFound(result.Errors);

            return Ok(result.Data);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSliderCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return CreatedAtAction(nameof(GetById), new { id = result.Data }, result.Data);
        }

  
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSliderCommand command)
        {
            if (id != command.Id)
                return BadRequest("Route Id ile body Id uyuşmuyor.");

            var result = await _mediator.Send(command);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return NoContent();
        }

        [HttpPost("{id:guid}/items")]
        public async Task<IActionResult> AddItem(Guid id, [FromBody] AddSliderItemCommand command)
        {
            if (id != command.SliderId)
                return BadRequest("Route Id ile body SliderId uyuşmuyor.");

            var result = await _mediator.Send(command);
            if (!result.Succeeded)
                return BadRequest(result.Errors);


            return Ok(result.Data);
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteSliderCommand(id, "system"));
            if (!result.Succeeded)
                return NotFound(result.Errors);

            return NoContent();
        }
    }
}
