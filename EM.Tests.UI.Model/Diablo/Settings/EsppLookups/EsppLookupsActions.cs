using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;


namespace EM.Tests.UI.Model.Diablo.Settings.EsppLookups
{
    public class EsppLookupsActions : ActionsMenu<EsppLookupsActions>
    {
        public EsppLookupsActions(IWebDriver Driver)
            : base(Driver)
        {
        }

        public bool NewLookupDisplayed => IsDisplayedByText(ActionOptions.NewLookup);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);

        public EsppLookupDetails NewLookup()
        {
            ClickOnAction(ActionOptions.NewLookup);
            return new EsppLookupDetails(driver).Load();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public EsppLookups DeleteAndConfirm()
        {
            DeleteSelected().Ok();
            return new EsppLookups(driver).Load();
        }
    }
}
