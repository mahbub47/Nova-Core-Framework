using Service.Results;

namespace NovaCoreFramework.Results.ResultTypes;

public class NotFoundResult : IResult
{
    private readonly string _message;

    public NotFoundResult(string message = "Not Found") => _message = message;
    public int StatusCode => 404;
    public string StatusText => "Not Foundd";
    public string Body => $"{{\"error\":\"{_message}\"}}";
    public string ContentType => "application/json";
}
