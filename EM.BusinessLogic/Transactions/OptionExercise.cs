using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.TransactionAttribute;

namespace EM.BusinessLogic.Transactions
{
    public class OptionExercise : BaseEntity
    {
        // other entities
        public int SecurityId { get; set; }
        public int AwardId { get; set; }
        public int EquityHolderId { get; set; }
        public int CompanyId { get; set; }
        public int? BrokerId { get; set; }
        public int? AdvisorId { get; set; }

        // details
        public int SequenceNumber { get; set; }
        public TransactionType TransactionType { get; set;}
        public string ClientExerciseId { get; set;  }
        public ExerciseStatus ExerciseStatus { get; set; }
        public decimal GrantPrice { get; set; }
        public int PlanId { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public DateTime? DateTraded { get; set; }
        public AwardPaymentMethod PaymentMethod { get; set; }
        public TaxPaymentMethod TaxPayment { get; set; }
        public ShareElectionMethod ShareElection { get; set; }
        public RoundingRule? SarRoundingRule { get; set; }
        public RoundingRule? GrantPriceRoundingRule { get; set; }
        public RoundingRule? TaxPaymentRoundingRule { get; set; }
        public RoundingResidualTreatment? UpResidualTreatment { get; set; }
        public RoundingResidualTreatment? DownResidualTreatment { get; set; }
        public decimal TaxableGain { get; set; }
        public DateTime? TaxPaymentDate { get; set; }
        public decimal SharesExercised { get; set; }
        public decimal CashDistributed { get; set; }
        public decimal SharesDistributed { get; set; }
        public bool ApprovalRequired { get; set; }
        public bool IsApproved { get; set; }
        public DateTime? ElectedDate { get; set; }
        public DateTime? ExecutionDate { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public DateTime? SettlementDate { get; set; }
        public decimal SharesEarlyExercised { get; set; }
        public decimal SalePrice { get; set; }
        public decimal GrossProceeds { get; set; }
        public decimal CashFromAccount { get; set; }
        public decimal PreOwnedSharesSold { get; set; }
        public decimal PreOwnedSharesPrice { get; set; }
        public bool WithholdTaxInPayroll { get; set; }
        public decimal TotalTaxesDue { get; set; }
        public decimal ExercisedSharesSold { get; set; }
        public decimal OtherFundsOwed { get; set; }


        public decimal ShippingHandlingFees { get; set; }
        public decimal CommissionRate { get; set; }
        public decimal CommissionAmount { get; set; }
        public CommissionBasis CommissionBasis { get; set; }
        public decimal CommissionMinimum { get; set; }
        public decimal DwacFee { get; set; }
        public decimal WireFee { get; set; }
        public decimal SecFee { get; set; }
        public decimal MarginInterestFee { get; set; }
        public decimal BrokerFee { get; set; }
        public decimal BrokerTransactionFees { get; set; }
        public decimal OtherBrokerExpenses { get; set; }
        public decimal TransactionFees { get; set; }
        public decimal BrokerFees { get; set; }
        public decimal FeesAndCommissions { get; set; }
        public bool ChargeParticipantForShippingFees { get; set; }
        public bool ChargeParticipantForBrokerFee { get; set; }
        public bool ChargeParticipantForDWACFee { get; set; }
        public bool ChargeParticipantForWireFee { get; set; }
        public bool ChargeParticipantForBrokerTransactionsFees { get; set; }
        public bool ChargeParticipantForMarginInterestFee { get; set; }

        public decimal FMVonExerciseDate { get; set; }
        public decimal WithholdToCoverFMV { get; set; }
        public decimal StockSwapFMV { get; set; }
        public decimal SARAppreciationFMV { get; set; }
        public decimal TotalGrantPrice { get; set; }
        public decimal ValueOfSharesExercised { get; set; }
        public decimal OrdinaryIncome { get; set; }
        public decimal SellRemainingTaxableGain { get; set; }
        public bool Elected83b => ElectionDate83b.HasValue;
        public DateTime? ElectionDate83b { get; set; }
        public bool IsEarlyExercise { get; set; }
        public bool IsCashTransaction { get; set; }
        public bool BypassAutomaticExecution { get; set; }
        public bool ReleaseForSettlement { get; set; }
        public bool ISOTaxedAsNQ { get; set; }
        public string Comment { get; set; }
        public StockSwapMethod StockSwapMethod { get; set; }
        public decimal SurrenderedShares { get; set; }
        public ExerciseCancellationReason CancellationReason { get; set; }
        public DateTime? ExerciseCancellationDate { get; set; }
        public decimal? ExercisePrice { get; set; }

        public decimal? SharesWithheldGrantPrice { get; set; }
        public decimal? SharesWithheldTax { get; set; }
        public decimal? SharesWithheldValue { get; set; }
        public decimal? SharesWithheldTotal { get; set; }

        public decimal? SharesSwapGrantPrice { get; set; }
        public decimal? SharesSwapTax { get; set; }
        public decimal? SharesSwapValue { get; set; }
        public decimal? SharesSwapTotal { get; set; }

        public decimal? Residual { get; set; }



        public decimal? SarAppreciationValue { get; set; }
        public decimal? SarAppreciationShares { get; set; }




        //public double? SharesWithheldOrSwapGrantPriceSharesPayment => PaymentMethod == AwardPaymentMethod.WithholdToCover && TaxPayment == TaxPaymentMethod.WithholdToCover ? (SharesWithheldGrantPrice.HasValue ? Math.Round((double)SharesWithheldGrantPrice, 6) : 0): 0;
        public decimal? SharesWithheldOrSwapGrantPriceSharesPayment =>
            PaymentMethod == AwardPaymentMethod.WithholdToCover || PaymentMethod != AwardPaymentMethod.WithholdToCover && PaymentMethod != AwardPaymentMethod.StockSwap && TaxPayment == TaxPaymentMethod.WithholdToCover
                ? SharesWithheldGrantPrice
                : PaymentMethod == AwardPaymentMethod.StockSwap || PaymentMethod != AwardPaymentMethod.WithholdToCover && PaymentMethod != AwardPaymentMethod.StockSwap && TaxPayment == TaxPaymentMethod.StockSwap
                    ? SharesSwapGrantPrice
                    : null;


        public decimal? SharesWithheldOrSwapTaxSharesPayment =>
            PaymentMethod == AwardPaymentMethod.WithholdToCover || PaymentMethod != AwardPaymentMethod.WithholdToCover && PaymentMethod != AwardPaymentMethod.StockSwap && TaxPayment == TaxPaymentMethod.WithholdToCover
                ? SharesWithheldTax
                : PaymentMethod == AwardPaymentMethod.StockSwap || PaymentMethod != AwardPaymentMethod.WithholdToCover && PaymentMethod != AwardPaymentMethod.StockSwap && TaxPayment == TaxPaymentMethod.StockSwap
                    ? SharesSwapTax
                    : null;


        public decimal? SharesWithheldOrSwapValueOfShares =>
            PaymentMethod == AwardPaymentMethod.WithholdToCover || PaymentMethod != AwardPaymentMethod.WithholdToCover && PaymentMethod != AwardPaymentMethod.StockSwap && TaxPayment == TaxPaymentMethod.WithholdToCover
                ? SharesWithheldValue
                : PaymentMethod == AwardPaymentMethod.StockSwap || PaymentMethod != AwardPaymentMethod.WithholdToCover && PaymentMethod != AwardPaymentMethod.StockSwap && TaxPayment == TaxPaymentMethod.StockSwap
                    ? SharesSwapValue
                    : null;


        public decimal? SharesWithheldOrSwapTotal =>
            PaymentMethod == AwardPaymentMethod.WithholdToCover || PaymentMethod != AwardPaymentMethod.WithholdToCover && PaymentMethod != AwardPaymentMethod.StockSwap && TaxPayment == TaxPaymentMethod.WithholdToCover
                ? SharesWithheldTotal
                : PaymentMethod == AwardPaymentMethod.StockSwap || PaymentMethod != AwardPaymentMethod.WithholdToCover && PaymentMethod != AwardPaymentMethod.StockSwap && TaxPayment == TaxPaymentMethod.StockSwap
                    ? SharesSwapTotal
                    : null;

        public decimal? TotalExerciseCost => TotalGrantPrice + TotalTaxesDue;
        public decimal? NetProceeds { get; set; }


        public Order Order { get; set; } // never updated
        public IStockOption StockOption { get; set; } // only partially populated, never updated
        public EquityHolder EquityHolder { get; set; } // only partially populated, never updated

        public List<SecurityTransaction> SecurityTransactions { get; set; }
        public List<ExerciseTaxItem> TaxItems { get; set; }

        public bool RequireSoaReleaseForSettlementOfSale { get; set; }
        public bool RequireSoaReleaseForSettlementOfNonSale { get; set; }
        public bool HasLongSharesLots { get; set; }
        public bool HasCreatedLongSharesLots { get; set; }
        public bool RoleAllowedToCreateLots { get; set; }
        public List<TransactionAttributeMapping> TransactionAttributes { get; set; }

        public OptionExercise()
        {
            SecurityTransactions = new List<SecurityTransaction>();
            TaxItems = new List<ExerciseTaxItem>();
            TransactionAttributes = new List<TransactionAttributeMapping>();
        }

        [Trace]
        public ValidationResult Validate(ITransactionValidationRepository valRepo)
        {
            var validator = new OptionExerciseValidator(valRepo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        /// <summary>
        /// Updates an existing exercise.
        /// </summary>
        /// <param name="valRepo"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="repo"></param>
        /// <param name="roleId"></param>
        /// <param name="recalculate"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult Update(ITransactionRepository repo, ITransactionValidationRepository valRepo, int companyId, int userId, int roleId, bool recalculate)
        {
            var errFac = new ResultErrorFactory();
            if (IsValid)
            {
                if (Id == 0)
                {
                    return errFac.GetErrorResult(new List<string> {"Missing Exercise ID"});
                }
                return repo.UpdateExercise(companyId, userId, roleId, this, recalculate);
            }
          
            var result = Validate(valRepo);
            if (result.IsValid)
            {
                var saveResult = Update(repo, valRepo,companyId, userId, roleId, recalculate);
                return saveResult;
            }
            return errFac.GetErrorResult(result);
        }
    }
}
