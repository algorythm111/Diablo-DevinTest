using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.Entities.Results;

namespace EM.Tests.BusinessObjectTests.Securities.Mocks
{
    internal class MockSeedCapitalPaymentsRepository : ISeedCapitalPaymentsRepository
    {
        private readonly ISeedCapitalCalculatorService _calculatorService;
        private static int _paymentsIdSequence;
        private readonly IDictionary<int, SeedCapitalPayment> _paymentsStore;
        private readonly ISeedCapitalTransactionRepository _seedCapitalTransactionRepository;
        

        public MockSeedCapitalPaymentsRepository(ISeedCapitalTransactionRepository seedCapitalTransactionRepository,
            ISeedCapitalCalculatorService calculatorService)
        {
            _calculatorService = calculatorService;
            _paymentsStore = new Dictionary<int, SeedCapitalPayment>();
            _seedCapitalTransactionRepository = seedCapitalTransactionRepository;
        }

        protected static int NextPaymentId
        {
            get => ++_paymentsIdSequence;
        }

        public Task<int> Count(int companyId, CancellationToken token)
        {
            return Task.Run(() => _paymentsStore.Count, token);
        }

        public async Task<ISaveResult> Create(NewSeedCapitalPayments payments, int roleId, int userId, CancellationToken token)
        {
            var result = new SaveResult();

            foreach (var issuanceId in payments.IssuanceIds) {
                var issuance = await _seedCapitalTransactionRepository.Get(issuanceId, payments.CompanyId, token);

                if (issuance == null) {
                    result.Errors.Add($"Seed Capital Issuance with ID '{issuanceId}' could not be found");
                    continue;
                }

                decimal amountToInterest;
                decimal amountToPrincipal = 0;

                var interestPaymentsToDate = GetTotalAmountOfPaymentsToDate(issuance, DateTime.Now.Date);
                var totalInterestAccrued   = _calculatorService.CalculateInterestAccruedToDate(issuance, DateTime.Now.Date);

                var amountOfInterestMinusPreviousPayments = totalInterestAccrued - interestPaymentsToDate;

                if (payments.PayCurrentInterestAccrued) {
                    amountToInterest = Math.Round(amountOfInterestMinusPreviousPayments, 2);
                } else {
                    amountToInterest = payments.PartialInterestFixedAmount > 0
                        ? Math.Round(payments.PartialInterestFixedAmount, 2)
                        : Math.Round((payments.PartialInterestPercentageAmount / 100) * amountOfInterestMinusPreviousPayments, 2);
                }

                var newPaymentId = NextPaymentId;
                _paymentsStore.Add(newPaymentId, new SeedCapitalPayment
                                                 {
                                                     AmountAppliedToInterest = amountToInterest,
                                                     AmountAppliedToPrincipal = amountToPrincipal,
                                                     CompanyId = payments.CompanyId,
                                                     EquityHolderId = issuance.EquityHolderId,
                                                     EquityHolderCode = issuance.EquityHolder?.EquityHolderCode ?? string.Empty,
                                                     Id = newPaymentId,
                                                     InterestStartDate = issuance.InterestStartDate,
                                                     IssuanceId = issuanceId,
                                                     PaymentDate = payments.PaymentDate.Date,
                                                     SeedCapitalIdNumber = issuance.SeedCapitalIdNumber
                                                 });

                result.CreatedIds.Add(newPaymentId);
                result.RecordsChanged++;
            }

            return result;
        }

        public Task<ISaveResult> Delete(int[] ids, int companyId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public void Dispose() { }

        public Task<SeedCapitalPayment> Get(int id, int companyId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public Task<List<SeedCapitalPayment>> Get(int issuanceId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public Task<List<SeedCapitalPayment>> Get(int companyId, int pageSize, int page,
            IDictionary<string, List<object>> filters = null, string sortColumn = "", bool sortDescending = false,
            CancellationToken token = default(CancellationToken))
        {
            throw new NotImplementedException();
        }

        public Task<ISaveResult> Update(SeedCapitalPayment payment, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        private static decimal GetTotalAmountOfPaymentsToDate(SeedCapitalIssuance issuance, DateTime asOfDateTime)
        {
            return issuance.Payments.Where(p => p.PaymentDate <= asOfDateTime)
                .Select(p => p.AmountAppliedToInterest)
                .Sum();
        }

        public void SetRestrictionPredicate(int userId, int companyId)
        {
            throw new NotImplementedException();
        }
    }
}