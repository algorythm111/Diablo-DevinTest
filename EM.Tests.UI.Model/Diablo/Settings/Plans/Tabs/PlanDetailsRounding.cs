using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs
{
    public class PlanDetailsRounding : BaseEmPage<PlanDetailsRounding>
    {
        private const string PATH_START = "/em/Settings/Plan/Detail";
        private const string FRAGMENT = "/Rounding";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-form='roundingForm']")]
        private IWebElement roundingForm;

        [FindsBy(How = How.Id)]
        private IWebElement sharePrecision;

#pragma warning restore 649
        #endregion

        public int SharePrecision => int.Parse(sharePrecision.Value());
        public PlanDetailsRounding SetSharePrecision(int value) => EnterValue(sharePrecision, value.ToString());

        private ILoadableComponent parentPage;
        private int? id;
        private string path;

        public PlanDetailsRounding(IWebDriver driver)
            : this(driver, null, null) { }

        public PlanDetailsRounding(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;
            if (id.HasValue) this.path = id < 0 ? PATH_START : $"{PATH_START}/{id}";
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.FragmentEqual(FRAGMENT);
            if (path != null) this.PathEqual(path);
            this.ElementDisplayed(roundingForm);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[Rounding] Spinner is displayed";
                return false;
            }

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
    }
}
