using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http.Filters;

namespace EM.Services.Attributes
{
    /// <summary>
    /// If present, RouteAccessValidator will not check security level of the user. This is useful for readonly role that needs to run report
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class SkipReadOnlyCheckAttribute : ActionFilterAttribute
    {
    }
}