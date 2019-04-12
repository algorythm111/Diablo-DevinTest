using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans
{
    public class EsppPlanDetailFmv : BaseEmPage<EsppPlanDetailFmv>
    {
        private const string PATH_START = "/em/Settings/EsppPlans/Detail";
        private const string FRAGMENT = "/FMV";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".card-body > div > .col-sm-3:nth-child(1)")]
        private IWebElement label1;
        [FindsBy(How = How.CssSelector, Using = ".card-body > div > .col-sm-3:nth-child(2)")]
        private IWebElement label2;
        [FindsBy(How = How.CssSelector, Using = ".card-body > div > .col-sm-3:nth-child(3)")]
        private IWebElement label3;
        [FindsBy(How = How.CssSelector, Using = ".card-body > div > .col-sm-3:nth-child(4)")]
        private IWebElement label4;

#pragma warning restore 649
        #endregion

        private readonly int? id;
        private readonly ILoadableComponent parentPage;
        private readonly string path;

        public EsppPlanDetailFmv(IWebDriver driver)
            : this(driver, null, null) { }

        public EsppPlanDetailFmv(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.id = id;
            this.parentPage = parentPage;
            this.path = id >= 0 ? PATH_START + "/" + id : id != null ? PATH_START : null;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.FragmentEqual(FRAGMENT);
            if (path != null)
            {
                this.PathEqual(path);
            }
            EnsureSpinnerInactive();

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && path != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
        }

        public string Label1 => label1.Value();
        public string Label2 => label2.Value();
        public string Label3 => label3.Value();
        public string Label4 => label4.Value();
    }
}
