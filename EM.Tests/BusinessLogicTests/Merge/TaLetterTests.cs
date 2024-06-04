using System.IO;
using EM.BusinessLogic.Transactions;
using Xunit;

namespace EM.Tests.BusinessLogicTests.Merge
{
    [Trait("TestCategory", "IntegrationTest")]
    public class TaLetterTests
    {
        [Fact]
        public void ConvertTagsTest()
        {
            var path = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Directory.GetCurrentDirectory())), @"Files\MergeTags.docx");
            var outputFileName = Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path) + "-fields" + Path.GetExtension(path));

            var ta = new TaLetter()
            {
                Bytes = File.ReadAllBytes(path),
            };

            var newta = ta.ConvertTagsToMergeFields();

            File.WriteAllBytes(outputFileName, newta.Bytes);
        }
    }
}
