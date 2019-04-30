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

        protected T EnterValue(IWebElement element, string value)
        {
            element.Set(value);
            return (T)this;
        }

        //protected T EnterValue(IWebElement element, Enum value)
        //{
        //    element.Set(value.GetDescription());
        //    return (T)this;
        //}

        protected decimal GetDecimal(IWebElement element)
        {
            return decimal.Parse(element.Value(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);
        }

        protected T EnterDecimal(IWebElement element, decimal value)
        {
            return EnterValue(element, value.ToString("F"));
        }

        protected int GetInt(IWebElement element)
        {
            return int.Parse(element.Value(), NumberStyles.AllowThousands);
        }

        protected T EnterInt(IWebElement element, int value)
        {
            return EnterValue(element, value.ToString());
        }

        protected DateTime GetDate(IWebElement element)
        {
            return DiabloHelper.ParseDate(element.Value());
        }

        protected DateTime? GetNullableDate(IWebElement element)
        {
            string value = element.Value();
            return value == "" ? (DateTime?)null : DiabloHelper.ParseDate(value);
        }

        protected T EnterDate(IWebElement element, DateTime value)
        {
            return EnterValue(element, DiabloHelper.Date(value));
        }

        protected bool GetCheckBoxSelected(IWebElement element)
        {
            return new CheckboxElement(element).Selected;
        }

        protected T SetCheckBoxSelected(IWebElement element, bool value)
        {
            new CheckboxElement(element).SetSelect(value);
            return (T)this;
        }
    }
}
