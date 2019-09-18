using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class SeedCapitalTransactionsListActions : ActionsMenu<SeedCapitalTransactionsListActions>
    {
        public SeedCapitalTransactionsListActions(IWebDriver driver)
            : base(driver)
        {
        }

        public NewSeedCapitalIssuanceParticipant NewSeedCapitalIssuance()
        {
            ClickOnAction(ActionOptions.NewSeedCapitalIssuance);
            return new NewSeedCapitalIssuanceParticipant(driver).Load();
        }

        public ConfirmDialog ActivateSelectedPending()
        {
            ClickOnAction(ActionOptions.ActivateSelectedPending);
            return new ConfirmDialog(driver).Load();
        }

        public SeedCapitalTransactionsList ActivateSelectedPendingAndConfirm()
        {
            ActivateSelectedPending().Ok();
            new Alert(driver).ExpectingSuccess().Load();
            return new SeedCapitalTransactionsList(driver).Load();
        }

        public NewSeedCapitalConversionIssuance ConvertToStock()
        {
            ClickOnAction(ActionOptions.ConvertToStock);
            return new NewSeedCapitalConversionIssuance(driver).Load();
        }

        public void InterestPayout()
        {
            throw new NotImplementedException();
        }

        public void ProcessCashRepayment()
        {
            throw new NotImplementedException();
        }

        public SeedCapitalTransactionsPayments Payments()
        {
            ClickOnAction(ActionOptions.Payments);
            return new SeedCapitalTransactionsPayments(driver).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public SeedCapitalTransactionsList DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            Alert.WaitSpinning(driver);
            return new SeedCapitalTransactionsList(driver).Load();
        }

        public ConfirmDialog ReverseConversion()
        {
            ClickOnAction(ActionOptions.ReverseConversion);
            return new ConfirmDialog(driver).Load();
        }

        public SeedCapitalTransactionsList ReverseConversionAndConfirm()
        {
            ReverseConversion().Ok();
            Alert.WaitSpinning(driver);
            return new SeedCapitalTransactionsList(driver).Load();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
