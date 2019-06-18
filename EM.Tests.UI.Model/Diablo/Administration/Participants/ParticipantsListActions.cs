using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System.Data;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants
{
    public class ParticipantsListActions : ActionsMenu<ParticipantsListActions>
    {
        public ParticipantsListActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool NewParticipantDisplayed => IsDisplayedByText(ActionOptions.NewParticipant);
        public bool BulkEditDisplayed => IsDisplayedByText(ActionOptions.BulkEdit);
        public bool NewGrantDisplayed => IsDisplayedByText(ActionOptions.NewGrant);
        public bool ViewTransactionsDisplayed => IsDisplayedByText(ActionOptions.ViewTransactions);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ViewGrantsDisplayed => IsDisplayedByText(ActionOptions.ViewGrants);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);
        public bool RevealParticipantIdDisplayed => IsDisplayedByText(ActionOptions.RevealParticipantId);


        public ParticipantDetailsProfile NewParticipant()
        {
            ClickOnAction(ActionOptions.NewParticipant);
            return new ParticipantDetailsProfile(driver, null, null).Load();
        }

        public ParticipantsBulkEditModal BulkEdit()
        {
            ClickOnAction(ActionOptions.BulkEdit);
            return new ParticipantsBulkEditModal(driver).Load();
        }

        public NewGrantParticipant NewGrant()
        {
            ClickOnAction(ActionOptions.NewGrant);
            return new NewGrantParticipant(driver, null).Load();
        }

        public EquityTransactionsList ViewTransactions()
        {
            ClickOnAction(ActionOptions.ViewTransactions);
            return new EquityTransactionsList(driver, null).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public ParticipantsList DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            return new ParticipantsList(driver, null).Load();
        }

        public GrantsList ViewGrants()
        {
            ClickOnAction(ActionOptions.ViewGrants);
            return new GrantsList(driver, null).Load();
        }

        public DataTable ExportSelected()
        {
            var file = WebDriverDownloader.GetInstance(driver).InvokeDownload(() => ClickOnAction(ActionOptions.ExportSelected));
            return DiabloHelper.CsvToDataTable(file);
        }

        public void RevealParticipantId() => ClickOnAction(ActionOptions.RevealParticipantId);

        public void RevealAllParticipantIds() => ClickOnAction(ActionOptions.RevealAllParticipantIds);
    }
}
