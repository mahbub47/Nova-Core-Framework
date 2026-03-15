using NovaCoreFramework.Results.ResultTypes;
using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;

namespace Service.Results;

public static class Results
{
    public static IResult Ok(object? data = null)
    {
        string body = data == null ? "" : JsonSerializer.Serialize(data);

        return new OkResult(body);
    }

    public static IResult Created(object? data = null)
    {
        string body = data == null ? "" : JsonSerializer.Serialize(data);

        return new CreatedResult(body);
    }

    public static IResult NoContent() => new NoContentResult();

    public static IResult BadRequest(string message = "Bad Request") => new BadRequestResult(message);

    public static IResult Unauthorized() => new UnauthorizedResult();

    public static IResult Forbidden() => new ForbiddenResult();

    public static IResult NotFound(string message = "Not Found") => new NotFoundResult(message);

    public static IResult ServerError(string message = "Internal Server Error") => new InternalServerErrorResult(message);

    public static IResult Json(object data, int statusCode)
    {
        string json = JsonSerializer.Serialize(data);
        return new CustomResult(statusCode, json);
    }

    public static IResult Text(string text) => new TextResult(text);

    public static IResult ValidationError(Dictionary<string, List<string>> errors)
    {
        var body = JsonSerializer.Serialize(new
        {
            message = "validation failed",
            error = errors
        });

        return new ValidationErrorResult(body);
    }
}
