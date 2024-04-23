using EM.BusinessLogic.Documents;
using EM.DTO.Documents.Enums;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class DocumentManagementRepositoryTests : BaseTest
    {
        [Trait("TestCategory", "UnitTest")]
        [Theory]
        [InlineData("", true)]
        [InlineData("<html></html>", true)]
        [InlineData("<c", false)]
        [InlineData("<c>", false)]
        [InlineData("%PDF-1.4\r\n%Óëéá\r\n1 0 obj\r\n<</Creator", false)]
        public void HasHtmlParseErrorsTest(string input, bool expectedResult)
        {
            var bytes = Encoding.UTF8.GetBytes(input);
            var result = DocumentManagementRepository.HasHtmlParseErrors(bytes);
            Assert.Equal(expectedResult, result);
        }

        [Trait("TestCategory", "UnitTest")]
        [Theory]
        [InlineData("", false)]
        //[InlineData("<html></html>", false)]
        [InlineData("<c", false)]
        [InlineData("<c>", false)]
        [InlineData("%PDF-1.4\r\n%Óëéá\r\n1 0 obj\r\n<</Creator", false)]
        public void IsValidMsDocFileTest(string input, bool expectedResult)
        {
            var bytes = Encoding.UTF8.GetBytes(input);
            var result = DocumentManagementRepository.IsValidMsDocFile(bytes);
            Assert.Equal(expectedResult, result);
        }

        [Fact(Skip = "DEV test")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CanConvert()
        {
            var returnFormat = DocumentFormat.PDF;
            var dic = new Dictionary<string, string>();
            var data = Encoding.UTF8.GetBytes("<html></html>");
            Document document = new Document()
            {
                CategoryId = 1,
                ContentLength = data.Length,
                ContentType = "text/html",
                Data = data,
                Description = "",
                DocId = 1,
                DocumentIndex = 1,
                FileName = "document.html",
                Id = 1,
                Name = "",
                UseMergeTags = true,
            };

            DocumentManagementRepository.GetMergedDocument(returnFormat, document, null, null, 0, dic, dic, "", "");
        }
    }
}
