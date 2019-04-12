using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs
{
    public class TerminationPreview : Modal<TerminationPreview>
    {
        public TerminationPreview(IWebDriver driver)
            : base(driver)
        {
        }
    }
}
