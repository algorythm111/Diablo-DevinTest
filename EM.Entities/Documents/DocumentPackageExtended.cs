using System;

namespace EM.Entities.Documents
{
    public abstract class DocumentPackageExtended : DOCUMENT_PACKAGE
    {
        public DateTimeOffset? EFFECTIVEDATE { get; set; }
    }
}
