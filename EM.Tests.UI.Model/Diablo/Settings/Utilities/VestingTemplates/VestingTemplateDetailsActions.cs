using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.VestingTemplates
{
    public class VestingTemplateDetailsActions : ActionsMenu<VestingTemplateDetailsActions>
    {
        public VestingTemplateDetailsActions(IWebDriver driver)
            : base(driver)
        {
        }

        public ConfirmDialog SaveAndRecalculate()
        {
            ClickOnAction(ActionOptions.SaveAndRecalculate);
            return new ConfirmDialog(driver).Load();
        }

        public Alert SaveAndRecalculateExpectingError()
        {
            ClickOnAction(ActionOptions.SaveAndRecalculate);
            return new Alert(driver).ExpectingError().Load();
        }

        public ConfirmDialog SaveAndDontRecalculate()
        {
            ClickOnAction(ActionOptions.SaveAndDontRecalculate);
            return new ConfirmDialog(driver).Load();
        }

        public Alert SaveAndDontRecalculateExpectingError()
        {
            ClickOnAction(ActionOptions.SaveAndDontRecalculate);
            return new Alert(driver).ExpectingError().Load();
        }

        public VestingTemplatesList SaveAndRecalculateAndConfirm()
        {
            SaveAndRecalculate().Ok();
            new Alert(driver).ExpectingSucccess().Load();
            return new VestingTemplatesList(driver).Load();
        }

        public Alert SaveAndRecalculateAndConfirmExpectingError()
        {
            SaveAndRecalculate().Ok();
            return new Alert(driver).ExpectingError().Load();
        }

        public VestingTemplatesList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            new Alert(driver).ExpectingSucccess().Load();
            return new VestingTemplatesList(driver).Load();
        }

        public Alert SaveAndExitExpectingError()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new Alert(driver).ExpectingError().Load();
        }

        public VestingTemplatesList ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            return new VestingTemplatesList(driver).Load();
        }
    }
}
