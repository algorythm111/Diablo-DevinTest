using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Equityholders.Queries;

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

    }
}
