using EM.Imports.Common.Models.Enums;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Imports
{
    [Trait("TestCategory", "IntegrationTest")]
    public class ImportsIntegrationTests : BaseTest
    {
        [Fact(Skip = "Dev Test")]
        //[Fact]
        [Trait("TestCategory", "DevTest")]
        public void Import()
        {
            this.HangfireJobManager.Import(2910906, "DaniTest", (int)ImportType.UploadDocuments);
        }
    }
}
