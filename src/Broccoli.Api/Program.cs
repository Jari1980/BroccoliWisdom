using Broccoli.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddOpenApi();
builder.Services.AddSingleton<WisdomService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("Frontend");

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
