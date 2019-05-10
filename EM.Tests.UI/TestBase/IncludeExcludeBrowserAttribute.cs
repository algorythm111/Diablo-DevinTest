using EM.Tests.UI.Model.Components;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core.Configuration;

namespace EM.Tests.UI.TestBase
{
    /// <summary>
    /// Attribute used to white-list a browser
    /// </summary>
    public class IncludeBrowserAttribute : IncludeExcludeBrowserAttribute
    {
        public IncludeBrowserAttribute(Browser browser, string reason = null)
            : base(browser, reason) { }
    }

    /// <summary>
    /// Attribute used to black-list a browser
    /// </summary>
    public class ExcludeBrowserAttribute : IncludeExcludeBrowserAttribute
    {
        public ExcludeBrowserAttribute(Browser browser, string reason = null)
            : base(browser, reason) { }
    }

    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public abstract class IncludeExcludeBrowserAttribute : NUnitAttribute, IApplyToTest
    {
        protected IncludeExcludeBrowserAttribute(Browser browser, string reason)
        {
            Browser = browser;
            Reason = reason;
        }

        public Browser Browser { get; }
        public string Reason { get; }

        public void ApplyToTest(Test test)
        {
            if (test.RunState != RunState.NotRunnable)
            {
                /*
                var attributes = test.IsSuite ?
                    test.TypeInfo?.GetCustomAttributes<IncludeExcludeBrowserAttribute>(true) :
                    test.Method?.GetCustomAttributes<IncludeExcludeBrowserAttribute>(true);
                    */

                List<IncludeExcludeBrowserAttribute> attributes = new List<IncludeExcludeBrowserAttribute>();
                var typeAttributes = test.TypeInfo?.GetCustomAttributes<IncludeExcludeBrowserAttribute>(true);
                var methodAttributes = test.Method?.GetCustomAttributes<IncludeExcludeBrowserAttribute>(true);

                if (typeAttributes != null) attributes.AddRange(typeAttributes);
                if (methodAttributes != null) attributes.AddRange(methodAttributes);

                if (attributes.Any())
                {
                    var includeBrowserAttributes = attributes.Where(x => x is IncludeBrowserAttribute);
                    var excludeBrowserAttributes = attributes.Where(x => x is ExcludeBrowserAttribute);

                    if (excludeBrowserAttributes.Any(a => IsCurrentBrowserEqualTo(a.Browser)))
                    {
                        IgnoreTest(test, excludeBrowserAttributes);
                    }

                    if (includeBrowserAttributes.Any() && !includeBrowserAttributes.Any(a => IsCurrentBrowserEqualTo(a.Browser)))
                    {
                        IgnoreTest(test, includeBrowserAttributes);
                    }
                }
            }
        }

        private static void IgnoreTest(Test test, IEnumerable<IncludeExcludeBrowserAttribute> attributes)
        {
            string reason = "Excluded browser: " + BrowserUtils.FromString(EnvironmentManager.Instance.Browser) + ".";
            var reasons = attributes.Where(x => !string.IsNullOrEmpty(x.Reason)).Select(x => x.Reason);
            if (reasons.Any())
            {
                reason += " " + string.Join("; ", reasons);
            }

            test.RunState = RunState.Ignored;
            test.Properties.Set(PropertyNames.SkipReason, reason);
        }

        private static bool IsCurrentBrowserEqualTo(Browser browser)
        {
            return browser.Equals(Browser.All) || browser.Equals(BrowserUtils.FromString(EnvironmentManager.Instance.Browser));
        }
    }
}
