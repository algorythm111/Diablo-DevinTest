using System;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;
using AutoMapper;
using Datadog.Trace.Annotations;


namespace EM.Services.Attributes
{
    /// <summary>
    /// Handles specific AutoMapper mapping exceptions during API calls by returning a BadRequest (400) response.
    /// This filter only handles mapping errors that occur when trying to map from DTOs to business objects.
    /// </summary>
    /// <remarks>
    /// This filter catches potential AutoMapper mapping exceptions and returns a 400 Bad Request response 
    /// if the source type originates from the "EM.DTO" assembly, indicating an issue with the DTO to business object mapping.
    /// This happens when the client app calls the API with garbage or invalid data.
    /// </remarks>
    public class MappingExceptionFilterAttribute : ExceptionFilterAttribute
    {
        private static readonly Serilog.ILogger Logger = Serilog.Log.ForContext<MappingExceptionFilterAttribute>();

        [Trace]
        public override void OnException(HttpActionExecutedContext context)
        {
            if (context.Exception is AutoMapperMappingException e)
            {
                try
                {
                    // We only handle mapping from DTO to business objects.
                    if (e.Context.InitialSourceType.Assembly.FullName.StartsWith("EM.DTO"))
                    {
                        context.Response = context.Request.CreateResponse(HttpStatusCode.BadRequest);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error(ex, "Failed to log a mapping error");
                }
            }

            // Let other exception filters handle non-mapping exceptions.
            base.OnException(context);
        }
    }
}