using Service.Results;

namespace NovaCoreFramework.Results.ResultTypes;

public class InternalServerErrorResult : IResult
{
    private readonly string _message;

    public InternalServerErrorResult(string message = "Internal server error") => _message = message;
    public int StatusCode => 500;
    public string StatusText => "Internal Server Error";
    public string Body => $"{{\"error\":\"{_message}\"}}";
    public string ContentType => "application/json";
}
