using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class NewEnrollmentModal : Modal<NewEnrollmentModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement enrollmentPeriod;

        [FindsBy(How = How.Id)]
        private IWebElement participants;

        [FindsBy(How = How.Id)]
        private IWebElement enrollmentDate;

        [FindsBy(How = How.Id)]
        private IWebElement electionDate;

        [FindsBy(How = How.Id)]
        private IWebElement enrollmentType;

        [FindsBy(How = How.Id)]
        private IWebElement electionAmount;

#pragma warning restore 649
        #endregion

        public NewEnrollmentModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(enrollmentPeriod);
            this.ElementDisplayed(enrollmentDate);
            this.ElementDisplayed(electionDate);
            this.ElementDisplayed(enrollmentType);
            this.ElementDisplayed(electionAmount);

            return base.EvaluateLoadedStatus();
        }

        public Typeahead Participants => new Typeahead(participants);

        public DateFormatEnum EnrollmentDateFormat => DiabloHelper.GetDateFormat(enrollmentDate);
        public DateFormatEnum ElectionDateFormat => DiabloHelper.GetDateFormat(electionDate);

        public NewEnrollmentModal SelectEnrollmentPeriodByNumber(string value)
        {
            var enrollmentPeriodSelect = new SelectElement(enrollmentPeriod);
            var itemText = enrollmentPeriodSelect.Options.Select(x => x.Text).First(x => x.StartsWith(value + " ("));
            enrollmentPeriod.Set(itemText);
            driver.WaitForPendingRequestsAndDigestCycle();
            return this;
        }

        public NewEnrollmentModal SelectEnrollmentPeriodById(int enrollmentPeriodId)
        {
            new SelectElement(enrollmentPeriod).SelectByValue($"number:{enrollmentPeriodId}");
            driver.WaitForPendingRequestsAndDigestCycle();
            return this;
        }

        public NewEnrollmentModal EnterParticipant(string value)
        {
            Participants.Set(value);
            return this;
        }

        //public NewEnrollmentModal EnterEnrollmentDate(string value)
        //{
        //    enrollmentDate.Set(value);
        //    return this;
        //}
        //public NewEnrollmentModal EnterEnrollmentDate(DateTime value) => EnterEnrollmentDate(DiabloHelper.Date(value));
        public DateTime? EnrollmentDate => GetNullableDate(enrollmentDate);

        public NewEnrollmentModal EnterElectionDate(string value)
        {
            electionDate.Set(value);
            return this;
        }
        public NewEnrollmentModal EnterElectionDate(DateTime value) => EnterElectionDate(DiabloHelper.Date(value));

        public NewEnrollmentModal SelectAmountType(string value)
        {
            enrollmentType.Set(value);
            return this;
        }

        public NewEnrollmentModal SelectAmountType(ElectionContributionMethod value)
        {
            enrollmentType.Set(value.GetDescription());
            return this;
        }

        public NewEnrollmentModal EnterAmount(string value)
        {
            electionAmount.Set(value);
            return this;
        }

        public NewEnrollmentModal EnterAmount(decimal value)
        {
            return EnterAmount(value.ToString());
        }

        public OfferingPeriodsDetailsEnrollment Save()
        {
            ClickSave();
            return new OfferingPeriodsDetailsEnrollment(driver).Load();
        }

        public OfferingPeriodsDetailsEnrollment Save(string enrollmentPeriodNumber, string pptCode, /*DateTime enrollmentDate, */DateTime electionDate, ElectionContributionMethod amountType, decimal electionAmount)
        {
            SelectEnrollmentPeriodByNumber(enrollmentPeriodNumber);
            EnterParticipant(pptCode);
            //EnterEnrollmentDate(enrollmentDate);
            EnterElectionDate(electionDate);
            SelectAmountType(amountType);
            EnterAmount(electionAmount);
            return Save();
        }

        public Alert SaveExpectingAlert() => ClickSaveExpectingAlert();
    }
}
