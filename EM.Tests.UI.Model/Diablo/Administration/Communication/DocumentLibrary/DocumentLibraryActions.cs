using EM.Tests.UI.Model.Components;

using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication.DocumentLibrary
{
    public class DocumentLibraryActions : ActionsMenu<DocumentLibraryActions>
    {
        public DocumentLibraryActions(IWebDriver driver)
            : base(driver)
        {
        }

        public bool NewDocumentDisplayed => IsDisplayedByText(ActionOptions.NewDocument);
        public bool DeleteSelectedDisplayed => IsDisplayedByText(ActionOptions.DeleteSelected);
        public bool ExportSelectedDisplayed => IsDisplayedByText(ActionOptions.ExportSelected);

        /// <summary>
        /// Press Actions, select Save expecting success <see cref="Alert"/>
        /// </summary>
        /// <returns></returns>
        public DocumentDetails NewDocument()
        {
            ClickOnAction(ActionOptions.NewDocument);
            return new DocumentDetails(driver).Load();
        }

        /// <summary>
        /// Press Actions, select Save expecting error <see cref="Alert"/>
        /// </summary>
        /// <returns></returns>
        public ConfirmDialog DeleteSelected()
        {
            ClickOnAction(ActionOptions.DeleteSelected);
            return new ConfirmDialog(driver).Load();
        }

        public DocumentLibrary DeleteSelectedAndConfirm()
        {
            DeleteSelected().Ok();
            new Alert(driver).ExpectingSucccess().Load();
            return new DocumentLibrary(driver).Load();
        }

        /// <summary>
        /// Press Actions, select Save expecting the <see cref="ConfirmDialog"/>
        /// </summary>
        /// <returns></returns>
        public ConfirmDialog ExportSelected()
        {
            ClickOnAction(ActionOptions.ExportSelected);
            return new ConfirmDialog(driver).Load();
        }
    }
}
