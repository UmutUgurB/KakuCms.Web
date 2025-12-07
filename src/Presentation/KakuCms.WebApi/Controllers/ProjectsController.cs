using KakuCms.Application.Common;
using KakuCms.Application.Features.Projects.Commands.CreateProject;
using KakuCms.Application.Features.Projects.Commands.DeleteProject;
using KakuCms.Application.Features.Projects.Commands.UpdateProject;
using KakuCms.Application.Features.Projects.Dtos;
using KakuCms.Application.Features.Projects.Queries.GetAllProjects;
using KakuCms.Application.Features.Projects.Queries.GetProjectById;
using KakuCms.Application.Features.Projects.Queries.GetProjectBySlug;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace KakuCms.WebApi.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProjectsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<ProjectDto>), StatusCodes.Status200OK)]
        [SwaggerOperation(
            Summary = "Get all projects",
            Description = "Retrieves a paginated list of projects with optional filtering"
        )]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] bool? isPublished = null,
            [FromQuery] bool? isFeatured = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(
                new GetAllProjectsQuery(pageNumber, pageSize, isPublished, isFeatured),
                cancellationToken);

            return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [SwaggerOperation(
            Summary = "Get project by ID",
            Description = "Retrieves a specific project by its unique identifier"
        )]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetProjectByIdQuery(id), cancellationToken);
            return result.IsSuccess ? Ok(result.Data) : NotFound(result.Error);
        }

        [AllowAnonymous]
        [HttpGet("slug/{slug}")]
        [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [SwaggerOperation(
            Summary = "Get project by slug",
            Description = "Retrieves a specific project by its slug"
        )]
        public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetProjectBySlugQuery(slug), cancellationToken);
            return result.IsSuccess ? Ok(result.Data) : NotFound(result.Error);
        }

        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [SwaggerOperation(
            Summary = "Create a new project",
            Description = "Creates a new project. Requires authentication."
        )]
        public async Task<IActionResult> Create(
            [FromBody] CreateProjectCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.IsSuccess ? CreatedAtAction(nameof(GetById), new { id = result.Data }, result.Data) : BadRequest(result.Error);
        }

        [Authorize]
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [SwaggerOperation(
            Summary = "Update a project",
            Description = "Updates an existing project. Requires authentication."
        )]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateProjectCommand command,
            CancellationToken cancellationToken)
        {
            if (id != command.Id)
                return BadRequest("ID mismatch");

            var result = await _mediator.Send(command, cancellationToken);
            return result.IsSuccess ? NoContent() : BadRequest(result.Error);
        }

        [Authorize]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [SwaggerOperation(
            Summary = "Delete a project",
            Description = "Soft deletes a project. Requires authentication."
        )]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new DeleteProjectCommand(id), cancellationToken);
            return result.IsSuccess ? NoContent() : NotFound(result.Error);
        }
    }
}





