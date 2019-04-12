using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    public class DropdownCalendar : BaseEmPage<DropdownCalendar>
    {
        private IWebElement datePickerElement;
        private IWebElement dropdownButton => datePickerElement.FindElement(By.CssSelector(".date-picker-btn [ng-click='vm.toggleOpen()']"));
        private IWebElement calendar => datePickerElement.FindElement(By.CssSelector("[uib-datepicker]"));
        private IWebElement calendarHeader => datePickerElement.FindElement(By.CssSelector("[uib-datepicker] thead"));

        public DropdownCalendar(IWebElement datePickerElement)
            : base(datePickerElement.GetDriver(), TimeSpan.FromSeconds(15))
        {
            this.datePickerElement = datePickerElement;
        }

        protected override void ExecuteLoad()
        {
            datePickerElement.ScrollToCenter();
            dropdownButton.ClickOnceReady();
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(calendar);

            return true;
        }

        public string GetHeaderBackgroundColor()
        {
            return calendarHeader.GetCssValue("background-color");
        }
    }
}
