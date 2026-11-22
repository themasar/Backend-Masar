using FluentValidation;
using Masar.SharedKernel.Results;
using Masar.SharedKernel.Results.Abstraction;
using MediatR;

namespace Masar.Identity.Application.Common.Behaviours
{
    public sealed class ValidationBehaviour<TRequest, TResponse>(
    IValidator<TRequest>? validator = null)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : IResult
    {
        private readonly IValidator<TRequest>? _validator = validator;

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken ct)
        {
            if (_validator is null)
            {
                return await next(ct);
            }

            var validationResult = await _validator.ValidateAsync(request, ct);

            if (validationResult.IsValid)
            {
                return await next(ct);
            }

            var errors = validationResult.Errors
                .ConvertAll(error => Error.Validation(
                    code: error.PropertyName,
                    description: error.ErrorMessage));

            return (dynamic)errors;
        }
    }
}
