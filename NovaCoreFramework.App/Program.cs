using NovaCoreFramework.Binding;
using NovaCoreFramework.Core;
using NovaCoreFramework.NovaCoreFramework.App.Dtos;
using NovaCoreFramework.NovaCoreFramework.App.Models;
using NovaCoreFramework.NovaCoreFramework.App.Services;
using Service.Results;
using System.Text.Json;

var app = new WebApp(5000);

app.Services.AddSingleton<IUserService, UserService>();

app.Use(async(ctx, next) =>
{
    Console.WriteLine($"{ctx.Request.Method} : {ctx.Request.Path}" );
    await next(ctx);
    Console.WriteLine($"{ctx.Response.StatusCode}: {ctx.Response.StatusText}");
});

app.Use(async (ctx, next) =>
{
    var start = DateTime.UtcNow;

    await next(ctx);

    var ms = (DateTime.UtcNow - start).TotalMilliseconds;
    Console.WriteLine($" Took: {ms:F2} miliseconds");
});

app.Use(async (ctx, next) =>
{
    try
    {
        await next(ctx);
    }
    catch(Exception ex)
    {
        var error = Results.ServerError(ex.Message);
        ctx.Response.StatusCode = error.StatusCode;
        ctx.Response.ContentType = error.ContentType;
        ctx.Response.StatusText = error.StatusText;
        ctx.Response.Body = error.Body;
    }
});

app.Get("/api/health", (ctx) =>
{
    return Results.Ok(new { status = "Healthy" });
});

app.MapControllers();

await app.Run();
