using Service.Results;

namespace NovaCoreFramework.Results.ResultTypes;

public class NoContentResult : IResult
{
    public int StatusCode => 204;
    public string StatusText => "No Content";
    public string Body => "";
    public string ContentType => "application/json";
}
