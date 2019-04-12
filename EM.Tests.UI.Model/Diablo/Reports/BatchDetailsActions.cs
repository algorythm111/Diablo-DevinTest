using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using System;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Reports
{
    public class BatchDetailsActions : ActionsMenu<BatchDetailsActions>
    {
        public BatchDetailsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public BatchDetails AddSelected()
        {
            ClickOnAction(ActionOptions.AddSelected);
            new WebDriverWait(driver, TimeSpan.FromSeconds(15))
                .Until(d => !new Alert(d).IsSpinning);
            var page = new BatchDetails(driver).Load();
            page.Grid.Load();
            return page;
        }

        public void ExportSelected()
        {
            throw new NotImplementedException();
        }
    }
}
