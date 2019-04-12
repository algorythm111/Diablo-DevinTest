using EM.Tests.UI.Model.Components;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Details
{
    public class NewDividendActions : ActionsMenu<NewDividendActions>
    {
        public NewDividendActions(IWebDriver driver) 
            : base(driver)
        {
        }

        public NewDividendPreview PreviewDividendDeuCreation()
        {
            ClickOnAction(ActionOptions.PreviewDividendDeuCreation);
            return new NewDividendPreview(driver).Load();
        }

        public void ExitWithoutSaving()
        {
            ClickOnAction(ActionOptions.ExitWithoutSaving);
            throw new NotImplementedException();
        }
    }
}
