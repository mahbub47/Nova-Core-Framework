namespace NovaCoreFramework.Http;

public class HTTPRequest
{
    public string Method { get; set; } = "";
    public string Path { get; set; } = "";
    public string Version { get; set; } = "";
    public Dictionary<string, string> Headers { get; set; } = new();
    public string Body { get; set; } = "";
    public Dictionary<string, string> Query { get; set; } = new();
    public Dictionary<string, string> RouteParams {  get; set; } = new();

    public static HTTPRequest Parse(string raw)
    {
        var request = new HTTPRequest();

        var lines = raw.Split("\r\n");

        string[] requestLines = lines[0].Split(' ');
        request.Method = requestLines[0];

        string fullPath = requestLines[1];
        if (fullPath.Contains('?'))
        {
            string[] parts = fullPath.Split('?');
            request.Path = parts[0];

            foreach (var param in parts[1].Split('&'))
            {
                var kv = param.Split('=');
                if (kv.Length == 2)
                    request.Query[kv[0]] = kv[1];
            }
        }
        else
        {
            request.Path = fullPath;
        }

        request.Version = requestLines[2];

        int i = 1;
        while(i < lines.Length && lines[i] != "")
        {
            var colonIndex = lines[i].IndexOf(':');
            if(colonIndex > 0)
            {
                string key = lines[i].Substring(0, colonIndex).Trim();
                string value = lines[i].Substring(colonIndex + 1).Trim();
                request.Headers[key] = value;
            }
            i++;
        }

        i++;
        if(i < lines.Length)
        {
            request.Body = string.Join("\r\n", lines[i..]).Trim();
        }

        return request;
    }
}
