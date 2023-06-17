using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Securities.Enums.Extensions;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Enums;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

[assembly: InternalsVisibleTo("EM.Tests")]

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Repository provides CRUD functionality for <see cref="EmsSeedCapital"/> objects.
    /// </summary>
    /// <inheritdoc cref="BaseRepository"/>
    /// <inheritdoc cref="ISeedCapitalRepository"/>
    /// <seealso cref="BaseRepository"/>
    /// <seealso cref="ISeedCapitalRepository"/>
    public sealed class SeedCapitalRepository : BaseRepository, ISeedCapitalRepository
    {
        private static readonly Serilog.ILogger _log = Serilog.Log.ForContext<SeedCapitalRepository>();
        private static readonly SecurityEnumTranslator _securityEnumTranslator = new SecurityEnumTranslator();

        private readonly ICompanyRepository companyRepository;
        private readonly IUserRepository userRepository;

        public SeedCapitalRepository(
            IOracleContext databaseContext,
            ICompanyRepository companyRepository,
            IUserRepository userRepository
            ) : base(databaseContext)
        {
            this.companyRepository = companyRepository;
            this.userRepository = userRepository;
        }

        #region public methods

        [Transaction]
        public List<SeedCapital> GetSeedCapital(int companyId)
        {
            return BaseSeedCapitalQuery(companyId, null).ToList()
                .Select(MapEntityToObject).Where(d => d != null).ToList();
        }

        [Transaction]
        public Task<List<SeedCapital>> GetSeedCapitalAsync(int companyId, CancellationToken token)
        {
            return BaseSeedCapitalQuery(companyId, null).ToListAsync(token)
                .ContinueWith(t =>
                {
                    return t.Result.Select(MapEntityToObject)
                        .Where(d => d != null)
                        .ToList();
                }, token);
        }

        [Transaction]
        public Task<List<SeedCapital>> GetProposedSeedCapitalAsync(int companyId, CancellationToken token)
        {
            return BaseProposedSeedCapitalQuery(companyId, null).ToListAsync(token)
                .ContinueWith(t =>
                {
                    return t.Result.Select(MapEntityToObject)
                        .Where(d => d != null)
                        .ToList();
                }, token);
        }

        [Transaction]
        public SeedCapital GetSeedCapital(int securityId, int companyId)
        {
            var entity = BaseSeedCapitalQuery(companyId, securityId).FirstOrDefault();
            return MapEntityToObject(entity);
        }

        [Transaction]
        public Task<SeedCapital> GetSeedCapitalAsync(int securityId, int companyId, CancellationToken token)
        {
            return BaseSeedCapitalQuery(companyId, securityId).FirstOrDefaultAsync(token)
                .ContinueWith(t => MapEntityToObject(t.Result), token);
        }

        [Transaction]
        public Task<SeedCapital> GetProposedSeedCapitalAsync(int securityId, int companyId, CancellationToken token)
        {
            return BaseProposedSeedCapitalQuery(companyId, securityId).FirstOrDefaultAsync(token)
                .ContinueWith(t => MapEntityToObject(t.Result), token);
        }

        [Transaction]
        public SeedCapitalConversion GetSeedCapitalConversion(int id, int companyId)
        {
            return this.GetSeedCapitalConversionAsync(id, companyId, CancellationToken.None).Result;
        }

        [Transaction]
        public Task<SeedCapitalConversion> GetSeedCapitalConversionAsync(int id, int companyId,
            CancellationToken token)
        {
            return context.SeedCapitalConversions.AsNoTracking()
                .FirstOrDefaultAsync(c => c.SeedCapitalIssuanceId == id && c.CompanyId == companyId, token)
                .ContinueWith(task => MapEntityToObject(task.Result), token);
        }

        [Transaction]
        public SeedCapitalOptions GetSeedCapitalOptions(int companyId)
        {
            var task = GetSeedCapitalOptionsAsync(companyId, CancellationToken.None);
            task.Wait();
            return task.Result;
        }

        [Transaction]
        public async Task<SeedCapitalOptions> GetSeedCapitalOptionsAsync(int companyId, CancellationToken token)
        {
            return new SeedCapitalOptions
            {
                ConversionSecurities = await GetConversionSecurityOptionsAsync(companyId, token),
                EquityHolders = await GetEquityHolderOptionsAsync(companyId, token),
                GrantActionSetup = GetGrantActionSetupOptions(),
                GrantPackageCodes = await GetGrantPackageCodeOptionsAsync(companyId, token),
                SeedCapitalSecurities = await GetSeedCapitalSecuritiesOptionsAsync(companyId, token),
                SpecialInstructions = GetSpecialInstructionOptions()
            };
        }

        [Transaction]
        public async Task<ISaveResult> ReverseSeedCapitalConversionAsync(int seedCapitalIssuanceId, int companyId,
            CancellationToken token)
        {
            var conversion = await context.SeedCapitalConversions
                .Include(c => c.ConversionTransaction)
                .Include(c => c.SeedCapitalIssuance)
                .FirstOrDefaultAsync(c => c.CompanyId == companyId &&
                                          c.SeedCapitalIssuanceId == seedCapitalIssuanceId, token);

            if (conversion == null)
            {
                return new SaveResult
                {
                    Errors = new[]
                                    {
                                        "A Seed Capital conversion for issuance ID " +
                                        $"'{seedCapitalIssuanceId}' could not be found."
                                    }.ToList()
                };
            }

            conversion.SeedCapitalIssuance.CONVERSIONDATE = null;
            conversion.SeedCapitalIssuance.CONVERSIONREFERENCEID = null;
            conversion.SeedCapitalIssuance.STATUS = "A";

            context.BS__EMS_SECURITY_ISSUES.Remove(conversion.ConversionTransaction);
            context.SeedCapitalConversions.Remove(conversion);

            var result = new SaveResult();

            try
            {
                result.RecordsChanged += await context.SaveChangesAsync(token);
                return result;
            }
            catch (AggregateException exception)
            {
                _log.Error(exception, "Aggregate exception thrown when saving Seed Capital entity");
                foreach (var innerException in exception.InnerExceptions)
                {
                    _log.Error(innerException, "Exception thrown when saving Seed Capital entity: {ExceptionMessage}", innerException.Message);
                    result.Errors.Add(innerException.Message);
                }

                return result;
            }
        }

        [Transaction]
        public ISaveResult SaveSeedCapital(SeedCapital seedCapital, int userId, int roleId, int equityHolderId)
        {
            var task = SaveSeedCapitalAsync(seedCapital, userId, roleId, equityHolderId);
            return task.Result;
        }

        [Transaction]
        public Task<ISaveResult> SaveSeedCapitalAsync(SeedCapital seedCapital, int userId,
            int roleId, int equityHolderId, CancellationToken token = default(CancellationToken))
        {
            return SaveSeedCapitalEntityAsync(seedCapital, userId, roleId, equityHolderId, token);
        }

        /// <summary>
        /// Saves the specified Seed Capital Conversion business object to the underlying data store.
        /// </summary>
        /// <param name="conversion">The <see cref="SeedCapitalConversion"/> business object instance to
        /// persist to the underlying data store.</param>
        /// <param name="userId">An <see cref="int"/> value representing the current user's unique ID.</param>
        /// <param name="roleId">An <see cref="int"/> value representing the current user's role ID.</param>
        /// <param name="companyId"></param>
        /// <param name="token">A <see cref="CancellationToken"/> used to send cancellation requests.</param>
        /// <returns>A <see cref="Task{ISaveResult}"/> representing the result of the asynchronous operation.</returns>
        [Transaction]
        public Task<ISaveResult> SaveSeedCapitalConversionAsync(SeedCapitalConversion conversion,
            int userId, int roleId, int companyId, CancellationToken token)
        {
            return SaveSeedCapitalConversionEntityAsync(conversion, userId, roleId, companyId, token);
        }

        [Transaction]
        public ISaveResult ResetSeedCapitalStatus(int companyId, int userId, int seedCapitalId)
        {
            var result = new SaveResult();

            EMS_SEEDCAPITAL_SECURITY_ISSUE issuance = context.EMS_SEEDCAPITAL_SEC_ISSUE
                .FirstOrDefault(iss => iss.COMPANYID == companyId && iss.ID == seedCapitalId);

            if (issuance != null)
            {
                issuance.GRANTACTIONSTATUSCODE = 0;
                issuance.GRANTACTIONCHANGEUSERID = null;
                issuance.GRANTACTIONCHANGEDATETIME = null;
                issuance.LASTMODDATETIME = DateTime.Now;
                issuance.LASTMODUSERID = userId;
                issuance.GRANTACTIONACCEPTBYDATE = null;
            }

            // Defer: When Documents are associated with a grant acceptance, their disassociation should go here. Potential code provided below:
            //var grantDocuments =
            //    context.EMS_GRANT_DOCUMENTS.Where(a => a.COMPANYID == companyId && a.GRANTID == seedCapitalId).ToList();

            //if (grantDocuments.Any())
            //    grantDocuments.ForEach(document => context.EMS_GRANT_DOCUMENTS.Remove(document));

            using (DbContextTransaction trans = context.Database.BeginTransaction())
            {
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    _log.Error(ex, "Unable to reset grant action status for the selected grant.");
                    result.Errors.Add("Unable to reset grant action status for the selected grant.");
                    trans.Rollback();
                }
            }

            return result;
        }

        [Transaction]
        public ISaveResult DeleteProposedSeedCapital(int companyId, int seedCapitalId)
        {
            return DeleteProposedSeedCapitalAsync(companyId, seedCapitalId).Result;
        }

        [Transaction]
        public async Task<ISaveResult> DeleteProposedSeedCapitalAsync(int companyId, int seedCapitalId)
        {
            var result = new SaveResult();
            var entity = context.EMS_PROPOSED_SEEDCAPITALS.SingleOrDefault(x => x.COMPANYID == companyId && x.ID == seedCapitalId);

            if (entity == null)
            {
                result.Errors.Add("Proposed Seed Capital not found");
                return result;
            }

            context.EMS_PROPOSED_SEEDCAPITALS.Remove(entity);
            result.RecordsChanged += await context.SaveChangesAsync();

            return result;
        }

        [Transaction]
        public async Task<IConvertSeriesResult> ConvertProposedSeedCapitalAsync(
            int companyId,
            int securityId,
            int userId,
            int roleId,
            int equityHolderId,
            CancellationToken token = default)
        {
            var result = new ConvertSeriesResult(securityId);
            var seedCapital = await GetProposedSeedCapitalAsync(securityId, companyId, token);

            if (seedCapital == null)
            {
                result.Errors.Add("Proposed seed capital not found.");
                return result;
            }

            seedCapital.Id = 0;
            seedCapital.CompanyId = companyId;
            seedCapital.IsProposed = false;

            var saveResult = await SaveSeedCapitalAsync(seedCapital, userId, roleId, equityHolderId, token);
            result.Add(saveResult);

            if (!saveResult.Successful)
            {
                result.Errors.Add("Error converting proposed seed capital.");
                return result;
            }

            var deleteResult = await DeleteProposedSeedCapitalAsync(companyId, securityId);
            result.Add(deleteResult);

            if (!deleteResult.Successful)
            {
                result.Warnings.Add("Production security has been created, but an error occurred while deleting the proposed security. Please, try to delete it manually or contact customer support.");
            }

            return result;
        }

        [Transaction]
        public IConvertSeriesResult ConvertProposedSeedCapital(
            int companyId,
            int securityId,
            int userId,
            int roleId,
            int equityHolderId)
        {
            return ConvertProposedSeedCapitalAsync(companyId, securityId, userId, roleId, equityHolderId).Result;
        }

        #endregion

        #region internal methods (internal for unit test access)

        /// <summary>
        /// Saves the specified Seed Capital Conversion business object to the underlying data store.
        /// </summary>
        /// <param name="conversion">The <see cref="SeedCapitalConversion"/> business object instance to
        /// persist to the underlying data store.</param>
        /// <param name="userId">An <see cref="int"/> value representing the current user's unique ID.</param>
        /// <param name="roleId">An <see cref="int"/> value representing the current user's role ID.</param>
        /// <param name="companyId"></param>
        /// <param name="token">A <see cref="CancellationToken"/> used to send cancellation requests.</param>
        /// <param name="commitTransaction">Optional <see cref="bool"/> value used to commit the save operation
        /// transaction or not. Defaults to <c>true</c>. Used for unit testing.</param>
        /// <returns>A <see cref="Task{ISaveResult}"/> representing the result of the asynchronous operation.</returns>
        [Transaction]
        internal async Task<ISaveResult> SaveSeedCapitalConversionEntityAsync(SeedCapitalConversion conversion,
            int userId, int roleId, int companyId, CancellationToken token, bool commitTransaction = true)
        {
            using (var transaction = context.Database.BeginTransaction())
            {
                // Generate new, unique certificate number
                var certificateNumber = await GenerateNewCertificateNumberAsync(companyId, token);

                // Create the security transaction we are converting to
                var securityTransaction = CreateNewSecurityTransactionForConversion(conversion,
                    companyId, Convert.ToInt32(conversion.EquityHolderId), certificateNumber);

                var result = await SaveConversionSecurityTransactionEntityAsync(securityTransaction, token);

                // Handle/react to unsuccessful security transaction save result
                if (!result.Successful)
                {
                    transaction.Rollback();
                    return result;
                }

                conversion.Id = await GetNewSeedCapitalConversionKeyAsync(context, token);
                conversion.ConversionTransactionId = result.CreatedIds.FirstOrDefault();

                var entity = MapObjectToEntity(conversion, roleId, userId);

                context.SeedCapitalConversions.Add(entity);

                // Mark original issuance record as "converted" by updating it with conversion details
                await UpdateSeedCapitalIssuanceWithConversionDetailsAsync(entity.SeedCapitalIssuanceId,
                    entity.ConversionTransactionId, token);

                try
                {
                    result.RecordsChanged += await context.SaveChangesAsync(token);
                    result.CreatedIds.Add(entity.Id);
                }
                catch (AggregateException exception)
                {
                    _log.Error(exception, "Exception thrown when saving Seed Capital conversion");
                    foreach (var innerException in exception.InnerExceptions)
                    {
                        _log.Error(innerException, "Exception thrown when saving Seed Capital conversion: {ExceptionMessage}", innerException.Message);
                        result.Errors.Add(innerException.Message);
                    }
                    transaction.Rollback();
                    return result;
                }

                if (commitTransaction)
                {
                    transaction.Commit();
                }
                else
                {
                    transaction.Rollback();
                }

                return result;
            }
        }

        /// <summary>
        /// Saves the specified Seed Capital business object to the underlying data store.
        /// </summary>
        /// <param name="seedCapital">The <see cref="SeedCapital"/> business object instance to persist.</param>
        /// <param name="userId">An <see cref="int"/> value representing the current user's unique ID.</param>
        /// <param name="roleId">An <see cref="int"/> value representing the current user's role ID.</param>
        /// <param name="equityHolderId">An <see cref="int"/> value representing the current equity holder
        /// unique ID.</param>
        /// <param name="token">A <see cref="CancellationToken"/> used to send cancellation requests.</param>
        /// <param name="commitTransaction">Optional <see cref="bool"/> value used to commit the save operation
        /// transaction or not. Defaults to <c>true</c>. Used for unit testing.</param>
        /// <returns>A <see cref="Task{ISaveResult}"/> representing the result of the asynchronous operation.</returns>
        [Transaction]
        internal async Task<ISaveResult> SaveSeedCapitalEntityAsync(SeedCapital seedCapital, int userId,
            int roleId, int equityHolderId, CancellationToken token, bool commitTransaction = true)
        {
            var result = new SaveResult();

            var isSeedCapitalStartingNumberUnique = await IsSeedCapitalStartingNumberUniqueAsync(
                seedCapital.SeedCapitalStartingNumber, seedCapital.Id, seedCapital.CompanyId, token);

            if (!isSeedCapitalStartingNumberUnique)
            {
                result.Errors.Add($"Seed Capital Starting ID '{seedCapital.SeedCapitalStartingNumber}' " +
                                  $"is already being used; select a unique starting number.");
                return result;
            }

            bool isSeedCapitalSecurityNameUnique = await this.IsSeedCapitalSecurityNameUniqueAsync(
                seedCapital.Id, seedCapital.CompanyId, seedCapital.SecurityName, token);

            if (!isSeedCapitalSecurityNameUnique)
            {
                result.Errors.Add($"Seed Capital Security Name '{seedCapital.SecurityName}' " +
                    $"is already being used; choose a unique security name.");
                return result;
            }

            using (var transaction = context.Database.BeginTransaction())
            {
                EmsSeedCapital emsSeedCapital = null;
                EMS_PROPOSED_SEEDCAPITAL emsProposedSeedCapital = null;

                if (seedCapital.IsProposed)
                {
                    if (!companyRepository.IsCapTableAnalyticsEnabled(seedCapital.CompanyId) || !userRepository.IsCapTableAnalyticsEnabled(userId))
                    {
                        result.Errors.Add("You cannot create Proposed Seed Capitals.");
                        return result;
                    }

                    emsProposedSeedCapital = await SaveProposedSeedCapital(seedCapital, userId, roleId, equityHolderId, token);
                }
                else
                {
                    emsSeedCapital = await SaveSeedCapital(seedCapital, userId, roleId, equityHolderId, token);
                }

                try
                {
                    result.RecordsChanged += await context.SaveChangesAsync(token);
                    var id = emsSeedCapital != null ? emsSeedCapital.Id : emsProposedSeedCapital.ID;
                    result.CreatedIds.Add(id.ToInt());
                }
                catch (AggregateException exception)
                {
                    _log.Error(exception, "Aggregate exception thrown when saving Seed Capital entity");
                    foreach (var innerException in exception.InnerExceptions)
                    {
                        _log.Error(innerException, "Exception thrown when saving Seed Capital entity: {ExceptionMessage}", innerException.Message);
                        result.Errors.Add(innerException.Message);
                    }
                    transaction.Rollback();
                    return result;
                }

                if (commitTransaction)
                {
                    transaction.Commit();
                }
                else
                {
                    transaction.Rollback();
                }
            }

            return result;
        }

        #endregion

        #region private methods

        [Trace]
        private async Task<EmsSeedCapital> SaveSeedCapital(SeedCapital seedCapital, int userId, int roleId, int equityHolderId, CancellationToken token)
        {
            var entity = await BaseSeedCapitalQuery(seedCapital.CompanyId, seedCapital.Id, false)
                .FirstOrDefaultAsync(token);

            if (entity == null)
            {
                var newKeyLong = await GetNewSeedCapitalKeyAsync(context, token);
                var newKey = newKeyLong.ToInt();

                entity = new EmsSeedCapital
                {
                    CompanyId = seedCapital.CompanyId,
                    Id = newKey
                };

                context.SeedCapital.Add(entity);
                seedCapital.Id = newKey;
            }

            entity.AccrualDays = seedCapital.AccrualDays.ToDbString();
            entity.AdditionalConversionCost = seedCapital.AdditionalConversionCost;
            entity.BoardApprovalDate = seedCapital.BoardApprovalDate.Date;
            entity.ConversionPrice = seedCapital.ConversionPrice;
            entity.ConversionSecurityId = seedCapital.ConversionSecurityId;
            entity.ConvertAccruedInterest = seedCapital.ConvertAccruedInterest.ToDbString();
            entity.DebtMaturityDate = seedCapital.DebtMaturityDate?.Date ?? seedCapital.DebtMaturityDate;
            entity.DiscountPercentage = seedCapital.DiscountPercentage;
            entity.FractionalSharePayoutMethod = seedCapital.FractionalSharePayoutMethod.ToDbString();
            entity.InterestCalculationFrequency = seedCapital.InterestCalculationFrequency.ToDbString();
            entity.InterestCompounding = seedCapital.InterestCompounding.ToDbString();
            entity.InterestPaymentMethod = seedCapital.InterestPaymentMethod.ToDbString();
            entity.InterestRate = seedCapital.InterestRate;
            entity.InterestRateVariesOverTime = seedCapital.InterestRateVariesOverTime.ToDbString();
            entity.MaxAuthorizedPrincipal = seedCapital.MaxAuthorizedPrincipal;
            entity.PostMoneyValuation = seedCapital.PostMoneyValuation;
            entity.PreMoneyValuation = seedCapital.PreMoneyValuation;
            entity.SecurityName = seedCapital.SecurityName;
            entity.SecurityTypeId = _securityEnumTranslator.TranslateSecurityType(seedCapital.SecurityType);
            entity.SeedCapitalStartingNumber = seedCapital.SeedCapitalStartingNumber;
            entity.SingleInterestRate = seedCapital.SingleInterestRate.ToDbString();
            entity.ValuationCap = seedCapital.ValuationCap;
            entity.ModelingConversionPrice = seedCapital.ModelingConversionPrice;

            await DeleteVariableInterestRatesAsync(entity, token);
            await CreateVariableInterestRatesAsync(entity, seedCapital, token);

            await DeleteInterestRateSchedulesAsync(entity, token);
            await CreateInterestRateSchedulesAsync(entity, seedCapital, token);

            int companyRepId, employeeRepId;
            GetCompanyAndEmployeeRepIds(seedCapital, userId, roleId, equityHolderId, out companyRepId,
                out employeeRepId);

            entity.LastModfiedCompanyId = companyRepId;
            entity.LastModifiedDateTime = DateTime.Now;
            entity.LastModifiedSalesRepId = employeeRepId;
            entity.LastModifiedRoleId = roleId;
            entity.LastModifiedUserId = userId;

            return entity;
        }

        [Trace]
        private async Task<EMS_PROPOSED_SEEDCAPITAL> SaveProposedSeedCapital(SeedCapital seedCapital, int userId, int roleId, int equityHolderId, CancellationToken token)
        {
            var entity = await BaseProposedSeedCapitalQuery(seedCapital.CompanyId, seedCapital.Id, false)
                .FirstOrDefaultAsync(token);

            if (entity == null)
            {
                entity = new EMS_PROPOSED_SEEDCAPITAL
                {
                    COMPANYID = seedCapital.CompanyId,
                };

                context.EMS_PROPOSED_SEEDCAPITALS.Add(entity);
            }

            entity.ACCRUALDAYS = seedCapital.AccrualDays.ToDbString();
            entity.ADDITIONALCONVERSIONCOST = seedCapital.AdditionalConversionCost;
            entity.BOARDAPPROVALDATE = seedCapital.BoardApprovalDate.Date;
            entity.CONVERSIONPRICE = seedCapital.ConversionPrice;
            entity.CONVERSIONSECURITYID = seedCapital.ConversionSecurityId;
            entity.CONVERTACCRUEDINTEREST = seedCapital.ConvertAccruedInterest.ToDbString();
            entity.DEBTMATURITYDATE = seedCapital.DebtMaturityDate?.Date ?? seedCapital.DebtMaturityDate;
            entity.DISCOUNTPERCENTAGE = seedCapital.DiscountPercentage;
            entity.FRACTIONALSHAREPAYOUTMETHOD = seedCapital.FractionalSharePayoutMethod.ToDbString();
            entity.INTERESTCALCULATIONFREQUENCY = seedCapital.InterestCalculationFrequency.ToDbString();
            entity.INTERESTCOMPOUNDING = seedCapital.InterestCompounding.ToDbString();
            entity.INTERESTPAYMENTMETHOD = seedCapital.InterestPaymentMethod.ToDbString();
            entity.INTERESTRATE = seedCapital.InterestRate;
            entity.INTERESTRATEVARIES = seedCapital.InterestRateVariesOverTime.ToDbString();
            entity.MAXAUTHORIZEDPRINCIPAL = seedCapital.MaxAuthorizedPrincipal;
            entity.POSTMONEYVALUATION = seedCapital.PostMoneyValuation;
            entity.PREMONEYVALUATION = seedCapital.PreMoneyValuation;
            entity.SECURITYNAME = seedCapital.SecurityName;
            entity.SECURITYTYPELOOKUPID = _securityEnumTranslator.TranslateSecurityType(seedCapital.SecurityType);
            entity.SEEDCAPITALSTARTNUMBER = seedCapital.SeedCapitalStartingNumber;
            entity.SINGLEINTERESTRATE = seedCapital.SingleInterestRate.ToDbString();
            entity.VALUATIONCAP = seedCapital.ValuationCap;
            entity.MODELINGCONVERSIONPRICE = seedCapital.ModelingConversionPrice;

            //await DeleteVariableInterestRatesAsync(entity, token);
            //await CreateVariableInterestRatesAsync(entity, seedCapital, token);

            GetCompanyAndEmployeeRepIds(seedCapital, userId, roleId, equityHolderId, out int companyRepId, out int employeeRepId);

            entity.LASTMODCOMPANYID = companyRepId;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODEMPSALESREPID = employeeRepId;
            entity.LASTMODROLEID = roleId;
            entity.LASTMODUSERID = userId;

            return entity;
        }

        [Trace]
        private IQueryable<EmsSeedCapital> BaseSeedCapitalQuery(int companyId, int? securityId, bool readOnly = true)
        {
            var query = readOnly
                ? context.SeedCapital.Include(d => d.InterestRates).Include(r => r.InterestRateSchedules).Include(s => s.SecurityType).AsNoTracking()
                : context.SeedCapital.Include(d => d.InterestRates).Include(r => r.InterestRateSchedules).Include(s => s.SecurityType).AsQueryable();

            return query.Where(s => (!securityId.HasValue || s.Id == securityId.Value) &&
                                    s.CompanyId == companyId);
        }

        [Trace]
        private IQueryable<EMS_PROPOSED_SEEDCAPITAL> BaseProposedSeedCapitalQuery(int companyId, int? securityId, bool readOnly = true)
        {
            var query = readOnly
                ? context.EMS_PROPOSED_SEEDCAPITALS/*.Include(d => d.InterestRates)*/.Include(s => s.SecurityType).AsNoTracking()
                : context.EMS_PROPOSED_SEEDCAPITALS/*.Include(d => d.InterestRates)*/.Include(s => s.SecurityType).AsQueryable();

            var q = query.Where(s => (!securityId.HasValue || s.ID == securityId.Value) &&
                                    s.COMPANYID == companyId);
            return q;
        }

        [Trace]
        private static SecurityTransaction CreateNewSecurityTransactionForConversion(SeedCapitalConversion conversion,
            int companyId, int equityHolderId, decimal certificateNumber)
        {
            return new SecurityTransaction
            {
                CertificateNumber = certificateNumber,
                CompanyId = companyId,
                EquityholderId = equityHolderId,
                IssueDate = conversion.ConversionDate,
                IssueStatus = IssueStatus.Active,
                IssueType = IssueType.ConversionSecurity,
                RegisteredOwner = new EquityHolder
                {
                    OwnerName = conversion.RegisteredOwnerName
                },
                Security = new Security
                {
                    Id = Convert.ToInt32(conversion.ConversionSecurityId)
                },
                SharePrice = conversion.DiscountPurchasePrice > 0
                           ? conversion.DiscountPurchasePrice
                           : conversion.PricePerShare,
                SharesIssued = conversion.ConversionShares
            };
        }

        [Trace]
        private async Task CreateVariableInterestRatesAsync(EmsSeedCapital entity, SeedCapital security,
            CancellationToken token)
        {
            if (security.InterestRateVariesOverTime)
            {
                foreach (var rate in security.InterestRates)
                {
                    var rateEntity = MapObjectToEntity(rate);
                    rateEntity.Id = await GetNewVariableInterestRateKeyAsync(context, token);
                    entity.InterestRates.Add(rateEntity);
                }
            }
        }

        [Trace]
        private async Task CreateInterestRateSchedulesAsync(EmsSeedCapital entity, SeedCapital security,
            CancellationToken token)
        {
            if (security.SecurityType.Equals(SecurityType.ConvertibleDebt))
            {
                foreach (var rate in security.InterestRateSchedules)
                {
                    var interestRateScheduleEntity = MapObjectToEntity(rate);
                    interestRateScheduleEntity.InterestRateScheduleId = await GetNewInterestRateScheduleKeyAsync(context, token);
                    entity.InterestRateSchedules.Add(interestRateScheduleEntity);
                }
            }
        }

        [Trace]
        private async Task DeleteVariableInterestRatesAsync(EmsSeedCapital entity, CancellationToken token)
        {
            var rates = await context.VariableInterestRates.Where(r => r.SecurityId == entity.Id)
                                     .ToListAsync(token);
            foreach (var rate in rates)
            {
                context.VariableInterestRates.Remove(rate);
            }
        }

        [Trace]
        private async Task DeleteInterestRateSchedulesAsync(EmsSeedCapital entity, CancellationToken token)
        {
            var interestRateSchedules = await context.InterestRateSchedules.Where(r => r.SecurityId == entity.Id)
                                     .ToListAsync(token);
            foreach (var interestRateSchedule in interestRateSchedules)
            {
                context.InterestRateSchedules.Remove(interestRateSchedule);
            }
        }

        [Trace]
        private Task<decimal> GenerateNewCertificateNumberAsync(int companyId, CancellationToken token)
        {
            return context.BS__EMS_SECURITY_ISSUES.AsNoTracking()
                .Where(s => s.COMPANYID == companyId && s.CERTIFICATENUMBER.HasValue)
                .MaxAsync(s => s.CERTIFICATENUMBER, token)
                .ContinueWith(task => task.Result + 1m ?? 1m, token);
        }

        [Trace]
        private static void GetCompanyAndEmployeeRepIds(
            SeedCapital security,
            int userId,
            int roleId,
            int equityHolderId,
            out int companyRepId,
            out int employeeRepId)
        {
            var role = GetRole(roleId);

            switch (role)
            {
                case RoleEnum.Employee:
                    companyRepId = security.CompanyId;
                    employeeRepId = equityHolderId;
                    break;
                case RoleEnum.Implementation_Admin:
                case RoleEnum.Stock_Option_Admin:
                    companyRepId = 0;
                    employeeRepId = userId;
                    break;
                default:
                    companyRepId = 0;
                    employeeRepId = 0;
                    break;
            }
        }

        [Trace]
        private Task<Dictionary<int, string>> GetConversionSecurityOptionsAsync(int companyId,
            CancellationToken token)
        {
            return context.BS__EMS_SECURITIES.AsNoTracking()
                .Where(s => s.COMPANYID == companyId)
                .Select(s => new { Id = s.SECURITYID, Value = s.SECURITYNAME })
                .ToDictionaryAsync(s => s.Id.ToInt(), s => s.Value, token);
        }

        [Trace]
        private async Task<IDictionary<int, string>> GetEquityHolderOptionsAsync(int companyId,
            CancellationToken token)
        {
            return (await context.EMS_EQUITYHOLDERS.AsNoTracking()
                    .Where(e => e.COMPANYID == companyId)
                    .ToListAsync(token))
                .ToDictionary(e => e.EQUITYHOLDERID.ToInt(),
                    e =>
                    {
                        if (!string.IsNullOrWhiteSpace(e.OWNERNAME))
                        {
                            return e.OWNERNAME;
                        }

                        if (string.IsNullOrWhiteSpace(e.FIRSTNAME) &&
                            string.IsNullOrWhiteSpace(e.LASTNAME))
                        {
                            return "N/A";
                        }

                        return $"{e.LASTNAME}, {e.FIRSTNAME} {e.MIDDLENAME}".TrimEnd();
                    });
        }

        [Trace]
        private static IDictionary<int, string> GetGrantActionSetupOptions()
        {
            return Enum.GetNames(typeof(GrantActionSetup))
                .Select(name => Enum.Parse(typeof(GrantActionSetup), name))
                .ToDictionary(Convert.ToInt32,
                    parsedValue => ((GrantActionSetup)parsedValue).GetDescription());
        }

        [Trace]
        private Task<Dictionary<int, string>> GetGrantPackageCodeOptionsAsync(int companyId, CancellationToken token)
        {
            const int grantPackageCodeValue = (int)LookupCategory.GrantPackageCode;
            return context.BS__LOOKUP_VALUES.AsNoTracking()
                .Where(lv => lv.COMPANYID == companyId && lv.LOOKUPCATEGORYID == grantPackageCodeValue)
                .Select(lv => new { Id = lv.LOOKUPID, Value = lv.VALUE })
                .ToDictionaryAsync(g => g.Id.ToInt(), g => g.Value, token);
        }

        [Trace]
        private static Task<decimal> GetNewSecurityIssuanceIdAsync(IOracleContext context, CancellationToken token)
        {
            const string commandText = "SELECT SEQ_BS__EMS_SECURITY_ISSUE.NEXTVAL FROM DUAL";
            return context.Database.SqlQuery<decimal>(commandText).FirstOrDefaultAsync(token);
        }

        [Trace]
        private static Task<int> GetNewSeedCapitalConversionKeyAsync(IOracleContext context, CancellationToken token)
        {
            const string commandText = "SELECT SEQ_EMS_SEEDCAP_CONVERSIONS.NextVal FROM DUAL";
            return context.Database.SqlQuery<long>(commandText).FirstOrDefaultAsync(token)
                .ContinueWith(task => Convert.ToInt32(task.Result), token);
        }

        [Trace]
        private static Task<int> GetNewSeedCapitalKeyAsync(IOracleContext context, CancellationToken token)
        {
            const string commandText = "SELECT SEQ_EMS_SEEDCAPITAL.NextVal FROM DUAL";
            return context.Database.SqlQuery<long>(commandText).FirstOrDefaultAsync(token)
                .ContinueWith(task => Convert.ToInt32(task.Result), token);
        }

        [Trace]
        private static Task<int> GetNewVariableInterestRateKeyAsync(IOracleContext context, CancellationToken token)
        {
            const string commandText = "SELECT SEQ_EMS_VARIABLEINTERESTRATES.NextVal FROM DUAL";
            return context.Database.SqlQuery<long>(commandText).FirstOrDefaultAsync(token)
                .ContinueWith(task => Convert.ToInt32(task.Result), token);
        }

        [Trace]
        private static Task<int> GetNewInterestRateScheduleKeyAsync(IOracleContext context, CancellationToken token)
        {
            const string commandText = "SELECT SEQ_EMS_INTEREST_RATE_SCHEDULE.NextVal FROM DUAL";
            return context.Database.SqlQuery<long>(commandText).FirstOrDefaultAsync(token)
                .ContinueWith(task => Convert.ToInt32(task.Result), token);
        }

        [Trace]
        private static RoleEnum GetRole(int roleId)
        {
            try
            {
                return (RoleEnum)roleId;
            }
            catch
            {
                return RoleEnum.Undefined;
            }
        }

        [Trace]
        private Task<List<SeedCapital>> GetSeedCapitalSecuritiesOptionsAsync(int companyId, CancellationToken token)
        {
            return context.SeedCapital.AsNoTracking()
                .Where(sc => sc.CompanyId == companyId)
                .ToListAsync(token)
                .ContinueWith(task => task.Result.Select(MapEntityToObject).ToList(), token);
        }

        [Trace]
        private static IDictionary<int, string> GetSpecialInstructionOptions()
        {
            return Enum.GetNames(typeof(SpecialInstructions))
                .Select(name => Enum.Parse(typeof(SpecialInstructions), name))
                .ToDictionary(Convert.ToInt32,
                    parsedValue => ((SpecialInstructions)parsedValue).GetDescription());
        }

        [Trace]
        private static SeedCapital MapEntityToObject(EmsSeedCapital entity)
        {
            if (entity == null) { return null; }

            var seedCapital = new SeedCapital
            {
                AccrualDays = entity.AccrualDays.ToAccrualDaysType(),
                AdditionalConversionCost = entity.AdditionalConversionCost,
                BoardApprovalDate = entity.BoardApprovalDate.Date,
                CompanyId = entity.CompanyId.ToInt(),
                ConversionPrice = entity.ConversionPrice,
                ConversionSecurityId = entity.ConversionSecurityId.ToInt(),
                ConvertAccruedInterest = entity.ConvertAccruedInterest.ToBoolean(),
                DebtMaturityDate = entity.DebtMaturityDate?.Date ?? entity.DebtMaturityDate,
                DiscountPercentage = entity.DiscountPercentage,
                FractionalSharePayoutMethod = entity.FractionalSharePayoutMethod
                                      .ToFractionalPayoutMethodType(),
                Id = entity.Id.ToInt(),
                InterestCalculationFrequency = entity.InterestCalculationFrequency
                                      .ToInterestCalculationFrequencyType(),
                InterestCompounding = entity.InterestCompounding.ToBoolean(),
                InterestPaymentMethod = entity.InterestPaymentMethod.ToInterestPaymentMethodType(),
                InterestRate = entity.InterestRate,
                InterestRateVariesOverTime = entity.InterestRateVariesOverTime.ToBoolean(),
                MaxAuthorizedPrincipal = entity.MaxAuthorizedPrincipal,
                PostMoneyValuation = entity.PostMoneyValuation,
                PreMoneyValuation = entity.PreMoneyValuation,
                SecurityName = entity.SecurityName,
                SecurityType = _securityEnumTranslator.TranslateSecurityType(entity.SecurityType.VALUE),
                SecurityTypeId = entity.SecurityTypeId.ToInt(),
                SeedCapitalStartingNumber = entity.SeedCapitalStartingNumber,
                SequenceNumber = entity.SequenceNumber.ToInt(),
                SingleInterestRate = entity.SingleInterestRate.ToBoolean(),
                ValuationCap = entity.ValuationCap,
                ModelingConversionPrice = entity.ModelingConversionPrice
            };

            if (seedCapital.InterestRateVariesOverTime)
            {
                seedCapital.InterestRates.AddRange(entity.InterestRates.Select(MapEntityToObject));
            }
            if (seedCapital.SecurityType.Equals(SecurityType.ConvertibleDebt))
            {
                seedCapital.InterestRateSchedules.AddRange(entity.InterestRateSchedules.Select(MapEntityToObject));
            }

            return seedCapital;
        }

        [Trace]
        private static SeedCapital MapEntityToObject(EMS_PROPOSED_SEEDCAPITAL entity)
        {
            if (entity == null) { return null; }

            var seedCapital = new SeedCapital
            {
                AccrualDays = entity.ACCRUALDAYS.ToAccrualDaysType(),
                AdditionalConversionCost = entity.ADDITIONALCONVERSIONCOST,
                BoardApprovalDate = entity.BOARDAPPROVALDATE.Date,
                CompanyId = entity.COMPANYID.ToInt(),
                ConversionPrice = entity.CONVERSIONPRICE,
                ConversionSecurityId = entity.CONVERSIONSECURITYID.ToInt(),
                ConvertAccruedInterest = entity.CONVERTACCRUEDINTEREST.ToBoolean(),
                DebtMaturityDate = entity.DEBTMATURITYDATE?.Date ?? entity.DEBTMATURITYDATE,
                DiscountPercentage = entity.DISCOUNTPERCENTAGE,
                FractionalSharePayoutMethod = entity.FRACTIONALSHAREPAYOUTMETHOD
                                      .ToFractionalPayoutMethodType(),
                Id = entity.ID.ToInt(),
                InterestCalculationFrequency = entity.INTERESTCALCULATIONFREQUENCY
                                      .ToInterestCalculationFrequencyType(),
                InterestCompounding = entity.INTERESTCOMPOUNDING.ToBoolean(),
                InterestPaymentMethod = entity.INTERESTPAYMENTMETHOD.ToInterestPaymentMethodType(),
                InterestRate = entity.INTERESTRATE,
                InterestRateVariesOverTime = entity.INTERESTRATEVARIES.ToBoolean(),
                MaxAuthorizedPrincipal = entity.MAXAUTHORIZEDPRINCIPAL,
                PostMoneyValuation = entity.POSTMONEYVALUATION,
                PreMoneyValuation = entity.PREMONEYVALUATION,
                SecurityName = entity.SECURITYNAME,
                SecurityType = _securityEnumTranslator.TranslateSecurityType(entity.SecurityType.VALUE),
                SecurityTypeId = entity.SECURITYTYPELOOKUPID.ToInt(),
                SeedCapitalStartingNumber = entity.SEEDCAPITALSTARTNUMBER,
                SequenceNumber = entity.SEQUENCENUM.ToInt(),
                SingleInterestRate = entity.SINGLEINTERESTRATE.ToBoolean(),
                ValuationCap = entity.VALUATIONCAP,
                ModelingConversionPrice = entity.MODELINGCONVERSIONPRICE,

                IsProposed = true,
            };

            if (seedCapital.InterestRateVariesOverTime)
            {
                // seedCapital.InterestRates.AddRange(entity.InterestRates.Select(MapEntityToObject));
            }

            return seedCapital;
        }

        [Trace]
        private static SeedCapitalConversion MapEntityToObject(EMS_SEEDCAPITAL_CONVERSIONS entity)
        {
            if (entity == null) { return null; }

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
                TotalConversionAmount = entity.TotalConversionAmount,
                RecordImported = entity.RecordImported.ToBoolean()
            };
        }

        [Trace]
        private static InterestRate MapEntityToObject(EmsVariableInterestRate entity)
        {
            return new InterestRate
            {
                From = entity.From.Date,
                Id = entity.Id.ToInt(),
                Rate = entity.Rate,
                SecurityId = entity.SecurityId.ToInt(),
                To = entity.To.Date
            };
        }

        private static EmsVariableInterestRate MapObjectToEntity(InterestRate rate)
        {
            return new EmsVariableInterestRate
            {
                From = rate.From.Date,
                Rate = rate.Rate,
                SecurityId = rate.SecurityId,
                To = rate.To.Date
            };
        }

        [Trace]
        private static InterestRateSchedule MapEntityToObject(EMS_INTEREST_RATE_SCHEDULE entity)
        {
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
        private static EMS_INTEREST_RATE_SCHEDULE MapObjectToEntity(InterestRateSchedule interestRateSchedule)
        {
            return new EMS_INTEREST_RATE_SCHEDULE
            {
                InterestRateScheduleId = interestRateSchedule.InterestRateScheduleId,
                StartDate = interestRateSchedule.StartDate,
                ExpirationDate = interestRateSchedule.ExpirationDate,
                InterestRate = interestRateSchedule.InterestRate,
                SecurityId = interestRateSchedule.SecurityId
            };
        }

        [Trace]
        private static EMS_SEEDCAPITAL_CONVERSIONS MapObjectToEntity(SeedCapitalConversion conversion,
            int roleId = 0, int userId = 0)
        {
            return new EMS_SEEDCAPITAL_CONVERSIONS
            {
                AdditionalConversionCost = conversion.AdditionalConversionCost,
                ApprovalDate = conversion.ApprovalDate,
                CalculatedConversionShares = conversion.CalculatedConversionShares,
                CompanyId = conversion.CompanyId,
                ConversionDate = conversion.ConversionDate,
                ConversionInterest = conversion.ConversionInterest,
                ConversionInterestOverridden = conversion.ConversionInterestOverridden.ToDbString(),
                ConversionResidual = conversion.ConversionResidual,
                ConversionSecurityId = conversion.ConversionSecurityId,
                ConversionTransactionId = conversion.ConversionTransactionId,
                DebtIdNumber = conversion.DebtIdNumber,
                DiscountPercentage = conversion.DiscountPercentage,
                DiscountPurchasePrice = conversion.DiscountPurchasePrice,
                EquityHolderId = conversion.EquityHolderId,
                Id = conversion.Id,
                LastModifiedByRoleId = roleId,
                LastModifiedByUserId = userId,
                PricePerShare = conversion.PricePerShare,
                Principal = conversion.Principal,
                SeedCapitalId = conversion.SeedCapitalId,
                SeedCapitalIssuanceId = conversion.SeedCapitalIssuanceId,
                TotalConversionAmount = conversion.TotalConversionAmount,
                TotalSharesConverted = conversion.ConversionShares
            };
        }

        [Trace]
        private async Task<ISaveResult> SaveConversionSecurityTransactionEntityAsync(
            SecurityTransaction securityTransaction, CancellationToken token)
        {
            var translator = new SecurityEnumTranslator();

            var issue = new BS__EMS_SECURITY_ISSUE
            {
                CANCELLATIONDATE = securityTransaction.CancellationDate,
                CERTIFICATENUMBER = securityTransaction.CertificateNumber,
                COMMENTS = securityTransaction.Comment,
                COMPANYID = securityTransaction.CompanyId,
                EQUITYHOLDERID = securityTransaction.EquityholderId,
                ISSUEDATE = securityTransaction.IssueDate,
                ISSUETYPECODE = translator.TranslateIssueType(securityTransaction.IssueType),
                LASTMODDATETIME = DateTime.Now,
                NUMBEROFSHARES = securityTransaction.SharesIssued,
                REGISTEREDNAME = securityTransaction.RegisteredOwner.DisplayName,
                SECURITYID = securityTransaction.Security.Id,
                SECURITYISSUEID = await GetNewSecurityIssuanceIdAsync(context, token),
                SHAREPRICE = securityTransaction.SharePrice,
                STATUS = translator.TranslateIssueStatus(securityTransaction.IssueStatus)
            };

            context.BS__EMS_SECURITY_ISSUES.Add(issue);
            var result = new SaveResult();

            try
            {
                result.RecordsChanged = await context.SaveChangesAsync(token);
                result.CreatedIds.Add(issue.SECURITYISSUEID.ToInt());
                return result;
            }
            catch (AggregateException ex)
            {
                _log.Error(ex, "Exception thrown when saving new security issuance for seed capital conversion");
                result.AddError("Error saving new security issuance for seed capital conversion");
                foreach (var innerException in ex.InnerExceptions)
                {
                    _log.Error(innerException, "Exception thrown when saving Seed Capital conversion: {ExceptionMessage}", innerException.Message);
                    result.Errors.Add(innerException.Message);
                }

                return result;
            }
        }

        [Trace]
        private Task UpdateSeedCapitalIssuanceWithConversionDetailsAsync(decimal seedCapitalIssuanceId,
            decimal conversionTransactionId, CancellationToken token)
        {
            return context.EMS_SEEDCAPITAL_SEC_ISSUE
                .FindAsync(token, seedCapitalIssuanceId)
                .ContinueWith(task =>
                {
                    if (task.Result == null)
                    {
                        return;
                    }

                    task.Result.CONVERSIONDATE = DateTime.Now;
                    task.Result.CONVERSIONREFERENCEID = conversionTransactionId;
                    task.Result.STATUS = "C";
                }, token);
        }

        /// <summary>
        /// Checks the specified Seed Capital starting ID number for uniqueness in the database. The starting ID
        /// must be unique to the company.
        /// </summary>
        /// <param name="startingId">An <see cref="int"/> value representing the starting ID number to validate.</param>
        /// <param name="seedCapitalId">An <see cref="int"/> value representing the ID of the Seed Capital entity
        /// being updated or 0 if creating a new Seed Capital entity.</param>
        /// <param name="companyId">An <see cref="int"/> value representing the company ID.</param>
        /// <param name="token">A <see cref="CancellationToken"/> used to send cancellation requests.</param>
        /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
        [Trace]
        private Task<bool> IsSeedCapitalStartingNumberUniqueAsync(int startingId, int seedCapitalId, int companyId,
            CancellationToken token)
        {
            return context.SeedCapital.AsNoTracking()
                .Where(s => (seedCapitalId == 0 || s.Id != seedCapitalId) &&
                            s.CompanyId == companyId && s.SeedCapitalStartingNumber == startingId)
                .Select(s => s.SeedCapitalStartingNumber)
                .ToListAsync(token)
                .ContinueWith(task => !task.Result.Any(), token);
        }

        /// <summary>
        /// Checks the specified Seed Capital security name for uniqueness in the database. The security name
        /// must be unique to the company.
        /// </summary>
        /// <param name="excludeSeedCapitalId">An <see cref="int?"/> value representing the seed capital Id of a record to exclude when checking for unique names (this should be the Id of the record being updated in the case of an update).</param>
        /// <param name="companyId">An <see cref="int"/> value representing the company ID.</param>
        /// <param name="securityName">A <see cref="string"/> value representing the desired security name being 
        /// checked for uniqueness.</param>
        /// <param name="token">A <see cref="CancellationToken"/> used to send cancellation requests.</param>
        /// <returns>A <see cref="bool"/> indicating whether <paramref name="securityName"/> is unique with respect
        /// to <paramref name="companyId"/>.</returns>
        [Trace]
        private async Task<bool> IsSeedCapitalSecurityNameUniqueAsync(int? excludeSeedCapitalId, int companyId, string securityName, CancellationToken token)
        {
            IQueryable<EmsSeedCapital> qNames = context.SeedCapital.AsNoTracking()
                .Where(sc => sc.CompanyId == companyId && sc.SecurityName.ToLower() == securityName.ToLower());

            if (excludeSeedCapitalId.HasValue)
            {
                qNames = qNames.Where(sc => sc.Id != excludeSeedCapitalId.Value);
            }

            bool isNameInUse = await qNames.AnyAsync(token);
            return !isNameInUse;
        }
        #endregion
    }
}
