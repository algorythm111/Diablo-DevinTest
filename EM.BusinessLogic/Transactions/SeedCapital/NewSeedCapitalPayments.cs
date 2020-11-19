using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.SeedCapital.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Transactions.SeedCapital
{
    /// <summary>
    /// Represents a new payment on a Seed Capital issuance/transaction.
    /// </summary>
    /// <remarks>Instances of this class should only be used in one direction, from client to data layer and
    /// not the other was around.</remarks>
    public class NewSeedCapitalPayments
    {
        public int        CompanyId                       { get; set; }
        public IList<int> IssuanceIds                     { get; set; }
        public decimal    PartialInterestFixedAmount      { get; set; }
        public decimal    PartialInterestPercentageAmount { get; set; }
        public bool       PayCurrentInterestAccrued       { get; set; }
        public DateTime   PaymentDate                     { get; set; }
        public bool       PayPartialInterestAccrued       { get; set; }

        [Transaction]
        public ISaveResult Save(int roleId, int userId,ISeedCapitalPaymentsRepository repository)
        {
            var result = SaveAsync(repository, roleId, userId, CancellationToken.None)
                .ConfigureAwait(false)
                .GetAwaiter()
                .GetResult();
            return result;
        }

        [Transaction]
        public async Task<ISaveResult> SaveAsync(ISeedCapitalPaymentsRepository repository, int roleId,
            int userId, CancellationToken token)
        {
            var validationResult = Validate();

            return validationResult.IsValid
                ? await repository.Create(this, roleId, userId, token)
                : new ResultErrorFactory().GetErrorResult(validationResult);
        }

        [Transaction]
        public ValidationResult Validate()
        {
            return new NewSeedCapitalPaymentsValidator().Validate(this);
        }
    }
}