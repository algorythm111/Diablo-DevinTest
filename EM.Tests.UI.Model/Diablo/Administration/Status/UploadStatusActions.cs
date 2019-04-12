using EM.Tests.UI.Model.Components;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Status
{
    public class UploadStatusActions : ActionsMenu<UploadStatusActions>
    {
        public UploadStatusActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public void DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            DiabloHelper.WaitForDiabloSpinner(driver);
        }

        public UploadStatus Refresh()
        {
            ClickOnAction(ActionOptions.Refresh);
            return new UploadStatus(driver).Load();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }

        public UploadStatusErrorDetailModal ShowErrors()
        {
            ClickOnAction(ActionOptions.ShowErrors);
            return new UploadStatusErrorDetailModal(driver).Load();
        }

        public UploadStatusDataDetailModal DisplayData()
        {
            ClickOnAction(ActionOptions.DisplayData);
            return new UploadStatusDataDetailModal(driver).Load();
        }
    }
}
