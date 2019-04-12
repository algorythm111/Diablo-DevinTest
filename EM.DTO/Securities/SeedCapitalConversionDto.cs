using System;

namespace EM.DTO.Securities
{
    public class SeedCapitalConversionDto
    {
        public decimal   AdditionalConversionCost     { get; set; }
        public DateTime? ApprovalDate                 { get; set; }
        public decimal   CompanyId                    { get; set; }
        public DateTime  ConversionDate               { get; set; }
        public decimal   ConversionInterest           { get; set; }
        public decimal   ConversionResidual           { get; set; }
        public decimal   ConversionSecurityId         { get; set; }
        public decimal   ConversionTransactionId      { get; set; }
        public DateTime  CreatedDate                  { get; internal set; }
        public string    DebtIdNumber                 { get; set; }
        public decimal   DiscountPercentage           { get; set; }
        public decimal   DiscountPurchasePrice        { get; set; }
        public int       Id                           { get; set; }
        public decimal   EquityHolderId               { get; set; }
        public decimal   PricePerShare                { get; set; }
        public decimal   Principal                    { get; set; }
        public string    RegisteredOwnerName          { get; set; }
        public decimal   SeedCapitalId                { get; set; }
        public decimal   SeedCapitalIssuanceId        { get; set; }
        public decimal   TotalConversionAmount        { get; set; }
        public int       TotalSharesConverted         { get; set; }
        public bool      ConversionInterestOverridden { get; set; }
    }
}