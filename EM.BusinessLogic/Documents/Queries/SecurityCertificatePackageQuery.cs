using System;

namespace EM.BusinessLogic.Documents.Queries
{
    public class SecurityCertificatePackageQuery : DocumentPackageQuery
    {
        public DateTime? EffectiveDate { get; set; }
    }
}
