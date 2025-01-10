using System;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.DTO.Equityholders;
using EM.DTO.Securities;

namespace EM.DTO.Transactions
{
    [Obsolete("Use " + nameof(SeedCapitalIssuanceDto) + " instead")]
    public class SeedCapitalSecurityTransactionDTO
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public CompanyDTO Company { get; set; }
        public decimal? CertificateNumber { get; set; }
        public SeedCapitalConversionDto Conversion { get; set; }
        public string DebtIdNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime? BoardApprovalDate { get; set; }
        public DateTime? ActivatedDate { get; set; }
        public decimal DebtIssued { get; set; }
        public decimal? ConversionPrice { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal? AdditionalConversionCost { get; set; }
        public DateTime? InterestStartDate { get; set; }
        public string InterestPaymentMethod { get; set; }
        public decimal? InterestRate { get; set; }
        public string Status { get; set; } //enum
        public string IssueTypeCode { get; set; } //enum
        public decimal EquityHolderId { get; set; }

        [MaskAttribute(PropertyName = MaskableProperty.FirstName)]
        public string RegisteredName { get; set; }
        public EquityHolderDTO EquityHolder { get; set; }
        public AddressDTO EqhAddress { get; set; }
        public decimal SeedCapitalId { get; set; }
        public DateTime? ConversionDate { get; set; }
        public decimal? ConversionReferenceId { get; set; }
        public SecurityTransactionDTO SecurityTransaction { get; set; }
        public decimal ConversionSecurityId { get; set; }
        public int? GrantPkgCode { get; set; }
        public int? GrantActionSetupCode { get; set; }
        public int? SpecialInstructionsCode { get; set; }
        public int? GrantActionStatusCode { get; set; }
        public string GrantActionStatus { get; set; }
        public string GrantActionSetup { get; set; }
        public DateTime? GrantActionAcceptByDate { get; set; }
        public int? GrantActionChangedUserId { get; set; }
        public string GrantActionChangedByLoginId { get; set; }
        public DateTime? GrantActionChangeDateTime { get; set; }
        public string GrantStatusChangeName { get; set; }
        public DateTime? DeletedDate { get; set; }
        public DateTime? RepaymentDate { get; set; }
        public DateTime? DebtMaturityDate { get; set; }
        public decimal? ValuationCap { get; set; }
        public string WarrantCoverage { get; set; }
        public decimal? WarrantCoveragePercentage { get; set; }
        public string ErrorInfo { get; set; }
        public decimal? InterestAccruedToDate { get; set; }
        public decimal? InterestAccruedToMaturityDate { get; set; }
        public decimal? EstimatedConversionSharesToDate { get; set; }
        public decimal? EstimatedConversionSharesToMaturityDate { get; set; }
        public decimal? ConversionAmountToDate { get; set; }
        public decimal? ConversionAmountToMaturityDate { get; set; }
        public string SecurityHolderCategory { get; set; }
        public SecurityDTO Security { get; set; }
        public SeedCapitalDto SeedCapital { get; set; }
    }
}