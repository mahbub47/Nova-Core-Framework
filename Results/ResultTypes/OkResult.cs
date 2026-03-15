using Service.Results;

namespace NovaCoreFramework.Results.ResultTypes;

public class OkResult : IResult
{
    private readonly string _body;

    public OkResult(string body) => _body = body;

    public int StatusCode => 200;
    public string StatusText => "Ok";
    public string Body => _body;
    public string ContentType => "application/json";
}
