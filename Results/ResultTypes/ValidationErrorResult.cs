using Service.Results;

namespace NovaCoreFramework.Results.ResultTypes;

public class ValidationErrorResult : IResult
{
    private readonly string _body;

    public ValidationErrorResult(string body) => _body = body;
    public int StatusCode => 422;

    public string StatusText => "Unproccessable Entity";

    public string Body => _body;

    public string ContentType => "application/json";
}
