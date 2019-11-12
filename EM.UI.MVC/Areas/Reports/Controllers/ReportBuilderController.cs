using EM.DTO;
using EM.DTO.Users;
using EM.UI.MVC.Controllers;
using EM.UI.MVC.Helpers;
using EM.UI.MVC.Models.Common;
using EM.Utilities.Extensions;
using log4net;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.Reports.Controllers
{
    [RouteArea("Reports")]
    [RoutePrefix("Builder")]
    public class ReportBuilderController : BaseController
    {
      
        [Route("Index")]
        public ActionResult Index()
        {

            //var suid = LegacySession.ReadEncryptedSUIDCookie(Request);

            //var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken());
            //HttpStatusCode code = new HttpStatusCode();

            //var userProfile = api.GetData<UserProfileDTO>("account/profile", null, out code);
            //var companyId = userProfile.Company.Id;
            //var roles = api.GetData<MetaData<List<RoleDTO>>>("account/role", null, out code);
            //var roleId = roles.Data.Find(x => x.Name == "Report Builder").Id.ToString();
            //var request = new List<KeyValuePair<string, string>>
            //{
            //    new KeyValuePair<string, string>("roleID", roleId)
            //};
            //var roleChanged = api.SharpPost<bool>("account/role", JsonConvert.SerializeObject(roleId));
            ////var roleChanged = api.PostData<bool>("account/role", null, request, out code);

            //var changeCompany = api.SharpPost<bool>("account/company", JsonConvert.SerializeObject(companyId));

            //var host = Request.Url.DnsSafeHost;
            //var protocol = Request.Url.Scheme;
            //var redirectUrl = Request.Url.Scheme + "://" + host + "/sys/reports/ems_report_builder.aspx?suid=" + UserSession.SUID;
            //return new RedirectResult(redirectUrl, false);

            HttpStatusCode code = new HttpStatusCode();
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken());
            var userProfile = api.GetData<UserProfileDTO>("account/profile", null, out code);
            var companyId = userProfile.Company.Id;

            var request = new List<KeyValuePair<string, string>>
            {
                    new KeyValuePair<string, string>("Url", HttpContext.Request.Url.ToString()),
                    new KeyValuePair<string, string>("UserAgent", HttpContext.Request.UserAgent),
                    new KeyValuePair<string, string>("ReportCode", null)
                };
            var log = api.PostDataAsync<SaveResult>("account/log", postValues: request).ConfigureAwait(false);
            return View();
        }
    }
}