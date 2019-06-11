using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    public class CustomizeColumnsModal : Modal<CustomizeColumnsModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.clickAvailableColumn(aCol, $event)']")]
        private IList<IWebElement> availableColumns;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.clickSelectedColumn(sCol, $event)']")]
        private IList<IWebElement> selectedColumns;

        [FindsBy(How = How.ClassName, Using = "fa-arrow-right")]
        private IWebElement arrowRight;

        [FindsBy(How = How.ClassName, Using = "fa-arrow-left")]
        private IWebElement arrowLeft;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.reset()']")]
        private IWebElement ctrlResetButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.ok()']")]
        private IWebElement ctrlOkButton;

        [FindsBy(How = How.CssSelector, Using = "[ng-click='ctrl.cancel()']")]
        private IWebElement ctrlCancelButton;

#pragma warning restore 649
        #endregion

        public CustomizeColumnsModal(IWebDriver driver)
            : base(driver)
        {
        }

        public void Reset()
        {
            ctrlResetButton.Click();
            WaitForClose();
            System.Threading.Thread.Sleep(1000);
        }

        public void Ok()
        {
            ctrlOkButton.Click();
            WaitForClose();
        }

        public void Cancel()
        {
            ctrlCancelButton.Click();
            WaitForClose();
        }

        public string[] VisibleAvailableColumns => availableColumns.Select(e => e.Text).ToArray();
        public string[] VisibleSelectedColumns => selectedColumns.Select(e => e.Text).ToArray();

        public string[] PickedAvailableColumns => availableColumns.Where(x => x.ClassContains("active")).Select(e => e.Text).ToArray();
        public string[] PickedSelectedColumns => selectedColumns.Where(x => x.ClassContains("active")).Select(e => e.Text).ToArray();

        public CustomizeColumnsModal PickAvailableColumns(params string[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                var xpath = $"//*[@ng-click='ctrl.clickAvailableColumn(aCol, $event)' and normalize-space()='{values[i]}']";
                driver.FindElement(By.XPath(xpath)).Click();
                if (i == 0)
                {
                    new Actions(driver).KeyDown(Keys.Control).Perform();
                }
            }
            new Actions(driver).KeyUp(Keys.Control).Perform();

            if (values.Except(PickedAvailableColumns).Any())
                throw new InvalidOperationException("Failed to pick columns using Ctrl+Click.");

            return this;
        }

        public CustomizeColumnsModal PickSelectedColumns(params string[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                var xpath = $"//*[@ng-click='ctrl.clickSelectedColumn(sCol, $event)' and normalize-space()='{values[i]}']";
                driver.FindElement(By.XPath(xpath)).Click();
                if (i == 0)
                {
                    new Actions(driver).KeyDown(Keys.Control).Perform();
                }
            }
            new Actions(driver).KeyUp(Keys.Control).Perform();

            if (values.Except(PickedSelectedColumns).Any())
                throw new InvalidOperationException("Failed to pick columns using Ctrl+Click.");

            return this;
        }

        public CustomizeColumnsModal MakeColumnsSelected(params string[] values)
        {
            var haveColumnsToAddToSelected = false;
            new Actions(driver).KeyDown(Keys.Control).Perform();
            foreach (string columnName in values)
            {
                var xpathAvailable = $"//*[@ng-click='ctrl.clickAvailableColumn(aCol, $event)' and normalize-space()='{columnName}']";
                var elementAvailable = driver.FindElements(By.XPath(xpathAvailable)).FirstOrDefault();
                if (elementAvailable == null)
                {
                    var xpathSelected = $"//*[@ng-click='ctrl.clickSelectedColumn(sCol, $event)' and normalize-space()='{columnName}']";
                    if (!driver.FindElements(By.XPath(xpathSelected)).Any())
                    {
                        throw new InvalidOperationException($"No such column: '{columnName}'");
                    }
                }
                else
                {
                    elementAvailable.Click();
                    haveColumnsToAddToSelected = true;
                }
            }
            new Actions(driver).KeyUp(Keys.Control).Perform();

            if (haveColumnsToAddToSelected)
            {
                Add();
            }

            if (values.Except(VisibleSelectedColumns).Any())
                throw new InvalidOperationException("Failed to select columns using Ctrl+Click.");

            return this;
        }

        public CustomizeColumnsModal MakeAllColumnsSelected()
        {
            while (VisibleAvailableColumns.Any())
                MakeColumnsSelected(VisibleAvailableColumns);

            return this;
        }

        public string GetItemBackgroundColor(string value)
        {
            var xpath = $"//*[contains(@class, 'list-group-item') and normalize-space()='{value}']";
            var element = driver.FindElement(By.XPath(xpath));
            return element.GetCssValue("background-color");
        }

        public CustomizeColumnsModal Add()
        {
            arrowRight.Click();
            return this;
        }

        public CustomizeColumnsModal Remove()
        {
            arrowLeft.Click();
            return this;
        }

        public CustomizeColumnsModal Add(params string[] values)
        {
            PickAvailableColumns(values);
            return Add();
        }

        public CustomizeColumnsModal Remove(params string[] values)
        {
            PickSelectedColumns(values);
            return Remove();
        }
    }
}