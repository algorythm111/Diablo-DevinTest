using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;
using System.Data;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Details
{
    public class NewDividendPreviewActions : ActionsMenu<NewDividendPreviewActions>
    {
        public NewDividendPreviewActions(IWebDriver driver)
            : base(driver)
        {
        }

        public DividendsAndDeusSummary ProcessSelected()
        {
            ClickOnAction(ActionOptions.ProcessSelected);
            //new Alert(driver).ExpectingSucccess().Load();
            DiabloHelper.WaitForDiabloSpinner(driver);
            return new DividendsAndDeusSummary(driver).Load();
        }

        public void ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            throw new NotImplementedException();
        }

        public DataTable ExportSelected()
        {
            var file = WebDriverDownloader.GetInstance(driver).InvokeDownload(() => ClickOnAction(ActionOptions.ExportSelected));
            return DiabloHelper.CsvToDataTable(file);
        }
    }
}
