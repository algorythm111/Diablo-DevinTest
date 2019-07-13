using EM.Tests.UI.Model.Components;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace EM.Tests.UI.TestBase
{
    public class NUnitLogger : ILineWriter
    {
        private readonly DateTime timestamp;
        private readonly List<string> messages;

        public NUnitLogger()
        {
            timestamp = DateTime.Now;
            messages = new List<string>();
        }

        public IReadOnlyList<string> Messages => messages.AsReadOnly();

        public void WriteLine(string message)
        {
            var line = Format(message);
            messages.Add(line);
            Debug.WriteLine(line);
            TestContext.WriteLine(line);
        }

        private string Format(string message)
        {
            var delta = DateTime.Now - timestamp;
            var min = (int)delta.TotalMinutes;
            var sec = delta.Seconds;
            var mil = delta.Milliseconds;
            var line = $"({min:00}:{sec:00}.{mil:000}) {message}";
            return line;
        }
    }
}
