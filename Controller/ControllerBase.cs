using NovaCoreFramework.Controller.ActionResults;
using NovaCoreFramework.Controller.ActionResults.ActionResultTypes;
using NovaCoreFramework.Core;
using NovaCoreFramework.Http;
using NovaCoreFramework.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace NovaCoreFramework.Controller
{
    public abstract class ControllerBase
    {
        public HTTPContext HttpContext { get; set; } = null!;

        public HTTPRequest Request => HttpContext.Request;
        public HTTPResponse Response => HttpContext.Response;

        protected IActionResult Ok(object? data  = null) => new OkActionResult(data);

        protected IActionResult Created(object? data = null) => new CreatedActionResult(data);

        protected IActionResult CreatedAtAction(string actionName, object? data = null)
        {
            var result = new CreatedActionResult(data);
            return result;
        }

        protected IActionResult NoContent() => new NoContentActionResult();

        protected IActionResult BadRequest(object? error = null) => new BadRequestActionResult(error);

        protected IActionResult Unauthorized() => new UnauthorizedActionResult();

        protected IActionResult Forbid() => new ForbiddenActionResult();

        protected IActionResult NotFound(string message = "Not Found") => new NotFoundActionResult(message);

        protected IActionResult ServerError(string message = "Internal Server Error") => new ServerErrorActionResult(message);

        protected ValidationResult<T> Validate<T>(T? obj) => Validator.Validate(obj);

        protected IActionResult ValidationError(Dictionary<string, List<string>> errors) => new ValidationErrorActionResult(errors);

        protected T? GetServices<T>() => HttpContext.Services.GetService<T>();
    }
}
