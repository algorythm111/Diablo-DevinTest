using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodDetailsTabBar : TabBar
    {
        private const string TAB_PROFILE = "Profile";
        private const string TAB_ELECTION_SETTINGS = "Election Settings";
        private const string TAB_ENROLLMENT_PERIOD = "Enrollment Periods";
        private const string TAB_ELIGIBILITY = "Eligibility";
        private const string TAB_ENROLLMENT = "Enrollment";
        private const string TAB_PURCHASE_PERIOD = "Purchase Period";

        public OfferingPeriodDetailsTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool ProfileDisplayed => IsDisplayedByUiSref("Profile");
        public bool ElectionSettingsDisplayed => IsDisplayedByUiSref("ElectionSettings");
        public bool EnrollmentPeriodDisplayed => IsDisplayedByUiSref("EnrollmentPeriods");
        public bool EligibilityDisplayed => IsDisplayedByUiSref("Eligibility");
        public bool EnrollmentDisplayed => IsDisplayedByUiSref("Enrollment");
        public bool PurchasePeriodDisplayed => IsDisplayedByUiSref("PurchasePeriods");

        public OfferingPeriodsDetailsProfile OpenProfile()
        {
            ClickTabByText(TAB_PROFILE);
            return new OfferingPeriodsDetailsProfile(driver).Load();
        }

        public OfferingPeriodsDetailsElectionSettings OpenElectionSettings()
        {
            ClickTabByText(TAB_ELECTION_SETTINGS);
            return new OfferingPeriodsDetailsElectionSettings(driver).Load();
        }

        public OfferingPeriodsDetailsEnrollmentPeriods OpenEnrollmentPeriod()
        {
            ClickTabByText(TAB_ENROLLMENT_PERIOD);
            return new OfferingPeriodsDetailsEnrollmentPeriods(driver).Load();
        }

        public OfferingPeriodsDetailEligibility OpenEligibility()
        {
            ClickTabByText(TAB_ELIGIBILITY);
            return new OfferingPeriodsDetailEligibility(driver).Load();
        }

        public OfferingPeriodsDetailsEnrollment OpenEnrollment()
        {
            ClickTabByText(TAB_ENROLLMENT);
            return new OfferingPeriodsDetailsEnrollment(driver).Load();
        }

        public OfferingPeriodsDetailPurchasePeriods OpenPurchasePeriods()
        {
            ClickTabByText(TAB_PURCHASE_PERIOD);
            return new OfferingPeriodsDetailPurchasePeriods(driver).Load();
        }
    }
}