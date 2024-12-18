using EM.Services.Attributes;
using EM.Services.Helpers;
using EM.Services.Security;
using EM.Utilities.Extensions;
using Microsoft.Owin.Security.OAuth;
using Datadog.Trace.Annotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Configuration;
using System.Linq;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Dependencies;
using System.Web.Http.Dispatcher;

namespace EM.Services
{
    /// <summary>
    /// WebApi 2.1 main configuration
    /// </summary>
    public static class WebApiConfig
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext(typeof(WebApiConfig));

        /// <summary>
        /// Initializer
        /// </summary>
        /// <param name="config">Your HTTP environment</param>
        /// <param name="resolver">SimpleInjector Container</param>
        [Trace]
        public static void Register(HttpConfiguration config, IDependencyResolver resolver)
        {
            log.Information("WebAPI starting initialization...");

            // Web API routes
            config.MapHttpAttributeRoutes();

            // setup IOC
            config.DependencyResolver = resolver;
            config.Services.Replace(typeof(IHttpControllerSelector), new HttpNotFoundAwareDefaultHttpControllerSelector(config));
            config.Services.Replace(typeof(IHttpActionSelector), new HttpNotFoundAwareControllerActionSelector());

            // use only bearer tokens!
            config.SuppressDefaultHostAuthentication();
            config.Filters.Add(new HostAuthenticationFilter(OAuthDefaults.AuthenticationType));

            // force authentication check on all actions unless [AllowAnonymous] is used
            config.Filters.Add(new BaseAuthenticationFilter());
            // force anti forgery token check on all actions unless [AllowAnonymous] is used
            config.Filters.Add(new ValidateAntiForgeryTokenAttribute());
            // tack on extra security related HTTP headers on all responses
            config.Filters.Add(new SecurityResponseHeadersFilter());

            // this will log all unhandled exceptions (does not handle them though)
            config.Filters.Add(new ExceptionLoggingFilter());

            // this will log model errors (before passing the models to the controller)
            config.Filters.Add(new ModelErrorLoggingFilter());

            // this will enrich all logs within a request with session values 
            config.Filters.Add(new LoggingActionFilter());

            // this will convert mapping exceptions into 400 BadRequest with empty result.
            config.Filters.Add(new MappingExceptionFilterAttribute());

            // this will convert validation exceptions into 400 BadRequest with ISaveResult
            config.Filters.Add(new ValidationExceptionFilterAttribute());

            // this will convert user defined oracle exceptions into 400 BadRequest with SaveResult
            config.Filters.Add(new OracleExceptionFilterAttribute());

            // this will change HttpStatusCode to 400 for unsuccessful SaveResult.
            // TODO uncomment after testing!
            //config.Filters.Add(new SaveResultErrorHandlerFilter());

            // this will convert dates passed through url to utc
            config.ParameterBindingRules.Add(typeof(DateTime), des => new DateTimeParameterBinding(des));
            config.ParameterBindingRules.Add(typeof(DateTime?), des => new DateTimeParameterBinding(des));
            // this will return stuff from controllers in JSON format
            var jsonFormatter = config.Formatters.OfType<JsonMediaTypeFormatter>().First();
            jsonFormatter.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            jsonFormatter.SerializerSettings.DateFormatHandling = DateFormatHandling.IsoDateFormat;
            jsonFormatter.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
            jsonFormatter.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
            jsonFormatter.SerializerSettings.Converters.Add(new HackyTimezoneConverter());
            jsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/html"));
            jsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("application/csp-report"));

            // Enable/Disable public API list from web.config
            if (ConfigurationManager.AppSettings["EnableSwagger"].ToBool())
            {
                SwaggerConfig.Register(config);
            }

            config.Routes.MapHttpRoute(
                name: "Error404",
                routeTemplate: "{*url}",
                defaults: new { controller = "Error", action = "Handle404" }
            );

            log.Information("WebAPI initialization complete");
        }
    }
}