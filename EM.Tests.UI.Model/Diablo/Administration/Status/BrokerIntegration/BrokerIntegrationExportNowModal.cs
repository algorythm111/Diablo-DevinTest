using EM.BusinessLogic.Connectors.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Status.BrokerIntegration
{
    public class BrokerIntegrationExportNowModal : Modal<BrokerIntegrationExportNowModal>
    {
        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.CssSelector, Using = ".modal-body #asOfDate")]
        IWebElement asOfDate;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #ToBroker")]
        IWebElement toBroker;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #ToIssuer")]
        IWebElement toIssuer;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #ToBrokerAndIssuer")]
        IWebElement toBrokerAndIssuer;

        [FindsBy(How = How.CssSelector, Using = ".modal-body #includePrevious")]
        IWebElement includePrevious;

        [FindsBy(How = How.CssSelector, Using = ".modal-body label[for='includePrevious']")]
        IWebElement includePreviousLabel;

#pragma warning restore 649, 169
        #endregion

        public BrokerIntegrationExportNowModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(asOfDate);
            this.ElementDisplayed(includePreviousLabel);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[BrokerIntegrationExportNowModal] Spinner is displayed";
                return false;
            }

            return base.EvaluateLoadedStatus();
        }

        public void SelectExportType(ExportType exportType)
        {
            switch (exportType)
            {
                case ExportType.ToBroker:
                    new CheckboxElement(toBroker).Select();
                    break;
                case ExportType.ToIssuer:
                    new CheckboxElement(toIssuer).Select();
                    break;
                case ExportType.ToBrokerAndIssuer:
                    new CheckboxElement(toBrokerAndIssuer).Select();
                    break;
                default:
                    throw new InvalidOperationException("Invalid export type");
            }
        }

        public BrokerIntegrationList Submit()
        {
            ClickCtrlOk();

            Alert.WaitSpinning(driver);
            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(15)).Until(d => !Alert.IsAlertDisplayed(d));
            }
            catch (WebDriverTimeoutException)
            {
                Alert.ThrowIfError(driver);
                throw;
            }
            return new BrokerIntegrationList(driver).Load();
        }

        public BrokerIntegrationList Cancel()
        {
            ClickCancel();
            return new BrokerIntegrationList(driver).Load();
        }
    }
}
