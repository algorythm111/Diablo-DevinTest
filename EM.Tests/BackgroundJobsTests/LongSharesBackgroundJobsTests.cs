using EM.Entities.BackgroundJobs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BackgroundJobsTests
{
    public class LongSharesBackgroundJobsTests : BaseTest
    {
        [Fact(Skip ="Dev Test")]
        [Trait("TestCategory", "Integration")]
        public void CancelPendingBlackoutOrders()
        {
            LongSharesBackgroundJobs.CancelPendingBlackoutOrders();
        }
    }
}
