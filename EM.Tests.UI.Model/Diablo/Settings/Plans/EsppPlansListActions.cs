using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans
{
    public class EsppPlansListActions : ActionsMenu<EsppPlansListActions>
    {
        public EsppPlansListActions(IWebDriver driver) : base(driver)
        {
        }

        public bool NewEsppPlanDisplayed => IsDisplayedByText(ActionOptions.NewEsppPlan);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public EsppPlanDetailProfile NewEsppPlan()
        {
            ClickOnAction(ActionOptions.NewEsppPlan);
            return new EsppPlanDetailProfile(driver).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public EsppPlansList DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            return new EsppPlansList(driver).Load();
        }

        public Alert DeleteSelectedExpectingError()
        {
            DeleteSelected().Ok();
            return new Alert(driver).ExpectingError().Load();
        }
    }
}
