using System;
using System.Web.Http.Filters;

namespace EM.Services.Attributes
{
    /// <summary>
    /// If present, the action will not be ran through the role check for the route being hit
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class SkipURLCheckAttribute : ActionFilterAttribute
    {
    }
}