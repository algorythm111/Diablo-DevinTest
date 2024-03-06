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

namespace EM.BusinessLogic.ESPP
{
    public class ESPPDispositionShallow : BaseEntity
    {
        public int DispositionSequenceNumber { get; set; }
        public string DispositionNumber { get; set; }
        public int EquityHolderId { get; set; }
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
#nullable enable
        public string? DispositionCurrency { get; set; }
#nullable disable
    }
}
