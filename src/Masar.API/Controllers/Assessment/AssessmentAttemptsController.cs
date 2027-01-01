using Masar.Assessment.Application.AssessmentAttempts.Commands.CreateAssessmentAttempt;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Masar.API.Controllers.Assessment
{
    [Route("api/assessments/attempts")]
    [Authorize]
    public sealed class AssessmentAttemptsController(ISender sender) : ApiController
    {
        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        [EndpointSummary("Creates a new assessment attempt.")]
        [EndpointDescription("Saves the authenticated user's assessment answers and analysis result.")]
        [EndpointName("CreateAssessmentAttempt")]
        public async Task<IActionResult> Create(
            [FromBody] CreateAssessmentAttemptCommand command,
            CancellationToken ct)
        {
            var result = await sender.Send(command, ct);

            if (!result.IsSuccess)
                return Problem(result.Errors!);

            return StatusCode(
                StatusCodes.Status201Created,
                result.Value);
        }
    }
}
