using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Details
{
    public class WarrantsListActions : ActionsMenu<WarrantsListActions>
    {
        public WarrantsListActions(IWebDriver driver) 
            : base(driver)
        {
        }

        public bool NewWarrantDisplayed => IsDisplayedByText(ActionOptions.NewWarrant);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public void NewWarrant()
        {
            ClickOnAction(ActionOptions.Save);
            throw new NotImplementedException();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public Warrants DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            new Alert(driver).ExpectingSucccess().Load();
            return new Warrants(driver).Load();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
