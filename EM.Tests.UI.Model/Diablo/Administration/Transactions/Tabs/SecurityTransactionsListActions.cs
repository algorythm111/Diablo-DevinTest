using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class SecurityTransactionsListActions : ActionsMenu<SecurityTransactionsListActions>
    {
        public SecurityTransactionsListActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool NewSecurityIssuanceDisplayed => IsDisplayedByText(ActionOptions.NewSecurityIssuance);
        public bool RepurchaseSelectedSharesDisplayed => IsDisplayedByText(ActionOptions.RepurchaseSelectedShares);
        public bool TransferSelectedSharesDisplayed => IsDisplayedByText(ActionOptions.TransferSelectedShares);
        public bool CancelSelectedDisplayed => IsDisplayedByText(ActionOptions.CancelSelected);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public bool RepurchaseSelectedSharesEnabled => IsEnabled(ActionOptions.RepurchaseSelectedShares);

        public NewSecurityTransactionOwner NewSecurityIssuance()
        {
            ClickOnAction(ActionOptions.NewSecurityIssuance);
            return new NewSecurityTransactionOwner(driver).Load();
        }

        public SecurityTransactionsRepurchaseShares RepurchaseSelectedShares()
        {
            ClickOnAction(ActionOptions.RepurchaseSelectedShares);
            return new SecurityTransactionsRepurchaseShares(driver).Load();
        }

        public TransferSharesPage TransferSelectedShares()
        {
            ClickOnAction(ActionOptions.TransferSelectedShares);
            return new TransferSharesPage(driver).Load();
        }

        public void CancelSelected()
        {
            ClickOnAction(ActionOptions.CancelSelected);
            new SecurityCancellationModal(driver).Load().Save();
        }

        public void CancelSelected(DateTime date)
        {
            ClickOnAction(ActionOptions.CancelSelected);
            var cancellationModal = new SecurityCancellationModal(driver).Load();
            cancellationModal.EnterCancellationDate(date);
            cancellationModal.Save();
        }

        public void DeleteSelectedAndConfirm()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            new ConfirmDialog(driver).Load().Ok();
            driver.WaitForDiabloSpinner(2, 30);
            new Alert(driver).ExpectingSucccess().Load();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
