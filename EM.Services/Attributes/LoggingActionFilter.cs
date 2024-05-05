using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using EM.BusinessLogic.Interfaces.Results;
using EM.Services.Helpers;
using Serilog.Context;

namespace EM.Services.Attributes
{
    /// <summary>
    /// This filter wraps action execution in a Serilog context with UserId, CompanyId and other session values.
    /// </summary>
    /// <remarks>
    /// Unlike <see cref="EM.Utilities.Middleware.LoggingMiddleware"/>, the filter is called after authentication and can access session values.
    /// </remarks>
    public class LoggingActionFilter : FilterAttribute, IActionFilter
    {
        private readonly Serilog.ILogger _log = Serilog.Log.ForContext<LoggingActionFilter>();

        async Task<HttpResponseMessage> IActionFilter.ExecuteActionFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var request = actionContext?.Request;
            var sessionValues = request?.LoadSessionValues().StripPii();
            var actionName = actionContext?.ActionDescriptor?.ActionName;
            var logContext = new
            {
                request?.RequestUri,
                HttpMethod = request?.Method,
                SessionVars = new
                {
                    AdvisorCompanyId = sessionValues?.AdvisorCompanyId == 0 ? null : sessionValues?.AdvisorCompanyId,
                    SessionID = sessionValues?.SessionID == 0 ? null : sessionValues?.SessionID,
                    UserID = sessionValues?.UserID == 0 ? null : sessionValues?.UserID,
                    SUID = sessionValues?.SUID == "" ? null : sessionValues?.SUID,
                    CompanyID = sessionValues?.CompanyID == 0 ? null : sessionValues?.CompanyID,
                    RoleID = sessionValues?.RoleID == 0 ? null : sessionValues?.RoleID,
                    ParentRoleID = sessionValues?.ParentRoleID == 0 ? null : sessionValues?.ParentRoleID,
                    BrokerID = sessionValues?.BrokerID == 0 ? null : sessionValues?.BrokerID,
                    BrokerCompanyID = sessionValues?.BrokerCompanyID == 0 ? null : sessionValues?.BrokerCompanyID,
                    BrokerInterfaceID = sessionValues?.BrokerInterfaceID == 0 ? null : sessionValues?.BrokerInterfaceID,
                    SecurityLevel = sessionValues?.SecurityLevel == 0 ? null : sessionValues?.SecurityLevel,
                    EquityHolderID = sessionValues?.EquityHolderID == 0 ? null : sessionValues?.EquityHolderID,
                    ProxyEquityHolderID = sessionValues?.ProxyEquityHolderID == 0 ? null : sessionValues?.ProxyEquityHolderID,
                    ProxyCompanyID = sessionValues?.ProxyCompanyID == 0 ? null : sessionValues?.ProxyCompanyID,
                },
                ActionName = actionName
            };
            
            using (LogContext.PushProperty("WebApiActionContext", logContext, true))
            {
                _log.Debug("Executing WebAPI action {ActionName}, user {UserId}, role {RoleId}, company {CompanyId}", actionName, sessionValues?.UserID, sessionValues?.RoleID, sessionValues?.CompanyID);
                var response = await continuation();
                _log.Debug("WebAPI action {ActionName} completed with status {StatusCodeInt} {ReasonPhrase}", actionName, (int?)response?.StatusCode, response?.ReasonPhrase);

                try
                {
                    if ((response?.Content as ObjectContent)?.Value is ISaveResult saveResult)
                    {
                        _log.Debug("WebAPI action {ActionName} result: {@SaveResult}", actionName, saveResult);
                    }
                }
                catch (Exception ex)
                {
                    _log.Error(ex, "Error logging save result for action {ActionName}", actionName);
                }

                return response;
            }
        }
    }
}