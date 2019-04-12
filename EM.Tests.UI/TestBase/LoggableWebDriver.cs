using EM.Utilities.Extensions;
using log4net;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.Events;
using System;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.TestBase
{
    /// <summary>
    /// Methods for tracing WebDriver events (used for logs)
    /// </summary>
    public class LoggableWebDriver : EventFiringWebDriver
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(LoggableWebDriver));

        /// <summary>
        /// Subscribe for driver events
        /// </summary>
        /// <param name="parentDriver"></param>
        public LoggableWebDriver(IWebDriver parentDriver) : base(parentDriver)
        {
            Navigating += LoggableWebDriver_Navigating;
            FindingElement += LoggableWebDriver_FindingElement;
            ElementClicking += LoggableWebDriver_ElementClicking;
            ElementValueChanging += LoggableWebDriver_ElementValueChanging;
            ScriptExecuting += LoggableWebDriver_ScriptExecuting;
            ExceptionThrown += LoggableWebDriver_ExceptionThrown;
        }

        private void LoggableWebDriver_Navigating(object sender, WebDriverNavigationEventArgs e)
        {
            LogMessage($"Navigating {e.Url}");
        }

        private void LoggableWebDriver_Navigated(object sender, WebDriverNavigationEventArgs e)
        {
            LogMessage($"Navigated {e.Url}");
        }

        private void LoggableWebDriver_FindingElement(object sender, FindElementEventArgs e)
        {
            LogMessage($"FindingElement {e.FindMethod}");
        }

        private void LoggableWebDriver_FindElementCompleted(object sender, FindElementEventArgs e)
        {
            LogMessage($"FindElementCompleted {e.FindMethod}");
        }

        private void LoggableWebDriver_ElementValueChanging(object sender, WebElementEventArgs e)
        {
            LogMessage($"ElementValueChanging {Html(e.Element)}");
        }

        private void LoggableWebDriver_ElementValueChanged(object sender, WebElementEventArgs e)
        {
            LogMessage($"ElementValueChanged {Html(e.Element)}");
        }

        private void LoggableWebDriver_ElementClicking(object sender, WebElementEventArgs e)
        {
            LogMessage($"ElementClicking {Html(e.Element)}");
        }

        private void LoggableWebDriver_ElementClicked(object sender, WebElementEventArgs e)
        {
            LogMessage($"ElementClicked {Html(e.Element)}");
        }

        private void LoggableWebDriver_ScriptExecuting(object sender, WebDriverScriptEventArgs e)
        {
            var logEntry = RemoveLineBreaks(e.Script, " ").Truncate(80, "...");
            LogMessage($"ScriptExecuting {logEntry}");
        }

        private void LoggableWebDriver_ExceptionThrown(object sender, WebDriverExceptionEventArgs e)
        {
            var msg = e.ThrownException.ToString();
            var index = msg.IndexOfAny(Environment.NewLine.ToCharArray());
            msg = index > 0 ? msg.Substring(0, index) : msg;
            LogMessage($"ExceptionThrown {msg}");
        }

        private void LogMessage(string message)
        {
            log.Debug(message);
        }

        private string RemoveLineBreaks(string value, string replacement = "")
        {
            return Regex.Replace(value, @"\r?\n\s*", replacement);
        }

        private string Html(IWebElement element)
        {
            var html = element.ToString();
            try
            {
                html = element.GetAttribute("outerHTML");

                if (element.FindElements(By.XPath(".//*")).Count > 0)
                {
                    var inner = element.GetAttribute("innerHTML");
                    var closingTag = "</" + element.TagName + ">";
                    var innerStart = html.Length - inner.Length - closingTag.Length;
                    html = html.Substring(0, innerStart - 1).Truncate(80, "...") + ">..." + html.Substring(innerStart + inner.Length);
                }

                html = RemoveLineBreaks(html);
            }
            catch (Exception e)
            {
                log.Error("Html(IWebElement)", e);
            }

            return html;
        }
    }
}
