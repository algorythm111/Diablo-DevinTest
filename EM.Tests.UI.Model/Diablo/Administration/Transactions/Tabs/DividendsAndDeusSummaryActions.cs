using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class DividendsAndDeusSummaryActions : ActionsMenu<DividendsAndDeusSummaryActions>
    {
        public DividendsAndDeusSummaryActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool AddNewRecordDatePaymentDisplayed => IsDisplayedByText(ActionOptions.AddNewRecordDatePayment);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);


        public NewDividend AddNewRecordDatePayment()
        {
            ClickOnAction(ActionOptions.AddNewRecordDatePayment);
            return new NewDividend(driver).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public DividendsAndDeusSummary DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            return new DividendsAndDeusSummary(driver).Load();
        }

        public EquityTransactionsList ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
