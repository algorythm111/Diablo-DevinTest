using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedPackageRecipientQuery : PackageRecipientQuery
    {
        public EnvelopeStatus? EnvelopeStatus { get; set; }
        public DateTime? EnvelopeStatusLastModDateTime { get; set; }
        public int PackageRecipientId { get; set; }
    }

    public class DyanamicPackageRecipientQuery: PackageRecipientQuery
    {
        public int PackageRecipientId { get; set; }
        public RecipientDynamicType? LinkedType { get; set; }
    }
}
