using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Equityholders.Queries;
using System;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedPackageRecipientQuery : PackageRecipientQuery
    {
        public RecipientLinkType LinkType { get; set; }
        public EnvelopeStatus? EnvelopeStatus { get; set; }
        public DateTimeOffset? EnvelopeStatusLastModDateTime { get; set; }
        public int PackageRecipientId { get; set; }
        public int PackageRecipientLinkId { get; set; }
        public int? SequenceNumber { get; set; }
        public CompanyContactQuery CompanyContactQuery { get; set; }
        public EquityHolderQuery EquityHolder { get; set; }
    }
}
