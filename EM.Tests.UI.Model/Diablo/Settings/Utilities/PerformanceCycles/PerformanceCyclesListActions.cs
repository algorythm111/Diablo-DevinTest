using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles
{
    public class PerformanceCyclesListActions : ActionsMenu<PerformanceCyclesListActions>
    {
        public bool NewScheduleDisplayed => IsDisplayedByText(ActionOptions.NewSchedule);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public PerformanceCyclesListActions(IWebDriver Driver)
            : base(Driver)
        {
        }

        public NewPerformanceCycle NewSchedule()
        {
            ClickOnAction(ActionOptions.NewSchedule);
            return new NewPerformanceCycle(driver).Load();
        }


        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public PerformanceCyclesList DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            new Alert(driver).ExpectingSucccess().Load();
            return new PerformanceCyclesList(driver, null).Load();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
