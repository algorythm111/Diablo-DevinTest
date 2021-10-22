using System;
using System.Collections.Generic;

namespace EM.DTO.Transactions
{

    public class ProcessInterimAwardDTO : ProcessOverrideDTO
    {

        public List<InterimAwardDTO> Awards { get; set; }
        public List<DateTime> MarketPriceZeros { get; set; }

        public string MarketpriceZeroMessage { get; set; }
        public bool IsWithoutMarketPrice { get; set; }
        public bool IsPlansWithoutFmvRecords { get; set; }
        public string PlansWithoutFmvRecordsMessage { get; set; }
        public string RsTaxEventTypeCode { get; set; }
        public DateTime? RepurchaseDate { get; set; }
        public int? DivEquivalentsId { get; set; }
    }
}