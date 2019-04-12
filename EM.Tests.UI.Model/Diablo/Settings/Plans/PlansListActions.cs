using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans
{
    public class PlansListActions : ActionsMenu<PlansListActions>
    {
        public PlansListActions(IWebDriver driver) : base(driver)
        {
        }

        public bool NewPlanDisplayed => IsDisplayedByText(ActionOptions.NewPlan);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public PlansList DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            return new PlansList(driver).Load();
        }

        public Alert DeleteSelectedExpectingError()
        {
            DeleteSelected().Ok();
            return new Alert(driver).ExpectingError().Load();
        }

        public PlanDetailsGeneral NewPlan()
        {
            ClickOnAction(ActionOptions.NewPlan);
            return new PlanDetailsGeneral(driver).Load();
        }
    }
}
