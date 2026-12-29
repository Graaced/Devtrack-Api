using System.Text.Json.Serialization;
using DevTrack.Api.Middleware;
using DevTrack.Api.Services;
using DevTrack.Api.Options;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Enums are read and written as text in JSON ("Open"), not as numbers (0)
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();

// One instance for the whole application: the in-memory data must survive between requests
builder.Services.AddSingleton<IProjectsService, InMemoryProjectsService>();
builder.Services.AddSingleton<ITicketsService, InMemoryTicketsService>();

// Settings are validated at startup: a wrong value stops the application immediately
builder.Services.AddOptions<DevTrackOptions>()
    .Bind(builder.Configuration.GetSection(DevTrackOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<MonitoringOptions>()
    .Bind(builder.Configuration.GetSection(MonitoringOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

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

// Shows testers which environment they are using; not exposed in Production
if (!app.Environment.IsProduction())
{
    app.MapGet("/api/info", (IOptions<DevTrackOptions> options) => new
    {
        options.Value.EnvironmentName,
        options.Value.MaxTicketsPerPage
    });
}

app.Run();
