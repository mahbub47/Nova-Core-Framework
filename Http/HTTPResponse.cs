using System.Text;

namespace NovaCoreFramework.Http;

public class HTTPResponse
{
    public int StatusCode { get; set; } = 200;
    public string StatusText { get; set; } = "OK";
    public string ContentType { get; set; } = "application/json";
    public string Body { get; set; } = "";
    public Dictionary<string, string> Headers { get; set; } = new();

    public byte[] ToBytes()
    {
        var response = new StringBuilder();

        response.Append($"HTTP/1.1 {StatusCode} {StatusText}\r\n");

        response.Append($"Content-Type: {ContentType}\r\n");
        response.Append($"Content-Length: " +
            $"{Encoding.UTF8.GetByteCount(Body)}\r\n");
        response.Append($"Server: CustomKestrel\r\n");
        response.Append($"Date: {DateTime.UtcNow:R}\r\n");

        foreach (var header in Headers)
        {
            response.Append(
                $"{header.Key}: {header.Value}\r\n");
        }

        response.Append("\r\n");

        response.Append(Body);

        return Encoding.UTF8.GetBytes(response.ToString());
    }
}