using OpenQA.Selenium;
using OpenQA.Selenium.Internal;
using OpenQA.Selenium.Support.Extensions;
using System;

namespace EM.Tests.UI.Model.Components
{
    public class SessionStorage : IWrapsDriver
    {
        readonly IWebDriver driver;
        readonly IJavaScriptExecutor executor;

        public SessionStorage(IWebDriver driver)
        {
            var javaScriptExecutor = driver as IJavaScriptExecutor;

            if (javaScriptExecutor == null)
            {
                throw new ArgumentException("driver as IJavaScriptExecutor");
            }

            this.executor = javaScriptExecutor;
            this.driver = driver;
        }

        public IWebDriver WrappedDriver => driver;

        public string Key(int key)
        {
            return driver.ExecuteJavaScript<string>("return window.sessionStorage.key(arguments[0]);", key);
        }

        public String GetItem(string key)
        {
            return driver.ExecuteJavaScript<string>("return window.sessionStorage.getItem(arguments[0]);", key);
        }

        public void SetItem(string keyName, string keyValue)
        {
            executor.ExecuteScript("window.sessionStorage.setItem(arguments[0], arguments[1]);", keyName, keyValue);
        }

        public void RemoveItem(string keyName)
        {
            executor.ExecuteScript("window.sessionStorage.removeItem(arguments[0]);", keyName);
        }

        public void Clear()
        {
            executor.ExecuteScript("window.sessionStorage.clear();");
        }
    }
}
