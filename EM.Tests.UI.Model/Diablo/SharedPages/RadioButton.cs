using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Internal;
using System;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    [Obsolete("Use CheckboxElement")]
    public class RadioButton : IWrapsElement
    {
        private readonly IWebElement element;
        private readonly By labelLocator = By.XPath("./following-sibling::label");

        /// <summary>
        /// Provides a convenience method for manipulating the Diablo checkbox element
        /// </summary>
        /// <param name="element">The element to be wrapped</param>
        /// <exception cref="ArgumentNullException">Thrown when the <see cref="IWebElement"/> object is <see langword="null"/></exception>
        public RadioButton(IWebElement element)
        {
            if (element == null)
            {
                throw new ArgumentNullException(nameof(element), "element cannot be null");
            }

            this.element = element;
        }

        public IWebElement WrappedElement
        {
            get { return this.element; }
        }

        public string LabelText
        {
            get { return element.FindElement(labelLocator).Text; }
        }

        public bool Selected
        {
            get { return element.Selected; }
        }

        public void Select()
        {
            SetSelect(true);
        }

        public void Deselect()
        {
            SetSelect(false);
        }

        private void SetSelect(bool select)
        {
            if (select != this.Selected)
            {
                element.FindElement(labelLocator).ClickOnceReady();
            }
        }
    }
}
