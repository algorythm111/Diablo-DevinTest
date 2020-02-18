using System.IO;
using EM.Services.Helpers;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.UtilityTests
{
    public class FileSystemTests
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void SynchronizeCompanyFilesTest()
        {
            decimal companyId = 109671; // this has images. healthcare reit

            var pathProvider = new TestPathProvider(@"c:\temp");
            var fileSync = new FileSynchronizer("", pathProvider);

            fileSync.SynchronizeCompanyFiles(companyId,false);

            // there should be a file in c:\temp\images
            string path = Path.Combine(pathProvider.TestingPath, "images", companyId + ".png");
            bool exists = File.Exists(path);

            // now cleanup the file if it exists
            if (exists)
            {
                File.Delete(path);
            }

            Assert.Equal(true,exists);

        }


    }
}
