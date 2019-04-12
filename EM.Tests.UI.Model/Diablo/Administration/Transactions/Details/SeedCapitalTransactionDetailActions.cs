using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Details
{
    public class SeedCapitalTransactionDetailActions : ActionsMenu<SeedCapitalTransactionDetailActions>
    {
        public SeedCapitalTransactionDetailActions(IWebDriver driver)
            : base(driver)
        {
        }
        public SeedCapitalTransactionDetail Save()
        {
            ClickOnAction(ActionOptions.Save);
            Alert.WaitSpinning(driver);
            driver.WaitForDiabloSpinner();
            return new SeedCapitalTransactionDetail(driver);
        }

        public SeedCapitalTransactionsList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveANDExit);
            return new SeedCapitalTransactionsList(driver).Load();
        }

        public EquityTransactionsList ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new EquityTransactionsList(driver).Load();
        }
    }
}
