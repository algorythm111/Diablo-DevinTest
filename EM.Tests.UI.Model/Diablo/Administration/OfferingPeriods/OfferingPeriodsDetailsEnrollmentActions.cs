using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsDetailsEnrollmentActions : ActionsMenu<OfferingPeriodsDetailsEnrollmentActions>
    {
        public bool RevealParticipantIdDisplayed => IsDisplayedByText(ActionOptions.RevealParticipantId);

        public OfferingPeriodsDetailsEnrollmentActions(IWebDriver driver)
            : base(driver)
        {
        }

        public NewEnrollmentModal NewEnrollment()
        {
            ClickOnAction(ActionOptions.NewEnrollment);
            return new NewEnrollmentModal(driver).Load();
        }
    }
}
