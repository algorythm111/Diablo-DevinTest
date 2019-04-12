using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo
{
    public class Typeahead
    {
        private static By spinnerLocator = By.ClassName("fa-spin");
        private readonly IWebElement container;
        private readonly IWebDriver driver;

        public Typeahead(IWebElement container)
        {
            this.container = container;
            this.driver = container.GetDriver();
        }

        public Typeahead Set(string text)
        {
            EnterText(text).Single().Select();
            return this;
        }

        public IReadOnlyList<Match> EnterText(string text)
        {
            container.Set(text);

            var listboxId = container.GetAttribute("aria-owns");
            var listboxLocator = By.CssSelector($"ul#{listboxId}");
            var matchLocator = By.CssSelector($"[id^='{listboxId}-option-']");

            var listboxElement = new WebDriverWait(driver, TimeSpan.FromSeconds(15)).Until(d =>
            {
                if (d.FindElements(spinnerLocator).Any(e => e.IsDisplayed()))
                {
                    return null;
                }

                var noResultsElement = container.FindElements(By.XPath("./..//i[contains(@class, 'glyphicon-remove')]"))
                    .Where(e => e.IsDisplayed()).ToList();
                if (noResultsElement.Any())
                {
                    return noResultsElement.First();
                }
                return d.FindElements(listboxLocator).FirstOrDefault(e => e.IsDisplayed());
            });

            return listboxElement.FindElements(matchLocator).Select(e => new Match(e)).ToList().AsReadOnly();
        }

        public class Match
        {
            private readonly IWebElement element;

            internal Match(IWebElement element)
            {
                this.element = element;
            }

            public bool Active => element.ClassContains("active");
            public string Text => element.Value();

            public Match Focus()
            {
                element.Focus();
                return this;
            }

            public void Select()
            {
                element.Click();
            }
        }
    }
}
