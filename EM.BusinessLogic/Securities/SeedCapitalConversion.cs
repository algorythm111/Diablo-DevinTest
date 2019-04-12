using System;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.Securities
{
    public class SeedCapitalConversion : BaseEntity
    {
        public decimal AdditionalConversionCost { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public decimal CompanyId { get; set; }
        /// <summary>
        /// The date that the conversion happened or will happen.
        /// This is the date that we use to calculate interest.
        /// </summary>
        public DateTime ConversionDate { get; set; }
        public decimal ConversionInterest { get; set; }
        public decimal ConversionResidual { get; set; }
        public decimal ConversionSecurityId { get; set; }
        public decimal ConversionTransactionId { get; set; }
        /// <summary>
        /// The date this conversion record was created.
        /// This value should never change.
        /// </summary>
        public DateTime CreatedDate { get; set; }
        public string DebtIdNumber { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountPurchasePrice { get; set; }
        public decimal EquityHolderId { get; set; }
        public decimal PricePerShare { get; set; }
        public decimal Principal { get; set; }
        public string RegisteredOwnerName { get; set; }
        public decimal SeedCapitalId { get; set; }
        public decimal SeedCapitalIssuanceId { get; set; }
        public decimal TotalConversionAmount { get; set; }
        public int TotalSharesConverted { get; set; }
        public bool ConversionInterestOverridden { get; set; }

        #region public methods

        public ISaveResult Save(ISeedCapitalRepository seedCapitalrepository, int userId, int roleId,
            int equityHolderId, int companyId)
        {
            var task = SaveAsync(seedCapitalrepository, userId, roleId, companyId,
                CancellationToken.None);
            task.Wait();
            return task.Result;
        }

        public async Task<ISaveResult> SaveAsync(ISeedCapitalRepository seedCapitalRepository, int userId,
            int roleId, int companyId, CancellationToken token)
        {
            while (true) {
                if (IsValid) {
                    return await seedCapitalRepository.SaveSeedCapitalConversionAsync(this, userId,
                        roleId, companyId, token);
                }

                var validationResult = Validate();
                if (IsValid) {
                    continue;
                }

                return new ResultErrorFactory().GetErrorResult(validationResult);
            }
        }

        public ValidationResult Validate()
        {
            var result = new SeedCapitalConversionValidator().Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        #endregion
    }
}