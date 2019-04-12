using log4net;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Portal2
{
    [SetUpFixture]
    public class SetUpFixture
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(SetUpFixture));

        [OneTimeSetUp]
        public void RunBeforeAllTests()
        {
            
        }

        [OneTimeTearDown]
        public void RunAfterAllTests()
        {
        }
    }
}
