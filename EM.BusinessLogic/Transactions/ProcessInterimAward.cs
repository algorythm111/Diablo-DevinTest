using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessInterimAward : ProcessOverride
    {
        public ProcessInterimAward()
        {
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

        public DateTime? RepurchaseDate { get; set; }

        public string PlansWithoutFmvRecordsMessage
            =>
            IsPlansWithoutFmvRecords
                ? @"Process Vesting cannot continue until All Plans have FMV definitions set up at the plan level."
                : string.Empty;

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new ProcessInterimAwardValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Transaction]
        public ISaveResult ProcessPiuRepurchase(IEventRepository eventRepository, int companyId, int userId)
        {
            if (IsValid)
            {
                return eventRepository.ProcessPiuRepurchase(companyId, userId, this);
            }

            var result = Validate();
            if (result.IsValid)
            {
                return ProcessPiuRepurchase(eventRepository, companyId, userId);
            }

            var errFac = new ResultErrorFactory();
            var saveResult = errFac.GetErrorResult(result);
            return saveResult;
        }

    }
}