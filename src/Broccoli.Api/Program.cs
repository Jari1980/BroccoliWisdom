using Broccoli.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddOpenApi();
builder.Services.AddSingleton<WisdomService>();

var app = builder.Build();

// OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// GET: Return current wisdom
app.MapGet("/api/wisdom", (WisdomService wisdomService) =>
{
    return Results.Ok(wisdomService.GetCurrentWisdom());
})
.WithName("GetCurrentWisdom");

// POST: Generate next wisdom
app.MapPost("/api/wisdom/next", (WisdomService wisdomService) =>
{
    return Results.Ok(wisdomService.SetNextWisdom());
})
.WithName("GetNextWisdom");

app.Run();
