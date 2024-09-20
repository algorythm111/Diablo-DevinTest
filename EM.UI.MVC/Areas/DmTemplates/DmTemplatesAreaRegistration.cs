using NewRelic.Api.Agent;
using System.Web.Mvc;

namespace EM.UI.MVC.Areas.DmTemplates
{
    public class DmTemplatesAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "DmTemplates";
            }
        }

        [Transaction]
        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "DmTemplates_default",
                "DmTemplates/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}