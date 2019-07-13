using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    // [Obsolete]
    public abstract class UiAccordeonSection<T> : SlowLoadableComponentEx<T>
        where T : SlowLoadableComponentEx<T>
    {
        IWebElement element;
        ILineWriter output;

        public UiAccordeonSection(IWebElement element, ILineWriter output)
             : base(null, output, TimeSpan.FromSeconds(10))
        {
            this.element = element;
            this.output = output;
            PageFactory.InitElements(element, this);
        }

        protected override void ExecuteLoad()
        {
            //
        }

        protected override bool EvaluateLoadedStatus()
        {
            return element.Displayed && IsExpanded;
        }


        // Or possible to use class value of Expand arrow: if 'glyphicon-chevron-right' - collapsed, if 'glyphicon-chevron-down' - expanded
        public bool IsExpanded => element.GetAttribute("class").Contains("panel-open"); 
    }
}
