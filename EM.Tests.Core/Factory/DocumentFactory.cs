using System;
using EM.BusinessLogic.Communications;

namespace EM.Tests.Core.Factory
{
    public static class DocumentFactory
    {
        public static Document CreateGrantPackageDocument(string documentName, int categoryId, int grantPackageId, DateTime? effectiveDate = null)
        {
            var date = effectiveDate ?? DateTime.Today;

            var document = new Document
            {
                Category = new DocumentCategory { Id = categoryId },
                DocumentName = documentName,
                EffectiveDate = date,
                GrantPackageDocument = true,
                MergeTypeDocument = true,
            };

            var documentLink = new DocumentLink()
            {
                Id = grantPackageId,
                Type = "grantpackagecode"
            };

            document.Links.Add(documentLink);

            return document;
        }

        public static Document CreatePublicDocument(string documentName, string desccription, int categoryId, DateTime? effectiveDate = null)
        {
            return new Document
            {
                Category = new DocumentCategory { Id = categoryId },
                DocumentName = documentName,
                DocumentDescription = desccription,
                EffectiveDate = effectiveDate ?? DateTime.Today,
                PublicFlag = true,
            };
        }
    }
}
