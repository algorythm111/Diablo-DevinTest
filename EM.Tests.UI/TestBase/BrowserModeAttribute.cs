using System;

namespace EM.Tests.UI.TestBase
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class BrowserModeAttribute : Attribute
    {
        public Browser Browser { get; }
        public BrowserMode Mode { get; }

        public BrowserModeAttribute(Browser browser, BrowserMode mode)
        {
            Browser = browser;
            Mode = mode;
        }
    }
}
