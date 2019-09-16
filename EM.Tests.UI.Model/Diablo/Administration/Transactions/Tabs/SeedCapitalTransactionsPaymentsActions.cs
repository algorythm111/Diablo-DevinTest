using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class SeedCapitalTransactionsPaymentsActions : ActionsMenu<SeedCapitalTransactionsPaymentsActions>
    {
        public SeedCapitalTransactionsPaymentsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public SeedCapitalTransactionsCreatePayments ProcessCashRepayments()
        {
            ClickOnAction(ActionOptions.ProcessCashRepayments);
            return new SeedCapitalTransactionsCreatePayments(driver).Load();
        }

        public void DeleteSelectedPayments()
        {
            ClickOnAction(ActionOptions.DeleteSelectedPayments);
            throw new NotImplementedException();
        }
    }
}
