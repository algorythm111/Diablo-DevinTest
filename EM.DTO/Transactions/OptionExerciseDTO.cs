using System;
using System.Collections.Generic;
using EM.DTO.Awards;
using EM.DTO.Equityholders;
using EM.DTO.Taxes;
using EM.DTO.TransactionAttribute;

namespace EM.DTO.Transactions
{
    public class OptionExerciseDTO
    {
        public int Id { get; set; }
        // other entities
        public int SecurityId { get; set; }
        public int AwardId { get; set; }
        public int EquityHolderId { get; set; }
        public int CompanyId { get; set; }
        public int? BrokerId { get; set; }
        public int? AdvisorId { get; set; }

        // details
        public int SequenceNumber { get; set; }
        public string TransactionType { get; set; } // enum
        public string ClientExerciseId { get; set; }
        public string ExerciseStatus { get; set; } // enum
        public decimal GrantPrice { get; set; }
        public int PlanId { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public DateTime? DateTraded { get; set; }
        public string PaymentMethod { get; set; } // enum
        public string TaxPayment { get; set; } // enum
        public string ShareElection { get; set; } // enum
        public string SarRoundingRule { get; set; } // enum
        public string GrantPriceRoundingRule { get; set; } // enum
        public string TaxPaymentRoundingRule { get; set; } // enum
        public string UpResidualTreatment { get; set; } // enum
        public string DownResidualTreatment { get; set; } // enum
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
        public string CommissionBasis { get; set; } // enum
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
        public DateTime? ElectionDate83b { get; set; }
        public bool IsEarlyExercise { get; set; }
        public bool IsCashTransaction { get; set; }
        public bool BypassAutomaticExecution { get; set; }
        public bool ReleaseForSettlement { get; set; }
        public bool ISOTaxedAsNQ { get; set; }
        public string Comment { get; set; }
        public string StockSwapMethod { get; set; }
        public decimal SurrenderedShares { get; set; }
        public string CancellationReason { get; set; } // enum
        public DateTime? ExerciseCancellationDate { get; set; }

        public decimal? SharesWithheldTotal { get; set; }

        public decimal? Residual { get; set; }


        public decimal? SarAppreciationValue { get; set; }
        public decimal? SarAppreciationShares { get; set; }


        public decimal? SharesWithheldOrSwapGrantPriceSharesPayment { get; set; }
        public decimal? SharesWithheldOrSwapTaxSharesPayment { get; set; }
        public decimal? SharesWithheldOrSwapValueOfShares { get; set; }
        public decimal? SharesWithheldOrSwapTotal { get; set; }
        public decimal? TotalExerciseCost { get; set; }
        public decimal? NetProceeds { get; set; }

        public OrderDTO Order { get; set; }
        public StockOptionDTO StockOption { get; set; } // only partially populated, never updated
        public EquityHolderDTO EquityHolder { get; set; } // only partially populated, never updated

        public List<ExerciseTaxItemDTO> TaxItems { get; set; }
        public List<SecurityTransactionDTO> SecurityTransactions { get; set; }

        public bool RequireSoaReleaseForSettlementOfSale { get; set; }
        public bool RequireSoaReleaseForSettlementOfNonSale { get; set; }
        public bool HasLongSharesLots { get; set; }
        public bool HasCreatedLongSharesLots { get; set; }
        public bool RoleAllowedToCreateLots { get; set; }
        public List<TransactionAttributeMappingDto> TransactionAttributes { get; set; }

        public OptionExerciseDTO()
        {
            TaxItems = new List<ExerciseTaxItemDTO>();
            SecurityTransactions = new List<SecurityTransactionDTO>();
            TransactionAttributes = new List<TransactionAttributeMappingDto>();
        }
    }
}
