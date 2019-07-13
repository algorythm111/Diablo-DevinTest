using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class BrokersCompanyDetails : UiAccordeonSection<BrokersCompanyDetails>
    {
        public BrokersCompanyDetails(IWebElement element, ILineWriter output) : base(element, output)
        {
        }
#pragma warning disable 649
        [FindsBy(How = How.Id)]
        IWebElement brokerCompanies;
        [FindsBy(How = How.Id)]
        IWebElement maxValueAllowedSoldSharesFIX;
        [FindsBy(How = How.Id)]
        IWebElement dwacRequestTiming;
        [FindsBy(How = How.Id)]
        IWebElement dwacNumber;
        [FindsBy(How = How.Id)]
        IWebElement dwacEligible;
        [FindsBy(How = How.Id)]
        IWebElement minCommissionAmount;
        [FindsBy(How = How.Id)]
        IWebElement maxCommissionAmount;
        [FindsBy(How = How.Id)]
        IWebElement calculateSFCSection31FCC;
        [FindsBy(How = How.Id)]
        IWebElement gtcOrdersSupported;
        [FindsBy(How = How.Id)]
        IWebElement gtcOrderDays;
        [FindsBy(How = How.Id)]
        IWebElement gtcOrderMonths;
        [FindsBy(How = How.Id)]
        IWebElement dayLimitOrdersSupported;
        [FindsBy(How = How.Id)]
        IWebElement chargeForSameDaySale;
        [FindsBy(How = How.Id)]
        IWebElement chargeForNonSameDaySale;
#pragma warning restore 649
        public string BrokerCompany { get { return brokerCompanies.GetSelectedOption(); } set { new SelectElement(brokerCompanies).SelectByText(value); } }
        public string MaxValueAllowedSoldSharesFIX => maxValueAllowedSoldSharesFIX.Value(); 
        public string DwacRequestTiming => dwacRequestTiming.Value(); 
        public string DwacNumber => dwacNumber.Value(); 
        public bool DwacEligible => dwacEligible.Selected; 
        public string MinCommissionAmount => minCommissionAmount.Value(); 
        public string MaxCommissionAmount => maxCommissionAmount.Value(); 
        public bool CalculateSFCSection31FCC => calculateSFCSection31FCC.Selected; 
        public bool GtcOrdersSupported => gtcOrdersSupported.Selected; 
        public string GtcOrderDays => gtcOrderDays.Value(); 
        public string GtcOrderMonths => gtcOrderMonths.Value(); 
        public bool DayLimitOrdersSupported => dayLimitOrdersSupported.Selected; 
        public bool ChargeForSameDaySale => chargeForSameDaySale.Selected; 
        public bool ChargeForNonSameDaySale => chargeForNonSameDaySale.Selected; 
    }
}
