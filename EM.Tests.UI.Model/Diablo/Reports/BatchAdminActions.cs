using System;
using EM.Tests.UI.Model.Components;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Reports
{
    public class BatchListActions : ActionsMenu<BatchListActions>
    {
        public BatchListActions(IWebDriver driver)
            : base(driver) { }

        public bool NewBatchReportDisplayed => IsDisplayedByText(ActionOptions.NewBatchReport);
        public bool ScheduleBatchDisplayed => IsDisplayedByText(ActionOptions.ScheduleBatch);
        public bool SubmitBatchDisplayed => IsDisplayedByText(ActionOptions.SubmitBatch);
        public bool CopyBatchIntoNewDisplayed => IsDisplayedByText(ActionOptions.CopyBatchIntoNew);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public BatchDetails NewBatchReport()
        {
            ClickOnAction(ActionOptions.NewBatchReport);
            return new BatchDetails(driver).Load();
        }

        public void ScheduleBatch()
        {
            ClickOnAction(ActionOptions.ScheduleBatch);
            throw new NotImplementedException();
        }

        public SubmitBatchModal SubmitBatch()
        {
            ClickOnAction(ActionOptions.SubmitBatch);
            return new SubmitBatchModal(driver).Load();
        }

        public void CopyBatchIntoNew()
        {
            ClickOnAction(ActionOptions.CopyBatchIntoNew);
            throw new NotImplementedException();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public BatchList DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            new Alert(driver).ExpectingSucccess("Batch not deleted").Load();
            return new BatchList(driver).Load();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}