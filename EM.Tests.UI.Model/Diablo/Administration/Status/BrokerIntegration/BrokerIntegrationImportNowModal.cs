using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Status.BrokerIntegration
{
    public class BrokerIntegrationImportNowModal : Modal<BrokerIntegrationImportNowModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".modal-body #fileTypes")]
        IWebElement fileTypes;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #file-upload")]
        IWebElement fileUpload;

        [FindsBy(How = How.CssSelector, Using = ".modal-body [ng-show='vm.loadedFile']")]
        IWebElement loadedFile;

        [FindsBy(How = How.CssSelector, Using = ".modal-body file-upload .btn-file")]
        IWebElement chooseFile;

#pragma warning restore 649
        #endregion

        public string FileName => loadedFile.Text;

        public bool ChooseFileButtonEnabled => chooseFile.IsEnabled();

        public BrokerIntegrationImportNowModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(fileTypes);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[BrokerIntegrationImportNowModal] Spinner is displayed";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        public BrokerIntegrationImportNowModal SelectFileType(string fileType)
        {
            fileTypes.Set(fileType);
            return this;
        }

        public BrokerIntegrationImportNowModal ChooseFile(string value)
        {
            fileUpload.SendKeys(value);
            return new BrokerIntegrationImportNowModal(driver).Load();
        }

        public BrokerIntegrationList Import()
        {
            ClickCtrlOk();

            Alert.WaitSpinning(driver);
            return new BrokerIntegrationList(driver).Load();
        }

        public BrokerIntegrationList Cancel()
        {
            ClickCancel();
            return new BrokerIntegrationList(driver).Load();
        }
    }
}
