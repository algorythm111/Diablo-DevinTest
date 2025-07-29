using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;
using EM.Entities.Equityholders;
using System.Linq.Expressions;
using LinqKit;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Provides storage and retrieval of <see cref="SeedCapitalPayment"/> related business objects to
    /// an underlying data store.
    /// </summary>
    /// <inheritdoc cref="SeedCapitalRepositoryBase"/>
    /// <inheritdoc cref="ISeedCapitalPaymentsRepository"/>
    /// <seealso cref="SeedCapitalRepositoryBase"/>
    /// <seealso cref="ISeedCapitalPaymentsRepository"/>
    public class SeedCapitalPaymentsRepository : SeedCapitalRepositoryBase, ISeedCapitalPaymentsRepository
    {
        private readonly ISeedCapitalCalculatorService _calculatorService;
        private readonly ISeedCapitalTransactionRepository _seedCapitalTransactionRepository;
        private Expression<Func<EMS_EQUITYHOLDER, bool>> restrictionPredicate;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;

        #region ctors

        /// <summary>
        /// Initializes the <see cref="SeedCapitalPaymentsRepository"/> type.
        /// </summary>
        static SeedCapitalPaymentsRepository()
        {
            Logger = Serilog.Log.ForContext<SeedCapitalPaymentsRepository>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SeedCapitalPaymentsRepository"/> class.
        /// </summary>
        /// <param name="context">An <see cref="IOracleContext"/> instance used to query the underlying data store.</param>
        /// <param name="calculatorService">An <see cref="ISeedCapitalCalculatorService"/> implementation instance.</param>
        /// <param name="seedCapitalTransactionRepository"></param>
        public SeedCapitalPaymentsRepository(IOracleContext context,
            ISeedCapitalTransactionRepository seedCapitalTransactionRepository,
            ISeedCapitalCalculatorService calculatorService,
            IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository)
            : base(context)
        {
            _calculatorService = calculatorService;
            _seedCapitalTransactionRepository = seedCapitalTransactionRepository;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
        }

        #endregion

        #region public methods

        /// <inheritdoc cref="ISeedCapitalPaymentsRepository.Count"/>
        [Trace]
        public Task<int> Count(int companyId, CancellationToken token)
        {
            return Context.SeedCapitalPayments.AsNoTracking()
                .Where(p => p.CompanyId == companyId)
                .CountAsync(token);
        }

        /// <inheritdoc cref="ISeedCapitalPaymentsRepository.Create"/>
        [Trace]
        public async Task<ISaveResult> Create(NewSeedCapitalPayments payments, int roleId, int userId,
            CancellationToken token)
        {
            var result = new SaveResult();

            foreach (var issuanceId in payments.IssuanceIds) {

                if (token.IsCancellationRequested) {
                    result.Warnings.Add("Request cancelled");
                    break;
                }

                var issuance = await _seedCapitalTransactionRepository.Get(issuanceId, payments.CompanyId, token,
                    new[]
                    {
                        nameof(EMS_SEEDCAPITAL_SECURITY_ISSUE.EMS_EQUITYHOLDER),
                        nameof(EMS_SEEDCAPITAL_SECURITY_ISSUE.EmsSeedCapital),
                        nameof(EMS_SEEDCAPITAL_SECURITY_ISSUE.Payments)
                    });

                if (issuance == null) {
                    result.Errors.Add($"Seed Capital Issuance with ID '{issuanceId}' could not be found");
                    continue;
                }

                decimal amountToInterest;
                decimal amountToPrincipal = 0;

                var interestPaymentsToDate = GetTotalAmountOfPaymentsToDate(issuance, DateTime.Now.Date);
                var totalInterestAccrued = Math.Round(_calculatorService.CalculateInterestAccruedToDate(issuance,
                    DateTime.Now.Date), 2);

                var amountOfInterestMinusPreviousPayments = totalInterestAccrued - interestPaymentsToDate;
                
                if (payments.PayCurrentInterestAccrued) {
                    amountToInterest = amountOfInterestMinusPreviousPayments;
                } else {
                    amountToInterest = payments.PartialInterestFixedAmount > 0
                        ? Math.Round(payments.PartialInterestFixedAmount, 2)
                        : Math.Round((payments.PartialInterestPercentageAmount / 100) * amountOfInterestMinusPreviousPayments, 2);
                }

                if (amountToInterest > amountOfInterestMinusPreviousPayments) {
                    result.Errors.Add($"Unable to create a payment for Seed Capital ID '{issuance.SeedCapitalIdNumber}'" +
                                      $"in the amount of {amountToInterest:C} as it exceeds the amount of interest " +
                                      $"acrrued {amountOfInterestMinusPreviousPayments:C}");
                    continue;
                }

                // TODO Add principal payment logic

                var newPaymentEntity = new EMS_SEEDCAPITAL_PAYMENT
                                       {
                                           AmountAppliedToPrincipal = amountToPrincipal,
                                           AmountAppliedToInterest = amountToInterest,
                                           CompanyId = payments.CompanyId,
                                           EquityHolderId = issuance.EquityHolderId,
                                           Id = await GetNewPaymentPrimaryKeyAsync(token),
                                           IssuanceId = issuanceId,
                                           PaymentDate = payments.PaymentDate.Date,
                                           RoleId = roleId,
                                           UserId = userId
                                       };

                Context.SeedCapitalPayments.Add(newPaymentEntity);

                result.CreatedIds.Add(newPaymentEntity.Id);
            }

            try {
                result.RecordsChanged += await Context.SaveChangesAsync(token);
            } catch (SystemException exception) {
                var innerException = GetInnermostException(exception);
                Logger.Error(exception, "An error occurred creating payments for a Seed Capital issuance; {ExceptionType}: {ExceptionMessage}", innerException.GetType().FullName, innerException.Message);
                result.Errors.Add("An error occurred creating or saving a Seed Capital issuance; " +
                                      $"{innerException.Message}");
            }

            return result;
        }

        /// <inheritdoc cref="ISeedCapitalPaymentsRepository.Delete"/>
        [Trace]
        public async Task<ISaveResult> Delete(int[] ids, int companyId, CancellationToken token)
        {
            var metaResult = new SaveResult();

            foreach (var id in ids) {
                if (token.IsCancellationRequested) {
                    metaResult.Warnings.Add("Request cancellation notification received");
                    break;
                }

                var result = await DeleteSeedCapitalPaymentAsync(id, companyId, token);

                metaResult.RecordsChanged += result.RecordsChanged;
                metaResult.Errors = metaResult.Errors.Union(result.Errors).ToList();
                metaResult.Messages = metaResult.Messages.Union(result.Messages).ToList();
                metaResult.Warnings = metaResult.Warnings.Union(result.Warnings).ToList();
            }

            return metaResult;
        }

        /// <inheritdoc cref="ISeedCapitalPaymentsRepository.Get(int,int,CancellationToken)"/>
        [Trace]
        public Task<SeedCapitalPayment> Get(int id, int companyId, CancellationToken token)
        {
            return Context.SeedCapitalPayments.AsNoTracking()
                .Where(p => p.Id == id && p.CompanyId == companyId)
                .Include(p => p.Issuance)
                .Include(p => p.EquityHolder)
                .FirstOrDefaultAsync(token)
                .ContinueWith(task => Map(task.Result), token);
        }

        /// <inheritdoc cref="ISeedCapitalPaymentsRepository.Get(int,CancellationToken)"/>
        [Trace]
        public Task<List<SeedCapitalPayment>> Get(int issuanceId, CancellationToken token)
        {
            return Context.SeedCapitalPayments.AsNoTracking()
                .Where(p => p.IssuanceId == issuanceId)
                .Include(p => p.Issuance)
                .Include(p => p.EquityHolder)
                .ToListAsync(token)
                .ContinueWith(task => task.Result.Select(Map).ToList(), token);
        }

        /// <inheritdoc cref="ISeedCapitalPaymentsRepository.Get(int,int,int,IDictionary{string,List{object}},string,bool,CancellationToken)"/>
        [Trace]
        public Task<List<SeedCapitalPayment>> Get(int companyId, int pageSize, int page,
            IDictionary<string, List<object>> filters = null, string sortColumn = null,
            bool sortDescending = true, CancellationToken token = default(CancellationToken))
        {
            if (string.IsNullOrWhiteSpace(sortColumn)) {
                sortColumn = nameof(EMS_SEEDCAPITAL_PAYMENT.PaymentDate);
            }

            var predicate = PredicateBuilder.True<EMS_SEEDCAPITAL_PAYMENT>();
            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EquityHolder != null && restrictionPredicate.Invoke(x.EquityHolder));
            }
            predicate = predicate.And(x => x.CompanyId == companyId);

            return Context.SeedCapitalPayments.AsNoTracking().AsExpandable()
                .Where(predicate)
                .Include(p => p.Issuance)
                .Include(p => p.EquityHolder)
                .FilterBy(filters)
                .OrderByProperty(sortColumn, sortDescending)
                .Skip(pageSize * (page - 1))
                .Take(pageSize)
                .ToListAsync(token)
                .ContinueWith(task => task.Result.Select(Map).ToList(), token);
        }

        /// <inheritdoc cref="ISeedCapitalPaymentsRepository.Update"/>
        [Trace]
        public Task<ISaveResult> Update(SeedCapitalPayment payment, CancellationToken token)
        {
            throw new NotImplementedException(nameof(Update));
        }

        /// <summary>
        /// Set Restriction Predicate
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        [Trace]
        public void SetRestrictionPredicate(int userId, int companyId)
        {
            if (restrictionPredicate == null)
            {
                restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            }
        }

        #endregion

        #region private methods

        [Trace]
        private async Task<ISaveResult> DeleteSeedCapitalPaymentAsync(int id, int companyId, CancellationToken token)
        {
            var result = new SaveResult();
            var entity = await Context.SeedCapitalPayments
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id, token);

            if (entity == null) {
                result.AddError($"Seed Capital payment with ID '{id}' was not found");
                return result;
            }

            Context.SeedCapitalPayments.Remove(entity);

            try {
                result.RecordsChanged += await Context.SaveChangesAsync(token);
            } catch (SystemException exception) {
                var innerException = GetInnermostException(exception);
                Logger.Error(exception, "An error occurred deleting a Seed Capital payment; {ExceptionType}: {ExceptionMessage}", innerException.GetType().FullName, innerException.Message);
                result.Errors.Add("An error occurred deleting a Seed Capital payment; " +
                                  $"{innerException.Message}");
            }

            return result;
        }

        /// <summary>
        /// Asynchronously creates a new primary key for a <see cref="EMS_SEEDCAPITAL_PAYMENT"/> entity
        /// using the sequence <c>SEQ_EMS_SEEDCAPITAL_PAYMENTS</c>.
        /// </summary>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation requests.</param>
        /// <returns>A <see cref="Task{TResult}"/> representing the asyncrhonous operation. The
        /// <see cref="Task{TResult}.Result"/> property will contain the new primary key value if the
        /// operation succeeds.</returns>
        [Trace]
        private Task<int> GetNewPaymentPrimaryKeyAsync(CancellationToken token)
        {
            const string commandText = "SELECT SEQ_EMS_SEEDCAPITAL_PAYMENTS.NEXTVAL FROM DUAL";
            return Context.Database.SqlQuery<int>(commandText).SingleAsync(token);
        }

        [Trace]
        private static decimal GetTotalAmountOfPaymentsToDate(SeedCapitalIssuance issuance, DateTime asOfDateTime)
        {
            return issuance.Payments.Where(p => p.PaymentDate <= asOfDateTime)
                .Select(p => p.AmountAppliedToInterest)
                .Sum();
        }

       
        #endregion
    }
}