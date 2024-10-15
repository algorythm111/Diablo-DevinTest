using System;
using System.Web.Http;
using System.Web.Http.Controllers;
using Datadog.Trace.Annotations;

namespace EM.Services.Helpers
{
    /// <summary>
    /// 
    /// </summary>
    public class HttpNotFoundAwareControllerActionSelector : ApiControllerActionSelector
    {
        /// <summary>
        /// 
        /// </summary>
        public HttpNotFoundAwareControllerActionSelector()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="controllerContext"></param>
        /// <returns></returns>
        [Trace]
        public override HttpActionDescriptor SelectAction(HttpControllerContext controllerContext)
        {
            HttpActionDescriptor decriptor = null;
            try
            {
                decriptor = base.SelectAction(controllerContext);
            }
            catch (HttpResponseException)
            {
                throw new NotImplementedException();
            }
            return decriptor;
        }
    }
}