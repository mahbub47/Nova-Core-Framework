using Service.Results;

namespace NovaCoreFramework.Results.ResultTypes;

public class CreatedResult : IResult
{
    private readonly string _body;

    public CreatedResult(string body) => _body = body;

    public int StatusCode => 201;
    public string StatusText => "Created";
    public string Body => _body;
    public string ContentType => "application/json";
}
