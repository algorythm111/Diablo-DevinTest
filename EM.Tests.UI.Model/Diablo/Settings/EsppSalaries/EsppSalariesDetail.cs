using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.UI.Model.Components;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings
{
    public class EsppSalariesDetail : BaseEmPage<EsppSalariesDetail>
    {
        private const string PATH_START = "/em/Settings/ESPPSalaries/Detail";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-show='!ctrl.isNewSalary && ctrl.finished'] > div > span")]
        IWebElement existingSalaryEquityholderName;

        [FindsBy(How = How.Id)]
        IWebElement equityholderId;

        [FindsBy(How = How.Id)]
        IWebElement asOfDate;

        [FindsBy(How = How.Id)]
        IWebElement annualSalary;

        [FindsBy(How = How.Id)]
        IWebElement payPeriodFrequency;

#pragma warning restore 649
        #endregion

        public EsppSalariesDetailActions Actions { get; }

        readonly ILoadableComponent parentPage;
        readonly string path;
        readonly int? id;

        public EsppSalariesDetail(IWebDriver driver)
            : this(driver, null, null) { }

        public EsppSalariesDetail(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;
            this.path = id >= 0 ? PATH_START + "/" + id : id != null ? PATH_START : null;

            Actions = new EsppSalariesDetailActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(payPeriodFrequency);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EsppSalariesDetail] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && path != null)
            {
                parentPage.Load();
                driver.Open(path);
            }
        }

        public Typeahead EquityHolderId => new Typeahead(equityholderId);
        public string EmployeeName => existingSalaryEquityholderName.Value();
        public string EquityholderId => equityholderId.Value();
        public string AsOfDate => asOfDate.Value();
        public string AnnualSalary => annualSalary.Value();
        public string PayPeriodFrequency => payPeriodFrequency.Value();

        public EsppSalariesDetail EnterEquityHolderId(string value)
        {
            new Typeahead(equityholderId).Set(value);
            return this;
        }

        public EsppSalariesDetail EnterSalaryDate(string value)
        {
            asOfDate.Set(value);
            return this;
        }

        public EsppSalariesDetail EnterSalaryDate(DateTime value)
        {
            return EnterSalaryDate(DiabloHelper.Date(value));
        }

        public EsppSalariesDetail EnterAnnualSalary(string value)
        {
            annualSalary.Set(value);
            return this;
        }

        public EsppSalariesDetail EnterAnnualSalary(decimal value)
        {
            return EnterAnnualSalary(value.ToString());
        }

        public EsppSalariesDetail SelectPayFrequency(string value)
        {
            payPeriodFrequency.Set(value);
            return this;
        }

        public EsppSalariesDetail SelectPayFrequency(ESPPEquityholderPayPeriod value)
        {
            return SelectPayFrequency(value.GetDescription());
        }
    }
}
