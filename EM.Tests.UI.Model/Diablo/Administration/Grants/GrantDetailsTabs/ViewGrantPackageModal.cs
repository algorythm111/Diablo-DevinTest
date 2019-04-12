using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs
{
    public class ViewGrantPackageModal : Modal<ViewGrantPackageModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.takeGrantActionForParticiapnt(2)']")]
        IWebElement takeGrantActionForParticiapnt;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.exitModal()']")]
        IWebElement exitModal;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #participantId")]
        IWebElement participantId;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #grantNumber")]
        IWebElement grantNumber;

        [FindsBy(How = How.Id)]
        IWebElement grantPrice;

        [FindsBy(How = How.Id, Using = "document-0")]
        IWebElement documentName;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.viewDownloadDocument(document.id, document.mergeTypeDocument )']")]
        IWebElement viewDownloadDocument;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #status")]
        IWebElement grantActionStatus;

#pragma warning restore 649
        #endregion


        public ViewGrantPackageModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (ModalTitle != "View Grant Package")
            {
                UnableToLoadMessage = "[ViewGrantPackageModal] invalid ModalTitle";
                return false;
            }

            if (!TakeGrantActionForParticiapntDisplayed && !ExitDisplayed)
            {
                UnableToLoadMessage = "[ViewGrantPackageModal] !TakeGrantActionForParticiapntDisplayed && !ExitDisplayed";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ViewGrantPackageModal] Spinner is displayed";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        public string GrantPrice => grantPrice.Value();

        public bool TakeGrantActionForParticiapntDisplayed => takeGrantActionForParticiapnt.IsDisplayed();
        public bool ExitDisplayed => exitModal.IsDisplayed();

        public string ViewDownloadDocument()
        {
            return WebDriverDownloader.GetInstance(driver).InvokeDownload(() => viewDownloadDocument.Click());
        }

        public ViewGrantPackageModal AcceptForParticipant()
        {
            takeGrantActionForParticiapnt.Click();
            DiabloHelper.WaitForUniversalSpinner(driver);
            new Alert(driver).ExpectingSucccess().Load();
            return new ViewGrantPackageModal(driver).Load();
        }

        public GrantDetailsProfile Exit()
        {
            exitModal.Click();
            return new GrantDetailsProfile(driver).Load();
        }

        public string DocumentName => documentName.Value();
        public string ParticipantId => participantId.Value();
        public string GrantNumber => grantNumber.Value();
        public string GrantActionStatus => grantActionStatus.Value();
        public GrantActionStatus GrantActionStatusAsEnum => GrantActionStatus.GetValueFromDescription<GrantActionStatus>();

        public class Document : BaseComponent
        {
            #region Elements
#pragma warning disable 649

            [FindsBy(How = How.XPath, Using = ".//*[contains(@name, 'document-')]")]
            IWebElement document;

#pragma warning restore 649
            #endregion

            public Document(IWebElement container) : base(container)
            {
            }

            public string DocumentName => document.Value();
        }
    }
}
