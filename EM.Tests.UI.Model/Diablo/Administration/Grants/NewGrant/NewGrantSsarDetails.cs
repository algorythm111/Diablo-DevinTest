using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant
{
    /// <summary>
    /// Administration - Grants - Actions - New Grant - Second Tab: 2. GRANT DETAILS (SSAR Grant Details)
    /// https://beta.easiadmin.com/em/Administration/Grants/Detail#/Details
    /// </summary>
    public class NewGrantSsarDetails : NewGrantDetailsPageL<NewGrantSsarDetails>
    {
        public NewGrantSsarDetails(IWebDriver driver)
            : base(driver)
        {
        }

        public override string GetGrantType()
        {
            return "SSAR";
        }
    }
}
