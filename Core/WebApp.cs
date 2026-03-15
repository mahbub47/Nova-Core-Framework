using NovaCoreFramework.Controller;
using NovaCoreFramework.DependencyInjection;
using NovaCoreFramework.Http;
using NovaCoreFramework.Routing;
using Service.Results;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Reflection;
using System.Text;

namespace NovaCoreFramework.Core;

public class WebApp
{
    private readonly TcpListener _listener;
    private readonly Router _router;
    private readonly MiddlewarePipeline _pipelines;
    private readonly ControllerRegistry _registry;
    public ServiceContainer Services { get; }

    public WebApp(int port)
    {
        _listener = new TcpListener(IPAddress.Any, port);
        _router = new Router();
        _pipelines = new MiddlewarePipeline();
        Services = new ServiceContainer();

        _registry = new ControllerRegistry(_router);
    }

    public void Get(string path, Func<HTTPContext, IResult> handler)
    {
        _router.Register("GET", path, handler);
    }

    public void Post(string path, Func<HTTPContext, IResult> handler)
    {
        _router.Register("POST", path, handler);
    }

    public void Put(string path, Func<HTTPContext, IResult> handler)
    {
        _router.Register("PUT", path, handler);
    }

    public void Delete(string path, Func<HTTPContext, IResult> handler)
    {
        _router.Register("DELETE", path, handler);
    }


    public void Use(Func<HTTPContext, Func<HTTPContext, Task>, Task> middleware)
    {
        _pipelines.Add(middleware);
    }

    public void MapControllers()
    {
        var assembly = Assembly.GetEntryAssembly()!;

        _registry.RegisterControllers(assembly);
    }

    public async Task Run()
    {
        Services.BuildSingletons();

        _listener.Start();
        Console.WriteLine(
            "╔════════════════════════════════════╗");
        Console.WriteLine(
            "║       NovaCoreFramework            ║");
        Console.WriteLine(
            "║  Running → http://localhost:5000   ║");
        Console.WriteLine(
            "║  Press Ctrl+C to stop              ║");
        Console.WriteLine(
            "╚════════════════════════════════════╝\n");

        while (true)
        {
            TcpClient client = await _listener.AcceptTcpClientAsync();

            _ = Task.Run(() => HandleClientAsync(client));
        }
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        try
        {
            NetworkStream stream = client.GetStream();
            var buffer = new byte[4096];
            var byteRead = 0;

            while (byteRead == 0)
            {
                if (stream.DataAvailable)
                    byteRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                else
                    await Task.Delay(10);
            }

            var rawRequest = Encoding.UTF8.GetString(buffer, 0, byteRead);

            var request = HTTPRequest.Parse(rawRequest);

            var connection = new ConnectionInfo
            {
                RemoteIpAddress = client.Client.RemoteEndPoint?.ToString()?.Split(':')[0] ?? "Unknown",
                RemotePort = int.Parse(client.Client.RemoteEndPoint?.ToString()?.Split(':')[1] ?? "0"),
                LocalIpAddress = client.Client.LocalEndPoint?.ToString()?.Split(':')[0] ?? "Unknown",
                LocalPort = int.Parse(client.Client.LocalEndPoint?.ToString()?.Split(':')[1] ?? "0")
            };

            ScopedContainer scopedServices = Services.CreateScope();

            HTTPContext context = new HTTPContext
                (
                    request,
                    new HTTPResponse(),
                    connection,
                    scopedServices
                );

            await _pipelines.Run(context, async (ctx) =>
            {
                IResult result = _router.Handle(ctx);
                ctx.Response.Body = result.Body;
                ctx.Response.StatusCode = result.StatusCode;
                ctx.Response.StatusText = result.StatusText;
                ctx.Response.ContentType = result.ContentType;

                await Task.CompletedTask;
            });

            byte[] responseBytes = context.Response.ToBytes();
            await stream.WriteAsync(responseBytes);
            await stream.FlushAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            client.Close();
        }
    }
}