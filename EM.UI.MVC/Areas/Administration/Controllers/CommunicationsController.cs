using EM.DTO.Users;
using EM.UI.MVC.Controllers;
using EM.UI.MVC.Helpers;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using Serilog;
using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Administration.Controllers
{
    [RouteArea("Administration")]
    [RoutePrefix("Communication")]
    public class CommunicationsController : BaseController
    {
        public CommunicationsController()
            : base(Log.Logger.ForContext<CommunicationsController>())
        { }

        [Route("Index")]
        [Transaction(Web = true)]
        public ActionResult Index()
        {
            var accessibleMenus = new List<string>();

            try
            {
                var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
                HttpStatusCode code = new HttpStatusCode();
                var userProfile = api.GetData<UserProfileDTO>("account/profile", null, out code);

                accessibleMenus = userProfile.AccessibleMenus;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error getting the dto");
            }
            return View(accessibleMenus);
        }
    }
}