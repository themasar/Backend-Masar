using Masar.Identity.Application.Common.Interfaces;
using Masar.SharedKernel.Abstractions.Interfaces;
using MediatR.Pipeline;
using Microsoft.Extensions.Logging;

namespace Masar.Identity.Application.Common.Behaviours
{
    public sealed class LoggingBehaviour<TRequest>(
    ILogger<TRequest> logger,
    IUser user)
    : IRequestPreProcessor<TRequest>
    where TRequest : notnull
    {
        private readonly ILogger _logger = logger;
        private readonly IUser _user = user;

        public Task Process(TRequest request, CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;
            var userId = _user.Id?.ToString() ?? string.Empty;

            _logger.LogInformation(
                "Request: {Name} {@UserId} {@Request}",
                requestName,
                userId,
                request);

            return Task.CompletedTask;
        }
    }
}
