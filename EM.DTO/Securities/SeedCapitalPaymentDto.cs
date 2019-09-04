using System;

namespace EM.DTO.Securities
{
    public class SeedCapitalPaymentDto
    {
        public decimal   AmountAppliedToInterest  { get; set; }
        public decimal   AmountAppliedToPrincipal { get; set; }
        public int       CompanyId                { get; set; }
        public string    EquityHolderCode         { get; set; }
        public int       EquityHolderId           { get; set; }
        public DateTime? InterestStartDate        { get; set; }
        public int       Id                       { get; set; }
        public int       IssuanceId               { get; set; }
        public DateTime  PaymentDate              { get; set; }
        public string    RegisteredName           { get; set; }
        public string    SeedCapitalIdNumber      { get; set; }
        public decimal   TotalAmount              { get; set; }
        public decimal   TotalConversionAmount    { get; set; }
    }
}