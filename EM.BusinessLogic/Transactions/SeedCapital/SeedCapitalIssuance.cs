using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.SeedCapital.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Transactions.SeedCapital
{
    /// <summary>
    /// Represents a Seed Capital issuance/transaction.
    /// </summary>
    /// <remarks>This class is meant to replace and consolidate the <see cref="SeedCapitalSecurityTransaction"/>
    /// and <see cref="SeedCapitalSecurityTransactionWithOptions"/> classes</remarks>
    /// <inheritdoc cref="BaseEntity"/>
    /// <seealso cref="BaseEntity"/>
    public class SeedCapitalIssuance : BaseEntity
    {
        public SeedCapitalIssuance()
        {
            Payments = new List<SeedCapitalPayment>();
        }

        public DateTime?             ActivatedDate                  { get; set; }
        public decimal?              AdditionalConversionCost       { get; set; }
        public DateTime?             BoardApprovalDate              { get; set; }
        public decimal               CashResidual                   { get; set; }
        public decimal?              CertificateNumber              { get; set; }
        public Company               Company                        { get; set; }
        public int                   CompanyId                      { get; set; }
        public SeedCapitalConversion Conversion                     { get; set; }
        public decimal?              ConversionAmountToDate         { get; set; }
        public decimal?              ConversionAmountToMaturityDate { get; set; }
        public DateTime?             ConversionDate                 { get; set; }
        public int?                  ConvertedSecurityTransactionId { get; set; }
        public decimal?              ConversionPrice                { get; set; }
        public int                   ConversionSecurityId           { get; set; }
        public string                ConversionSecurityName         { get; set; }
        public DateTime              DateIssued                     { get; set; }
        public decimal               DebtConverted                  { get; set; }

        [Obsolete("Use " + nameof(SeedCapitalIdNumber) + " instead; keep only for compatibility with " +
                  nameof(SeedCapitalSecurityTransaction) + "." +
                  nameof(SeedCapitalSecurityTransaction.DebtIdNumber))]
        public string DebtIdNumber { get { return SeedCapitalIdNumber; } }

        [Obsolete("Use " + nameof(PrincipalIssued) + " instead; keep only for compatibility with " +
                  nameof(SeedCapitalSecurityTransaction) + "." +
                  nameof(SeedCapitalSecurityTransaction.DebtIssued))]
        public decimal DebtIssued { get { return PrincipalIssued; } }

        public DateTime?                  DebtMaturityDate                        { get; set; }
        public DateTime?                  DeletedDate                             { get; set; }
        public decimal?                   DiscountPercentage                      { get; set; }
        public EquityHolder               EquityHolder                            { get; set; }
        public int                        EquityHolderId                          { get; set; }
        public string                     ErrorInfo                               { get; set; }
        public decimal?                   EstimatedConversionSharesToDate         { get; set; }
        public decimal?                   EstimatedConversionSharesToMaturityDate { get; set; }
        public FractionalPayoutMethodType FractionalSharePayoutMethod             { get; set; }
        public DateTime?                  GrantActionAcceptByDate                 { get; set; }
        public DateTime?                  GrantActionChangeDateTime               { get; set; }
        public string                     GrantActionChangedByLoginId             { get; set; }
        public int?                       GrantActionChangedUserId                { get; set; }
        public int?                       GrantActionSetupCode                    { get; set; }
        public int?                       GrantActionStatusCode                   { get; set; }
        public int?                       GrantPackageCode                        { get; set; }
        public string                     GrantStatusChangeName                   { get; set; }
        public decimal?                   InterestAccruedToDate                   { get; set; }
        public decimal?                   InterestAccruedToMaturityDate           { get; set; }
        public decimal?                   InterestPaid                            { get; set; }
        public decimal                    InterestPaymentAmount                   { get; set; }
        public InterestPaymentMethodType  InterestPaymentMethod                   { get; set; }
        public decimal?                   InterestRate                            { get; set; }
        public DateTime?                  InterestStartDate                       { get; set; }

        [Obsolete("Use " + nameof(DateIssued) + " instead; keep only for compatibility with " +
                  nameof(SeedCapitalSecurityTransaction) + "." +
                  nameof(SeedCapitalSecurityTransaction.IssueDate))]
        public DateTime IssueDate { get { return DateIssued; } }

        public IssueType                      IssuanceType              { get; set; }
        public List<SeedCapitalPayment>       Payments                  { get; }
        public decimal                        PrincipalIssued           { get; set; }
        public string                         RegisteredName            { get; set; }
        public DateTime?                      RepaymentDate             { get; set; }
        public Security                       Security                  { get; set; }
        public string                         SecurityHolderCategory    { get; set; }
        public int                            SecurityId                { get; set; }
        public string                         SecurityName              { get; set; }
        public SecurityTransaction            SecurityTransaction       { get; set; }
        public int                            SeedCapitalId             { get; set; }
        public string                         SeedCapitalIdNumber       { get; set; }
        public Securities.SeedCapital         SeedCapitalSecurity       { get; set; }
        public int?                           SpecialInstructionsCode   { get; set; }
        public SeedCapitalSecurityIssueStatus Status                    { get; set; }
        public decimal?                       TotalConversionAmount     { get; set; }
        public decimal?                       ValuationCap              { get; set; }
        public bool                           WarrantCoverage           { get; set; }
        public decimal?                       WarrantCoveragePercentage { get; set; }

        [Transaction]
        public ISaveResult Save(ISeedCapitalTransactionRepository repository, int userId, int roleId)
        {
            var result = SaveAsync(repository, userId, roleId, CancellationToken.None)
                .ConfigureAwait(false)
                .GetAwaiter()
                .GetResult();
            return result;
        }

        [Transaction]
        public async Task<ISaveResult> SaveAsync(ISeedCapitalTransactionRepository repository, int userId,
            int roleId, CancellationToken token)
        {
            while (true) {
                if (IsValid) {
                    return await repository.CreateOrUpdate(this, userId, roleId, token);
                }

                var validationResult = Validate();

                if (IsValid) { continue; }

                return new ResultErrorFactory().GetErrorResult(validationResult);
            }
        }

        [Transaction]
        public override string ToString()
        {
            return string.IsNullOrWhiteSpace(SeedCapitalIdNumber) ? string.Empty : SeedCapitalIdNumber;
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var result = new SeedCapitalIssuanceValidator().Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}