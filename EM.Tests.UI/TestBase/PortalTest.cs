using EM.BusinessLogic.Users;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.Model.OldPortal;
using EM.Tests.UI.Model.OldPortal.Documents;
using OpenQA.Selenium;
using OpenQA.Selenium.Internal;

namespace EM.Tests.UI.TestBase
{
    public class PortalTest : IWrapsDriver
    {
        public LoginPage LoginPage { get; }

        // Portal pages
        public PortalSecured PortalSecured { get; }
        public PortalNavBar NavBar { get; }
        public PortalDashboard Dashboard { get; }
        public DocumentsPage Documents { get; }
        public PortfolioPage Portfolio { get; }
        public PortalTransactions Transactions { get; }
        public Contact ContactInfo { get; }
        public Account AccountDetails { get; }
        public SharesIssued SharesIssued { get; }
        public EsppPage Espp { get; }
        public ExerciseWizardStep1 ExerciseWizard { get; }

        // IWrapsDriver
        public IWebDriver WrappedDriver => driver;

        private readonly IWebDriver driver;

        public PortalTest(IWebDriver driver, UserAccount userAccount)
            : this(driver, userAccount.LoginId, userAccount.Password, userAccount.EquityHolderCode)
        {
        }

        public PortalTest(IWebDriver driver, string loginId, string password, string equityHolderCode)
        {
            this.driver = driver;
            LoginPage = new LoginPage(driver);

            // Portal pages
            PortalSecured = new PortalSecured(driver, loginId, password, equityHolderCode);
            NavBar = new PortalNavBar(driver);
            Dashboard = new PortalDashboard(driver, PortalSecured);
            Documents = new DocumentsPage(driver, PortalSecured);
            Portfolio = new PortfolioPage(driver, PortalSecured);
            Transactions = new PortalTransactions(driver, PortalSecured);
            SharesIssued = new SharesIssued(driver, PortalSecured);
            Espp = new EsppPage(driver, PortalSecured);
            ContactInfo = new Contact(driver, PortalSecured);
            AccountDetails = new Account(driver, PortalSecured);
            ExerciseWizard = new ExerciseWizardStep1(driver, PortalSecured);
        }
    }
}
