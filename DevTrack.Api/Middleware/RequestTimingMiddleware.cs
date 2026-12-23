using System.Diagnostics;

namespace DevTrack.Api.Middleware
{
    /// Measures how long each HTTP request takes and logs a warning when it exceeds the threshold.
    /// Register it early in the pipeline, so it also measures the work of the middleware that follows.
    public class RequestTimingMiddleware
    {
        /// Duration above which a request is considered slow.
        private const int SlowRequestThresholdMs = 500;

        /// The next middleware in the pipeline.
        private readonly RequestDelegate next;

        private readonly ILogger<RequestTimingMiddleware> logger;

        /// Receives the next step of the pipeline and the logger.
        public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
        {
            this.next = next;
            this.logger = logger;
        }

        /// Called by ASP.NET Core for every request: writes the X-Response-Time-Ms header and logs slow requests.
        public async Task InvokeAsync(HttpContext context)
        {
            long start = Stopwatch.GetTimestamp();

            // Runs just before the headers are sent: after next they may already be read-only
            context.Response.OnStarting(() =>
            {
                TimeSpan elapsed = Stopwatch.GetElapsedTime(start);
                context.Response.Headers["X-Response-Time-Ms"] = ((int)elapsed.TotalMilliseconds).ToString();

                return Task.CompletedTask;
            });

            await next(context);

            // The whole request is done here, body included: this is the complete duration
            TimeSpan totalElapsed = Stopwatch.GetElapsedTime(start);
            if (totalElapsed.TotalMilliseconds > SlowRequestThresholdMs)
            {
                logger.LogWarning("Slow request: {Method} {Path} took {ElapsedMs} ms",
                    context.Request.Method, context.Request.Path, (int)totalElapsed.TotalMilliseconds);
            }
        }
    }
}
