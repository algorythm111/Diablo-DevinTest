using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Portal2
{
    public class EsppEnrollModal : ModalWindow<EsppEnrollModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".modal-footer button:nth-child(1)")]
        private IWebElement enrollButton;

        [FindsBy(How = How.CssSelector, Using = ".modal-footer button:nth-child(2)")]
        private IWebElement closeButton;

#pragma warning restore 649
        #endregion


        public EsppEnrollModal(IWebDriver driver)
            : base(driver)
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            return base.EvaluateLoadedStatus();
        }

        public Portal2Espp Enroll()
        {
            enrollButton.Click();
            return new Portal2Espp(driver).Load();
        }

        public Portal2Espp Close()
        {
            closeButton.Click();
            return new Portal2Espp(driver).Load();
        }
    }
}
