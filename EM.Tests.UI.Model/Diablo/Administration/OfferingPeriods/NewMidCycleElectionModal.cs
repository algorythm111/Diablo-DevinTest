using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class NewMidCycleElectionModal : Modal<NewMidCycleElectionModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-form='midCycleElectionForm'] #appliesToPurchasePeriod[name='appliesToPurchasePeriod'][ng-model='ctrl.enrollment.purchasePeriodId']")]
        private IWebElement appliesToPurchasePeriod;

        [FindsBy(How = How.Id)]
        private IWebElement electionDate;

        [FindsBy(How = How.Id)]
        private IWebElement enrollmentStatus;

        [FindsBy(How = How.Id)]
        private IWebElement refundContribution;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.payrollElection.electionContributionMethod']")]
        private IWebElement electionContributionMethod;

        [FindsBy(How = How.CssSelector, Using = "[ng-model='ctrl.payrollElection.electionAmount']")]
        private IWebElement electionAmount;

#pragma warning restore 649
        #endregion

        public NewMidCycleElectionModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(electionDate);
            this.ElementDisplayed(enrollmentStatus);

            return base.EvaluateLoadedStatus();
        }

        public string AppliesToPurchasePeriod => appliesToPurchasePeriod.Value();
        public NewMidCycleElectionModal SelectAppliesToPurchasePeriod(string value) => EnterValue(appliesToPurchasePeriod, value);
        public void SelectAppliesToPurchasePeriodById(int id) => new SelectElement(appliesToPurchasePeriod).SelectByValue("number:" + id.ToString());
        public void SelectAppliesToFirstPurchasePeriod() => new SelectElement(appliesToPurchasePeriod).SelectByIndex(1);
        public string ElectionDate => electionDate.Value();
        public string EnrollmentStatus => enrollmentStatus.Value();

        public CheckboxElement RefundContribution => new CheckboxElement(refundContribution);



        public NewMidCycleElectionModal EnterElectionDate(string value)
        {
            electionDate.Set(value);
            return this;
        }

        public NewMidCycleElectionModal EnterElectionDate(DateTime value)
        {
            return EnterElectionDate(DiabloHelper.Date(value));
        }

        public NewMidCycleElectionModal SelectEnrollmentChange(string value)
        {
            enrollmentStatus.Set(value);
            return this;
        }

        public NewMidCycleElectionModal SelectEnrollmentChange(ESPPElectionStatus value)
        {
            return SelectEnrollmentChange(value.GetDescription());
        }

        public NewMidCycleElectionModal SelectAmountType(ElectionContributionMethod value)
        {
            electionContributionMethod.Set(value.GetDescription());
            return this;
        }

        public NewMidCycleElectionModal EnterElectionAmount(decimal value)
        {
            electionAmount.Set(value.ToString());
            return this;
        }

        public EnrollmentProfile Save()
        {
            ClickSave();
            new Alert(driver).ExpectingSucccess().Load();
            return new EnrollmentProfile(driver).Load();
        }

        public Alert SaveExpectingAlert() => ClickSaveExpectingAlert();

        public void Cancel()
        {
            throw new NotImplementedException();
        }
    }
}
