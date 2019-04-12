using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Status.BrokerIntegration
{
    public class BrokerIntegrationActions : ActionsMenu<BrokerIntegrationActions>
    {
        public BrokerIntegrationActions(IWebDriver driver)
            : base(driver)
        {
        }

        public BrokerIntegrationImportNowModal ImportNow()
        {
            ClickOnAction(ActionOptions.ImportNow);
            return new BrokerIntegrationImportNowModal(driver).Load();
        }

        public BrokerIntegrationExportNowModal ExportNow()
        {
            ClickOnAction(ActionOptions.ExportNow);
            return new BrokerIntegrationExportNowModal(driver).Load();
        }

        public BrokerInterfaceConfigurationModal ConfigureInterface()
        {
            ClickOnAction(ActionOptions.ConfigureInterface);
            return new BrokerInterfaceConfigurationModal(driver).Load();
        }
    }
}
