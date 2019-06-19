using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using System.Linq;

namespace EM.Tests.UI.Model.OldPortal
{
    public static class PortalHelper
    {
        public static readonly string PortalPath = "/sys/ParticipantPortal/Default.html";

        /// <summary>
        /// Verify, if ParticipantPortal specific spinner displayed (used for Page is already Loaded validation)
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public static bool IsPortalSpinnerDisplayed(ISearchContext context)
        {
            return context.FindElements(By.CssSelector("loading .spinner")).Any(e => e.IsDisplayed());
        }
    }
}
