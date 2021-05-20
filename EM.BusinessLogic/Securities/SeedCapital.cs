using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Securities.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.Securities
{
    /// <summary>
    /// Represents a security type used by private companies that can be converted into a traditional
    /// security after a certain amount of time.
    /// </summary>
    /// <inheritdoc cref="BaseEntity"/>
    /// <seealso cref="BaseEntity"/>
    public class SeedCapital : BaseEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SeedCapital"/> class.
        /// </summary>
        public SeedCapital()
        {
            InterestRates = new List<InterestRate>();
            InterestRateSchedules = new List<InterestRateSchedule>();
        }

        public AccrualDaysType AccrualDays { get; set; }
        public decimal? AdditionalConversionCost { get; set; }
        public DateTime BoardApprovalDate { get; set; }
        public int CompanyId { get; set; }
        public decimal ConversionPrice { get; set; }
        public int ConversionSecurityId { get; set; }
        public bool ConvertAccruedInterest { get; set; }
        public DateTime? DebtMaturityDate { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public FractionalPayoutMethodType FractionalSharePayoutMethod { get; set; }
        public InterestCalculationFrequencyType InterestCalculationFrequency { get; set; }
        public bool InterestCompounding { get; set; }
        public InterestPaymentMethodType InterestPaymentMethod { get; set; }
        public decimal? InterestRate { get; set; }
        public List<InterestRate> InterestRates { get; set; }
        public List<InterestRateSchedule> InterestRateSchedules { get; set; }
        public bool InterestRateVariesOverTime { get; set; }
        public decimal MaxAuthorizedPrincipal { get; set; }
        public decimal? PostMoneyValuation { get; set; }
        public decimal? PreMoneyValuation { get; set; }
        public string SecurityName { get; set; }
        public SecurityType SecurityType { get; set; }
        public int SecurityTypeId { get; set; }
        public int SeedCapitalStartingNumber { get; set; }
        public int SequenceNumber { get; set; }
        public bool SingleInterestRate { get; set; }
        public decimal? ValuationCap { get; set; }
        public decimal ModelingConversionPrice { get; set; }

        public bool IsProposed { get; set; }

        public ISaveResult Save(ISeedCapitalRepository repository, int userId, int roleId,
            int equityHolderId)
        {
            while (true) {
                if (IsValid) {
                    return repository.SaveSeedCapital(this, userId, roleId, equityHolderId);
                }

                var validationResult = Validate();
                if (IsValid) { continue; }

                return new ResultErrorFactory().GetErrorResult(validationResult);
            }
        }

        public async Task<ISaveResult> SaveAsync(ISeedCapitalRepository repository, int userId,
            int roleId, int equityHolderId, CancellationToken token = default(CancellationToken))
        {
            while (true) {
                if (IsValid) {
                    return await repository.SaveSeedCapitalAsync(this, userId, roleId,
                        equityHolderId, token);
                }

                var validationResult = Validate();
                if (IsValid) { continue; }

                return new ResultErrorFactory().GetErrorResult(validationResult);
            }
        }

        public ValidationResult Validate()
        {
            var result = new SeedCapitalValidator().Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}