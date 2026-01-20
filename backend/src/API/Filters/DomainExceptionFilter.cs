using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Reservas.Domain.Exceptions;

namespace Reservas.Api.Filters;

public sealed class DomainExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is DomainException ex)
        {
            context.Result = new BadRequestObjectResult(new
            {
                error = ex.Message
            });

            context.ExceptionHandled = true;
        }
    }
}
