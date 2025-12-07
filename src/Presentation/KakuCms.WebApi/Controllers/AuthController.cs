using KakuCms.Application.Features.Auth.Commands.Register;
using KakuCms.Application.Features.Auth.Queries.Login;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace KakuCms.WebApi.Controllers
{
    
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [SwaggerOperation(
            Summary = "User login",
            Description = "Authenticate user with username and password. Returns JWT token for subsequent requests.",
            Tags = new[] { "Authentication" }
        )]
        public async Task<IActionResult> Login(
            [FromBody] LoginQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);

            if (!result.Succeeded)
                return Unauthorized(result.Errors);

            return Ok(result.Data);
        }

        
        [HttpPost("register")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [SwaggerOperation(
            Summary = "Register new user",
            Description = "Create a new user account. Email and username must be unique.",
            Tags = new[] { "Authentication" }
        )]
        public async Task<IActionResult> Register(
            [FromBody] RegisterCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Created(string.Empty, new { id = result.Data });
        }
    }
}
