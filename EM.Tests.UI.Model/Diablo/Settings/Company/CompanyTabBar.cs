using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class CompanyTabBar : TabBar
    {
        /// <summary>
        /// Tab bar on Securities Details page
        /// </summary>
        /// <param name="driver"></param>
        public CompanyTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool GeneralDisplayed => IsDisplayedByUiSref("General");
        public bool BrokerListDisplayed => IsDisplayedByUiSref("BrokerList");
        public bool ConfigureParticipantPortalDisplayed => IsDisplayedByUiSref("ConfigureParticipantPortal");


        /// <summary>
        /// Open 'General' tab
        /// </summary>
        /// <returns></returns>
        public CompanyGeneral OpenGeneral()
        {
            ClickTabByText("General");
            return new CompanyGeneral(driver).Load();
        }

        /// <summary>
        /// Open 'Brokers' tab
        /// </summary>
        /// <returns></returns>
        public CompanyBrokers OpenBrokers()
        {
            ClickTabByText("Brokers");
            return new CompanyBrokers(driver).Load();
        }

        /// <summary>
        /// Open 'Confgure Participant Portal' tab
        /// </summary>
        /// <returns></returns>
        public CompanyConfigurePortal OpenConfigureParticipantPortal()
        {
            ClickTabByText("Configure Participant Portal");
            return new CompanyConfigurePortal(driver).Load();
        }
    }
}