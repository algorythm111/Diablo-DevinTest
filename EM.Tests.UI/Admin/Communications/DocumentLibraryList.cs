using EM.Entities.Enums;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Communication.DocumentLibrary;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Admin.Communications
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class DocumentLibraryList : BaseDiabloTest
    {
        [Test]
        public void DocumentLibraryListOpenDetails()
        {
            var grantPackageCode = GetNextName();
            var filePath = EnvironmentManager.Instance.GetInputFile("document.docx");
            const string contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

            // Create GrantPackageCode
            var lookup = LookupFactory.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, grantPackageCode);
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            // Create Document
            var document = DocumentFactory.CreateGrantPackageDocument(GetNextName(), (int)DocumentCategory.Miscellaneous, lookup.Id);
            document.DocumentDescription = GetNextName();
            document.Id = TestTemporaryEntities.CreateDocument(document, filePath, contentType);
            document = ApiClient.GetDocumentDetails(document.Id);

            DocumentLibrary.Load();
            var details = DocumentLibrary.Open(document.DocumentCode);
            Assert.Multiple(() =>
            {
                Assert.That(details.Id, Is.EqualTo(document.Id));
                Assert.That(details.FileName, Is.EqualTo(document.FileName));
                Assert.That(details.DocumentCode, Is.EqualTo(document.DocumentCode));
                Assert.That(details.DocumentName, Is.EqualTo(document.DocumentName));
                Assert.That(details.DocumentDescription, Is.EqualTo(document.DocumentDescription));
                Assert.That(details.MergeTypeDocument.Selected, Is.EqualTo(document.MergeTypeDocument));
                Assert.That(details.PublicFlag.Selected, Is.EqualTo(document.PublicFlag));
            });
        }
    }
}
