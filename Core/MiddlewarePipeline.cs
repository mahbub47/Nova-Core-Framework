
namespace NovaCoreFramework.Core;

public class MiddlewarePipeline
{
    private readonly List<Func<HTTPContext, Func<HTTPContext, Task>, Task>> _middlewares = new();

    public void Add(Func<HTTPContext, Func<HTTPContext, Task>, Task> middleware)
    {
        _middlewares.Add(middleware);   
    }

    public async Task Run(HTTPContext context, Func<HTTPContext, Task> finalHandler)
    {
        Func<HTTPContext, Task> pipeline = BuildPipeline(0, finalHandler);

        await pipeline(context);
    }

    private Func<HTTPContext, Task> BuildPipeline(int index,  Func<HTTPContext, Task> finalHandler)
    {
        if (index >= _middlewares.Count)
            return finalHandler;

        var current = _middlewares[index];

        var next = BuildPipeline(index + 1, finalHandler);

        return (ctx) => current(ctx, next);
    }
}
