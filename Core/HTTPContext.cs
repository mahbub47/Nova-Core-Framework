using NovaCoreFramework.DependencyInjection;
using NovaCoreFramework.Http;

namespace NovaCoreFramework.Core;

public class HTTPContext
{
    public HTTPRequest Request { get; set; }
    public HTTPResponse Response { get; set; }
    public Dictionary<string, object> Items { get; set; } = new();
    public ConnectionInfo Connection { get; set; }

    public ScopedContainer Services { get; set; }

    public HTTPContext(HTTPRequest request, HTTPResponse response, ConnectionInfo connectionInfo, ScopedContainer services)
    {
        Request = request; Response = response; Connection = connectionInfo; Services = services;
    }
}