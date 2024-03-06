using System;
using System.Collections.Generic;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.ESPP.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPDisposition : BaseEntity
    {
        public int DispositionId { get; set;}
        public int DispositionSequenceNumber { get; set; }
        public string DispositionNumber { get; set; }
        public EquityHolder EquityHolder { get; set; }
        public ESPPDispositionType DispositionType { get; set; }
        public DateTime DispositionDate { get; set; }
        public decimal Shares { get; set; }
        public decimal? DispositionPrice { get; set; }
        public decimal? ShippingAndHandling { get; set; }
        public decimal? BrokerFees { get; set; }
        public decimal? TransactionFees { get; set; }
        public decimal? SecFee { get; set; }
        public decimal? Commission { get; set; }
        public string FeesPaid { get; set; }
        public decimal? TotalFees { get; set; }
        public decimal? TotalLotShares { get; set; }
        public decimal? TotalOrdinaryIncome { get; set; }
        public decimal? TotalCapitalGains { get; set; }
#nullable enable
        public string? DispositionCurrency { get; set; }
#nullable disable
        public List<ESPPDispositionPurchaseLot> DispositionPurchaseLots { get; set; }

        public ESPPDisposition()
        {
            DispositionPurchaseLots = new List<ESPPDispositionPurchaseLot>();
        }

        [Transaction]
        public ISaveResult Save(int userId, IESPPValidationRepository validatonRepo, IESPPDispositionsRepository repo)
        {
            var validationResult = Validate(validatonRepo);
            IsValid = validationResult.IsValid;
            if (IsValid)
            {
                return repo.SaveEsppDisposition(userId, this);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        [Transaction]
        public ValidationResult Validate(IESPPValidationRepository repo)
        {
            var validator = new ESPPDispositionValidator(repo);
            var validationResult = validator.Validate(this);
            return validationResult;
        }

    }
}
