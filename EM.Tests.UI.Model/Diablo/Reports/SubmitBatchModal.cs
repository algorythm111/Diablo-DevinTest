using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core.Enums;

namespace EM.Tests.UI.Model.Diablo.Reports
{
    public class SubmitBatchModal : Modal<SubmitBatchModal>
    {
        #region Elements
#pragma warning disable 649
        [FindsBy(How = How.Name, Using = "scheduleDuration-From")]
        private IWebElement scheduleDurationFrom;

        [FindsBy(How = How.Name, Using = "scheduleDuration-To")]
        private IWebElement scheduleDurationTo;

        [FindsBy(How = How.Id)]
        private IWebElement state;

        [FindsBy(How = How.CssSelector, Using = "#notifyOnCompletion[ng-value='true']")]
        private IWebElement notifyOnCompletionYes;

        [FindsBy(How = How.CssSelector, Using = "#notifyOnCompletion[ng-value='false']")]
        private IWebElement notifyOnCompletionNo;

        [FindsBy(How = How.Id)]
        private IWebElement emailForNotification;

#pragma warning restore 649
        #endregion

        public SubmitBatchModal(IWebDriver driver)
            : base(driver, 15)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(state);

            if (!FiscalPeriods.Any())
            {
                UnableToLoadMessage = "[SubmitBatchModal] FiscalPeriod has no options";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        public IReadOnlyList<string> FiscalPeriods => state.Values();

        public SubmitBatchModal SelectFiscalPeriod(string value)
        {
            new SelectElement(state).SelectByText(value);
            return this;
        }

        public SubmitBatchModal SelectAnyFiscalPeriod()
        {
            new SelectElement(state).SelectAny();
            return this;
        }

        public SubmitBatchModal EnterFromDate(DateTime value)
        {
            scheduleDurationFrom.Set(value);
            return this;
        }

        public SubmitBatchModal EnterToDate(DateTime value)
        {
            scheduleDurationTo.Set(value);
            return this;
        }

        public SubmitBatchModal SelectDateRange(DateRange dateRange)
        {
            new SelectElement(state).SelectByValue($"string:{(char)dateRange}");
            return this;
        }

        public SubmitBatchModal SelectNotifyOnCompletionYes()
        {
            notifyOnCompletionYes.Click();
            return this;
        }

        public SubmitBatchModal SelectNotifyOnCompletionNo()
        {
            notifyOnCompletionNo.Click();
            return this;
        }

        public SubmitBatchModal EnterEmail(string value)
        {
            emailForNotification.Set(value);
            return this;
        }

        public BatchList Submit()
        {
            ClickSubmit();
            new Alert(driver).ExpectingSucccess().Load();
            return new BatchList(driver).Load();
        }

        public BatchList Cancel()
        {
            ClickClose();
            return new BatchList(driver).Load();
        }
    }
}