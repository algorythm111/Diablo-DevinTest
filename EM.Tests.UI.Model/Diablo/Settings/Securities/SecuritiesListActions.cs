using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;

using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using System.Data;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities
{
    public class SecuritiesListActions : ActionsMenu<SecuritiesListActions>
    {
        public SecuritiesListActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool NewSecurityDisplayed => IsDisplayedByText(ActionOptions.NewSecurity);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public bool NewSecurityEnabled => IsEnabled(ActionOptions.NewSecurity);
        public bool DeleteSelectedEnabled => IsEnabled(ActionOptions.DeleteSelected);
        public bool ExportSelectedEnabled => IsEnabled(ActionOptions.ExportSelected);

        public SecurityDetailGeneral NewSecurity()
        {
            ClickOnAction(ActionOptions.NewSecurity);
            return new SecurityDetailGeneral(driver).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public DataTable ExportSelected()
        {
            //var file = driver.InvokeDownload(() => ClickOnAction(ActionOptions.ExportSelected));
            var file = WebDriverDownloader.GetInstance(driver).InvokeDownload(() => ClickOnAction(ActionOptions.ExportSelected));
            return DiabloHelper.CsvToDataTable(file);
        }
    }
}
