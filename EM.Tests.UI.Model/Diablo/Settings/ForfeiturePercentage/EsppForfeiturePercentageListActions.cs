using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.ForfeiturePercentage
{
    public class EsppForfeiturePercentageListActions : ActionsMenu<EsppForfeiturePercentageListActions>
    {
        public EsppForfeiturePercentageListActions(IWebDriver Driver) : base(Driver)
        {
        }

        public bool NewForfeitureDisplayed => IsDisplayedByText(ActionOptions.NewForfeiture);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public void NewForfeiture()
        {
            ClickOnAction(ActionOptions.NewForfeiture);
            throw new NotImplementedException();
        }

        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public EsppForfeiturePercentageList DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            new Alert(driver).ExpectingSucccess().Load();
            return new EsppForfeiturePercentageList(driver).Load();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
