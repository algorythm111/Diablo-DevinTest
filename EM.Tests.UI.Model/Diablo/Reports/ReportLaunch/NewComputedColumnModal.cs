using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class NewComputedColumnModal : BaseEmPage<NewComputedColumnModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Name)]
        IWebElement calculationdialog_column_label;

        [FindsBy(How = How.ClassName)]
        IWebElement calculation_dialog_advanced_expression; // EnterExpression

        [FindsBy(How = How.CssSelector, Using = ".actuate-widget-btn.btn-primary")]
        IWebElement okButton; //OK button

#pragma warning restore 649
        #endregion

        public NewComputedColumnModal(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(10))
        {
        }

        protected override void ExecuteLoad()
        {
            // 
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(calculationdialog_column_label);
            return true;
        }

        public NewComputedColumnModal EnterColumnLabel(string value)
        {
            calculationdialog_column_label.Set(value);
            return this;
        }

        public NewComputedColumnModal SelectFunction(string value)
        {
            driver.FindElement(By.CssSelector($"[title='{value}']")).Click();
            return this;
        }

        public NewComputedColumnModal EnterExpression(string value)
        {
            calculation_dialog_advanced_expression.Set(value);
            calculation_dialog_advanced_expression.SendKeys(Keys.Enter);
            return this;
        }

        public ReportsLoader Ok()
        {
            okButton.Click();
            return new ReportsLoader(driver, null).Load();
        }

    }
}