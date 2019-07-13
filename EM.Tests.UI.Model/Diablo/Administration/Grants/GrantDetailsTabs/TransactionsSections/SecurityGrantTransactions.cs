using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs.TransactionsSections
{
    public class SecurityGrantTransactions : UiAccordeonSection<SecurityGrantTransactions>
    {
#pragma warning disable 649
        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        IWebElement gridContainer;
#pragma warning restore 649

        public UiGrid Grid;
        ILineWriter output;
        public SecurityGrantTransactions(IWebElement element, ILineWriter output) 
            : base(element, output)
        {
            this.output = output;
            PageFactory.InitElements(element, this);
            Grid = new UiGrid(gridContainer, output);
        }
    }
}
