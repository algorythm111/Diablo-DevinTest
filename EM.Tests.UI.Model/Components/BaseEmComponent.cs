using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Components
{
    public abstract class BaseEmComponent<T> : BaseComponent
         where T : BaseEmComponent<T>
    {
        protected BaseEmComponent(ISearchContext context)
            : base(context)
        {

        }

        public T EnterValue(IWebElement element, string value)
        {
            element.Set(value);
            return (T)this;
        }

        //public T EnterValue(IWebElement element, Enum value)
        //{
        //    element.Set(value.GetDescription());
        //    return (T)this;
        //}

        public decimal GetDecimal(IWebElement element)
        {
            return decimal.Parse(element.Value(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);
        }

        public T EnterDecimal(IWebElement element, decimal value)
        {
            return EnterValue(element, value.ToString("F"));
        }

        public int GetInt(IWebElement element)
        {
            return int.Parse(element.Value(), NumberStyles.AllowThousands);
        }

        public T EnterInt(IWebElement element, int value)
        {
            return EnterValue(element, value.ToString());
        }

        public DateTime GetDate(IWebElement element)
        {
            return DiabloHelper.ParseDate(element.Value());
        }

        public DateTime? GetNullableDate(IWebElement element)
        {
            string value = element.Value();
            return value == "" ? (DateTime?)null : DiabloHelper.ParseDate(value);
        }

        public T EnterDate(IWebElement element, DateTime value)
        {
            return EnterValue(element, DiabloHelper.Date(value));
        }

        public bool GetCheckBoxSelected(IWebElement element)
        {
            return new CheckboxElement(element).Selected;
        }

        public T SetCheckBoxSelected(IWebElement element, bool value)
        {
            new CheckboxElement(element).SetSelect(value);
            return (T)this;
        }
    }
}
