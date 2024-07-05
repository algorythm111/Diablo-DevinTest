using System.Linq;
using Xunit;

namespace EM.Tests.BackgroundJobsTests
{
    public class TaLetterBackgroundJobsTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UploadTaLetter()
        {
            var logId = Database.TA_LETTER_LOG.OrderByDescending(x => x.LOGID).First().LOGID;
            TaLetterBackgroundJobs.UploadTaLetter(logId);
        }
    }
}
