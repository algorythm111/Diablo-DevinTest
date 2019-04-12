using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;


namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.VestingTemplates
{
    public class VestingTemplatesListActions : ActionsMenu<VestingTemplatesListActions>
    {
        public bool NewVestingTemplateDisplayed => IsDisplayedByText(ActionOptions.NewVestingTemplate);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public VestingTemplatesListActions(IWebDriver driver) : base(driver)
        {
        }

        public VestingTemplateDetails NewVestingTemplate()
        {
            ClickOnAction(ActionOptions.NewVestingTemplate);
            return new VestingTemplateDetails(driver).Load();
        }

        public VestingTemplatesList DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            new Alert(driver).ExpectingSucccess().Load();
            return new VestingTemplatesList(driver).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }
    }
}
