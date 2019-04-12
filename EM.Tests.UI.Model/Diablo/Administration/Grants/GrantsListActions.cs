using EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;

using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using System.Data;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants
{
    public class GrantsListActions : ActionsMenu<GrantsListActions>
    {
        public GrantsListActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool NewGrantDisplayed => IsDisplayedByText(ActionOptions.NewGrant);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool DeleteSelectedEnabled => IsEnabled(ActionOptions.DeleteSelected);
        public bool ActivateAllPendingDisplayed => IsDisplayedByText(ActionOptions.ActivateAllPending);
        public bool ActivateSelectedPendingDisplayed => IsDisplayedByText(ActionOptions.ActivateSelectedPending);
        public bool NewOptionExerciseDisplayed => IsDisplayedByText(ActionOptions.NewOptionExercise);
        public bool ProcessRsEventsDisplayed => IsDisplayedByText(ActionOptions.ProcessRsEvents);
        public bool ProcessPerformanceEventsDisplayed => IsDisplayedByText(ActionOptions.ProcessPerformanceEvents);
        public bool ViewParticipantRecordDisplayed => IsDisplayedByText(ActionOptions.ViewParticipantRecord);
        public bool ViewTransactionsDisplayed => IsDisplayedByText(ActionOptions.ViewTransactions);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);


        public NewGrantParticipant NewGrant()
        {
            ClickOnAction(ActionOptions.NewGrant);
            return new NewGrantParticipant(driver, null).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public GrantsList DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            new Alert(driver).ExpectingSucccess().Load();
            var grantsList = new GrantsList(driver, null).Load();
            grantsList.Grid.WaitForFilterRefresh();
            return grantsList;
        }

        public ConfirmDialog ActivateSelectedPending()
        {
            ClickOnAction(ActionOptions.ActivateSelectedPending);
            return new ConfirmDialog(driver).Load();
        }

        public GrantsList ActivateSelectedPendingAndConfirm()
        {
            ActivateSelectedPending().Ok();
            new Alert(driver).ExpectingSucccess().Load();
            return new GrantsList(driver).Load();
        }

        public NewOptionExercisePage NewOptionExercise()
        {
            var executor = (IJavaScriptExecutor)driver;
            string participant_id = (string)executor.ExecuteScript("sessionStorage.getItem('participant_id')");
            string grant_id = (string)executor.ExecuteScript("sessionStorage.getItem('grant_id')");
            string award_type = (string)executor.ExecuteScript("sessionStorage.getItem('award_type')");
            log.Debug($"[NewOptionExercise()] participant_id: {participant_id}");
            log.Debug($"[NewOptionExercise()] grant_id: {grant_id}");
            log.Debug($"[NewOptionExercise()] award_type: {award_type}");

            ClickOnAction(ActionOptions.NewOptionExercise);
            return new NewOptionExercisePage(driver).Load();
        }

        public Alert ClickNewOptionExerciseExpectingError()
        {
            ClickOnAction(ActionOptions.NewOptionExercise);
            return new Alert(driver).ExpectingError().Load();
        }

        public ProcessPerformanceEvents ProcessPerformanceEventsAction()
        {
            ClickOnAction(ActionOptions.ProcessPerformanceEvents);
            return new ProcessPerformanceEvents(driver, null).Load();
        }

        public ProcessRsEventsPage ProcessRsEventsAction()
        {
            ClickOnAction(ActionOptions.ProcessRsEvents);
            return new ProcessRsEventsPage(driver, null).Load();
        }

        public DataTable ExportSelected()
        {
            var file = WebDriverDownloader.GetInstance(driver).InvokeDownload(() => ClickOnAction(ActionOptions.ExportSelected));
            return DiabloHelper.CsvToDataTable(file);
        }
    }
}
