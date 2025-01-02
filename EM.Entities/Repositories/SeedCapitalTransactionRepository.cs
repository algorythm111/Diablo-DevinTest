using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Securities.Enums.Extensions;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.Entities.Awards;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using EM.Utilities.Extensions;
using LinqKit;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// A repository used to perform CRUD operations primarily on <see cref="SeedCapitalIssuance"/> business objects.
    /// </summary>
    /// <inheritdoc cref="ISeedCapitalTransactionRepository"/>
    /// <inheritdoc cref="SeedCapitalRepositoryBase"/>
    /// <seealso cref="ISeedCapitalTransactionRepository"/>
    /// <seealso cref="SeedCapitalRepositoryBase"/>
    public class SeedCapitalTransactionRepository : SeedCapitalRepositoryBase, ISeedCapitalTransactionRepository, IFieldLevelRestrictionFilter
    {
        private readonly ISeedCapitalCalculatorService _calculatorService;
        private static readonly EquityHolderEnumTranslator _equityHolderTranslator;
        private static readonly List<string> _seedCapitalTransactionEntityTypeProperties;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;
        private Expression<Func<EMS_EQUITYHOLDER, bool>> restrictionPredicate;

        static SeedCapitalTransactionRepository()
        {
            Logger = Serilog.Log.ForContext<SeedCapitalTransactionRepository>();
            _equityHolderTranslator = new EquityHolderEnumTranslator();

            _seedCapitalTransactionEntityTypeProperties = new List<string>(
                typeof(EMS_SEEDCAPITAL_SECURITY_ISSUE).GetProperties().ToList().Select(p => p.Name)
            );
        }

        public SeedCapitalTransactionRepository(IOracleContext context,
            ISeedCapitalCalculatorService calculatorService,
            IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository) : base(context)
        {
            _calculatorService = calculatorService;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
        }

        #region public methods

        /// <inheritdoc cref="ISeedCapitalTransactionRepository.ActivatePending(int, int, int, int, CancellationToken)"/>
        [Trace]
        public Task<ISaveResult> ActivatePending(int id, int companyId, int userId, int roleId, CancellationToken token)
        {
            return ActivePendingSeedCapitalIssuanceAsync(id, companyId, userId, roleId, token);
        }

        /// <inheritdoc cref="ISeedCapitalTransactionRepository.Count(int)"/>
        [Trace]
        public int Count(int companyId)
        {
            return CountAsync(companyId, CancellationToken.None).Result;
        }

        /// <inheritdoc cref="ISeedCapitalTransactionRepository.CountAsync(int, CancellationToken)"/>
        [Trace]
        public Task<int> CountAsync(int companyId, CancellationToken token)
        {
            var seedCapitalTransactionPredicate = PredicateBuilder.True<EMS_SEEDCAPITAL_SECURITY_ISSUE>();

            if (restrictionPredicate != null)
            {
                seedCapitalTransactionPredicate = seedCapitalTransactionPredicate
                    .And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            return Context.EMS_SEEDCAPITAL_SEC_ISSUE.AsNoTracking()
                .AsExpandable()
                .Where(seedCapitalTransactionPredicate)
                .Where(i => i.COMPANYID == companyId)
                .CountAsync(token);
        }

        /// <inheritdoc cref="ISeedCapitalTransactionRepository.Create(SeedCapitalIssuance, int, int, CancellationToken)"/>
        [Trace]
        public Task<ISaveResult> Create(SeedCapitalIssuance issuance, int userId, int roleId, CancellationToken token)
        {
            return CreateSeedCapitalIssuanceEntityAsync(issuance, userId, roleId, token);
        }

        /// <inheritdoc cref="ISeedCapitalTransactionRepository.CreateOrUpdate(SeedCapitalIssuance, int, int, CancellationToken)"/>
        [Trace]
        public Task<ISaveResult> CreateOrUpdate(SeedCapitalIssuance issuance, int userId, int roleId,
            CancellationToken token)
        {
            if (issuance == null) {
                throw new ArgumentNullException(nameof(issuance));
            }

            if (token.IsCancellationRequested) {
                return Task.FromResult(GetTaskCancelledSaveResult());
            }

            return issuance.Id == 0 ? Create(issuance, userId, roleId, token) : Update(issuance, userId, roleId, token);
        }

        /// <inheritdoc cref="ISeedCapitalTransactionRepository.Delete(int, int, CancellationToken)"/>
        [Trace]
        public Task<ISaveResult> Delete(int id, int companyId, CancellationToken token)
        {
            return DeleteSeedCapitalIssuanceAsync(id, companyId, token);
        }

        /// <summary>
        /// Asynchronously gets a Seed Capital issuance with the specified ID for the specified company ID.
        /// </summary>
        /// <param name="id">The ID of the <see cref="SeedCapitalIssuance"/> to retrieve.</param>
        /// <param name="companyId">An <see cref="int"/> value that is the unique ID of the associated company.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation requests.</param>
        /// <param name="includeProperties">An optional array of <see cref="string"/> instances representing property
        /// names on the <see cref="EMS_SEEDCAPITAL_SECURITY_ISSUE"/> entity type to include in the query in
        /// orer to eagerly load.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [Trace]
        public async Task<SeedCapitalIssuance> Get(int id, int companyId, CancellationToken token,
            string[] includeProperties = null)
        {
            if (token.IsCancellationRequested) {
                return null;
            }

            var entity = includeProperties == null
                    ? await Context.EMS_SEEDCAPITAL_SEC_ISSUE.AsNoTracking()
                        .Where(i => i.ID == id && i.COMPANYID == companyId)
                        .Include(i => i.BS__EMS_SECURITIES)
                        .Include(i => i.EMS_EQUITYHOLDER)
                        .Include(i => i.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOCATION)
                        .Include(i => i.EmsSeedCapital)
                        .Include(i => i.EMS_SEEDCAPITAL_CONVERSIONS)
                        .Include(i => i.BS__EMS_SECURITY_ISSUE)
                        .Include(i => i.Payments)
                        .FirstOrDefaultAsync(token)
                    : await Get(id, companyId, includeProperties, token);

            return await MapDetailAsync(entity, token);
        }

        /// <inheritdoc cref="ISeedCapitalTransactionRepository.Get(int, int, int, IDictionary{string, List{object}}, string, bool, CancellationToken)"/>
        [Trace]
        public async Task<List<SeedCapitalIssuance>> Get(int companyId, int pageSize, int page,
            IDictionary<string, List<object>> filters = null, string sortColumn = null, bool sortDescending = false,
            CancellationToken token = default(CancellationToken))
        {
            if (string.IsNullOrWhiteSpace(sortColumn)) {
                sortColumn = nameof(EMS_SEEDCAPITAL_SECURITY_ISSUE.ISSUEDATE);
            }

            if (token.IsCancellationRequested) {
                return Enumerable.Empty<SeedCapitalIssuance>().ToList();
            }

            var seedCapitalTransactionPredicate = PredicateBuilder.True<EMS_SEEDCAPITAL_SECURITY_ISSUE>();
            seedCapitalTransactionPredicate = seedCapitalTransactionPredicate.And(x => x.COMPANYID == companyId);

            if (restrictionPredicate != null)
            {
                seedCapitalTransactionPredicate = seedCapitalTransactionPredicate
                    .And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            if (filters != null)
            {
                var seedCapitalTransactionFilterPredicate = BuildSeedCapitalTransactionFilterPredicate(filters, companyId);
                seedCapitalTransactionPredicate = seedCapitalTransactionPredicate.And(seedCapitalTransactionFilterPredicate);
            }

            var entities = await Context.EMS_SEEDCAPITAL_SEC_ISSUE.AsExpandable()
                .Where(seedCapitalTransactionPredicate)
                .Include(i => i.EMS_EQUITYHOLDER)
                .Include(i => i.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOCATION)
                .Include(i => i.EmsSeedCapital)
                .Include(i => i.EMS_SEEDCAPITAL_CONVERSIONS)
                .Include(i => i.BS__EMS_SECURITY_ISSUE)
                .Include(i => i.Payments)
                .OrderByProperty(sortColumn, sortDescending)
                .ToListAsync(token);

            var seedCapitalIssuances = await MapBasicAsync(entities, token);

            if (filters.ContainsKey("interestAccruedToDate") && filters["interestAccruedToDate"].Count > 0)
            {
                var searchItems = filters["interestAccruedToDate"].ToList();
                seedCapitalIssuances = seedCapitalIssuances.Where(x => searchItems.Contains(string.Format("{0:F2}", x.InterestAccruedToDate))).ToList();
            }

            if (filters.ContainsKey("conversion.conversionInterestOverridden") && filters["conversion.conversionInterestOverridden"].Count > 0)
            {
                var searchItems = filters["conversion.conversionInterestOverridden"];
                var items = searchItems.Select(x => x.ToString().ToUpper().Equals("YES") ? "Y" : "N").ToList();
                seedCapitalIssuances = seedCapitalIssuances.Where(x => items.Contains((x.Conversion?.ConversionInterestOverridden ?? false) ? "Y" : "N")).ToList();
            }

            if (filters.ContainsKey("warrantCoverage") && filters["warrantCoverage"].Count > 0)
            {
                var searchItems = filters["warrantCoverage"];
                var items = searchItems.Select(x => x.ToString().ToUpper().Equals("NO") ? "N" : "Y").ToList();
                seedCapitalIssuances = seedCapitalIssuances.Where(x => items.Contains(x.WarrantCoverage ? "Y" : "N")).ToList();
            }

            if (filters.ContainsKey("estimatedConversionSharesToDate") && filters["estimatedConversionSharesToDate"].Count > 0)
            {
                var searchItems = filters["estimatedConversionSharesToDate"].ToList();
                seedCapitalIssuances = seedCapitalIssuances.Where(x => searchItems.Contains(Math.Floor(x.EstimatedConversionSharesToDate ?? 0).ToString())).ToList();
            }
            if (!filters.ContainsKey("dataForAllPages"))
            {
                seedCapitalIssuances = seedCapitalIssuances.Skip(pageSize * (page - 1))
                    .Take(pageSize).ToList();
            }

            return seedCapitalIssuances;
        }

        /// <inheritdoc cref="ISeedCapitalTransactionRepository.Update(SeedCapitalIssuance, int, int, CancellationToken)"/>
        [Trace]
        public async Task<ISaveResult> Update(SeedCapitalIssuance issuance, int userId, int roleId, CancellationToken token)
        {
            var entity = await Context.EMS_SEEDCAPITAL_SEC_ISSUE
                .Where(i => i.ID == issuance.Id && i.COMPANYID == issuance.CompanyId)
                .FirstOrDefaultAsync(token);

            return await UpdateSeedCapitalIssuanceAsync(entity, issuance, new SaveResult(), userId, roleId, token);
        }

        #endregion

        [Trace]
        public void SetRestrictionPredicate(int userId, int companyId)
        {
            if (restrictionPredicate == null)
            {
                restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            }
        }

        [Trace]
        public async Task<bool> ValidateFilter(Dictionary<string, int> ids, int userId, int companyId, EquityHolderFilterLevel level)
        {
            var id = 0;
            if (ids.ContainsKey("id"))
            {
                id = ids["id"];
            }
            restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);

            switch (level)
            {
                case EquityHolderFilterLevel.Seedcapital:
                    var predicate = PredicateBuilder.True<EMS_SEEDCAPITAL_SECURITY_ISSUE>();
                    predicate = predicate.And(x => x.ID == id);
                    if (restrictionPredicate != null)
                    {
                        predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
                    }
                    
                    return await Context.EMS_SEEDCAPITAL_SEC_ISSUE.AsExpandable().AnyAsync(predicate);
            }

            return true;
        }

        #region private methods

        [Trace]
        private async Task<ISaveResult> ActivePendingSeedCapitalIssuanceAsync(int id, int companyId, int userId,
            int roleId, CancellationToken token)
        {
            if (token.IsCancellationRequested) {
                return GetTaskCancelledSaveResult();
            }

            var entity = await Context.EMS_SEEDCAPITAL_SEC_ISSUE
                .FirstAsync(i => i.ID == id && i.COMPANYID == companyId, token);

            var now = DateTime.Now;
            entity.ACTIVATEDDATE = now.Date;
            entity.STATUS = SecurityTranslator.TranslateIssueStatus(IssueStatus.Active);

            SetLastModifiedInfo(entity, now.Date, userId, roleId);

            var result = new SaveResult();

            try {
                result.RecordsChanged = await Context.SaveChangesAsync(token);
            } catch (SystemException exception) {
                var innerException = GetInnermostException(exception);
                Logger.Error(exception, "An error occurred activating a Seed Capital issuance; {ExceptionType}: {ExceptionMessage}", innerException.GetType().FullName, innerException.Message);
                result.Errors.Add("An error occurred activating a Seed Capital issuance; " +
                                  $"{innerException.Message}");
            }

            return result;
        }

        [Trace]
        private async Task<ISaveResult> CreateSeedCapitalIssuanceEntityAsync(SeedCapitalIssuance issuance,
            int userId, int roleId, CancellationToken token)
        {
            if (token.IsCancellationRequested) {
                return GetTaskCancelledSaveResult();
            }

            if (issuance == null) {
                throw new ArgumentNullException(nameof(issuance));
            }

            if (issuance.Id != 0) {
                throw new InvalidOperationException("Create method called for a Seed Capital issuance that " +
                                                    $"already has a unique ID: '{issuance.Id}");
            }

            issuance.Id = await GetNewSeedCapitalIssuancePrimaryKeyAsync(token);
            issuance.SeedCapitalIdNumber = await GenerateUniqueSeedCapitalIdNumberAsync(issuance.CompanyId,
                issuance.SeedCapitalId, token);

            var entity = new EMS_SEEDCAPITAL_SECURITY_ISSUE
                         {
                             COMPANYID = issuance.CompanyId,
                             DEBTIDNUMBER = issuance.SeedCapitalIdNumber,
                             EQUITYHOLDERID = issuance.EquityHolderId,
                             ID = issuance.Id,
                             SEEDCAPITALID = issuance.SeedCapitalId
                         };

            var equityHolder = await Context.EMS_EQUITYHOLDERS.AsNoTracking()
                .Where(e => e.EQUITYHOLDERID == issuance.EquityHolderId && e.COMPANYID == issuance.CompanyId)
                .FirstAsync(token);

            entity.REGISTEREDNAME = string.IsNullOrWhiteSpace(equityHolder.OWNERNAME)
                ? $"{equityHolder.LASTNAME}, {equityHolder.FIRSTNAME} {equityHolder.MIDDLENAME ?? string.Empty}"
                    .Trim()
                : equityHolder.OWNERNAME;

            Context.EMS_SEEDCAPITAL_SEC_ISSUE.Add(entity);

            var result = new SaveResult();
            result.CreatedIds.Add(issuance.Id);

            return await UpdateSeedCapitalIssuanceAsync(entity, issuance, result, userId, roleId, token);
        }

        [Trace]
        private async Task<ISaveResult> DeleteSeedCapitalIssuanceAsync(int id, int companyId, CancellationToken token)
        {
            if (token.IsCancellationRequested) {
                return GetTaskCancelledSaveResult();
            }

            var entity = await Context.EMS_SEEDCAPITAL_SEC_ISSUE
                .Where(i => i.ID == id && i.COMPANYID == companyId)
                .FirstOrDefaultAsync(token);

            var result = new SaveResult();

            if (entity == null) {
                result.AddError($"Seed Capital issuance with ID '{id}' was not found");
                return result;
            }

            Context.EMS_SEEDCAPITAL_SEC_ISSUE.Remove(entity);

            try {
                result.RecordsChanged = await Context.SaveChangesAsync(token);
            } catch (SystemException exception) {
                var innerException = GetInnermostException(exception);
                Logger.Error(exception, "An error occurred deleting a Seed Capital issuance; {ExceptionType}: {ExceptionMessage}", innerException.GetType().FullName, innerException.Message);
                result.Errors.Add("An error occurred deleting a Seed Capital issuance; " +
                                  $"{innerException.Message}");
            }

            return result;
        }

        [Trace]
        private bool EntityHasUnsavedChanges(EMS_SEEDCAPITAL_SECURITY_ISSUE entity)
        {
            if (entity == null) {
                throw new ArgumentNullException(nameof(entity));
            }

            var entry = Context.Entry(entity);
            return entry.State == EntityState.Added ||
                   entry.State == EntityState.Deleted ||
                   entry.State == EntityState.Modified;
        }

        [Trace]
        private async Task<string> GenerateUniqueSeedCapitalIdNumberAsync(int companyId, int seedCapitalId,
            CancellationToken token)
        {
            if (token.IsCancellationRequested) {
                return null;
            }

            var seedCapitalSecurity = await Context.SeedCapital.AsNoTracking()
                .Include(s => s.SeedCapitalIssuances)
                .Where(s => s.Id == seedCapitalId && s.CompanyId == companyId)
                .FirstAsync(token);

            // default starting ID defined in seed capital security
            var startingIdNumber = seedCapitalSecurity.SeedCapitalStartingNumber;

            // Get all current Seed Capital ID numbers in use that can be converted to an integer
            // ignoring any custom seed capital ID number strings entered by users
            var existingSeedCapitalIdNumbers = seedCapitalSecurity.SeedCapitalIssuances
                .Where(i => {
                           int numericIdNumber;
                           return int.TryParse(i.DEBTIDNUMBER, out numericIdNumber);
                       })
                .Select(i => int.Parse(i.DEBTIDNUMBER))
                .Where(n => n >= startingIdNumber)
                .ToList();

            // take the next largest seed capital ID number if any exist; otherwise use the default
            return existingSeedCapitalIdNumbers.Any()
                ? (existingSeedCapitalIdNumbers.Max() + 1).ToString()
                : startingIdNumber.ToString();
        }

        [Trace]
        internal Task<EMS_SEEDCAPITAL_SECURITY_ISSUE> Get(int id, int companyId, string[] includeProperties,
            CancellationToken token)
        {
            if (token.IsCancellationRequested) {
                return Task.FromCanceled<EMS_SEEDCAPITAL_SECURITY_ISSUE>(token);
            }

            if (includeProperties == null) {
                throw new ArgumentNullException(nameof(includeProperties));
            }

            var query = Context.EMS_SEEDCAPITAL_SEC_ISSUE.AsNoTracking()
                .Where(i => i.ID == id && i.COMPANYID == companyId);

            return includeProperties.Where(ip => _seedCapitalTransactionEntityTypeProperties.Any(p => p.Equals(ip)))
                .Aggregate(query, (current, property) => current.Include(property))
                .FirstOrDefaultAsync(token);
        }

        /// <summary>
        /// Asynchronously creates a new primary key for a <see cref="EMS_SEEDCAPITAL_SECURITY_ISSUE"/> entity
        /// using the sequence <c>SEQ_EMS_SEEDCAPITAL_SEC_ISSUE</c>.
        /// </summary>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation requests.</param>
        /// <returns>A <see cref="Task"/> representing the asyncrhonous operation. The <see cref="Task{TResult}.Result"/>
        /// property will contain the new primary key value if the operation succeeds.</returns>
        [Trace]
        private Task<int> GetNewSeedCapitalIssuancePrimaryKeyAsync(CancellationToken token)
        {
            const string commandText = "SELECT SEQ_EMS_SEEDCAPITAL_SEC_ISSUE.NEXTVAL FROM DUAL";
            return Context.Database.SqlQuery<decimal>(commandText).FirstOrDefaultAsync(token)
                .ContinueWith(task => Convert.ToInt32(task.Result), token);
        }

        [Trace]
        private async Task<EquityHolderCompanyInfo> GetEquityHolderCompanyInfoAsync(int companyId, int equityHolderId,
            DateTime comparisonDate, CancellationToken token)
        {
            const string defaultRelationshipCode = "E";
            const string defaultStatusCode = "A";

            if (token.IsCancellationRequested) {
                return null;
            }

            var entity = await Context.EMS_EQUITYHOLDERS.AsNoTracking()
                .Where(e => e.EQUITYHOLDERID == equityHolderId && e.COMPANYID == companyId)
                .Select(e => new
                             {
                                 Relationship = OracleFunctions.F_EMS_EQH_LAST_VAL(e.EQUITYHOLDERID, comparisonDate, "RELATIONSHIPTOCOMPANYCODE"),
                                 StatusCode = OracleFunctions.F_EMS_EQH_LAST_VAL(e.EQUITYHOLDERID, comparisonDate, "STATUSCODE"),
                                 TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(e.EQUITYHOLDERID, comparisonDate)
                             })
                .FirstOrDefaultAsync(token);

            return new EquityHolderCompanyInfo
                   {
                       Relationship = _equityHolderTranslator.TranslateEquityHolderRelationship(entity?.Relationship ?? defaultRelationshipCode),
                       Status = _equityHolderTranslator.TranslateEquityHolderStatus(entity?.StatusCode ?? defaultStatusCode),
                       TerminationDate = entity?.TerminationDate,
                       TerminationDateAsOf = comparisonDate
                   };
        }

        [Trace]
        private async Task<EquityHolderInfo> GetEquityHolderInfoAsync(EMS_EQUITYHOLDER entity, CancellationToken token)
        {
            if (entity == null) {
                return null;
            }

            if (token.IsCancellationRequested) {
                return null;
            }

            var securityHolderCategory = await Context.BS__LOOKUP_VALUES.AsNoTracking()
                .Where(v => v.LOOKUPID == entity.SECURITYHOLDERCATEGORYID)
                .FirstOrDefaultAsync(token);

            return new EquityHolderInfo
                   {
                       SecurityHolderCategory = securityHolderCategory?.DESCRIPTION ?? string.Empty,
                       SecurityHolderGroup = entity.SECURITYHOLDERGROUP ?? string.Empty
                   };
        }

        [Trace]
        private async Task<Address> GetEquityHolderResidentialAddressAsync(int id, int companyId, CancellationToken token)
        {
            if (token.IsCancellationRequested) {
                return null;
            }

            var addressEntity = await Context.EMS_EQUITYHOLDER_LOCATIONS.AsNoTracking()
                .Where(l => l.EQUITYHOLDERID == id && l.LOCATIONTYPECODE.Equals("R", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(l => l.ASOFDATE)
                .FirstOrDefaultAsync(token);

            return await MapAsync(addressEntity, companyId, token);
        }

        [Trace]
        private async Task<string> GetEquityHolderTaxIdAsync(int equityHolderId, CancellationToken token)
        {
            if (token.IsCancellationRequested) {
                return null;
            }

            const string commandText = "SELECT DECRYPT(TAXID) FROM EMS_EQUITYHOLDER WHERE EQUITYHOLDERID = :EQUITYHOLDERID";

            var value = await Context.Database
                .SqlQuery<string>(commandText, equityHolderId)
                .FirstOrDefaultAsync(token);

            return string.IsNullOrWhiteSpace(value) ? string.Empty : value;
        }

        [Trace]
        private async Task<string> GetGrantActionChangedByLoginIdAsync(int userId, CancellationToken token)
        {
            if (token.IsCancellationRequested) {
                return null;
            }

            var value = await Context.BS__EMS_USERS.AsNoTracking()
                .Where(u => u.USERID == userId)
                .Select(u => u.LOGINID)
                .FirstOrDefaultAsync(token);

            return string.IsNullOrWhiteSpace(value) ? string.Empty : value;
        }

        [Trace]
        private async Task<string> GetGrantStatusChangedByNameAsync(int userId, CancellationToken token)
        {
            if (token.IsCancellationRequested) {
                return null;
            }
            var query = await Context.BS__EMS_USERS.Where(u => u.USERID == userId)
                .Include(u => u.BS__EMS_CONTACT_INFO)
                .Select(u => new
                             {
                                 ContactInfo = u.BS__EMS_CONTACT_INFO,
                                 Name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(userId, "A", null, null)
                             })
                .FirstOrDefaultAsync(token);

            var name = $"{query?.ContactInfo?.LASTNAME}, {query?.ContactInfo?.FIRSTNAME}".Trim();
            return name.Length > 1 ? name : query == null ? string.Empty : query.Name ?? string.Empty;
        }

        [Trace]
        private async Task<string> GetSecurityHolderCategoryAsync(EMS_SEEDCAPITAL_SECURITY_ISSUE entity, CancellationToken token)
        {
            if (entity?.EMS_EQUITYHOLDER?.SECURITYHOLDERCATEGORYID == null) {
                return string.Empty;
            }

            if (token.IsCancellationRequested) {
                return null;
            }

            var value = await Context.BS__LOOKUP_VALUES.AsNoTracking()
                .Where(lv => lv.LOOKUPID == entity.EMS_EQUITYHOLDER.SECURITYHOLDERCATEGORYID.Value)
                .Select(lv => lv.VALUE)
                .FirstOrDefaultAsync(token);

            return string.IsNullOrWhiteSpace(value) ? string.Empty : value;
        }

        [Trace]
        private async Task<SecurityTransaction> GetSecurityTransactionAsync(int id, int companyId, CancellationToken token)
        {
            if (token.IsCancellationRequested) {
                return null;
            }

            return await MapAsync(
                await Context.BS__EMS_SECURITY_ISSUES.AsNoTracking()
                    .Include(i => i.BS__EMS_SECURITIES)
                    .Where(i => i.SECURITYISSUEID == id && i.COMPANYID == companyId)
                    .FirstOrDefaultAsync(token),
                token);
        }

        [Trace]
        private async Task<SecurityType?> GetSecurityTypeAsync(decimal? securityTypeLookupId, CancellationToken token)
        {
            const int securityTypeLookupCategoryId = (int)LookupCategory.SecurityType;

            if (!securityTypeLookupId.HasValue) {
                return null;
            }

            if (token.IsCancellationRequested) {
                return null;
            }

            var value = await Context.BS__LOOKUP_VALUES.AsNoTracking()
                .Where(v => v.LOOKUPID == securityTypeLookupId.Value && v.LOOKUPCATEGORYID == securityTypeLookupCategoryId)
                .Select(v => v.VALUE)
                .FirstOrDefaultAsync(token);

            return string.IsNullOrWhiteSpace(value)
                ? (SecurityType?)null
                : SecurityTranslator.TranslateSecurityType(value);
        }

        [Trace]
        private async Task<bool> IsSeedCapitalIdNumberValidAndUniqueAsync(EMS_SEEDCAPITAL_SECURITY_ISSUE issuance,
            string newSeedCapitalIdNumber, CancellationToken token)
        {
            if (issuance == null || string.IsNullOrWhiteSpace(newSeedCapitalIdNumber)) {
                return false;
            }

            // if there's no change between the value that was sent in the
            // DTO and what the entity's property is currently set to simply return
            if (issuance.DEBTIDNUMBER.Equals(newSeedCapitalIdNumber, StringComparison.OrdinalIgnoreCase)) {
                return true;
            }

            // Check all other company issuances associated with the same
            // security to be sure the specified newSeedCapitalIdNumber is unique
            return await Context.EMS_SEEDCAPITAL_SEC_ISSUE.AsNoTracking()
                .Where(i => i.COMPANYID == issuance.COMPANYID &&
                            i.DEBTIDNUMBER.Equals(newSeedCapitalIdNumber, StringComparison.OrdinalIgnoreCase))
                .AnyAsync(token)
                .ContinueWith(task => !task.Result, token);
        }

        #region Entity to business object mapping methods

        // TODO Move these Map methods to an injectable service to be used by AutoMapper

        /// <summary>
        /// Asynchronously maps the specified <see cref="BS__EMS_SECURITY_ISSUE"/> entity to a
        /// <see cref="SecurityTransaction"/> business object.
        /// </summary>
        /// <param name="entity">The <see cref="BS__EMS_SECURITY_ISSUE"/> entity to map.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe</param>
        /// <returns>The resulting <see cref="SecurityTransaction"/> businesss object instance.</returns>
        [Trace]
        private async Task<SecurityTransaction> MapAsync(BS__EMS_SECURITY_ISSUE entity, CancellationToken token)
        {
            if (entity == null) {
                return null;
            }

            if (token.IsCancellationRequested) {
                return null;
            }

            return new SecurityTransaction
                   {
                       AwardId = entity.RSAWARDID.HasValue ? Convert.ToInt32(entity.RSAWARDID.Value) : 0,
                       CancellationDate = entity.CANCELLATIONDATE,
                       CertificateNumber = entity.CERTIFICATENUMBER,
                       Comment = entity.COMMENTS,
                       CompanyId = Convert.ToInt32(entity.COMPANYID),
                       EquityholderId = entity.EQUITYHOLDERID.HasValue
                           ? Convert.ToInt32(entity.EQUITYHOLDERID.Value)
                           : 0,
                       Id = Convert.ToInt32(entity.SECURITYISSUEID),
                       IssueDate = entity.ISSUEDATE?.Date,
                       IssueStatus = SecurityTranslator.TranslateIssueStatus(entity.STATUS ?? "A"),
                       IssueType = SecurityTranslator.TranslateIssueType(entity.ISSUETYPECODE),
                       Security = await MapAsync(entity.BS__EMS_SECURITIES, token),
                       SharePrice = entity.SHAREPRICE ?? 0m,
                       SharesFromTreasury = entity.TREASURYSHARES ?? 0m,
                       SharesIssued = entity.NUMBEROFSHARES ?? 0m,
                       TreasuryStockCostBasis = entity.COSTBASIS ?? 0m
                   };
        }

        /// <summary>
        /// Maps the specified <see cref="BS__EMS_SECURITIES"/> entity to a <see cref="Security"/>
        /// business object.
        /// </summary>
        /// <param name="entity">The <see cref="BS__EMS_SECURITIES"/> entity to map.</param>
        /// <param name="token"></param>
        /// <returns>The resulting <see cref="Security"/> businesss object instance or <c>null</c> if
        /// <paramref name="entity"/> is <c>null</c>.</returns>
        [Trace]
        private async Task<Security> MapAsync(BS__EMS_SECURITIES entity, CancellationToken token)
        {
            if (entity == null) {
                return null;
            }

            if (token.IsCancellationRequested) {
                return null;
            }

            return new Security
                   {
                       CertificatePrefix = entity.CERTIFICATEPREFIX,
                       Id = Convert.ToInt32(entity.SECURITYID),
                       NextCertificateNumber = entity.NEXTCERTIFICATENUMBER.HasValue
                           ? (int?)Convert.ToInt32(entity.NEXTCERTIFICATENUMBER.Value)
                           : null,
                       SecurityName = entity.SECURITYNAME,
                       SecurityType = await GetSecurityTypeAsync(entity.SECURITYTYPELOOKUPID, token),
                       TickerSymbol = entity.TICKERSYMBOL
                   };
        }

        [Trace]
        private static SeedCapital Map(EmsSeedCapital entity)
        {
            var security = new SeedCapital
                           {
                               AccrualDays = entity.AccrualDays.ToAccrualDaysType(),
                               AdditionalConversionCost = entity.AdditionalConversionCost,
                               BoardApprovalDate = entity.BoardApprovalDate.Date,
                               CompanyId = Convert.ToInt32(entity.CompanyId),
                               ConversionPrice = entity.ConversionPrice,
                               ConversionSecurityId = Convert.ToInt32(entity.ConversionSecurityId),
                               ConvertAccruedInterest = entity.ConvertAccruedInterest.ToBoolean(),
                               DebtMaturityDate = entity.DebtMaturityDate?.Date ?? entity.DebtMaturityDate,
                               DiscountPercentage = entity.DiscountPercentage,
                               FractionalSharePayoutMethod = entity.FractionalSharePayoutMethod.ToFractionalPayoutMethodType(),
                               Id = Convert.ToInt32(entity.Id),
                               InterestCalculationFrequency = entity.InterestCalculationFrequency.ToInterestCalculationFrequencyType(),
                               InterestCompounding = entity.InterestCompounding.ToBoolean(),
                               InterestPaymentMethod = entity.InterestPaymentMethod.ToInterestPaymentMethodType(),
                               InterestRate = entity.InterestRate,
                               InterestRateVariesOverTime = entity.InterestRateVariesOverTime.ToBoolean(),
                               MaxAuthorizedPrincipal = entity.MaxAuthorizedPrincipal,
                               PostMoneyValuation = entity.PostMoneyValuation,
                               PreMoneyValuation = entity.PreMoneyValuation,
                               SecurityName = entity.SecurityName,
                               SecurityType = SecurityTranslator.TranslateSecurityType(entity.SecurityType.VALUE), // entity.SecurityType.VALUE.ToSecurityType(),
                               SecurityTypeId = Convert.ToInt32(entity.SecurityTypeId),
                               SeedCapitalStartingNumber = entity.SeedCapitalStartingNumber,
                               SequenceNumber = Convert.ToInt32(entity.SequenceNumber),
                               SingleInterestRate = entity.SingleInterestRate.ToBoolean(),
                               ValuationCap = entity.ValuationCap,
                               ModelingConversionPrice = entity.ModelingConversionPrice
                           };

            if (security.InterestRateVariesOverTime && entity.InterestRates != null && entity.InterestRates.Any()) {
                security.InterestRates.AddRange(entity.InterestRates.Select(Map));
            }
            if(security.SecurityType.Equals(SecurityType.ConvertibleDebt) && entity.InterestRateSchedules != null && entity.InterestRateSchedules.Any())
            {
                security.InterestRateSchedules.AddRange(entity.InterestRateSchedules.Select(Map));
            }

            return security;
        }

        /// <summary>
        /// Maps an <see cref="EmsVariableInterestRate"/> entity to an <see cref="InterestRate"/>
        /// business object.
        /// </summary>
        /// <param name="entity">The <see cref="EmsVariableInterestRate"/> entity to map.</param>
        /// <returns>A <see cref="InterestRate"/> instance created from <paramref name="entity"/>
        /// or <c>null</c> if <paramref name="entity"/> is <c>null</c>.</returns>
        [Trace]
        private static InterestRate Map(EmsVariableInterestRate entity)
        {
            if (entity == null) {
                return null;
            }

            return new InterestRate
                   {
                       From = entity.From.Date,
                       Id = entity.Id.ToInt(),
                       Rate = entity.Rate,
                       SecurityId = entity.SecurityId.ToInt(),
                       To = entity.To.Date
                   };
        }

        [Trace]
        private static InterestRateSchedule Map(EMS_INTEREST_RATE_SCHEDULE entity)
        {
            if (entity == null)
            {
                return null;
            }

            return new InterestRateSchedule
            {
                InterestRateScheduleId = entity.InterestRateScheduleId,
                StartDate = entity.StartDate,
                ExpirationDate = entity.ExpirationDate,
                InterestRate = entity.InterestRate,
                SecurityId = entity.SecurityId.ToInt()
            };
        }

        [Trace]
        private static SeedCapitalConversion Map(EMS_SEEDCAPITAL_CONVERSIONS entity)
        {
            if (entity == null) {
                return null;
            }

            return new SeedCapitalConversion
                   {
                       AdditionalConversionCost = entity.AdditionalConversionCost,
                       ApprovalDate = entity.ApprovalDate,
                       CalculatedConversionShares = entity.CalculatedConversionShares,
                       CompanyId = entity.CompanyId,
                       ConversionDate = entity.ConversionDate,
                       ConversionInterest = entity.ConversionInterest,
                       ConversionInterestOverridden = entity.ConversionInterestOverridden.ToBoolean(),
                       ConversionResidual = entity.ConversionResidual,
                       ConversionSecurityId = entity.ConversionSecurityId,
                       ConversionShares = entity.TotalSharesConverted,
                       ConversionTransactionId = entity.ConversionTransactionId,
                       CreatedDate = entity.CreatedDate,
                       DebtIdNumber = entity.DebtIdNumber,
                       DiscountPercentage = entity.DiscountPercentage,
                       DiscountPurchasePrice = entity.DiscountPurchasePrice,
                       EquityHolderId = entity.EquityHolderId,
                       Id = entity.Id,
                       PricePerShare = entity.PricePerShare,
                       Principal = entity.Principal,
                       SeedCapitalId = entity.SeedCapitalId,
                       SeedCapitalIssuanceId = entity.SeedCapitalIssuanceId,
                       TotalConversionAmount = entity.TotalConversionAmount
                   };
        }

        /// <summary>
        /// Asynchronously maps the specified <see cref="EMS_EQUITYHOLDER"/> entity to a <see cref="EquityHolder"/>
        /// business object.
        /// </summary>
        /// <param name="entity">The <see cref="EMS_EQUITYHOLDER"/> entity to map.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications.</param>
        /// <returns>A <see cref="EquityHolder"/> instance created from <paramref name="entity"/> or
        /// <c>null</c> if <paramref name="entity"/> is <c>null</c>.</returns>
        [Trace]
        private async Task<EquityHolder> MapAsync(EMS_EQUITYHOLDER entity, CancellationToken token)
        {
            if (entity == null) {
                return null;
            }

            if (token.IsCancellationRequested) {
                return null;
            }

            var comparisonDate = DateTime.Now;
            var companyId      = entity.COMPANYID.HasValue ? Convert.ToInt32(entity.COMPANYID.Value) : 0;
            var equityHolderId = Convert.ToInt32(entity.EQUITYHOLDERID);

            return new EquityHolder
                   {
                       AsOfDate = comparisonDate,
                       Comments = entity.PARTICIPANTCOMMENT,
                       CompanyId = companyId,
                       EmailAddress = entity.EMAILADDRESS,
                       EquityHolderCode = entity.EQUITYHOLDERCODE,
                       EquityHolderCompanyInfo = await GetEquityHolderCompanyInfoAsync(companyId, equityHolderId,
                           comparisonDate, token),
                       EquityHolderInfo = await GetEquityHolderInfoAsync(entity, token),
                       FirstName = entity.FIRSTNAME,
                       Id = equityHolderId,
                       LastName = entity.LASTNAME,
                       MiddleName = entity.MIDDLENAME ?? string.Empty,
                       NickName = entity.NICKNAME,
                       OwnerName = entity.OWNERNAME,
                       ResidentialAddress = await GetEquityHolderResidentialAddressAsync(equityHolderId, companyId, token),
                       TaxID = await GetEquityHolderTaxIdAsync(equityHolderId, token),
                       UserId = entity.USERID.HasValue ? Convert.ToInt32(entity.USERID.Value) : 0
                   };
        }

        /// <summary>
        /// Asynchronously creates a <see cref="Address"/> business object using the specified equity holder
        /// location entity type.
        /// </summary>
        /// <param name="entity">The <see cref="EMS_EQUITYHOLDER_LOCATION"/> entity instance used to create
        /// the address information.</param>
        /// <param name="companyId">An <see cref="int"/> value representing the ID of the company to which the
        /// equity holder belongs.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe for cancellation notifications.</param>
        /// <returns>A <see cref="Task{Address}"/> representing the asynchronous operation.</returns>
        [Trace]
        private async Task<Address> MapAsync(EMS_EQUITYHOLDER_LOCATION entity, int companyId, CancellationToken token)
        {
            if (entity == null) {
                return null;
            }

            var state = await Context.BS__LOOKUP_VALUES.AsNoTracking()
                .Where(v => v.COMPANYID == companyId && v.LOOKUPCATEGORYID == (int)LookupCategory.State &&
                            v.VALUE.Equals(entity.STATEORPROVINCECODE, StringComparison.OrdinalIgnoreCase))
                .Select(v => v.DESCRIPTION)
                .FirstOrDefaultAsync(token);

            var country = await Context.BS__LOOKUP_VALUES.AsNoTracking()
                .Where(v => v.COMPANYID == companyId && v.LOOKUPCATEGORYID == (int)LookupCategory.Country &&
                            v.VALUE.Equals(entity.STATEORPROVINCECODE, StringComparison.OrdinalIgnoreCase))
                .Select(v => v.DESCRIPTION)
                .FirstOrDefaultAsync(token);

            if (token.IsCancellationRequested) {
                return null;
            }

            return new Address
                   {
                       AddressLine1 = entity.ADDRESSLINE1,
                       AddressLine2 = entity.ADDRESSLINE2,
                       AddressLine3 = entity.ADDRESSLINE3,
                       AddressLine4 = entity.ADDRESSLINE4,
                       AddressType = AddressType.Residential,
                       City = entity.CITY,
                       Country = country,
                       District = entity.DISTRICTORREGION,
                       Fax = entity.FAXPHONE,
                       Phone = entity.OFFICEPHONE,
                       PostalCode = entity.POSTALCODE,
                       State = state
                   };
        }

        /// <summary>
        /// Maps a <see cref="EMS_SEEDCAPITAL_SECURITY_ISSUE"/> entity to a <see cref="SeedCapitalIssuance"/> object
        /// with only a few basic property values mapped.
        /// Objects returned by this method are suitable for inclusion in a list page or the 'master' of a
        /// master/details view or relationship.
        /// </summary>
        /// <param name="entity">The <see cref="EMS_SEEDCAPITAL_SECURITY_ISSUE"/> entity to map.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns></returns>
        [Trace]
        private async Task<SeedCapitalIssuance> MapBasicAsync(EMS_SEEDCAPITAL_SECURITY_ISSUE entity, CancellationToken token)
        {
            if (token.IsCancellationRequested || entity == null) {
                return null;
            }

            var issuance = new SeedCapitalIssuance
                           {
                               AdditionalConversionCost = entity.ADDITIONALCONVERSIONCOST,
                               CompanyId = Convert.ToInt32(entity.COMPANYID),
                               Conversion = entity.EMS_SEEDCAPITAL_CONVERSIONS.Any()
                                   ? Map(entity.EMS_SEEDCAPITAL_CONVERSIONS.First())
                                   : null,
                               ConversionPrice = entity.CONVERSIONPRICE,
                               ConversionSecurityId = Convert.ToInt32(entity.CONVERSIONSECURITYID),
                               ConversionSecurityName = entity.BS__EMS_SECURITIES?.SECURITYNAME,
                               ConvertedSecurityTransactionId = entity.CONVERSIONREFERENCEID.HasValue
                                   ? (int?)Convert.ToInt32(entity.CONVERSIONREFERENCEID.Value)
                                   : null,
                               DateIssued = entity.ISSUEDATE,
                               DiscountPercentage = entity.DISCOUNTPERCENTAGE,
                               EquityHolder = await MapAsync(entity.EMS_EQUITYHOLDER, token),
                               EquityHolderId = Convert.ToInt32(entity.EQUITYHOLDERID),
                               FractionalSharePayoutMethod = entity.EmsSeedCapital.FractionalSharePayoutMethod
                                   .ToFractionalPayoutMethodType(),
                               Id = Convert.ToInt32(entity.ID),
                               InterestRate = entity.INTERESTRATE,
                               InterestStartDate = entity.INTERESTSTARTDATE,
                               PrincipalIssued = entity.DEBTISSUED,
                               SecurityHolderCategory = await GetSecurityHolderCategoryAsync(entity, token),
                               SecurityName = entity.EmsSeedCapital.SecurityName,
                               SeedCapitalId = Convert.ToInt32(entity.SEEDCAPITALID),
                               SeedCapitalIdNumber = entity.DEBTIDNUMBER,
                               SeedCapitalSecurity = Map(entity.EmsSeedCapital),
                               Status = SecurityTranslator.TranslateSeedCapitalSecurityIssueStatus(entity.STATUS),
                               WarrantCoverage = !string.IsNullOrWhiteSpace(entity.WARRANTCOVERAGE) &&
                                                 entity.WARRANTCOVERAGE.ToBoolean(),
                               WarrantCoveragePercentage = entity.WARRANTCOVERAGEPERCENTAGE
                           };

            if (issuance.EquityHolder != null) {
                issuance.RegisteredName = issuance.EquityHolder.DisplayName;
            }

            _calculatorService.CalculateInterestAccruedAndConversionAmount(issuance);
            _calculatorService.CalculateIssuanceConversionShares(issuance);

            if (entity.Payments.Any()) {
                var interestPaymentsToDate = entity.Payments.Sum(p => p.AmountAppliedToInterest);
                issuance.InterestPaymentAmount = interestPaymentsToDate;
                issuance.InterestAccruedToDate -= interestPaymentsToDate;
            }

            return issuance;
        }

        [Trace]
        private async Task<List<SeedCapitalIssuance>> MapBasicAsync(IEnumerable<EMS_SEEDCAPITAL_SECURITY_ISSUE> entities,
            CancellationToken token)
        {
            if (entities == null) {
                return Enumerable.Empty<SeedCapitalIssuance>().ToList();
            }

            if (token.IsCancellationRequested) {
                return Enumerable.Empty<SeedCapitalIssuance>().ToList();
            }

            var result = new List<SeedCapitalIssuance>();

            foreach (var entity in entities) {
                result.Add(await MapBasicAsync(entity, token));
            }

            return result;
        }

        [Trace]
        private async Task<SeedCapitalIssuance> MapDetailAsync(EMS_SEEDCAPITAL_SECURITY_ISSUE entity,
            CancellationToken token)
        {
            if (token.IsCancellationRequested || entity == null) {
                return null;
            }

            var issuance = await MapBasicAsync(entity, token);

            if (issuance == null) {
                return null;
            }

            issuance.ActivatedDate = entity.ACTIVATEDDATE;
            issuance.BoardApprovalDate = entity.BOARDAPPROVALDATE;
            issuance.CertificateNumber = entity.CERTIFICATENUMBER;
            issuance.ConversionDate = entity.CONVERSIONDATE?.Date;
            issuance.DebtMaturityDate = entity.DEBTMATURITYDATE;
            issuance.DeletedDate = entity.DELETEDDATE;
            issuance.ErrorInfo = entity.ERRORINFO;
            issuance.GrantActionAcceptByDate = entity.GRANTACTIONACCEPTBYDATE;
            issuance.GrantActionChangedByLoginId = entity.GRANTACTIONCHANGEUSERID.HasValue
                ? await GetGrantActionChangedByLoginIdAsync(entity.GRANTACTIONCHANGEUSERID.Value, token)
                : string.Empty;
            issuance.GrantActionChangeDateTime = entity.GRANTACTIONCHANGEDATETIME;
            issuance.GrantActionSetupCode = entity.GRANTACTIONSETUPCODE;
            issuance.GrantActionStatusCode = entity.GRANTACTIONSTATUSCODE;
            issuance.GrantPackageCode = entity.GRANTPKGCODE ?? 0;
            issuance.GrantStatusChangeName = entity.GRANTACTIONCHANGEUSERID.HasValue
                ? await GetGrantStatusChangedByNameAsync(entity.GRANTACTIONCHANGEUSERID.Value, token)
                : string.Empty;
            issuance.InterestPaymentMethod = entity.INTERESTPAYMENTMETHOD.ToInterestPaymentMethodType();
            issuance.IssuanceType = SecurityTranslator.TranslateIssueType(entity.ISSUETYPECODE);
            issuance.Payments.AddRange(entity.Payments.Select(Map));
            issuance.RepaymentDate = entity.REPAYMENTDATE;
            issuance.Security = new Security {SecurityName = entity.BS__EMS_SECURITIES.SECURITYNAME};
            issuance.SecurityTransaction = issuance.ConvertedSecurityTransactionId.HasValue
                ? await GetSecurityTransactionAsync(issuance.ConvertedSecurityTransactionId.Value, issuance.CompanyId, token)
                : null;
            issuance.SpecialInstructionsCode = entity.SPECIALINSTRUCTIONSCODE;
            issuance.ValuationCap = entity.VALUATIONCAP;

            return issuance;
        }

        #endregion

        [Trace]
        private static void SetLastModifiedInfo(EMS_SEEDCAPITAL_SECURITY_ISSUE entity, DateTime lastModifiedDateTime,
            int userId, int roleId)
        {
            var companyId      = Convert.ToInt32(entity.COMPANYID);
            var equityHolderId = Convert.ToInt32(entity.EQUITYHOLDERID);
            int companyRepresentativeId, employeeRepresentativeId;

            SetRepresentativeIds(companyId, roleId, userId, equityHolderId, out employeeRepresentativeId,
                out companyRepresentativeId);

            entity.LASTMODCOMPANYFIRMID = companyRepresentativeId;
            entity.LASTMODDATETIME = lastModifiedDateTime;
            entity.LASTMODEMPSALESREPID = employeeRepresentativeId;
            entity.LASTMODROLEID = roleId;
            entity.LASTMODUSERID = userId;
        }

        [Trace]
        private async Task<ISaveResult> UpdateSeedCapitalIssuanceAsync(EMS_SEEDCAPITAL_SECURITY_ISSUE entity,
            SeedCapitalIssuance issuance, ISaveResult result, int userId, int roleId, CancellationToken token)
        {
            if (entity == null) {
                throw new ArgumentNullException(nameof(entity));
            }

            if (issuance == null) {
                throw new ArgumentNullException(nameof(issuance));
            }

            if (token.IsCancellationRequested) {
                return GetTaskCancelledSaveResult();
            }

            if (!await IsSeedCapitalIdNumberValidAndUniqueAsync(entity, issuance.SeedCapitalIdNumber, token)) {
                result.Errors.Add(string.IsNullOrWhiteSpace(issuance.SeedCapitalIdNumber)
                    ? "A Seed Capital ID number is required"
                    : "The Seed Capital ID number must be unique. The number " +
                      $"'{issuance.SeedCapitalIdNumber}' is in use by another issuance.");
                return result;
            }

            var now = DateTime.Now;

            entity.ADDITIONALCONVERSIONCOST = issuance.AdditionalConversionCost;
            entity.BOARDAPPROVALDATE = issuance.BoardApprovalDate?.Date;
            entity.CERTIFICATENUMBER = issuance.CertificateNumber;
            entity.CONVERSIONPRICE = issuance.ConversionPrice;
            entity.CONVERSIONSECURITYID = issuance.ConversionSecurityId;
            entity.DEBTIDNUMBER = issuance.SeedCapitalIdNumber;
            entity.DEBTISSUED = issuance.PrincipalIssued;
            entity.DEBTMATURITYDATE = issuance.DebtMaturityDate?.Date;
            entity.DELETEDDATE = issuance.DeletedDate?.Date;
            entity.DISCOUNTPERCENTAGE = issuance.DiscountPercentage;
            entity.ERRORINFO = issuance.ErrorInfo;
            entity.GRANTACTIONACCEPTBYDATE = issuance.GrantActionAcceptByDate?.Date;
            entity.GRANTACTIONSETUPCODE = issuance.GrantActionSetupCode;
            entity.GRANTPKGCODE = issuance.GrantPackageCode > 0 ? issuance.GrantPackageCode : null;
            entity.INTERESTPAYMENTMETHOD = issuance.InterestPaymentMethod.ToDbString();
            entity.INTERESTRATE = issuance.InterestRate;
            entity.INTERESTSTARTDATE = issuance.InterestStartDate?.Date;
            entity.ISSUEDATE = issuance.DateIssued.Date;
            entity.ISSUETYPECODE = SecurityTranslator.TranslateIssueType(issuance.IssuanceType);
            entity.REPAYMENTDATE = issuance.RepaymentDate?.Date;
            entity.SPECIALINSTRUCTIONSCODE = issuance.SpecialInstructionsCode;
            entity.STATUS = SecurityTranslator.TranslateSeedCapitalSecurityIssueStatus(issuance.Status);
            entity.VALUATIONCAP = issuance.ValuationCap;
            entity.WARRANTCOVERAGE = issuance.WarrantCoverage.ToDbString();
            entity.WARRANTCOVERAGEPERCENTAGE = issuance.WarrantCoverage ? issuance.WarrantCoveragePercentage : null;

            if (issuance.GrantActionStatusCode != entity.GRANTACTIONSTATUSCODE) {
                entity.GRANTACTIONCHANGEDATETIME = now;
                entity.GRANTACTIONCHANGEUSERID = userId;
                entity.GRANTACTIONSTATUSCODE = issuance.GrantActionStatusCode;
            }

            if (EntityHasUnsavedChanges(entity)) {
                SetLastModifiedInfo(entity, now.Date, userId, roleId);
            }

            try {
                result.RecordsChanged = await Context.SaveChangesAsync(token);
            } catch (SystemException exception) {
                var innerException = GetInnermostException(exception);
                Logger.Error(exception, "An error occurred creating or saving a Seed Capital issuance; {ExceptionType}: {ExceptionMessage}", innerException.GetType().FullName, innerException.Message);
                result.Errors.Add("An error occurred creating or saving a Seed Capital issuance; " +
                                  $"{innerException.Message}");
            }

            return result;
        }

        [Trace]
        private Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, bool>> BuildSeedCapitalTransactionFilterPredicate(IDictionary<string, List<object>> filters, int companyId)
        {
            var predicate = PredicateBuilder.True<EMS_SEEDCAPITAL_SECURITY_ISSUE>();

            var asOfDate = DateTime.Now.Date;
            predicate.And(x => x.COMPANYID == companyId);

            if (filters.ContainsKey("registeredName") && filters["registeredName"].Count > 0)
            {
                var searchItem = filters["registeredName"].FirstOrDefault()?.ToString().ToLower();

                // if there is a comma, we will assume <lastname>, <firstname> pattern for the search, if there is a space we will assume <firstname> <lastname>
                var commaSeparatedSearch = searchItem.Split(',');
                var spaceSeparatedSearch = searchItem.Split(' ');
                if (commaSeparatedSearch.Length == 2)
                {
                    var firstName = commaSeparatedSearch[1].Trim();
                    var lastName = commaSeparatedSearch[0].Trim();
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(firstName) && x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(lastName));
                }
                else if (spaceSeparatedSearch.Length == 2)
                {
                    var firstName = spaceSeparatedSearch[0].Trim();
                    var lastName = spaceSeparatedSearch[1].Trim();
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(firstName) && x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(lastName));
                }
                else
                {
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem) || x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem));
                }
            }

            if (filters.ContainsKey("equityHolder.equityHolderCode") && filters["equityHolder.equityHolderCode"].Count > 0)
            {
                var searchItem = filters["equityHolder.equityHolderCode"].FirstOrDefault()?.ToString().ToLower();
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem));
            }

            if(filters.ContainsKey("debtIdNumber") && filters["debtIdNumber"].Count > 0)
            {
                var searchItem = filters["debtIdNumber"].FirstOrDefault()?.ToString().ToLower();
                predicate = predicate.And(x => x.DEBTIDNUMBER.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("debtIssued") && filters["debtIssued"].Count > 0)
            {
                var searchItems = filters["debtIssued"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.DEBTISSUED));
            }

            if (filters.ContainsKey("issueDate") && filters["issueDate"].Count == 2)
            {
                if (filters["issueDate"][0] != null && (string)filters["issueDate"][0] != string.Empty &&
                    filters["issueDate"][1] != null && (string)filters["issueDate"][1] != string.Empty)
                {
                    var startDate = filters["issueDate"][0].ToDateTime().Date;
                    var endDate = filters["issueDate"][1].ToDateTime().Date;
                    predicate = predicate.And(x => x.ISSUEDATE >= startDate && x.ISSUEDATE <= endDate);
                }
            }

            if (filters.ContainsKey("status") && filters["status"].Count > 0)
            {
                var searchItems = filters["status"].ToList();
                if(searchItems.Count == 1 && searchItems[0].ToString().Length == 1)
                {
                    var code = searchItems[0].ToString().ToUpper();
                    predicate = predicate.And(x => code.Contains(x.STATUS.ToString()));
                }
                else
                {
                    var items = searchItems.Select(x => x.ToString().GetValueFromDescription<SeedCapitalSecurityIssueStatus>());
                    var codes = items.Select(x => SecurityTranslator.TranslateSeedCapitalSecurityIssueStatus(x));
                    predicate = predicate.And(x => codes.Contains(x.STATUS.ToString()));
                }
            }

            if (filters.ContainsKey("interestStartDate") && filters["interestStartDate"].Count == 2)
            {
                if (filters["interestStartDate"][0] != null && (string)filters["interestStartDate"][0] != string.Empty && 
                    filters["interestStartDate"][1] != null && (string) filters["interestStartDate"][1] != string.Empty)
                {
                    var startDate = filters["interestStartDate"][0].ToDateTime().Date;
                    var endDate = filters["interestStartDate"][1].ToDateTime().Date;
                    predicate = predicate.And(x => x.INTERESTSTARTDATE >= startDate && x.INTERESTSTARTDATE <= endDate);
                }
            }

            if (filters.ContainsKey("securityName") && filters["securityName"].Count > 0)
            {
                var searchItem = filters["securityName"].FirstOrDefault()?.ToString().ToLower();
                predicate = predicate.And(x => x.EmsSeedCapital.SecurityName.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("conversionSecurityName") && filters["conversionSecurityName"].Count > 0)
            {
                var searchItem = filters["conversionSecurityName"].FirstOrDefault()?.ToString().ToLower();
                predicate = predicate.And(x => x.BS__EMS_SECURITIES.SECURITYNAME.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("interestRate") && filters["interestRate"].Count > 0)
            {
                var searchItems = filters["interestRate"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.EmsSeedCapital.InterestRate ?? 0));
            }

            if(filters.ContainsKey("conversion.totalConversionAmount") && filters["conversion.totalConversionAmount"].Count > 0)
            {
                var searchItems = filters["conversion.totalConversionAmount"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => x.EMS_SEEDCAPITAL_CONVERSIONS.Any(c => searchItems.Contains(c.TotalConversionAmount)));
            }

            if(filters.ContainsKey("fractionalSharePayoutMethod") && filters["fractionalSharePayoutMethod"].Count > 0)
            {
                var searchItems = filters["fractionalSharePayoutMethod"];
                var items = searchItems.Select(x => x.ToString()).ToList();
                predicate = predicate.And(x => items.Contains(x.EmsSeedCapital.FractionalSharePayoutMethod));
            }

            if (filters.ContainsKey("warrantCoveragePercentage") && filters["warrantCoveragePercentage"].Count > 0)
            {
                var searchItems = filters["warrantCoveragePercentage"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.WARRANTCOVERAGEPERCENTAGE ?? 0));
            }

            if (filters.ContainsKey("conversion.conversionShares") && filters["conversion.conversionShares"].Count > 0)
            {
                var searchItems = filters["conversion.conversionShares"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => x.EMS_SEEDCAPITAL_CONVERSIONS.Any(c => searchItems.Contains(c.TotalSharesConverted)));
            }

            if (filters.ContainsKey("conversion.calculatedConversionShares") && filters["conversion.calculatedConversionShares"].Count > 0)
            {
                var searchItems = filters["conversion.calculatedConversionShares"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => x.EMS_SEEDCAPITAL_CONVERSIONS.Any(c => searchItems.Contains(Math.Floor(c.CalculatedConversionShares))));
            }

            if (filters.ContainsKey("conversion.conversionInterest") && filters["conversion.conversionInterest"].Count > 0)
            {
                var searchItems = filters["conversion.conversionInterest"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => x.EMS_SEEDCAPITAL_CONVERSIONS.Any(c => searchItems.Contains(c.ConversionInterest)));
            }

            if (filters.ContainsKey("conversion.conversionResidual") && filters["conversion.conversionResidual"].Count > 0)
            {
                var searchItems = filters["conversion.conversionResidual"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => x.EMS_SEEDCAPITAL_CONVERSIONS.Any(c => searchItems.Contains(c.ConversionResidual)));
            }

            if (filters.ContainsKey("conversion.createdDate") && filters["conversion.createdDate"].Count == 2)
            {
                if (filters["conversion.createdDate"][0] != null && (string)filters["conversion.createdDate"][0] != string.Empty &&
                    filters["conversion.createdDate"][1] != null && (string)filters["conversion.createdDate"][1] != string.Empty)
                {
                    var startDate = filters["conversion.createdDate"][0].ToDateTime().Date;
                    var endDate = filters["conversion.createdDate"][1].ToDateTime().Date.AddHours(23).AddMinutes(59).AddSeconds(59);
                    predicate = predicate.And(x => x.EMS_SEEDCAPITAL_CONVERSIONS.Any(c => c.CreatedDate >= startDate && c.CreatedDate <= endDate));
                }
            }

            if (filters.ContainsKey("conversion.discountPurchasePrice") && filters["conversion.discountPurchasePrice"].Count > 0)
            {
                var searchItems = filters["conversion.discountPurchasePrice"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => x.EMS_SEEDCAPITAL_CONVERSIONS.Any(c => searchItems.Contains(c.DiscountPurchasePrice)));
            }

            if(filters.ContainsKey("securityHolderCategory") && filters["securityHolderCategory"].Count > 0)
            {
                var searchItems = filters["securityHolderCategory"].Select(x => x.ToString()).ToList();
                var codes = Context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.SecurityHolderCategory && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                predicate = predicate.And(x => codes.Contains(x.EMS_EQUITYHOLDER.SECURITYHOLDERCATEGORYID ?? 0));
            }
            return predicate;
        }

        #endregion
    }
}