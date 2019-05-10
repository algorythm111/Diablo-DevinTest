using EM.BusinessLogic.Communications;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class DocumentControllerTest : BaseWebDriverTest
    {
        public DocumentControllerTest()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [Test]
        public void Api_DocumentController_GetAllDocuments()
        {
            ApiClient.GetAllDocuments();
        }

        [Test]
        public void Api_DocumentController_CreateAndDeleteDocument()
        {
            const string fileName = "document.html";
            const string category = "Miscellaneous";
            var filePath = EnvironmentManager.Instance.GetInputFile(fileName);

            // Find the category ID by name
            var documentCategories = ApiClient.GetAvailableDocumentCategories();
            var categoryId = documentCategories.First(kv => kv.Value == category).Key;

            // Upload a document
            Document document = new Document
            {
                Category = new DocumentCategory { Id = categoryId },
                DocumentName = GetNextName(),
                EffectiveDate = DateTime.Today
            };
            var documentId = ApiClient.CreateDocument(document, filePath, "text/html").CheckSuccess().CreatedIds.Single();

            // Check that the uploaded document is present in the list of all documents
            Assert.That(ApiClient.GetAllDocuments().Where(d => d.DocumentName == document.DocumentName), Is.Not.Empty);

            // Delete the document
            ApiClient.DeleteDocument(documentId).CheckSuccess();

            // Check that the document is not in the list of all documents
            Assert.That(ApiClient.GetAllDocuments().Where(d => d.DocumentName == document.DocumentName), Is.Empty);
        }
    }
}
