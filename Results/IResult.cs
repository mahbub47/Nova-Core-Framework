
namespace Service.Results;

public interface IResult
{
    int StatusCode { get; }
    string StatusText { get; }
    string Body { get; }
    string ContentType { get; }
}
