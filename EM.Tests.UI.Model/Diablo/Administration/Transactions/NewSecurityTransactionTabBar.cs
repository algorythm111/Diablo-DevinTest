using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions
{
    public class NewSecurityTransactionTabBar : TabBar
    {
        public NewSecurityTransactionTabBar(IWebDriver driver) 
            : base(driver)
        {
        }

        public NewSecurityTransactionOwner SelectSecurityOwner()
        {
            ClickTabByText("Select Security Owner");
            return new NewSecurityTransactionOwner(driver).Load();
        }

        public NewSecurityTransactionDetails CompleteDetails()
        {
            ClickTabByText("Complete Details");
            return new NewSecurityTransactionDetails(driver).Load();
        }
    }
}
