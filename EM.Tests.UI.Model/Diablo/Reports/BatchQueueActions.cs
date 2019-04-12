using System;
using EM.Tests.UI.Model.Components;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Reports
{
    public class BatchQueueActions : ActionsMenu<BatchQueueActions>
    {
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);

        public BatchQueueActions(IWebDriver driver)
            : base(driver) { }



        public BatchQueue Refresh()
        {
            ClickOnAction(ActionOptions.Refresh);
            return new BatchQueue(driver).Load();
        }

        public void DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            throw new NotImplementedException();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}