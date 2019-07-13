using EM.Tests.UI.Model.Components;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.TestBase
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class IgnoreDriverAttribute : NUnitAttribute, IApplyToTest
    {
        private readonly Type driverType;
        private readonly string ignoreReason = string.Empty;

        public IgnoreDriverAttribute(Type browser)
        {
            this.driverType = browser;
        }

        public IgnoreDriverAttribute(Type browser, string reason)
            : this(browser)
        {
            this.ignoreReason = reason;
        }

        public Type Value
        {
            get { return driverType; }
        }

        public string Reason
        {
            get { return ignoreReason; }
        }

        public void ApplyToTest(Test test)
        {
            if (test.RunState != RunState.NotRunnable)
            {
                List<Attribute> ignoreAttributes = new List<Attribute>();
                if (test.IsSuite)
                {
                    Attribute[] ignoreClassAttributes = test.TypeInfo?.GetCustomAttributes<IgnoreDriverAttribute>(true);
                    if (ignoreClassAttributes != null && ignoreClassAttributes.Length > 0)
                    {
                        ignoreAttributes.AddRange(ignoreClassAttributes);
                    }
                }
                else
                {
                    IgnoreDriverAttribute[] ignoreMethodAttributes = test.Method?.GetCustomAttributes<IgnoreDriverAttribute>(true);
                    if (ignoreMethodAttributes != null && ignoreMethodAttributes.Length > 0)
                    {
                        ignoreAttributes.AddRange(ignoreMethodAttributes);
                    }
                }

                foreach (Attribute attr in ignoreAttributes)
                {
                    IgnoreDriverAttribute driverToIgnoreAttr = attr as IgnoreDriverAttribute;
                    if (driverToIgnoreAttr != null && IgnoreTestForDriver(driverToIgnoreAttr.Value))
                    {
                        string ignoreReason = "Ignoring driver " + EnvironmentManager.Instance.DriverType.Name;
                        if (!string.IsNullOrEmpty(driverToIgnoreAttr.Reason))
                        {
                            ignoreReason = ignoreReason + ". " + driverToIgnoreAttr.Reason;
                        }

                        test.RunState = RunState.Ignored;
                        test.Properties.Set(PropertyNames.SkipReason, ignoreReason);
                    }
                }
            }
        }

        private bool IgnoreTestForDriver(Type driverToIgnore)
        {
            return driverToIgnore.Equals(EnvironmentManager.Instance.DriverType);
        }
    }
}
