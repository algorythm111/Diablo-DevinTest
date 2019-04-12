using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsDetailsEnrollmentPeriodsActions : ActionsMenu<OfferingPeriodsDetailsEnrollmentPeriodsActions>
    {
        public OfferingPeriodsDetailsEnrollmentPeriodsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public EnrollmentPeriodModal NewEnrollmentPeriod()
        {
            ClickOnAction(ActionOptions.NewEnrollmentPeriod);
            return new EnrollmentPeriodModal(driver).Load();
        }
    }
}
