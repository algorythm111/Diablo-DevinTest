using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;


namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems
{
    public class TaxItemDetailsActions : ActionsMenu<TaxItemDetailsActions>
    {
        public TaxItemDetailsActions(IWebDriver driver) : base(driver)
        {
        }

        public TaxItemDetail Save()
        {
            ClickOnAction(ActionOptions.Save);
            new Alert(driver).ExpectingSucccess().Load();
            return new TaxItemDetail(driver).Load();
        }

        public TaxItemsList SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new TaxItemsList(driver).Load();
        }

        public TaxItemsList ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.SaveAndExit);
            return new TaxItemsList(driver).Load();
        }

        public ConfirmDialog DeleteTaxItem()
        {
            ClickOnAction(ActionOptions.DeleteTaxItem);
            return new ConfirmDialog(driver).Load();
        }

        public TaxItemsList DeleteAndConfirm()
        {
            DeleteTaxItem().Ok();
            return new TaxItemsList(driver).Load();
        }
    }
}
