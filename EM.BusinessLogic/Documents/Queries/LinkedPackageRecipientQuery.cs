using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Equityholders.Queries;
using System;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LinkedPackageRecipientQuery
    {
        public PackageRecipientQuery PackageRecipient { get; set; }
        public PackageRecipientLinkQuery PackageRecipientLink { get; set; }
        public PackageEnvelopeQuery PackageEnvelope { get; set; }
        public PackageEnvelopeRecipientQuery PackageEnvelopeRecipient { get; set; }
        public PackageEnvelopeRecipientLinkQuery PackageEnvelopeRecipientLink { get; set; }
        public CompanyContactQuery CompanyContactQuery { get; set; }
        public EquityHolderQuery EquityHolder { get; set; }

        public class PackageRecipientLinkQuery
        {
            public RecipientLinkType LinkType { get; set; }
            public int PackageRecipientLinkId { get; set; }
        }

        public class PackageEnvelopeQuery
        {
            public int Id { get; set; }
            public DateTimeOffset EnvelopeStatusLastModDateTime { get; set; }
            public EnvelopeStatus EnvelopeStatus { get; set; }
            public int SequenceNumber { get; set; }
        }

        public class PackageEnvelopeRecipientQuery
        {
            public RecipientRole RecipientRole { get; set; }
            public RecipientType RecipientType { get; set; }
            public RecipientAuth AuthType { get; set; }
            public int RecipientIndex { get; set; }
            public int SignOrder { get; set; }
        }

        public class PackageEnvelopeRecipientLinkQuery
        {
            public RecipientLinkType LinkType { get; set; }
        }
    }
}
