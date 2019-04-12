using NUnit.Framework;
using System;

namespace EM.Tests.UI.TestBase
{
    /// <summary>
    /// Test Case priority
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    public class PriorityAttribute : PropertyAttribute
    {
        public PriorityAttribute(int level)
            : base(level) { }
    }
}
