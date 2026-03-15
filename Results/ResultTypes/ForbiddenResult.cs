using Service.Results;

namespace NovaCoreFramework.Results.ResultTypes;

public class ForbiddenResult : IResult
{
    public int StatusCode => 403;
    public string StatusText => "Forbidden";
    public string Body => """{"error": "Forbidden"}""";
    public string ContentType => "application/json";
}
