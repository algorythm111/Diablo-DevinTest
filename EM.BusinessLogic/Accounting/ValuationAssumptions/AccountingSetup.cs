using System;
using EM.BusinessLogic.Accounting.Enums;
using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using Datadog.Trace.Annotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.BusinessLogic.Enums;

namespace EM.BusinessLogic.Accounting.ValuationAssumptions
{
    public class AccountingSetup : BaseEntity
    {
        public int CompanyId { get; set; }
        public DateTime? SFAS123REffectiveDate { get; set; }
        public Pre123RForfeitureMethod? Pre123RForfeitureMethod { get; set; }
        public bool ReturnForfCreditAfterSPO { get; set; }
        public TransitionMethod? TransitionMethod { get; set; }
        public bool PreAdoptionExpenseRecognized { get; set; }
        public PreAdoptionExpenseMethod? CalculatedValueMethod { get; set; }
        public APICPoolCalculationMethod? ApicPoolCalculationMethod { get; set; }
        public DTAReversalCalculation? DtaTaxReversalAsOf { get; set; }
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
        [NotMapped]
        public bool IsPerformanceHybridEnabled { get; set; }
        public ForfeitureMethod ForfeitureMethod { get; set; }
        public string ParticipantAttributesFRCalculation { get; set; }

        [Trace]
        public ISaveResult Save(IAccountingRepository accountingRepository)
        {
            if (IsValid)
            {
                return accountingRepository.SaveAccountingSetup(this);
            }
            var result = Validate();

            if (result.IsValid)
            {
                return Save(accountingRepository);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Trace]
        private FluentValidation.Results.ValidationResult Validate()
        {
            var validator = new AccountingSetupValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
