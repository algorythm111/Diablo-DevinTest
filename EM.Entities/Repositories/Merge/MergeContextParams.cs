using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using System;

namespace EM.Entities.Repositories.Merge
{
    public class MergeContextParams
    {
        public int CompanyId { get; set; }
        public int EquityHoderId { get; set; }
        public int StockOptionId { get; set; }
        public int RsAwardId { get; set; }
        public int ExerciseId { get; set; }
        public int SecurityIssueId { get; set; }
        public int SeedCapitalIssueId { get; set; }
        public int DocumentPackageId { get; set; } // DOCUMENT_PACKAGE.DOCUMENTPACKAGEID
        public int DocumentEnvelopeId { get; set; } // DOCUMENT_ENVELOPE.DOCUMENTENVELOPEID
        public int DocumentEnvelopeRecipientId { get; set; } // DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENTENVELOPERECIPIENTID
        public int PartnerId { get; set; }
    }
}
