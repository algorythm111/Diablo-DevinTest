using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Reports
{
    public class BatchReportsTabBar : TabBar
    {
        public BatchReportsTabBar(IWebDriver driver) 
            : base(driver)
        {
        }

        public bool BatchAdministrationDisplayed => IsDisplayedByUiSref("Admin");
        public bool BatchQueueDisplayed => IsDisplayedByUiSref("Queue");

        public BatchList BatchAdministration()
        {
            ClickTabByText("Batch Administration");
            return new BatchList(driver).Load();
        }

        public BatchQueue BatchQueue()
        {
            ClickTabByText("Batch Queue");
            return new BatchQueue(driver).Load();
        }
    }
}
