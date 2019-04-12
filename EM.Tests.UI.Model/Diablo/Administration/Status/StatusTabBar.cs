using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Status.Orders;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Status
{
    public class StatusTabBar : TabBar
    {
        private const string TAB_EXERCISE_APPROVALS = "Exercise Approvals";
        private const string TAB_UPLOAD_STATUS = "Upload Status";
        private const string TAB_SECTION_16_EVENT_LOG = "Section 16 Event Log";
        private const string TAB_ORDERS = "Orders";

        /// <summary>
        /// Tab bar on Status page
        /// </summary>
        /// <param name="driver"></param>
        public StatusTabBar(IWebDriver driver)
            : base(driver)
        {
        }

        public bool ExerciseApprovalsDisplayed => IsDisplayedByUiSref("ExerciseApprovals");
        public bool UploadStatusDisplayed => IsDisplayedByUiSref("UploadStatus");
        public bool Section16EventLogDisplayed => IsDisplayedByUiSref("Section16EventLog");
        public bool OrdersDisplayed => IsDisplayedByUiSref("Orders");

        /// <summary>
        /// Open 'Exercise Approvals' <see cref="ExerciseApprovals"/> tab
        /// </summary>
        /// <returns></returns>
        public ExerciseApprovals OpenExerciseApprovals()
        {
            ClickTabByText(TAB_EXERCISE_APPROVALS);
            return new ExerciseApprovals(driver).Load();
        }

        /// <summary>
        /// Open 'Upload StatusL' <see cref="UploadStatus"/> tab
        /// </summary>
        /// <returns></returns>
        public UploadStatus OpenUploadStatus()
        {
            ClickTabByText(TAB_UPLOAD_STATUS);
            return new UploadStatus(driver).Load();
        }

        /// <summary>
        /// Open 'Section 16 Event LogL' <see cref="Section16EventLog"/> tab
        /// </summary>
        /// <returns></returns>
        public Section16EventLog OpenSection16EventLog()
        {
            ClickTabByText(TAB_SECTION_16_EVENT_LOG);
            return new Section16EventLog(driver).Load();
        }

        /// <summary>
        /// Open 'Orders' <see cref="Orders"/> tab
        /// </summary>
        /// <returns></returns>
        public Orders.Orders OpenOrders()
        {
            ClickTabByText(TAB_ORDERS);
            return new Orders.Orders(driver).Load();
        }
    }
}
