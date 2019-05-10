using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using NUnit.Framework;
using System.IO;
using System.Linq;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Portal2.Documents
{
    public class AccountDocumentsTests : BasePortal2Test
    {
        [Test]
        public void AccountDocumentTest()
        {
            const string fileName = "Test Acceptance Document.htm";
            const string contentType = "text/html";
            var filePath = EnvironmentManager.Instance.GetInputFile(fileName);
            var fileType = Path.GetExtension(filePath);

            var document = DocumentFactory.CreatePublicDocument(GetNextName(), GetNextName(), (int)DocumentCategory.Participant);
            document.Id = TestTemporaryEntities.CreateDocument(document, filePath, contentType);
            document = ApiClient.GetDocumentDetails(document.Id);

            Page.Documents.Reload();
            var accountDocument = Page.Documents.AccountDocuments.Single(x => x.DocumentTitle == document.DocumentName);
            Assert.That(accountDocument.DocumentTitle, Is.EqualTo(document.DocumentName));
            Assert.That(accountDocument.DocumentDescription, Is.EqualTo(document.DocumentDescription));
            Assert.That(accountDocument.DocumentType, Is.EqualTo(fileType));
            Assert.That(accountDocument.Updated, Is.EqualTo(document.LastModified.Value.Date));
        }

        // TODO statements tests

        // TODO tax statements tests
    }
}
