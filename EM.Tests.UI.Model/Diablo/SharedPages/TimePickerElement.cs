using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Internal;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    public class TimePickerElement : IWrapsElement
    {
        private IWebDriver driver;

        #region Elements

        private IWebElement hour => WrappedElement.FindElement(By.Name("time_HH"));
        private IWebElement minute => WrappedElement.FindElement(By.Name("time_MM"));
        private IWebElement meridiemButton => WrappedElement.FindElement(By.CssSelector("md-meridiem md-select-value .md-select-icon"));
        private IWebElement meridiemText => WrappedElement.FindElement(By.CssSelector("md-meridiem md-select-value .md-text"));
        private IWebElement meridiemPopup => driver.FindElements(By.CssSelector(".md-select-menu-container.md-active md-select-menu")).FirstOrDefault();
        private IWebElement am => meridiemPopup.FindElement(By.CssSelector("md-option[value='AM']"));
        private IWebElement pm => meridiemPopup.FindElement(By.CssSelector("md-option[value='PM']"));

        #endregion

        public IWebElement WrappedElement { get; }

        public TimePickerElement(IWebDriver driver, IWebElement element)
        {
            if (element == null)
                throw new ArgumentNullException(nameof(element));

            this.driver = driver;
            WrappedElement = element;
        }

        public void ClickMeridiemButton()
        {
            meridiemButton.Click();
            new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => meridiemPopup != null && meridiemPopup.IsDisplayed());
        }

        public bool IsMeridiemPopupDisplayed() => meridiemPopup != null && meridiemPopup.IsDisplayed();

        public TimePickerElement Enter(TimeSpan time)
        {
            hour.Set((time.Hours % 12).ToString());
            minute.Set(time.Minutes.ToString());

            meridiemButton.Click();
            new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => meridiemPopup != null && meridiemPopup.IsDisplayed());

            if ((time.Hours / 12) % 2 == 0)
                am.Click();
            else
                pm.Click();
            new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => meridiemPopup == null);

            return this;
        }

        public TimeSpan Value()
        {
            var result = new TimeSpan(int.Parse(hour.Value()), int.Parse(minute.Value()), 0);

            var selectedMeridiem = meridiemText.Value();
            if (selectedMeridiem == "PM")
                result = result.Add(new TimeSpan(12, 0, 0));
            else if (selectedMeridiem != "AM")
                throw new InvalidOperationException("AM/PM is not selected");

            return result;
        }

        public bool IsEmpty()
        {
            return string.IsNullOrEmpty(hour.Value()) && string.IsNullOrEmpty(minute.Value());
        }
    }
}
