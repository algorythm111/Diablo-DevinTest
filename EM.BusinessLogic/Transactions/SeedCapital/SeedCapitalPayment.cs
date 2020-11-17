using System;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.SeedCapital.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Transactions.SeedCapital
{
    public class SeedCapitalPayment : BaseEntity
    {
        public decimal             AmountAppliedToInterest  { get; set; }
        public decimal             AmountAppliedToPrincipal { get; set; }
        public int                 CompanyId                { get; set; }
        public DateTime            CreatedDateTime          { get; set; }
        public string              EquityHolderCode         { get; set; }
        public int                 EquityHolderId           { get; set; }
        public DateTime?           InterestStartDate        { get; set; }
        public SeedCapitalIssuance Issuance                 { get; set; }
        public int                 IssuanceId               { get; set; }
        public DateTime            PaymentDate              { get; set; }
        public string              RegisteredName           { get; set; }
        public string              SeedCapitalIdNumber      { get; set; }

        public decimal TotalAmount
        {
            get { return AmountAppliedToInterest + AmountAppliedToPrincipal; }
        }

        public decimal TotalConversionAmount { get; set; }

        [Transaction]
        public ISaveResult Save(ISeedCapitalPaymentsRepository repository)
        {
            var result = SaveAsync(repository, CancellationToken.None)
                .ConfigureAwait(false)
                .GetAwaiter()
                .GetResult();
            return result;
        }

        [Transaction]
        public async Task<ISaveResult> SaveAsync(ISeedCapitalPaymentsRepository repository,
            CancellationToken token)
        {
            while (true) {
                if (IsValid) {
                    return await repository.Update(this, token);
                }

                var validationResult = Validate();
                if (IsValid) {
                    continue;
                }

                return new ResultErrorFactory().GetErrorResult(validationResult);
            }
        }

        [Transaction]
        public override string ToString()
        {
            return $"{Id}";
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var result = new SeedCapitalPaymentValidator().Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}