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
    public class BrokerInterfaceConfigurationModal : Modal<BrokerInterfaceConfigurationModal>
    {
        #region Elements
#pragma warning disable 649, 169
        [FindsBy(How = How.CssSelector, Using = ".modal-body #automaticApproval")]
        IWebElement automaticApproval;

        [FindsBy(How = How.CssSelector, Using = ".modal-body label[for='automaticApproval']")]
        IWebElement automaticApprovalLabel;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #taxlookup")]
        IWebElement taxlookup;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #brokerClientId")]
        IWebElement brokerClientId;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #filterName")]
        IWebElement filterName;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #filterType")]
        IWebElement filterType;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #isEnabled")]
        IWebElement isEnabled;

        [FindsBy(How = How.CssSelector, Using = ".modal-body label[for='isEnabled']")]
        IWebElement isEnabledLabel;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #filterCategory")]
        IWebElement filterCategory;

        [FindsBy(How = How.CssSelector, Using = ".modal-body [ng-model='ctrl.newFilter.selectedValues']")]
        IWebElement selectedValues;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #addFilterBtn")]
        IWebElement addFilterBtn;
#pragma warning restore 649, 169
        #endregion

        public CheckboxElement AutomaticApproval => new CheckboxElement(automaticApproval);

        public BrokerInterfaceConfigurationModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(automaticApprovalLabel);
            this.ElementDisplayed(taxlookup);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[BrokerIntegrationImportNowModal] Spinner is displayed";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        public BrokerIntegrationList Save()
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
