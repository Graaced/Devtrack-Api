using System.Text.Json.Serialization;
using DevTrack.Api.Middleware;
using DevTrack.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Enums are read and written as text in JSON ("Open"), not as numbers (0)
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();

// One instance for the whole application: the in-memory data must survive between requests
builder.Services.AddSingleton<IProjectsService, InMemoryProjectsService>();
builder.Services.AddSingleton<ITicketsService, InMemoryTicketsService>();

var app = builder.Build();

// First in the pipeline: measures the time of everything that follows
app.UseMiddleware<RequestTimingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
