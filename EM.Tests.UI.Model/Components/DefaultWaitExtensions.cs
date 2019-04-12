using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Components
{
    public static class DefaultWaitExtensions
    {
        public static TResult While<T, TResult>(this DefaultWait<T> defaultWait, Func<T, TResult> condition)
        {
            try
            {
                return defaultWait.Until(condition);
            }
            catch (WebDriverTimeoutException)
            {
            }
            return default(TResult);
        }
    }
}
