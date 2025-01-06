using System;
using System.Collections.Generic;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.DTO.Equityholders;
using EM.DTO.Transactions;

namespace EM.DTO.Securities
{
    public class SeedCapitalIssuanceDto
    {
        public SeedCapitalIssuanceDto()
        {
            Payments = new List<SeedCapitalPaymentDto>();
        }

        public DateTime?                ActivatedDate                  { get; set; }
        public decimal                  AdditionalConversionCost       { get; set; }
        public DateTime?                BoardApprovalDate              { get; set; }
        public decimal                  CashResidual                   { get; set; }
        public decimal?                 CertificateNumber              { get; set; }
        public CompanyDTO               Company                        { get; set; }
        public int                      CompanyId                      { get; set; }
        public SeedCapitalConversionDto Conversion                     { get; set; }
        public decimal?                 ConversionAmountToDate         { get; set; }
        public decimal?                 ConversionAmountToMaturityDate { get; set; }
        public DateTime?                ConversionDate                 { get; set; }
        public int?                     ConversionId                   { get; set; }
        public decimal?                 ConversionPrice                { get; set; }
        public int                      ConversionSecurityId           { get; set; }
        public string                   ConversionSecurityName         { get; set; }
        public DateTime                 DateIssued                     { get; set; }
        public decimal                  DebtConverted                  { get; set; }
        public string                   DebtIdNumber                   { get; set; }

        [Obsolete("Use " + nameof(PrincipalIssued) + " instead; keep only for compatibility with " +
                  nameof(SeedCapitalSecurityTransactionDTO) + "." +
                  nameof(SeedCapitalSecurityTransactionDTO.DebtIssued))]
        public decimal DebtIssued { get; set; }

        public DateTime        DebtMaturityDate                        { get; set; }
        public DateTime?       DeletedDate                             { get; set; }
        public decimal         DiscountPercentage                      { get; set; }
        public EquityHolderDTO EquityHolder                            { get; set; }
        public AddressDTO      EquityHolderAddress                     { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public int             EquityHolderId                          { get; set; }
        public string          ErrorInfo                               { get; set; }
        public decimal?        EstimatedConversionSharesToDate         { get; set; }
        public decimal?        EstimatedConversionSharesToMaturityDate { get; set; }
        public string          FractionalSharePayoutMethod             { get; set; }
        public DateTime?       GrantActionAcceptByDate                 { get; set; }
        public DateTime?       GrantActionChangeDateTime               { get; set; }
        public string          GrantActionChangedByLoginId             { get; set; }
        public int?            GrantActionChangedUserId                { get; set; }
        public int?            GrantActionSetupCode                    { get; set; }
        public int?            GrantActionStatusCode                   { get; set; }
        public int?            GrantPackageCode                        { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.FirstName)]
        public string          GrantStatusChangeName                   { get; set; }
        public int             Id                                      { get; set; }
        public decimal?        InterestAccruedToDate                   { get; set; }
        public decimal?        InterestAccruedToMaturityDate           { get; set; }
        public decimal?        InterestPaid                            { get; set; }
        public decimal         InterestPaymentAmount                   { get; set; }
        public string          InterestPaymentMethod                   { get; set; }
        public decimal?        InterestRate                            { get; set; }
        public DateTime?       InterestStartDate                       { get; set; }

        [Obsolete("Use " + nameof(DateIssued) + " instead; keep only for compatibility with " +
                  nameof(SeedCapitalSecurityTransactionDTO) + "." +
                  nameof(SeedCapitalSecurityTransactionDTO.IssueDate))]
        public DateTime IssueDate { get; set; }

        public string                      IssuanceType              { get; set; }
        public List<SeedCapitalPaymentDto> Payments                  { get; }
        public decimal                     PrincipalIssued           { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.DisplayName)]
        public string                      RegisteredName            { get; set; }
        public DateTime?                   RepaymentDate             { get; set; }
        public SecurityDTO                 Security                  { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.SecurityOwnerCategory)]
        public string                      SecurityHolderCategory    { get; set; }
        public int                         SecurityId                { get; set; }
        public string                      SecurityName              { get; set; }
        public SecurityTransactionDTO      SecurityTransaction       { get; set; }
        public int                         SeedCapitalId             { get; set; }
        public string                      SeedCapitalIdNumber       { get; set; }
        public SeedCapitalDto              SeedCapitalSecurity       { get; set; }
        public int?                        SpecialInstructionsCode   { get; set; }
        public string                      Status                    { get; set; }
        public decimal?                    TotalConversionAmount     { get; set; }
        public decimal?                    ValuationCap              { get; set; }
        public bool                        WarrantCoverage           { get; set; }
        public decimal                     WarrantCoveragePercentage { get; set; }
    }
}