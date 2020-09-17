using System;

namespace EM.BusinessLogic.Documents.Queries
{
    public class CertificateRepresentationPackageQuery : DocumentPackageQuery
    {
        public DateTimeOffset? EffectiveDate { get; set; }
    }
}
