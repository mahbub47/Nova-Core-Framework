using Service.Results;

namespace NovaCoreFramework.Results.ResultTypes;

public class CustomResult : IResult
{
    private readonly int _statusCode;
    private readonly string _body;

    public CustomResult(int statusCode, string body)
    {
        _statusCode = statusCode;
        _body = body;
    }

    public int StatusCode => _statusCode;

    public string StatusText => "Custom";

    public string Body => _body;

    public string ContentType => "application/json";
}
