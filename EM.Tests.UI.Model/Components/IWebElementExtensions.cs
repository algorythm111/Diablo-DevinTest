using EM.Tests.UI.Model.Diablo;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Internal;
using OpenQA.Selenium.Support.Extensions;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace EM.Tests.UI.Model.Components
{
    public static class IWebElementExtensions
    {
        private const int DEFAULT_TIMEOUT_IN_SECONDS = 15;

        /// <summary>
        /// Inner text of the element excluding child nodes
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static string GetNodeText(this IWebElement element)
        {
            const string script = "return document.evaluate('./text()', arguments[0], null, XPathResult.STRING_TYPE, null).stringValue";
            return element.GetDriver().ExecuteJavaScript<string>(script, element.Unwrap());
        }

        /// <summary>
        /// Inner text of the element including child <span> nodes
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static string GetNodeTextWithSpans(this IWebElement element)
        {
            var nodeText = element.GetNodeText().Trim();
            if (nodeText != "")
            {
                return nodeText;
            }
            else
            {
                var childSpans = element.FindElements(By.TagName("span"));
                return string.Join("", childSpans.Select(e => e.GetNodeText())).Trim();
            }
        }

        /// <summary>
        /// Get value of 'input' elements; selected option of 'select' elements
        /// </summary>
        /// <param name="element">IWebElement with 'input' or 'select' tag</param>
        /// <returns></returns>
        public static string Value(this IWebElement element)
        {
            switch (element.TagName)
            {
                case "select":
                    return new SelectElement(element).SelectedOption.Text;
                case "input":
                case "textarea":
                    return element.GetAttribute("value");
                default:
                    return element.Text;
            }
        }

        public static IReadOnlyList<string> Values(this IWebElement element)
        {
            return new SelectElement(element).Options.Select(e => e.Value()).Where(s => !string.IsNullOrEmpty(s)).ToList().AsReadOnly();
        }

        private static readonly Regex ColorRegex = new Regex(@"(?<=\()[0-9\s,]+(?=\))", RegexOptions.Compiled | RegexOptions.Singleline);

        public static Color BackgroundColor(this IWebElement element)
        {
            string backgroundColor = element.GetCssValue("background-color");
            string colorAsString = ColorRegex.Match(backgroundColor).Value;
            return ColorTranslator.FromHtml(colorAsString);
        }

        /// <summary>
        /// Set value for Select or Input elements
        /// </summary>
        /// <param name="element">Element to update</param>
        /// <param name="text">Value to set</param>
        /// <returns>A self-reference to this <see cref="IWebElement"/></returns>
        public static IWebElement Set(this IWebElement element, string text, bool selectToClear = false)
        {
            if (element.TagName.Equals("select"))
            {
                new SelectElement(element).SelectByText(text);
            }
            else
            {
                if (selectToClear)
                {
                    element.SendKeys(Keys.Control + "a");
                }
                else
                {
                    element.Clear();
                }
                element.SendKeys(text);
            }

            return element;
        }

        public static IWebElement Set(this IWebElement element, DateTime date)
        {
            var dateTimeFormat = element.GetAttribute("uib-datepicker-popup");
            var value = dateTimeFormat != null ? DiabloHelper.Date(date, dateTimeFormat) : DiabloHelper.Date(date);

            // Bug 33322:UX - FMV For Exercise Date on the Stock Option Exercise page sometimes displayes value for a wrong date
            // element.SendKeys(value);

            var value1 = value.Substring(0, value.Length - 1);
            var value2 = value.Substring(value.Length - 1);
            element.SetValue(value1);
            element.SendKeys(Keys.End);
            element.SendKeys(value2);

            return element;
        }

        /// <summary>
        /// Set element value by executing JavaScript
        /// </summary>
        /// <param name="element"></param>
        /// <param name="text"></param>
        /// <returns>A self-reference to this <see cref="IWebElement"/></returns>
        public static IWebElement SetValue(this IWebElement element, object text)
        {
            var script = "arguments[0].value=arguments[1]";
            element.GetDriver().ExecuteJavaScript(script, element.Unwrap(), text);
            return element;
        }

        /// <summary>
        /// Scrolls the <see cref="IWebElement"/> on which it's called into the visible area of the browser window.
        /// </summary>
        /// <param name="element"></param>
        /// <param name="alignToTop">If true, the top of the element will be aligned to the top of the visible area of the scrollable ancestor. This is the default value. If false, the bottom of the element will be aligned to the bottom of the visible area of the scrollable ancestor.</param>
        /// <returns>A self-reference to this <see cref="IWebElement"/></returns>
        public static IWebElement ScrollIntoView(this IWebElement element, bool alignToTop = true)
        {
            var script = "arguments[0].scrollIntoView(arguments[1]);";
            element.GetDriver().ExecuteJavaScript(script, element.Unwrap(), alignToTop);
            return element;
        }

        public static IWebElement ScrollToCenter(this IWebElement element)
        {
            var script = "window.scrollTo(0, arguments[0].getBoundingClientRect().top + window.pageYOffset - (window.innerHeight / 2));";
            element.GetDriver().ExecuteJavaScript(script, element.Unwrap());
            return element;
        }

        public static bool IsImageLoaded(this IWebElement element)
        {
            var script = "return arguments[0].complete && arguments[0].naturalHeight > 0 && arguments[0].naturalWidth > 0;";
            return element.GetDriver().ExecuteJavaScript<bool>(script, element.Unwrap());
        }

        public static bool IsVisibleInViewport(this IWebElement element)
        {
            var script = @"
                    var rect = arguments[0].getBoundingClientRect(); 
                    return  rect.top >= 0 &&
                            rect.left >= 0 &&
                            rect.bottom <= (window.innerHeight || document.documentElement.clientHeight)
                            rect.right <= (window.innerWidth || document.documentElement.clientWidth);
                ";
            return element.GetDriver().ExecuteJavaScript<bool>(script, element.Unwrap());
        }

        public static bool IsReadOnly(this IWebElement element)
        {
            return element.GetAttribute("readonly") != null;
        }

        public static bool IsPassword(this IWebElement element)
        {
            return element.GetAttribute("type").Equals("password", StringComparison.InvariantCultureIgnoreCase);
        }

        /// <summary>
        /// Gets a value indicating whether or not this element is displayed.
        /// </summary>
        /// <param name="elem">Element to get visibility value of</param>
        /// <returns></returns>
        public static bool IsDisplayed(this IWebElement elem)
        {
            return elem.InvokeIgnoringMissingElement(e => e.Displayed);
        }

        /// <summary>
        /// Gets a value indicating whether or not this element is enabled.
        /// </summary>
        /// <param name="elem">Element to get visibility value of</param>
        /// <returns></returns>
        public static bool IsEnabled(this IWebElement elem)
        {
            return elem.InvokeIgnoringMissingElement(e => e.Enabled);
        }

        /// <summary>
        /// true - when IWebElement's class attribute contains give value, false otherwive. Will return false when the element was not found.
        /// </summary>
        /// <param name="element"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool ClassContains(this IWebElement element, string value)
        {
            return element.InvokeIgnoringMissingElement(e => e.GetAttribute("class").Contains(value));
        }

        /// <summary>
        /// Moves the mouse to the specified element.
        /// </summary>
        /// <param name="element">The element to which to move the mouse.</param>
        /// <returns>A self-reference to this <see cref="IWebElement"/></returns>
        public static IWebElement Focus(this IWebElement element)
        {
            new Actions(element.GetDriver()).MoveToElement(element.Unwrap()).Perform();
            return element;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns>A self-reference to this <see cref="IWebElement"/></returns>
        public static IWebElement Click(this IWebElement element, int x, int y)
        {
            var wrappedElement = element.Unwrap();
            var size = wrappedElement.Size;
            var action = new Actions(element.GetDriver());

            var offsetX = x >= 0 ? x : size.Width + x;
            var offsetY = y >= 0 ? y : size.Height + y;

            action.MoveToElement(wrappedElement, offsetX, offsetY).Click().Perform();
            return element;
        }

        /// <summary>
        /// Double-clicks the mouse on the specified element.
        /// </summary>
        /// <param name="element">The element on which to double-click.</param>
        /// <returns>A self-reference to this <see cref="IWebElement"/></returns>
        public static IWebElement DoubleClick(this IWebElement element)
        {
            new Actions(element.GetDriver()).DoubleClick(element.Unwrap()).Perform();
            return element;
        }

        public static IWebElement Unwrap(this IWebElement element)
        {
            var wrapped = element as IWrapsElement;
            if (wrapped != null)
            {
                return wrapped.WrappedElement.Unwrap();
            }
            return element;
        }

        /// <summary>
        /// Gets the <see cref="IWebDriver"/> used to find this element.
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static IWebDriver GetDriver(this IWebElement element)
        {
            var wrapped = element.Unwrap() as IWrapsDriver;
            if (wrapped == null)
            {
                throw new ArgumentException("Element must wrap WebDriver");
            }
            return wrapped.WrappedDriver;
        }

        /// <summary>
        /// Wait until the element is Displayed and return that element
        /// </summary>
        /// <param name="element">An IWebElement</param>
        /// <param name="timeoutInSeconds">Timeout in seconds</param>
        /// <returns>A self-reference to this <see cref="IWebElement"/></returns>
        public static IWebElement WaitDisplayed(this IWebElement element, int timeoutInSeconds = DEFAULT_TIMEOUT_IN_SECONDS)
        {
            var wait = new DefaultWait<IWebElement>(element);
            wait.Timeout = TimeSpan.FromSeconds(timeoutInSeconds);
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            wait.Until(e => e.Displayed);
            return element;
        }

        /// <summary>
        /// Click on the <see cref="IWebElement"/> when it's user-accessible
        /// WARNING! This method is a hack, use as a last resort only! 
        /// Consider using <see cref="SlowLoadableComponent{T}"/> instead.
        /// <seealso cref="LoadableComponent{T}"/> 
        /// </summary>
        /// <param name="element"></param>
        /// <param name="timeoutInSeconds"></param>
        /// <returns>A self-reference to this <see cref="IWebElement"/></returns>
        public static IWebElement ClickOnceReady(this IWebElement element, int timeoutInSeconds = DEFAULT_TIMEOUT_IN_SECONDS)
        {
            element.InvokeOnceReady(e => e.Click(), timeoutInSeconds);
            return element;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        /// <param name="text"></param>
        /// <param name="timeoutInSeconds"></param>
        /// <returns>A self-reference to this <see cref="IWebElement"/></returns>
        public static IWebElement SelectOptionOnceReady(this IWebElement element, string text,
            int timeoutInSeconds = DEFAULT_TIMEOUT_IN_SECONDS)
        {
            element.InvokeOnceReady(e => new SelectElement(e).SelectByText(text), timeoutInSeconds);
            return element;
        }

        [DebuggerStepThrough]
        private static bool InvokeIgnoringMissingElement(this IWebElement element, Func<IWebElement, bool> func)
        {
            try
            {
                return func(element);
            }
            catch (StaleElementReferenceException) { }
            catch (NoSuchElementException) { }
            catch (TargetInvocationException e) when (e.InnerException is NoSuchElementException || e.InnerException is StaleElementReferenceException) { }
            return false;
        }

        [DebuggerStepThrough]
        public static void InvokeOnceReady(this IWebElement element, Action<IWebElement> action, int timeoutInSeconds)
        {
            var wait = new DefaultWait<Action<IWebElement>>(action);
            wait.Timeout = TimeSpan.FromSeconds(timeoutInSeconds);
            wait.IgnoreExceptionTypes(
                typeof(ElementClickInterceptedException),
                typeof(TargetInvocationException),
                typeof(InvalidOperationException),
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException),
                typeof(ElementNotVisibleException));
            wait.Until(a =>
            {
                try
                {
                    a(element);
                }
                catch (WebDriverException e)
                {
                    if (e.Message.Contains("Element is obscured"))
                    {
                        return false;
                    }

                    throw;
                }
                return true;
            });
        }

        [DebuggerStepThrough]
        public static TResult InvokeOnceReady<TResult>(this IWebElement element, Func<IWebElement, TResult> func, int timeoutInSeconds)
        {
            var wait = new DefaultWait<Func<IWebElement, TResult>>(func);
            wait.Timeout = TimeSpan.FromSeconds(timeoutInSeconds);
            wait.IgnoreExceptionTypes(
                typeof(ElementClickInterceptedException),
                typeof(TargetInvocationException),
                typeof(InvalidOperationException),
                typeof(NoSuchElementException),
                typeof(StaleElementReferenceException),
                typeof(ElementNotVisibleException));
            return wait.Until(a =>
            {
                try
                {
                    return a(element);
                }
                catch (WebDriverException e)
                {
                    if (e.Message.Contains("Element is obscured"))
                    {
                        return default(TResult);
                    }

                    throw;
                }
            });
        }
    }
}
