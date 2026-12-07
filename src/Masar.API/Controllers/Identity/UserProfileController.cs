using Masar.Identity.Application.Features.Identity.Commands.CreateUserProfile;
using Masar.Identity.Application.Features.Identity.Commands.UpdateUserProfile;
using Masar.Identity.Application.Features.Identity.Dtos;
using Masar.Identity.Application.Features.Identity.Queries.GetUserProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Masar.API.Controllers.Identity
{
    [Route("api/identity/profile")]
    [Authorize]
    public sealed class UserProfileController(ISender sender) : ApiController
    {
        [HttpGet]
        [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        [EndpointSummary("Retrieves the current user's profile.")]
        [EndpointDescription("Returns the profile associated with the authenticated user.")]
        [EndpointName("GetUserProfile")]
        public async Task<IActionResult> Get(CancellationToken ct)
        {
            var result = await sender.Send(new GetUserProfileQuery(), ct);

            if (!result.IsSuccess)
                return Problem(result.Errors!);

            return Ok(result.Value);
        }

        [HttpPost]
        [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        [EndpointSummary("Creates the current user's profile.")]
        [EndpointDescription("Creates a profile for the authenticated user.")]
        [EndpointName("CreateUserProfile")]
        public async Task<IActionResult> Create(
            [FromBody] CreateUserProfileCommand command,
            CancellationToken ct)
        {
            var result = await sender.Send(command, ct);

            if (!result.IsSuccess)
                return Problem(result.Errors!);

            return CreatedAtAction(
                nameof(Get),
                routeValues: null,
                value: result.Value);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        [EndpointSummary("Updates the current user's profile.")]
        [EndpointDescription("Updates the profile information of the authenticated user.")]
        [EndpointName("UpdateUserProfile")]
        public async Task<IActionResult> Update(
            [FromBody] UpdateUserProfileCommand command,
            CancellationToken ct)
        {
            var result = await sender.Send(command, ct);

            if (!result.IsSuccess)
                return Problem(result.Errors!);

            return NoContent();
        }
    }
}
