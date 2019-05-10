using System;
using NUnit.Framework;

namespace EM.Tests.Core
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
