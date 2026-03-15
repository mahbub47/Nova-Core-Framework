using NovaCoreFramework.Core;
using Service.Results;

namespace NovaCoreFramework.Routing;

public class Router
{
    private readonly List<RouteEntry> _routes = new();

    public void Register(string method, string pattern, Func<HTTPContext, IResult> handler)
    {
        _routes.Add(new RouteEntry(method, pattern, handler));
    }

    public IResult Handle(HTTPContext context)
    {
        string method = context.Request.Method;
        string path = context.Request.Path;

        foreach (var route in _routes)
        {
            try
            {
                if (!route.Method.Equals(method, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (RouteMatcher.TryMatch(route.Pattern, path, out var routeParams))
                {
                    context.Request.RouteParams = routeParams;

                    return route.Handler(context);
                }
                else
                {
                    continue;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error on route {route.Pattern}: {ex.Message}");
            }
        }
        return new NotFound();
    }

}

public class NotFound : IResult
{
    public int StatusCode => 404;

    public string StatusText => "Not Found";

    public string Body => """{"error": "Not Found"}""";

    public string ContentType => "application/json";
}