using KakuCms.Application.Features.Categories.Commands.CreateCategory;
using KakuCms.Application.Features.Categories.Commands.DeleteCategory;
using KakuCms.Application.Features.Categories.Commands.UpdateCategory;
using KakuCms.Application.Features.Categories.Queries.GetAllCategories;
using KakuCms.Application.Features.Categories.Queries.GetCategoryById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace KakuCms.WebApi.Controllers
{

    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    [Produces("application/json")]
    public class CategoriesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoriesController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet("tree")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [SwaggerOperation(
            Summary = "Get category tree",
            Description = "Get all categories in hierarchical tree structure. Public endpoint.",
            Tags = new[] { "Categories" }
        )]
        public async Task<IActionResult> GetTree()
        {
            var result = await _mediator.Send(new GetCategoryTreeQuery());
            if (!result.Succeeded) return BadRequest(result.Errors);
            return Ok(result.Data);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [SwaggerOperation(
            Summary = "Get category by ID",
            Description = "Retrieve a single category. Public endpoint.",
            Tags = new[] { "Categories" }
        )]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetCategoryByIdQuery(id));
            if (!result.Succeeded || result.Data is null) return NotFound(result.Errors);
            return Ok(result.Data);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [SwaggerOperation(
            Summary = "Create category",
            Description = "Create a new category. Supports parent category for hierarchy. Requires authentication.",
            Tags = new[] { "Categories" }
        )]
        public async Task<IActionResult> Create(CreateCategoryCommand command)
        {
            var result = await _mediator.Send(command);
            if (!result.Succeeded) return BadRequest(result.Errors);
            return CreatedAtAction(nameof(GetById), new { id = result.Data }, result.Data);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateCategoryCommand command)
        {
            if (id != command.Id) return BadRequest("Id uyuşmuyor.");
            var result = await _mediator.Send(command);
            if (!result.Succeeded) return BadRequest(result.Errors);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteCategoryCommand(id, "system"));
            if (!result.Succeeded) return NotFound(result.Errors);
            return NoContent();
        }
    }
}
