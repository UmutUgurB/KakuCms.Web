using KakuCms.Application.Features.Posts.Commands.CreatePost;
using KakuCms.Application.Features.Posts.Commands.DeletePost;
using KakuCms.Application.Features.Posts.Commands.UpdatePost;
using KakuCms.Application.Features.Posts.Queries.GetAllPosts;
using KakuCms.Application.Features.Posts.Queries.GetPostById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace KakuCms.WebApi.Controllers
{

    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    [Produces("application/json")]
    public class PostsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PostsController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [SwaggerOperation(
            Summary = "Create new post",
            Description = "Create a new blog post with title, slug, content, and optional categories/tags.",
            Tags = new[] { "Posts" }
        )]
        public async Task<IActionResult> Create([FromBody] CreatePostCommand command)
        {
            var result = await _mediator.Send(command);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return CreatedAtAction(nameof(Create), new { id = result.Data }, result.Data);
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [SwaggerOperation(
            Summary = "Get post by ID",
            Description = "Retrieve a single post by its unique identifier. Public endpoint.",
            Tags = new[] { "Posts" }
        )]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetPostByIdQuery(id));

            if (!result.Succeeded || result.Data is null)
                return NotFound(result.Errors);

            return Ok(result.Data);
        }


        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [SwaggerOperation(
            Summary = "List all posts",
            Description = "Get paginated list of posts with optional search. Public endpoint.",
            Tags = new[] { "Posts" }
        )]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            var result = await _mediator.Send(new ListPostsQuery(page, pageSize, search));

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(result.Data);
        }


        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [SwaggerOperation(
            Summary = "Update post",
            Description = "Update an existing post. Requires authentication.",
            Tags = new[] { "Posts" }
        )]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePostCommand command)
        {
            if (id != command.Id)
                return BadRequest("Route Id ile body Id uyuşmuyor.");

            var result = await _mediator.Send(command);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return NoContent();
        }


        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [SwaggerOperation(
            Summary = "Delete post",
            Description = "Soft delete a post. The post will be marked as deleted but not removed from database. Requires authentication.",
            Tags = new[] { "Posts" }
        )]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeletePostCommand(id, "system"));

            if (!result.Succeeded)
                return NotFound(result.Errors);

            return NoContent();
        }

    }
}

