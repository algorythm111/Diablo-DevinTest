using System;

namespace EM.DTO.Accounting.ValuationAssumptions
{
    public class AccountingSetupDTO
    {
        public int CompanyId { get; set; }
        public DateTime? SFAS123REffectiveDate { get; set; }
        public string Pre123RForfeitureMethod { get; set; }
        public bool ReturnForfCreditAfterSPO { get; set; }
        public string TransitionMethod { get; set; }
        public bool PreAdoptionExpenseRecognized { get; set; }
        public string CalculatedValueMethod { get; set; }
        public string ApicPoolCalculationMethod { get; set; }
        public string DtaTaxReversalAsOf { get; set; }
        public bool UseTaxBenefitInCalculation { get; set; }
        public bool IgnoreCETaxBenefit { get; set; }
        public decimal? DefaultPercentage { get; set; }
        public bool UseFIFOForExpenseReversal { get; set; }
        public bool UseHyperbolicForfCalc { get; set; }
        public decimal? DefaultEffectiveTaxRate { get; set; }
        public bool UseSalePriceOnExcerciseReporting { get; set; }
        public DateTime? AsuAdoptionDate { get; set; }
        public DateTime? Asu201807Date { get; set; }
        public bool IntrinsicValueForAwardValuation { get; set; }
        public bool IsPerformanceHybridEnabled { get; set; }
        public string ForfeitureMethod { get; set; }
        public string ParticipantAttributesFRCalculation { get; set; }
    }
}
