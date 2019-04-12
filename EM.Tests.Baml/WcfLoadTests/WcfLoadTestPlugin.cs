using Microsoft.VisualStudio.TestTools.LoadTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.Baml.WcfLoadTests
{
    public class WcfLoadTestPlugin : ILoadTestPlugin
    {
        LoadTest loadTest;

        public void Initialize(LoadTest loadTest)
        {
            this.loadTest = loadTest;
            loadTest.TestStarting += new EventHandler<TestStartingEventArgs>(TestStarting);
        }

        public void TestStarting(object sender, TestStartingEventArgs eventArgs)
        {
            foreach (var kv in loadTest.Context)
                eventArgs.TestContextProperties.Add(kv.Key, kv.Value);
        }
    }
}
