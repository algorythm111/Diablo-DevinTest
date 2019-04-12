using EM.Tests.UI.Model.Components;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Status
{
    public class Section16EventLogActions : ActionsMenu<Section16EventLogActions>
    {
        public Section16EventLogActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool UpdateFilingForSelectedDisplayed => IsDisplayedByText(ActionOptions.UpdateFilingForSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);


        public void DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            throw new NotImplementedException();
        }

        public void UpdateFilingForSelected()
        {
            ClickOnAction(ActionOptions.UpdateFilingForSelected);
            throw new NotImplementedException();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
