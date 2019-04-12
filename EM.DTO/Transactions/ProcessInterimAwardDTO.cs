using System;
using System.Collections.Generic;

namespace EM.DTO.Transactions
{

    public class ProcessInterimAwardDTO
    {

        public List<InterimAwardDTO> Awards { get; set; }
        public List<DateTime> MarketPriceZeros { get; set; }

        public DateTime? OverrideEventDate { get; set; }
        public decimal? OverrideTaxCompensationFmv { get; set; }
        public decimal? OverrideWhtcFmv { get; set; }

        public string MarketpriceZeroMessage { get; set; }
        public bool IsWithoutMarketPrice { get; set; }
        public bool IsPlansWithoutFmvRecords { get; set; }
        public string PlansWithoutFmvRecordsMessage { get; set; }
        public string RsTaxEventTypeCode { get; set; }
    }
}