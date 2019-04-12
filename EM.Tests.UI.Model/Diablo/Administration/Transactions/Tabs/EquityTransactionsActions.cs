using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class EquityTransactionsActions : ActionsMenu<EquityTransactionsActions>
    {
        public EquityTransactionsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool NewOptionExerciseDisplayed => IsDisplayedByText(ActionOptions.NewOptionExercise);
        public bool NewRsEventDisplayed => IsDisplayedByText(ActionOptions.NewRsEvent);
        public bool NewPerformanceEventDisplayed => IsDisplayedByText(ActionOptions.NewPerformanceEvent);
        public bool ViewParticipantRecordDisplayed => IsDisplayedByText(ActionOptions.ViewParticipantRecord);
        public bool ViewGrantsDisplayed => IsDisplayedByText(ActionOptions.ViewGrants);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public NewOptionExercisePage NewOptionExerciseAction()
        {
            ClickOnAction(ActionOptions.NewOptionExercise);
            return new NewOptionExercisePage(driver, null).Load();
        }

        public ConfirmDialog DeleteSelectedAction()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public EquityTransactionsList DeleteSelectedAndConfirm()
        {
            DeleteSelectedAction().Ok();
            return new EquityTransactionsList(driver, null).Load();
        }

        public ProcessRsEventsPage NewRsEventAction()
        {
            ClickOnAction(ActionOptions.NewRsEvent);
            return new ProcessRsEventsPage(driver, null);
        }

        public ProcessPerformanceEvents NewPerformanceEventAction()
        {
            ClickOnAction(ActionOptions.NewPerformanceEvent);
            return new ProcessPerformanceEvents(driver, null);
        }

        public GrantsList ViewGrantsAction()
        {
            ClickOnAction(ActionOptions.ViewGrants);
            return new GrantsList(driver, null).Load();
        }

        public ParticipantsList ViewParticipantRecordAction()
        {
            ClickOnAction(ActionOptions.ViewParticipantRecord);
            return new ParticipantsList(driver).Load();
        }

        public EquityTransactionsActions ExportSelectedAction()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            return this;
        }
    }
}
