using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Reflection;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication.DocumentLibrary
{
    public class DocumentDetailsActions : ActionsMenu<DocumentDetailsActions>
    {
        readonly DocumentDetails page;

        public DocumentDetailsActions(DocumentDetails page, IWebDriver driver)
            : base(driver)
        {
            this.page = page;
        }

        public bool SaveDisplayed => IsDisplayedByText(ActionOptions.Save);
        public bool SaveAndExitDisplayed => IsDisplayedByText(ActionOptions.SaveANDExit);
        public bool CancelDisplayed => IsDisplayedByText(ActionOptions.Cancel);


        public DocumentDetails Save()
        {
            ClickOnAction(ActionOptions.Save);

            var wait = new DefaultWait<DocumentDetails>(page)
            {
                Timeout = TimeSpan.FromSeconds(30),
                Message = "DocumentDetails not saved: DocumentCode is empty",
            };
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            wait.IgnoreExceptionTypes(typeof(NotFoundException));
            wait.IgnoreExceptionTypes(typeof(TargetInvocationException));
            wait.Until(d => !string.IsNullOrEmpty(d.DocumentCode));
            return new DocumentDetails(driver).Load();
        }

        public Alert SaveExpectingError()
        {
            ClickOnAction(ActionOptions.Save);
            return new Alert(driver).ExpectingError().Load();
        }

        public DocumentLibrary SaveAndExit()
        {
            ClickOnAction(ActionOptions.SaveANDExit);
            // new Alert(Driver).ExpectingSucccess().Load();
            Alert.WaitSpinning(driver);
            return new DocumentLibrary(driver).Load();
        }

        public DocumentLibrary Cancel()
        {
            ClickOnAction(ActionOptions.Cancel);
            return new DocumentLibrary(driver).Load();
        }
    }
}
