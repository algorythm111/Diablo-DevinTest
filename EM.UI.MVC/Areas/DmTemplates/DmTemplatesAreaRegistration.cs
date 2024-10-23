using Datadog.Trace.Annotations;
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

        [Trace]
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