using System;
using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Accounting.ValuationAssumptions
{
    public class PeerGroupCalcTicker : BaseEntity
    {
        public int PeerGroupProfileId { get; set; }
        public int PeerGroupTickerId { get; set; }
        public string TickerSymbol { get; set; }
        public string XIExchangeID { get; set; }
        public string StockExchange { get; set; }
        public string TickerName { get; set; }
        public decimal? TickerWeightingPercent{ get; set; }
        public decimal? PeriodVolatility{ get; set; }
        public DateTime? PriceDate { get; set; }
        public decimal WeightedVolatility => Math.Round((PeriodVolatility ?? 0) * (TickerWeightingPercent ?? 0) / 100, 6);

        [Trace]
        public ISaveResult AddTicker(IAccountingRepository accountingRepository, int companyId, int userId)
        {
            if (IsValid)
            {
                return  accountingRepository.AddProfileTicker(TickerSymbol, StockExchange, companyId, userId);
            }
            var result = Validate();
            if (IsValid)
            {
                return AddTicker(accountingRepository, companyId, userId);
            }

            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new PeerGroupCalcTickerValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
