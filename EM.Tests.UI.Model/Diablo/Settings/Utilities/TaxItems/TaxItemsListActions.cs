using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems
{
    public class TaxItemsListActions : ActionsMenu<TaxItemsListActions>
    {
        public TaxItemsListActions(IWebDriver driver) : base(driver)
        {
        }

        public bool CreateNewDisplayed => IsDisplayedByText(ActionOptions.CreateNew);

        public TaxItemDetail CreateNew()
        {
            ClickOnAction(ActionOptions.CreateNew);
            return new TaxItemDetail(driver).Load();
        }

        public TaxItemTransactions Transactions()
        {
            ClickOnAction(ActionOptions.Transactions);
            return new TaxItemTransactions(driver).Load();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public TaxItemsList DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            return new TaxItemsList(driver).Load();
        }
    }
}
