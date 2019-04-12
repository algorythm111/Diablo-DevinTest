using OpenQA.Selenium;
using OpenQA.Selenium.Html5;
using OpenQA.Selenium.Internal;
using OpenQA.Selenium.Support.Extensions;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace EM.Tests.UI.Model.Components
{
    public class WebStorage : IWrapsDriver, ILocalStorage, ISessionStorage
    {
        private readonly IWebDriver driver;
        private readonly string area;

        public static ISessionStorage SessionStorage(IWebDriver driver)
        {
            return new WebStorage(driver, "sessionStorage");
        }

        public static ILocalStorage LocalStorage(IWebDriver driver)
        {
            return new WebStorage(driver, "localStorage");
        }

        private WebStorage(IWebDriver driver, string area)
        {
            var javaScriptExecutor = driver as IJavaScriptExecutor;

            if (javaScriptExecutor == null)
            {
                throw new ArgumentException("driver as IJavaScriptExecutor");
            }

            this.area = area;
            this.driver = driver;
        }

        public IWebDriver WrappedDriver => driver;

        public int Count
        {
            get
            {
                return driver.ExecuteJavaScript<int>($"return window.{area}.length;");
            }
        }

        public string this[int index]
        {
            get
            {
                string keyName = Key(index);
                return this[keyName];
            }
            set
            {
                string keyName = Key(index);
                this[keyName] = value;
            }
        }

        public string this[string keyName]
        {
            get
            {
                return GetItem(keyName);
            }
            set
            {
                SetItem(keyName, value);
            }
        }

        public string Key(int key)
        {
            return driver.ExecuteJavaScript<string>($"return window.{area}.key(arguments[0]);", key);
        }

        public String GetItem(string key)
        {
            return driver.ExecuteJavaScript<string>($"return window.{area}.getItem(arguments[0]);", key);
        }

        public void SetItem(string keyName, string keyValue)
        {
            driver.ExecuteJavaScript($"window.{area}.setItem(arguments[0], arguments[1]);", keyName, keyValue);
        }

        public string RemoveItem(string keyName)
        {
            var value = GetItem(keyName);
            driver.ExecuteJavaScript($"window.{area}.removeItem(arguments[0]);", keyName);
            return value;
        }

        public void Clear()
        {
            driver.ExecuteJavaScript($"window.{area}.clear();");
        }

        public ReadOnlyCollection<string> KeySet()
        {
            // Not working in IE
            //return driver.ExecuteJavaScript<ReadOnlyCollection<string>>($"return Object.keys({area});");

            return driver.ExecuteJavaScript<ReadOnlyCollection<object>>($"return Object.keys({area});").Select(x => x.ToString()).ToList().AsReadOnly();
        }
    }

    public static class WebStorageExtensions
    {
        public static ILocalStorage LocalStorage(this IWebDriver driver)
        {
            var webStorageDriver = driver.Unwrap() as IHasWebStorage;
            if (webStorageDriver != null && webStorageDriver.HasWebStorage)
            {
                return webStorageDriver.WebStorage.LocalStorage;
            }
            else
            {
                return WebStorage.LocalStorage(driver);
            }
        }

        public static ISessionStorage SessionStorage(this IWebDriver driver)
        {
            var webStorageDriver = driver.Unwrap() as IHasWebStorage;
            if (webStorageDriver != null && webStorageDriver.HasWebStorage)
            {
                return webStorageDriver.WebStorage.SessionStorage;
            }
            else
            {
                return WebStorage.SessionStorage(driver);
            }
        }
    }
}
