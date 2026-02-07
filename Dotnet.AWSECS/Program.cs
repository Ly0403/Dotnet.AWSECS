using Dotnet.AWSECS;
using Microsoft.AspNetCore.Mvc;
using Refit;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services
    .AddRefitClient<IBaseApi>()
    .ConfigureHttpClient(cfg => cfg.BaseAddress=new Uri("https://jsonplaceholder.typicode.com/"));

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/posts", async (IBaseApi api) =>
{
    var result = await api.GetPostsAsync();

    return Results.Ok(result);
});

app.MapGet("/posts/{id}", async (
    int id,
    [FromServices] IBaseApi api) =>
{
    var result = await api.GetPostByIdAsync(id);

    return Results.Ok(result);
});

app.Run();