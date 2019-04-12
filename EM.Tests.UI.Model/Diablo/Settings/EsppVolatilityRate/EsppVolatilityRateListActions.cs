using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;


namespace EM.Tests.UI.Model.Diablo.Settings.EsppVolatilityRate
{
    public class EsppVolatilityRateListActions : ActionsMenu<EsppVolatilityRateListActions>
    {
        public EsppVolatilityRateListActions(IWebDriver Driver) : base(Driver)
        {
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveAndExit);
        public bool ExitWithoutSavingDisplayed => IsDisplayedByText(ActionOptions.ExitWithoutSaving);

        public EsppVolatilityRate NewVolatilityRate()
        {
            ClickOnAction(ActionOptions.NewVolatilityRate);
            return new EsppVolatilityRate(driver).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public EsppVolatilityRateList DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            return new EsppVolatilityRateList(driver).Load();
        }
    }
}
