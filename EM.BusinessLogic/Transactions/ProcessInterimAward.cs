using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessInterimAward : ProcessOverride
    {
        public ProcessInterimAward()
        {
            //AwardTempData = new AwardTempData();
            Awards = new List<InterimAward>();
            MarketPriceZeros = new List<DateTime>();
        }

        public string RsTaxEventTypeCode { get; set; }

        //public AwardTempData AwardTempData { get; set; }
        public List<InterimAward> Awards { get; set; }
        public List<DateTime> MarketPriceZeros { get; set; }
        public bool IsWithoutMarketPrice => MarketPriceZeros.Any();

        public string MarketpriceZeroMessage
            =>
            MarketPriceZeros.Any()
                ? @"No Market Price exists for the following date(s). Processing cannot occur until a Market Price has been entered for the following date(s):"
                : string.Empty;

        public bool IsPlansWithoutFmvRecords { get; set; }

        public string PlansWithoutFmvRecordsMessage
            =>
            IsPlansWithoutFmvRecords
                ? @"Process Vesting cannot continue until All Plans have FMV definitions set up at the plan level."
                : string.Empty;

        //public ISaveAwardsProcessingResult ProcessRestrictedAwards(IEventRepository eventRepository, int companyId, int userId)
        //{
        //    return eventRepository.ProcessRestrictedAwards(this, companyId, userId);
        //}
    }
}