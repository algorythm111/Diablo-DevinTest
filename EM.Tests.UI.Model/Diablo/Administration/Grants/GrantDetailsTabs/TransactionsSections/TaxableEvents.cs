using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs.TransactionsSections
{
    public class TaxableEvents : UiAccordeonSection<TaxableEvents>
    {
#pragma warning disable 649
        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.deleteTaxableEvents()']")]
        IWebElement deleteSelectedButton;
        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        IWebElement gridContainer;
#pragma warning restore 649

        public UiGrid Grid;

        ILineWriter output;
        public TaxableEvents(IWebElement element, ILineWriter output) 
            : base(element, output)
        {
            this.output = output;
            PageFactory.InitElements(element, this);
            Grid = new UiGrid(gridContainer, output);
        }

        public void ClickDeleteSelected()
        {
            deleteSelectedButton.Click();
        }
    }
}
