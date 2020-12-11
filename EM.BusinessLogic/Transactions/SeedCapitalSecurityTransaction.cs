using System;
using System.Linq;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.BusinessLogic.Transactions.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Transactions
{
    [Obsolete("Use " + nameof(SeedCapitalIssuance) + " instead")]
    public class SeedCapitalSecurityTransaction : BaseEntity
    {
        public DateTime? ActivatedDate { get; set; }
        public decimal? AdditionalConversionCost { get; set; }
        public DateTime? BoardApprovalDate { get; set; }
        public decimal? CertificateNumber { get; set; }
        public Company Company { get; set; }
        public int CompanyId { get; set; }
        public SeedCapitalConversion Conversion { get; set; }
        public decimal? ConversionAmountToDate { get; set; }
        public decimal? ConversionAmountToMaturityDate { get; set; }
        public DateTime? ConversionDate { get; set; }
        public decimal? ConversionPrice { get; set; }
        public decimal? ConversionReferenceId { get; set; }
        public decimal ConversionSecurityId { get; set; }
        public string DebtIdNumber { get; set; }
        public decimal DebtIssued { get; set; }
        public DateTime? DebtMaturityDate { get; set; }
        public DateTime? DeletedDate { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public Address EqhAddress { get; set; }
        public EquityHolder EquityHolder { get; set; }
        public int EquityHolderId { get; set; }
        public string ErrorInfo { get; set; }
        public decimal? EstimatedConversionSharesToDate { get; set; }
        public decimal? EstimatedConversionSharesToMaturityDate { get; set; }
        public DateTime? GrantActionAcceptByDate { get; set; }
        public DateTime? GrantActionChangeDateTime { get; set; }
        public string GrantActionChangedByLoginId { get; set; }
        public int? GrantActionChangedUserId { get; set; }
        public int? GrantActionSetupCode { get; set; }
        public string GrantActionSetup { get; set; }
        public int? GrantActionStatusCode { get; set; }
        public string GrantActionStatus { get; set; }
        public int? GrantPkgCode { get; set; }
        public string GrantStatusChangeName { get; set; }
        public decimal? InterestAccruedToDate { get; set; }
        public decimal? InterestAccruedToMaturityDate { get; set; }
        public string InterestPaymentMethod { get; set; }
        public decimal? InterestRate { get; set; }
        public DateTime? InterestStartDate { get; set; }
        public DateTime IssueDate { get; set; }
        public IssueType IssueTypeCode { get; set; }
        public string RegisteredName { get; set; }
        public DateTime? RepaymentDate { get; set; }
        public Security Security { get; set; }
        public string SecurityHolderCategory { get; set; }
        public SecurityTransaction SecurityTransaction { get; set; }
        public Securities.SeedCapital SeedCapital { get; set; }
        public decimal SeedCapitalId { get; set; }
        public int? SpecialInstructionsCode { get; set; }
        public SeedCapitalSecurityIssueStatus Status { get; set; }
        public decimal? ValuationCap { get; set; }
        public string WarrantCoverage { get; set; }
        public decimal? WarrantCoveragePercentage { get; set; }

        #region public methods

        [Transaction]
        public ISaveResult Save(ITransactionRepository transRepo, int companyId, int userId, int roleId, ITransactionValidationRepository valRepo)
        {
            if (IsValid)
            {
                if (Id == 0)
                {
                    var saveResult = transRepo.CreateSeedCapitalSecurityIssuance(CompanyId, userId, roleId, this);
                    if (!saveResult.Successful) {
                        return saveResult;
                    }

                    Id = saveResult.CreatedIds.First();
                    return saveResult;
                }

                // persist their updated data
                var updateResult = transRepo.UpdateSeedCapitalSecurityIssuance(CompanyId, userId, roleId, this);

                return updateResult;
            }
            if (CompanyId == 0) {
                CompanyId = companyId;
            }

            var result = Validate(valRepo);
            if (result.IsValid)
            {
                return Save(transRepo, userId, roleId, companyId, valRepo);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        // add GetCalculatedValues method to populate the 4 needed, call repo from here if needed

        [Transaction]
        public ValidationResult Validate(ITransactionValidationRepository valRepo)
        {
            var validator = new SeedCapitalSecurityTransactionValidator(valRepo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        #endregion
    }
}