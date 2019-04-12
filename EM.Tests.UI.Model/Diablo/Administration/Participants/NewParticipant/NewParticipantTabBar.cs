using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Administration.Participants.NewParticipant
{
    public class NewParticipantTabBar : TabBar
    {
        private const string TAB_PROFILE = "Profile";
        private const string TAB_EMPLOYMENT = "Employment";
        private const string TAB_CONTACT = "Contact";

        public NewParticipantTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public NewParticipantProfile OpenProfile()
        {
            ClickTabByText(TAB_PROFILE);
            return new NewParticipantProfile(driver, null).Load();
        }

        public NewParticipantEmployment OpenEmployment()
        {
            ClickTabByText(TAB_EMPLOYMENT);
            return new NewParticipantEmployment(driver, null).Load();
        }

        public NewParticipantContact OpenContact()
        {
            ClickTabByText(TAB_CONTACT);
            return new NewParticipantContact(driver, null).Load();
        }
    }
}
