using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication.DocumentLibrary
{
    public class DocumentDetailsGridActions : ActionsDropdown<DocumentDetailsGridActions>
    {
        public DocumentDetailsGridActions(ISearchContext searchContext, IWebDriver driver)
            : base(searchContext, driver)
        {
        }

        public bool AddSelectedDisplayed => IsDisplayedByText(ActionOptions.AddSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        public DocumentDetails AddSelected()
        {
            ClickOnAction(ActionOptions.AddSelected);
            new Alert(driver).ExpectingSucccess().Load();
            return new DocumentDetails(driver).Load();
        }

        public void ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            throw new NotImplementedException();
        }
    }
}
