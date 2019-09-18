using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class EnrollmentPeriodModal : Modal<EnrollmentPeriodModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        IWebElement enrollmentPeriodNumber;

        [FindsBy(How = How.Id)]
        IWebElement appliesToPurchasePeriod;

        [FindsBy(How = How.Id)]
        IWebElement openDate;

        [FindsBy(How = How.Id)]
        IWebElement closedEnd;

        [FindsBy(How = How.Id)]
        IWebElement closeDateCutoffTime;

        [FindsBy(How = How.Id)]
        IWebElement description;

#pragma warning restore 649
        #endregion

        public EnrollmentPeriodModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(enrollmentPeriodNumber);
            this.ElementDisplayed(appliesToPurchasePeriod);

            return base.EvaluateLoadedStatus();
        }

        public string EnrollmentPeriods => enrollmentPeriodNumber.Value();
        public string AppliesToPurchasePeriod => appliesToPurchasePeriod.Value();
        public string OpenDate => openDate.Value();
        public string ClosedEnd => closedEnd.Value();
        public string CloseDateCutoffTime => closeDateCutoffTime.Value();
        public string Description => description.Value();

        public EnrollmentPeriodModal EnterEnrollmentPeriodNumber(string value)
        {
            enrollmentPeriodNumber.Set(value);
            return this;
        }

        public EnrollmentPeriodModal EnterEnrollmentPeriodNumber(int value)
        {
            return EnterEnrollmentPeriodNumber(value.ToString());
        }

        public EnrollmentPeriodModal SelectAppliesTo(string value)
        {
            appliesToPurchasePeriod.Set(value);
            return this;
        }

        public EnrollmentPeriodModal SelectAppliesTo(int purchasePeriodId)
        {
            new SelectElement(appliesToPurchasePeriod).SelectByValue($"number:{purchasePeriodId}");
            return this;
        }

        public EnrollmentPeriodModal EnterOpenDate(string value)
        {
            openDate.Set(value);
            return this;
        }

        public EnrollmentPeriodModal EnterOpenDate(DateTime value)
        {
            return EnterOpenDate(DiabloHelper.Date(value));
        }

        public EnrollmentPeriodModal EnterCloseDate(string value)
        {
            closedEnd.Set(value);
            return this;
        }

        public EnrollmentPeriodModal EnterCloseDate(DateTime value)
        {
            return EnterCloseDate(DiabloHelper.Date(value));
        }

        public EnrollmentPeriodModal SelectCloseDateCutoffTime(string value)
        {
            closeDateCutoffTime.Set(value);
            return this;
        }

        public EnrollmentPeriodModal EnterDescription(string value)
        {
            description.Set(value);
            return this;
        }

        public OfferingPeriodsDetailsEnrollmentPeriods Save()
        {
            ClickSave();
            return new OfferingPeriodsDetailsEnrollmentPeriods(driver).Load();
        }

        public Alert SaveExpectingAlert() => ClickSaveExpectingAlert();
    }
}
