using System.Collections.Generic;
using EM.DTO.Transactions;

namespace EM.DTO.Awards
{
    public class ISODTO : StockOptionDTO
    {
        public override string AwardType => "ISO"; // enum
        public bool TaxAsNQSO { get; set; }
        public bool RelatedISOSplitGrantPresent { get; set; }
        public bool ExcludeFromISOSplit { get; set; }
        public List<ISODisqualifyingDispositionDTO> ISODisqualifyingDispositions { get; set; }
    }
}
