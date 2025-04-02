using EM.UI.MVC.Enums;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Helpers
{
    public static class NgRouteHelper
    {
        [Trace]
        public static string AddNgLanding(string controller, int roleId = 0, string roleName = null)
        {
            switch (controller.ToLower())
            {
                default:
                    return "";
            }
        }
    }
}