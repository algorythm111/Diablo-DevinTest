using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs
{
    [Obsolete]
    public class BlackoutPeriodsGroup : Modal<BlackoutPeriodsGroup>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.period.ignoreTerminationNonSection16Insiders']/..")]
        IWebElement ignoreTerminationNonSection16Insiders;

        [FindsBy(How = How.Id)]
        IWebElement tranTypesAll;
        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.blackoutMethod.sellAll']/..")]
        IWebElement sellAll;
        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.blackoutMethod.sellRemaining']/..")]
        IWebElement sellRemaining;
        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.blackoutMethod.sellToCover']/..")]
        IWebElement sellToCover;
        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.blackoutMethod.stockSwap']/..")]
        IWebElement stockSwap;
        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.blackoutMethod.withholdToCover']/..")]
        IWebElement withholdToCover;
        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.blackoutMethod.cash']/..")]
        IWebElement cash;
        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.blackoutMethod.account']/..")]
        IWebElement account;
        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.blackoutMethod.payroll']/..")]
        IWebElement payroll;
        [FindsBy(How = How.XPath, Using = "//*[@id='ctrl.blackoutMethod.loan']/..")]
        IWebElement loan;
        [FindsBy(How = How.XPath, Using = "//*[@id='allEquityHolders']/..")]
        IWebElement allEquityHolders;

#pragma warning restore 649
        #endregion

        public BlackoutPeriodsGroup(IWebDriver driver) :
            base(driver)
        {
        }

        public SecurityDetailBlackoutPeriods SaveAndClose()
        {
            driver.WaitForDiabloSpinner();
            ClickSaveAndClose();
            return new SecurityDetailBlackoutPeriods(driver).Load();
        }

        public SecurityDetailBlackoutPeriods Cancel()
        {
            ClickCancel();
            return new SecurityDetailBlackoutPeriods(driver).Load();
        }

        public CheckboxElement IgnoreInsiders
        {
            get { return new CheckboxElement(ignoreTerminationNonSection16Insiders); }
        }

        public CheckboxElement TransactionTypedAll
        {
            get { return new CheckboxElement(tranTypesAll); }
        }

        public CheckboxElement SellAll
        {
            get { return new CheckboxElement(sellAll); }
        }

        public CheckboxElement SellRemaining
        {
            get { return new CheckboxElement(sellRemaining); }
        }

        public CheckboxElement SellToCover
        {
            get { return new CheckboxElement(sellToCover); }
        }

        public CheckboxElement StockSwap
        {
            get { return new CheckboxElement(stockSwap); }
        }

        public CheckboxElement WithholdToCover
        {
            get { return new CheckboxElement(withholdToCover); }
        }

        public CheckboxElement Cash
        {
            get { return new CheckboxElement(cash); }
        }

        public CheckboxElement Account
        {
            get { return new CheckboxElement(account); }
        }

        public CheckboxElement Payroll
        {
            get { return new CheckboxElement(payroll); }
        }

        public CheckboxElement Loan
        {
            get { return new CheckboxElement(loan); }
        }

        public CheckboxElement AllEquityHolders
        {
            get { return new CheckboxElement(allEquityHolders); }
        }

        public BlackoutPeriodsEholders DeselectAllEquityHolders()
        {
            AllEquityHolders.Deselect();
            return new BlackoutPeriodsEholders(driver).Load();
        }
    }
}
