using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using System;
using System.Reflection;
using EM.Tests.Core.Configuration;

namespace EM.Tests.UI.Model.Portal2
{
    public abstract class Portal2BasePage<T> : BasePage<T>
        where T : BasePage<T>
    {
        public Portal2NavBar NavBar { get; }

        protected Portal2BasePage(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(60))
        {
            NavBar = new Portal2NavBar(driver);
        }

        protected void Open(string fragment)
        {
            var url = EnvironmentManager.Instance.BaseUrl;
            var path = "/sys/ParticipantPortal2/";
            var builder = new UriBuilder(url);
            if (!string.IsNullOrEmpty(path)) builder.Path = path;
            if (!string.IsNullOrEmpty(fragment)) builder.Fragment = fragment;
            var uri = builder.Uri.ToString();
            driver.Navigate().GoToUrl(uri);
        }

        protected override bool IsLoaded
        {
            get
            {
                bool isLoaded = false;
                try
                {
                    isLoaded = this.EvaluateLoadedStatus();
                    new Angular(driver).WaitForAngular("app-root");
                }
                catch (WebDriverException)
                {
                    return false;
                }
                catch (TargetInvocationException e) when (e.InnerException is WebDriverException)
                {
                    return false;
                }

                return isLoaded;
            }
        }
    }
}
