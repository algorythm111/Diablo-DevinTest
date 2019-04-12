using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs
{
    public class ParticipantDetailsTabBar : TabBar
    {
        private const string TAB_PROFILE = "Profile";
        private const string TAB_EMPLOYMENT = "Employment";
        private const string TAB_CONTACT = "Contact";
        private const string TAB_TAX = "Tax Withholding";
        private const string TAB_COMPENSATION = "Compensation";

        public ParticipantDetailsTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool ProfileDisplayed => IsDisplayedByUiSref(TAB_PROFILE);
        public bool EmploymentDisplayed => IsDisplayedByUiSref(TAB_EMPLOYMENT);
        public bool ContactDisplayed => IsDisplayedByUiSref(TAB_CONTACT);
        public bool TaxWithholdingDisplayed => IsDisplayedByUiSref("Tax");
        public bool CompensationDisplayed => IsDisplayedByUiSref(TAB_COMPENSATION);

        public ParticipantDetailsProfile OpenProfile()
        {
            ClickTabByText(TAB_PROFILE);
            return new ParticipantDetailsProfile(driver, null, null).Load();
        }

        public ParticipantDetailsEmpl OpenEmployment()
        {
            ClickTabByText(TAB_EMPLOYMENT);
            return new ParticipantDetailsEmpl(driver, null, null).Load();
        }

        public ParticipantDetailsContact OpenContact()
        {
            ClickTabByText(TAB_CONTACT);
            return new ParticipantDetailsContact(driver, null, null).Load();
        }


        public ParticipantDetailsTax OpenTax()
        {
            ClickTabByText(TAB_TAX);
            return new ParticipantDetailsTax(driver, null, null).Load();
        }

        public ParticipantDetailsCompensation OpenCompensation()
        {
            ClickTabByText(TAB_COMPENSATION);
            return new ParticipantDetailsCompensation(driver).Load();
        }
    }
}
