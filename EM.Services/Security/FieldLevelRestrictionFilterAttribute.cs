using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Users;
using EM.Services.Helpers;
using EM.Services.Providers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace EM.Services.Security
{
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class FieldLevelRestrictionFilterAttribute : AuthorizeAttribute
    {
        private Type _serviceType { get; set; }
        private string _queryParam { get; set; }
        private string _additionalQueryParam { get; set; }
        private EquityHolderFilterLevel _level { get; set; }

        public FieldLevelRestrictionFilterAttribute(Type serviceType, EquityHolderFilterLevel level = EquityHolderFilterLevel.Default, string queryParam = "id", string additionalQueryParam = "")
        {
            _serviceType = serviceType;
            _queryParam = queryParam;
            _additionalQueryParam = additionalQueryParam;
            _level = level;
        }

        protected override bool IsAuthorized(HttpActionContext actionContext)
        {
            var _repository = actionContext.Request.GetDependencyScope().GetService(_serviceType) as IFieldLevelRestrictionFilter;

            if (actionContext.ControllerContext.RouteData.Values.ContainsKey(_queryParam))
            {
                int id = Int32.Parse(actionContext.ControllerContext.RouteData.Values[_queryParam].ToString());
                Dictionary<string, int> ids = new Dictionary<string, int>
                {
                    { "id", id }
                };

                if (!string.IsNullOrWhiteSpace(_additionalQueryParam))
                {
                    ids.Add(_additionalQueryParam, Convert.ToInt32(actionContext.Request.RequestUri.ParseQueryString()[_additionalQueryParam]));
                }

                var sessionVars = actionContext.CreateSessionValues();

                var isValid = _repository.ValidateFilter(ids, sessionVars.UserID, sessionVars.CompanyID, _level).Result;

                return isValid;
            }

            return false;
        }
    }
}