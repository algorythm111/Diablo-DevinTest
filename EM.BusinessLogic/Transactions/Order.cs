using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Transactions
{
    public class Order : BaseEntity
    {
        public int OrderSequenceNumber { get; set; }
        public int ExerciseSequenceNumber { get; set; }
        public int? FIXOrderId { get; set; }
        public string ClientExerciseId { get; set; }
        public int SecurityId { get; set; }
        public int? EquityholderId { get; set; }
        public int CompanyId { get; set; }
        public int? ExerciseId { get; set; }
        public int? BrokerId { get; set; }
        public string ParticipantName { get; set; }
        public string ParticipantCode { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public decimal? ExercisedShares { get; set; }
        public ExerciseStatus ExerciseStatus { get; set; }
        public string BrokerNameAtOrder { get; set; }
        public string BrokerOrderId { get; set; }
        public string BrokerStatus { get; set; }
        public string StatusMessage { get; set; }
        public DateTime? OrderSubmission { get; set; }
        public DateTime OrderExpiration { get; set; }
        public int? AdvisorId { get; set; }
        public string AdvisorNameAtOrder { get; set; }
        public string Ticker { get; set; }
        public decimal? RequestedLimitPrice { get; set; }
        public decimal RequestedShares { get; set; }
        public decimal FilledQuantity { get; set; }
        public decimal FilledPrice { get; set; }
        public bool Form10B51Filed { get; set; }
        public bool Form144Filed { get; set; }
        public TransactionType TransactionType { get; set; }
        public OrderActionType OrderActionType { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public DateTime LastOrderStatusUpdate { get; set; }
        public OrderCancellationReason? OrderCancellationReason { get; set; }
        public bool OrderCancellationRejected { get; set; }
        public AwardPaymentMethod AwardPaymentMethod { get; set; }
        public TaxPaymentMethod TaxPaymentMethod { get; set; }
        public ShareElectionMethod ShareElectionMethod { get; set; }
        public string DestinationAccountNumber { get; set; }
        public string OrderComments { get; set; }
        public DateTime SystemEntryDate { get; set; }
        public string ExerciseErrorMessage { get; set; }
        public int? AssociatedGrantId { get; set; }
        public int? AssociatedAwardId { get; set; }
        public DateTime LastUpdate { get; set; }
        public int? FirstElectedSaveUserId { get; set; }
        public int? FirstElectedSaveRoleId { get; set; }
        public DateTime? FirstElectedSaveDate { get; set; }

        public DateTime? SameDaySaleDate { get; set; }
        public bool ReleaseForSettlement { get; set; }
        public DateTime? SettlementDate { get; set; }
        public decimal SalePrice { get; set; }
        public decimal GrossProceeds { get; set; }
        public DateTime? BustedTradeDate { get; set; }
        public DateTime? LimitOrderExpiration { get; set; }
        public DateTime? OrderCancellationDate { get; set; }
        public Advisor Advisor { get; set; }

        public List<FixOrder> FixOrderDetails { get; set; }

        public Order()
        {
            FixOrderDetails = new List<FixOrder>();
        }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new OrderValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
