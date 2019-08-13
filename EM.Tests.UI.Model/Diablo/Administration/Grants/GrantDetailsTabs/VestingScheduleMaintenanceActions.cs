using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class VestingScheduleMaintenanceActions : ActionsMenu<VestingScheduleMaintenanceActions>
    {
        public VestingScheduleMaintenanceActions(IWebDriver driver)
            : base(driver)
        {
        }

        public ModifyVestingScheduleModal ModifyVestingSchedule()
        {
            ClickOnAction(ActionOptions.ModifyVestingSchedule);
            new VestingScheduleModificationConfirmationModal(driver).Load().Continue();
            return new ModifyVestingScheduleModal(driver).Load();
        }

        public NewVestingScheduleModal NewVestingSchedule()
        {
            ClickOnAction(ActionOptions.NewVestingSchedule);
            return new NewVestingScheduleModal(driver).Load();
        }

        public ConfirmDialog DeleteSchedule()
        {
            ClickOnAction(ActionOptions.DeleteSchedule);
            return new ConfirmDialog(driver).Load();
        }

        public GrantDetailsVestingSchedule DeleteAndConfirm()
        {
            DeleteSchedule().Ok();
            new Alert(driver).ExpectingSuccess().Load();
            return new GrantDetailsVestingSchedule(driver).Load();
        }
    }
}
