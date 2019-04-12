using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Status.EsppIntegration
{
    public class EsppExportFilterActions : ActionsMenu<EsppExportFilterActions>
    {
        public EsppExportFilterActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool AddNewFileConfigurationDisplayed => IsDisplayedByText(ActionOptions.AddNewFileConfiguration);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public FileConfigurationModal AddNewFileConfiguration()
        {
            ClickOnAction(ActionOptions.AddNewFileConfiguration);
            return new FileConfigurationModal(driver, true).Load();
        }

        public EsppExportFilter DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new EsppExportFilter(driver).Load();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
