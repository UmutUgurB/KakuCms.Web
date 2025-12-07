using KakuCms.Application.Common;
using KakuCms.Application.Features.Comments.Commands.ApproveComment;
using KakuCms.Application.Features.Comments.Commands.CreateComment;
using KakuCms.Application.Features.Comments.Commands.DeleteComment;
using KakuCms.Application.Features.Comments.Dtos;
using KakuCms.Application.Features.Comments.Queries.GetAllComments;
using KakuCms.Application.Features.Comments.Queries.GetCommentsByPageId;
using KakuCms.Application.Features.Comments.Queries.GetCommentsByPostId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace KakuCms.WebApi.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CommentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<CommentDto>), StatusCodes.Status200OK)]
        [SwaggerOperation(
            Summary = "Get all comments",
            Description = "Retrieves a paginated list of comments with optional filtering. Requires authentication."
        )]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] bool? isApproved = null,
            [FromQuery] Guid? postId = null,
            [FromQuery] Guid? pageId = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(
                new GetAllCommentsQuery(pageNumber, pageSize, isApproved, postId, pageId),
                cancellationToken);

            return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
        }

        [AllowAnonymous]
        [HttpGet("post/{postId}")]
        [ProducesResponseType(typeof(List<CommentDto>), StatusCodes.Status200OK)]
        [SwaggerOperation(
            Summary = "Get comments by post ID",
            Description = "Retrieves all approved comments for a specific post"
        )]
        public async Task<IActionResult> GetByPostId(
            Guid postId,
            [FromQuery] bool onlyApproved = true,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(
                new GetCommentsByPostIdQuery(postId, onlyApproved),
                cancellationToken);

            return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
        }

        [AllowAnonymous]
        [HttpGet("page/{pageId}")]
        [ProducesResponseType(typeof(List<CommentDto>), StatusCodes.Status200OK)]
        [SwaggerOperation(
            Summary = "Get comments by page ID",
            Description = "Retrieves all approved comments for a specific page"
        )]
        public async Task<IActionResult> GetByPageId(
            Guid pageId,
            [FromQuery] bool onlyApproved = true,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(
                new GetCommentsByPageIdQuery(pageId, onlyApproved),
                cancellationToken);

            return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
        }

        [AllowAnonymous]
        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [SwaggerOperation(
            Summary = "Create a new comment",
            Description = "Creates a new comment. May require approval based on settings."
        )]
        public async Task<IActionResult> Create(
            [FromBody] CreateCommentCommand command,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(command.IpAddress))
                command = command with { IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() };

            if (string.IsNullOrEmpty(command.UserAgent))
                command = command with { UserAgent = Request.Headers["User-Agent"].ToString() };

            var result = await _mediator.Send(command, cancellationToken);
            return result.IsSuccess ? CreatedAtAction(nameof(GetAll), new { id = result.Data }, result.Data) : BadRequest(result.Error);
        }

        [Authorize]
        [HttpPost("{id}/approve")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [SwaggerOperation(
            Summary = "Approve a comment",
            Description = "Approves a pending comment. Requires authentication."
        )]
        public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ApproveCommentCommand(id), cancellationToken);
            return result.IsSuccess ? NoContent() : NotFound(result.Error);
        }

        [Authorize]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [SwaggerOperation(
            Summary = "Delete a comment",
            Description = "Soft deletes a comment. Requires authentication."
        )]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteCommentCommand(id), cancellationToken);
            return result.IsSuccess ? NoContent() : NotFound(result.Error);
        }
    }
}





