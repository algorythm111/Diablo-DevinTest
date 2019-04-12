using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Components
{
    /// <summary>
    /// Extensions for SelectElements
    /// </summary>
    public static class SelectElementExtensions
    {
        /// <summary>
        /// Select any options with non-empty value
        /// </summary>
        /// <param name="select"></param>
        public static void SelectAny(this SelectElement select)
        {
            foreach (var option in select.Options)
            {
                var text = option.Text;
                if (!string.IsNullOrWhiteSpace(text))
                {
                    select.SelectByText(text);
                    return;
                }
            }
            throw new InvalidOperationException("Select has no matching options");
        }

        [Obsolete]
        /// <summary>
        /// Select value for SelectElement by find VALUE option, containing defined text 
        /// </summary>
        /// <param name="element">Select element</param>
        /// <param name="text">Text to select one</param>
        public static void SelectByTextContaining(this SelectElement element, string text)
        {
            foreach (var option in element.Options)
            {
                var value = option.GetAttribute("value");
                if ((string.IsNullOrEmpty(text) && !string.IsNullOrWhiteSpace(value)) || value.Contains(text))
                {
                    element.SelectByValue(value);
                    return;
                }
            }
            throw new InvalidOperationException("Select has no matching options");
        }
    }
}
