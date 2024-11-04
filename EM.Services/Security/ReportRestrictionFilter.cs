using EM.BusinessLogic.Interfaces.Persistence;
using EM.Services.Helpers;
using System;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace EM.Services.Security
{
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ReportRestrictionFilter : AuthorizeAttribute
    {
        private const string QueryParam = "logiReportId";
        protected override bool IsAuthorized(HttpActionContext actionContext)
        {
            var logiReportRepository = actionContext.Request
                .GetDependencyScope()
                .GetService(typeof(ILogiReportRepository))
                as ILogiReportRepository;

            if (!actionContext.ControllerContext.RouteData.Values.TryGetValue(QueryParam, out var logiReportId))
                return false;

            var sessionVars = actionContext.CreateSessionValues();

            var isValid = logiReportRepository != null && logiReportRepository.ValidateUserReportRestrictions(
                sessionVars.CompanyID,
                sessionVars.RoleID,
                sessionVars.UserID,
                logiReportId.ToString()).Result;

            return isValid;
        }
    }
}