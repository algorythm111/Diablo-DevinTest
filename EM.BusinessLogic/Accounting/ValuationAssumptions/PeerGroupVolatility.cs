using System;
using System.Collections.Generic;
using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Utilities.Extensions;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Accounting.ValuationAssumptions
{
    public class PeerGroupVolatility : BaseEntity
    {
        public int CompanyId { get; set; }
        public DateTime CalculationStartDate { get; set; }
        public DateTime CalculationEndDate { get; set; }
        public Decimal DurationYears { get; set; }
        public VolatilityCalculationFrequency Frequency { get; set; }
        public decimal WeightedAverageVolatility { get; set; }
        public List<PeerGroupCalcTicker> PeerGroupTickers { get; set; }

        public PeerGroupVolatility()
        {
            PeerGroupTickers = new List<PeerGroupCalcTicker>();
        }

        [Transaction]
        public decimal CalculateWeightedAverageVolatility()
        {
            var averageVolatility = new decimal();
            foreach (var ticker in PeerGroupTickers)
            {
                averageVolatility = averageVolatility + ((ticker.TickerWeightingPercent*ticker.PeriodVolatility)/100).ToDecimal();
            }
            
            return averageVolatility;
        }

        [Transaction]
        public ISaveResult Save(IAccountingRepository accountingRepository, int userId, int sessionId)
        {
            if (IsValid)
            {
                return accountingRepository.SavePeerGroupCalculation(this, userId, sessionId);
            }
            var result = Validate(accountingRepository);
            if (result.IsValid)
            {
                return Save(accountingRepository, userId, sessionId);
            }

            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        [Trace]
        private ValidationResult Validate(IAccountingRepository repo)
        {
            var validator = new PeerGroupVolatilityValidator(repo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
