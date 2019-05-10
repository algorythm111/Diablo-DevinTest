using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class BankingCycleEventList : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void BankingCycleEventListHeaders_TC36871()
        {
            var expectedHeaders = new[]
            {
                "NAME",
                "PARTICIPANT ID",
                "GRANT NUMBER",
                "GRANT TYPE",
                "GRANT DATE",
                "BEGIN DATE",
                "END DATE",
                "METRIC NAME",
                "EVENT TARGET SHARES",
                "FINAL PERF FACTOR",
                "CANCELLED SHARES",
                "INCREMENTAL SHARES",
                "SHARES AFTER FACTOR APPLIED"
            };

            BankingCycleEvents.Load();
            var headers = BankingCycleEvents.Grid.Headers;
            Assert.That(headers, Is.SupersetOf(expectedHeaders));
        }
    }
}
