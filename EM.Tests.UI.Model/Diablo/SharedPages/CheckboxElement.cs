using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Internal;
using System;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    public class CheckboxElement : IWrapsElement
    {
        private readonly IWebElement element;
        private readonly By inpulLocator = By.TagName("input");
        private readonly By labelLocator = By.TagName("label");

        /// <summary>
        /// Provides a convenience method for manipulating the Diablo checkbox element
        /// </summary>
        /// <param name="element">The element to be wrapped</param>
        /// <exception cref="ArgumentNullException">Thrown when the <see cref="IWebElement"/> object is <see langword="null"/></exception>
        public CheckboxElement(IWebElement element)
        {
            if (element == null)
            {
                throw new ArgumentNullException(nameof(element), "element cannot be null");
            }

            this.element = element.TagName.Equals("input") ? element.FindElement(By.XPath("./..")) : element;
        }

        public IWebElement WrappedElement => element;

        public string LabelText => element.FindElement(labelLocator).Text;

        public bool Selected => element.FindElement(inpulLocator).Selected;

        public bool Enabled => element.FindElement(inpulLocator).Enabled;

        public void Select()
        {
            SetSelect(true);
        }

        public void Deselect()
        {
            SetSelect(false);
        }

        public void SetSelect(bool select)
        {
            if (select != this.Selected)
            {
                element.FindElement(labelLocator).ScrollToCenter().ClickOnceReady(5);
            }
        }
    }
}
