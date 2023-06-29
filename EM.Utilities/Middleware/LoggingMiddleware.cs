using System;
using System.Diagnostics;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.Owin;
using Serilog.Context;

namespace EM.Utilities.Middleware
{
    /// <summary>
    /// Wraps request processing in a Serilog context.
    /// </summary>
    /// <remarks>
    /// The middleware is called before authentication, so the logs sent during authentication will also be wrapped in this context.
    /// </remarks>
    public class LoggingMiddleware : OwinMiddleware
    {
        private readonly Serilog.ILogger _log = Serilog.Log.ForContext<LoggingMiddleware>();
        private readonly OwinMiddleware _next;

        /// <inheritdoc />
        public LoggingMiddleware(OwinMiddleware next) : base(next)
        {
            _next = next;
        }

        /// <inheritdoc />
        public override async Task Invoke(IOwinContext context)
        {
            var request = context?.Request;
            var userAgent = request?.Headers?["User-Agent"];
            var userIdentity = request?.User?.Identity;
            var suid = (userIdentity as ClaimsIdentity)?.FindFirstValue("SUID");

            var logContext = new
            {
                Uri = request?.Uri,
                HttpMethod = request?.Method,
                Suid = suid,
                UserId = userIdentity?.GetUserId(),
                AuthenticationType = userIdentity?.AuthenticationType,
                RequestGuid = Guid.NewGuid().ToString("D"),
                UserAgent = userAgent
            };

            using (LogContext.PushProperty("OwinContext", logContext, true))
            {
                var stopwatch = Stopwatch.StartNew();
                try
                {
                    await _next.Invoke(context);
                }
                finally
                {
                    var response = context?.Response;
                    _log.ForContext("ResponseContentType", response?.ContentType)
                        .Debug("{HttpMethod:l} {AbsolutePath:l} completed with status {StatusCodeInt} {ReasonPhrase} in {ElapsedMilliseconds} ms",
                            request?.Method, request?.Uri?.AbsolutePath, response?.StatusCode, response?.ReasonPhrase, stopwatch.ElapsedMilliseconds);
                }
            }
        }
    }
}