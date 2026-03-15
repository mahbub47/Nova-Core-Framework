using Service.Results;

namespace NovaCoreFramework.Results.ResultTypes;

public class BadRequestResult : IResult
{
    private readonly string _message;

    public BadRequestResult(string message) => _message = message;
    public int StatusCode => 400;
    public string StatusText => "Bad Request";
    public string Body => $"{{\"error\":\"{_message}\"}}";
    public string ContentType => "application/json";
}
