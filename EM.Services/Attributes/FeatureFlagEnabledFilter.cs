using System;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using EM.Services.Helpers;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using System.Net;
using Datadog.Trace.Annotations;
using EM.Entities.Repositories;
using Serilog;


namespace EM.Services.Attributes
{
    public class FeatureFlagEnabledFilter : ActionFilterAttribute
    {
        public FeatureCode _featurecode { get; }
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<FeatureFlagEnabledFilter>();

        public FeatureFlagEnabledFilter(FeatureCode featurecode)
        {
            _featurecode = featurecode;
        }

        /// <summary>
        /// The filter is to check whether the feature flag is enabled to trigger the controller action.
        /// </summary>
        [Trace]
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            try
            {
                var serviceProvider = actionContext.Request.GetDependencyScope().GetService(typeof(IFeatureRepository)) as IFeatureRepository;
                if (serviceProvider != null)
                {
                    var request = actionContext?.Request;
                    var sessionValues = request?.LoadSessionValues().StripPii();
                    var companyid = (decimal)sessionValues?.CompanyID;
                    bool enabled = serviceProvider.IsFeatureEnabled(_featurecode, companyid).Enabled;

                    if (!enabled)
                    {
                        actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"This operation is not allowed as the {_featurecode} feature flag is disabled.");
                        return;
                    }
                }
                else {
                    // If the service cannot be resolved, return a server error
                    actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Service not available.");
                    return;
                }
                base.OnActionExecuting(actionContext);
            }
            catch (Exception ex)
            {
                // Handle exceptions from the API request
                log.Error(ex, "Error occured in processing the request");
                actionContext.Response = actionContext.Request.CreateErrorResponse(HttpStatusCode.InternalServerError, $"Error occured in processing the request.");
                return;
            }
        }
    }
}