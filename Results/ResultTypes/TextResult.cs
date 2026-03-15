using Service.Results;

namespace NovaCoreFramework.Results.ResultTypes;

public class TextResult: IResult
{
    private readonly string _text;

    public TextResult(string text) => _text = text;

    public int StatusCode => 200;

    public string StatusText => "Ok";

    public string Body => _text;

    public string ContentType => "application/json";
}