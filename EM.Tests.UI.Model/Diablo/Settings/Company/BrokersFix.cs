using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Settings.Company
{
    public class BrokersFix : UiAccordeonSection<BrokersFix>
    {
        public BrokersFix(IWebElement element, ILineWriter output) : base(element, output)
        {
        }
#pragma warning disable 649
        [FindsBy(How = How.Id)]
        IWebElement companyAttestation;
        [FindsBy(How = How.Id)]
        IWebElement allowElectionSDSFixOrdersWhenExchClosed;
        [FindsBy(How = How.Id)]
        IWebElement exerciseDateNonSaleMarketClosedRule;
        [FindsBy(How = How.Id)]
        IWebElement sale_RequireSOAReleaseForSettlement;
        [FindsBy(How = How.Id)]
        IWebElement nonSale_RequireSOAReleaseForSettlement;
        [FindsBy(How = How.Id)]
        IWebElement sale_MinTransactionSpreadAmt;
        [FindsBy(How = How.Id)]
        IWebElement nonSale_MinTransactionSpreadAmt;
        [FindsBy(How = How.Id)]
        IWebElement sale_MinSaleProceedsAmt;
#pragma warning restore 649
        public string ExerciseDateNonSaleMarketClosedRule { get { return exerciseDateNonSaleMarketClosedRule.GetSelectedOption(); } set { new SelectElement(exerciseDateNonSaleMarketClosedRule).SelectByText(value); } }
        public bool CompanyAttestation { get { return companyAttestation.Selected; } set { if (value) new RadioButton(companyAttestation).Select(); else new RadioButton(companyAttestation).Deselect(); } }
        public bool AllowElectionSDSFixOrdersWhenExchClosed { get { return allowElectionSDSFixOrdersWhenExchClosed.Selected; } set { if (value) new RadioButton(allowElectionSDSFixOrdersWhenExchClosed).Select(); else new RadioButton(allowElectionSDSFixOrdersWhenExchClosed).Deselect(); } }
        public bool SaleRequireSOAReleaseForSettlement { get { return sale_RequireSOAReleaseForSettlement.Selected; } set { if (value) new RadioButton(sale_RequireSOAReleaseForSettlement).Select(); else new RadioButton(sale_RequireSOAReleaseForSettlement).Deselect(); } }
        public bool NonSaleRequireSOAReleaseForSettlement { get { return nonSale_RequireSOAReleaseForSettlement.Selected; } set { if (value) new RadioButton(nonSale_RequireSOAReleaseForSettlement).Select(); else new RadioButton(nonSale_RequireSOAReleaseForSettlement).Deselect(); } }
        public string SaleMinTransactionSpreadAmt { get { return sale_MinTransactionSpreadAmt.Text; } set { sale_MinTransactionSpreadAmt.ClearAndSendKey(value); } }
        public string NonSaleMinTransactionSpreadAmt { get { return nonSale_MinTransactionSpreadAmt.Text; } set { nonSale_MinTransactionSpreadAmt.ClearAndSendKey(value); } }
        public string SaleMinSaleProceedsAmt { get { return sale_MinSaleProceedsAmt.Text; } set { sale_MinSaleProceedsAmt.ClearAndSendKey(value); } }
    }
}
