using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Equityholders.Queries;
using EM.BusinessLogic.Exercises.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class DocumentLibraryDocumentQuery
    {
        public DocumentPackageQuery PackageQuery { get; set; }
        public DocumentLibraryEnvelopeDocumentQuery DocumentLibraryEnvelopeDocumentQuery { get; set; }
        public DocumentLibraryPackageDocumentQuery DocumentLibraryPackageDocumentQuery { get; set; }

        public CompanyContactQuery CompanyContact { get; set; }
        public EquityHolderQuery EquityHolder { get; set; }
        public StockOptionExerciseQuery Exercise { get; set; }
        public GrantQuery RsAward { get; set; }
        public GrantQuery StockOption { get; set; }
    }

    public class DocumentLibraryEnvelopeDocumentQuery
    {
        public PackageEnvelopeQuery EnvelopeQuery { get; set; }
        public PackageEnvelopeDocumentQuery EnvelopeDocumentQuery { get; set; }
        public PackageEnvelopeRecipientLinkQuery EnvelopeRecipientLink { get; set; }
    }

    public class DocumentLibraryPackageDocumentQuery
    {
        public PackageRecipientLinkQuery PackageRecipientLinkQuery { get; set; }
        public PackageDocumentQuery PackageDocumentQuery { get; set; }
    }
}
