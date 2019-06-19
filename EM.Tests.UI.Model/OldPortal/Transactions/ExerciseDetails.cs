using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.OldPortal
{
    public class ExerciseDetails : BaseEmPage<ExerciseDetails>
    {
        static readonly string FRAGMENT = "/grants/exercise-payment";
        readonly ILoadableComponent parentPage;

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "pre.ng-binding.ng-scope")]
        IWebElement paymentInstructions;

#pragma warning restore 649
        #endregion

        public ExerciseDetails(IWebDriver driver)
            : this(driver, null) { }

        public ExerciseDetails(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PortalHelper.PortalPath);
            this.FragmentContains(FRAGMENT);

            if (PortalHelper.IsPortalSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ExerciseDetails] Spinner is displayed";
                return false;
            }

            this.ElementDisplayed(paymentInstructions); // TODO test if this appears everytime

            return true;
        }

        protected override void ExecuteLoad()
        {
            // todo
        }

        public string PaymentInstructions => paymentInstructions.Text;
    }
}
