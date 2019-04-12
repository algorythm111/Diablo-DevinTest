using log4net.Appender;
using log4net.Core;
using NUnit.Framework;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.TestBase
{
    internal class TestOutputAppender : AppenderSkeleton
    {
        private static IDictionary<string, TextWriter> outputWriters = new ConcurrentDictionary<string, TextWriter>();

        public static void StartTestLog()
        {
            outputWriters[TestContext.CurrentContext.Test.ID] = new StringWriter();
        }

        public static string FinishTestLog()
        {
            var writer = outputWriters[TestContext.CurrentContext.Test.ID];
            var log = writer.ToString();

            outputWriters.Remove(TestContext.CurrentContext.Test.ID);
            writer.Dispose();
            return log;
        }

        protected override void Append(LoggingEvent loggingEvent)
        {
            var id = TestContext.CurrentContext.Test.ID;

            if (!outputWriters.ContainsKey(id))
            {
                TestContext.WriteLine("TestOutputAppender.Append called before StartTestLog or after FinishTestLog");
                Layout.Format(TestContext.Out, loggingEvent);
            }
            else
            {
                Layout.Format(outputWriters[id], loggingEvent);
            }
        }
    }
}
