using Service.Results;

namespace NovaCoreFramework.Results.ResultTypes;

public class UnauthorizedResult : IResult
{
    public int StatusCode => 401;
    public string StatusText => "Unauthorized";
    public string Body => """{"error": "Unauthorized"}""";
    public string ContentType => "application/json";
}
