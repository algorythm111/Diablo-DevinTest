using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Status.EsppIntegration
{
    public class EsppIntegrationsActions : ActionsMenu<EsppIntegrationsActions>
    {
        public EsppIntegrationsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public EsppExportFilter ConfigureInterface()
        {
            ClickOnAction(ActionOptions.ConfigureInterface);
            return new EsppExportFilter(driver).Load();
        }
    }
}
