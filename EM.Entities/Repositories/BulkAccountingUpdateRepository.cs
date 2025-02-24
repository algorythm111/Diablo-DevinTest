using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Plans.Enums;
using EM.Entities.Awards;
using EM.Entities.DataAccess;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Lookups;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Z.EntityFramework.Plus;
using EM.BusinessLogic.BulkAccountingUpdate.Override.CancellationExpenseTreatment;
using System.Diagnostics;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ExpenseOverride;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with Bulk Accounting Updates DB operations
    /// </summary>
    public class BulkAccountingUpdateRepository : SessionInfoRepository, IBulkAccountingUpdateRepository
    {
        private readonly IFeatureRepository _featureRepository;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;

        private const string AWARDTYPE_OPTION = "O";
        private const string AWARDTYPE_RESTRICTION = "R";
        private const string InvalidServicePeriodOverrides = "Invalid  Service Period Overrides";
        private const string InvalidExpenseOverride = "Invalid expense override data.";
        private const string TRAN_CANC = "CANC";
        private const string TRAN_CANA = "CANA";

        public BulkAccountingUpdateRepository(IOracleContext databaseContext, IFeatureRepository featureRepository, IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository) : base(databaseContext)
        {

            _featureRepository = featureRepository;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
        }
        /// <inheritdoc cref="IBulkAccountingUpdateRepository.CountAllRestrictedAwardsAsync"/>
        [Trace]
        public async Task<int> CountAllRestrictedAwardsAsync(int userId, int companyId, Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            var restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);

            if (filters != null)
            {
                var filterPredicate = BuildAwardFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
                if (filters.Any(participantAttributeFilter => participantAttributeFilter.Key.StartsWith("participantAttributeId_")))
                {
                    predicate = predicate.And(BuildAwardParticipantAttributeFilterPredicate(filters, companyId));
                }
                if (filters.Any(grantAttributeFilter => grantAttributeFilter.Key.StartsWith("grantAttributeId_")))
                {
                    predicate = predicate.And(BuildAwardGrantAttributeFilterPredicate(filters, companyId));
                }
            }

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            var count = await context.EMS_RS_AWARDS.AsExpandable().Where(predicate).CountAsync();
            return count;
        }
        /// <inheritdoc cref="IBulkAccountingUpdateRepository.CountAllOptionsAsync"/>
        [Trace]
        public async Task<int> CountAllOptionsAsync(int userId, int companyId, Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            var restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);

            if (filters != null)
            {
                var filterPredicate = BuildOptionFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
                if (filters.Any(participantAttributeFilter => participantAttributeFilter.Key.StartsWith("participantAttributeId_")))
                {
                    predicate = predicate.And(BuildOptionParticipantAttributeFilterPredicate(filters, companyId));
                }
                if (filters.Any(grantAttributeFilter => grantAttributeFilter.Key.StartsWith("grantAttributeId_")))
                {
                    predicate = predicate.And(BuildOptionGrantAttributeFilterPredicate(filters, companyId));
                }
            }

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            var count = await context.BS__EMS_OPTION_GRANTS.AsExpandable().Where(predicate).CountAsync();
            return count;
        }
        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetExperienceGroupAsync"/>
        [Trace]
        public async Task<BulkAccounting> GetExperienceGroupAsync(int companyId)
        {
            var experienceGroups = await context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 20 && a.COMPANYID == companyId)
                                                                  .Select(x => new { x.LOOKUPID, x.VALUE })
                                                                  .ToDictionaryAsync(x => (int)x.LOOKUPID, x => x.VALUE);
            var bulkAccounting = new BulkAccounting
            {
                ExperienceGroups = experienceGroups
            };

            return bulkAccounting;

        }
        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetEquityHolderExperienceAsync"/>
        [Trace]
        public async Task<string> GetEquityHolderExperienceAsync(decimal equityHolderId, DateTime asOfDate)
        {
            var maxAsOfDateQuery = await context.EMS_EQUITYHOLDER_LOOKUP_CATEG
                       .Where(y => y.EQUITYHOLDERID == equityHolderId
                                && y.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup
                                && y.ASOFDATE <= asOfDate)
                     .OrderByDescending(y => y.ASOFDATE)
                     .FirstOrDefaultAsync();

            if (maxAsOfDateQuery == null)
            {
                // Return a default value or handle the case where no record is found.
                return null; // Or some other appropriate value.
            }
            // Main query to get the experience group value
            var experienceGroupValueQuery = await context.EMS_EQUITYHOLDER_LOOKUP_CATEG
                .Where(x => x.ASOFDATE == maxAsOfDateQuery.ASOFDATE
                            && x.EQUITYHOLDERID == equityHolderId
                            && x.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup)
                .OrderByDescending(x => x.ASOFDATE)
                .Select(x => x.BS__LOOKUP_VALUE.VALUE)
                .FirstOrDefaultAsync();
            return experienceGroupValueQuery;
        }
        /// <inheritdoc cref="IBulkAccountingUpdateRepository.AwardAndOptionsListAsync"/>
        [Trace]
        public async Task<List<IAward>> AwardAndOptionsListAsync(int userId, int companyId, int pageSize, int grantsLoaded, int awardsLoaded,
            Dictionary<string, List<string>> filters, DateTime asOfDate, string sortColumn = "Id", bool sortDescending = false, bool loadAll = false)
        {
            var awardAndOptions = new List<IAward>();
            var optionsPredicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            optionsPredicate = optionsPredicate.And(x => x.COMPANYID == companyId);

            var awardsPredicate = PredicateBuilder.True<EMS_RS_AWARD>();
            awardsPredicate = awardsPredicate.And(x => x.COMPANYID == companyId);

            if (string.IsNullOrEmpty(sortColumn))
            {
                sortColumn = "grantDate";
            }
            var restrictionFilterPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            if (restrictionFilterPredicate != null)
            {
                awardsPredicate = awardsPredicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionFilterPredicate.Invoke(x.EMS_EQUITYHOLDER));
                optionsPredicate = optionsPredicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionFilterPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }


            if (filters != null)
            {
                awardsPredicate = awardsPredicate.And(BuildAwardFilterPredicate(filters, companyId));
                optionsPredicate = optionsPredicate.And(BuildOptionFilterPredicate(filters, companyId));

                if (filters.Any(participantAttributeFilter => participantAttributeFilter.Key.StartsWith("participantAttributeId_")))
                {
                    awardsPredicate = awardsPredicate.And(BuildAwardParticipantAttributeFilterPredicate(filters, companyId));
                    optionsPredicate = optionsPredicate.And(BuildOptionParticipantAttributeFilterPredicate(filters, companyId));
                }
                if (filters.Any(grantAttributeFilter => grantAttributeFilter.Key.StartsWith("grantAttributeId_")))
                {
                    awardsPredicate = awardsPredicate.And(BuildAwardGrantAttributeFilterPredicate(filters, companyId));
                    optionsPredicate = optionsPredicate.And(BuildOptionGrantAttributeFilterPredicate(filters, companyId));
                }
            }

            var stockOptions = GetStockOptionEntities(optionsPredicate, asOfDate);
            var awards = GetRestrictedAwardEntities(awardsPredicate, asOfDate);
            var optionEntities = new List<AwardAndOption>();
            var awardEntities = new List<AwardAndOption>();
            var combinedEntities = new List<AwardAndOption>();
            var sortExpression = GetSortExpression(sortColumn);
            if (sortDescending)
            {

                optionEntities = loadAll ? stockOptions.OrderByDescending(sortExpression).ToList()
                     : stockOptions.OrderByDescending(sortExpression).Skip(grantsLoaded).Take(pageSize).ToList();

                awardEntities = loadAll ? awards.OrderByDescending(sortExpression).ToList()
                     : awards.OrderByDescending(sortExpression).Skip(awardsLoaded).Take(pageSize).ToList();
            }
            else
            {
                optionEntities = loadAll ? stockOptions.OrderBy(sortExpression).ToList()
                     : stockOptions.OrderBy(sortExpression).Skip(grantsLoaded).Take(pageSize).ToList();

                awardEntities = loadAll ? awards.OrderBy(sortExpression).ToList()
                     : awards.OrderBy(sortExpression).Skip(awardsLoaded).Take(pageSize).ToList();
            }
            combinedEntities.AddRange(optionEntities);
            combinedEntities.AddRange(awardEntities);

            var sortProperty = ParseAwardAndOptionsSortColumn(sortColumn);
            combinedEntities = sortDescending ? combinedEntities.OrderByDescending(x => ReflectionHelper.GetPropertyValue(x, sortProperty)).ToList()
                : combinedEntities.OrderBy(x => ReflectionHelper.GetPropertyValue(x, sortProperty)).ToList();

            combinedEntities = loadAll ? combinedEntities.ToList()
                : combinedEntities.Take(pageSize).ToList();

            var awardTranslator = new AwardEnumTranslator();
            var planTranslator = new PlanEnumTranslator();
            var awardOptionFactory = new AwardOptionFactory();
            var longSharesEnabled = IsLongSharesEnabled(companyId);
            var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);


            foreach (var entity in combinedEntities)
            {
                var experienceGroup = entity.EquityHolder.EquityHolderCompanyInfo.ExperienceGroup = await GetEquityHolderExperienceAsync(entity.EquityHolder.Id, asOfDate);
                var perfAwardType = awardTranslator.TranslatePerformanceAwardType(entity.PerfAwardTypeCode.ToInt());
                var awardType = awardTranslator.TranslateAwardType(entity.AwardType);
                var award = awardOptionFactory.Construct(awardType, perfAwardType, entity.AutoGenerated);
                PopulateAwardDetails(award, entity, awardTranslator, planTranslator, longSharesEnabled, multicurrencyEnabled);
                awardAndOptions.Add(award);
            }

            return awardAndOptions;
        }

        /// <summary>
        /// Builds a predicate expression to filter EMS_RS_AWARD entities based on participant attribute filters.
        /// </summary>
        /// <param name="participantAttributeFilters"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private static Expression<Func<EMS_RS_AWARD, bool>> BuildAwardParticipantAttributeFilterPredicate(Dictionary<string, List<string>> participantAttributeFilters, int companyId)
        {
            var awardpredicate = PredicateBuilder.True<EMS_RS_AWARD>();
            if (participantAttributeFilters != null)
            {
                foreach (var participantAttributeFilter in participantAttributeFilters.Where(participantAttributeFilter => participantAttributeFilter.Key.StartsWith("participantAttributeId")))
                {
                    long.TryParse(participantAttributeFilter.Key.Replace("participantAttributeId_", ""), out long participantAttributeId);
                    awardpredicate = awardpredicate.And(award => award.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPINGS.Any(mapping => mapping.EQUITYHOLDERATTRIBUTEID == participantAttributeId && mapping.COMPANYID == companyId && participantAttributeFilter.Value.Any(participantAttributeValue => participantAttributeValue.Equals(mapping.EQUITYHOLDERATTRIBUTEVALUE, StringComparison.OrdinalIgnoreCase))));
                }
            }
            return awardpredicate;
        }
        /// <summary>
        /// Builds a predicate expression to filter BS__EMS_OPTION_GRANT entities based on participant attribute filters.
        /// </summary>
        /// <param name="participantAttributeFilters"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private static Expression<Func<BS__EMS_OPTION_GRANT, bool>> BuildOptionParticipantAttributeFilterPredicate(Dictionary<string, List<string>> participantAttributeFilters, int companyId)
        {
            var optionPredicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            if (participantAttributeFilters != null)
            {
                foreach (var participantAttributeFilter in participantAttributeFilters.Where(participantAttributeFilter => participantAttributeFilter.Key.StartsWith("participantAttributeId")))
                {
                    long.TryParse(participantAttributeFilter.Key.Replace("participantAttributeId_", ""), out long participantAttributeId);
                    optionPredicate = optionPredicate.And(option => option.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPINGS.Any(mapping => mapping.EQUITYHOLDERATTRIBUTEID == participantAttributeId && mapping.COMPANYID == companyId && participantAttributeFilter.Value.Any(z => z.Equals(mapping.EQUITYHOLDERATTRIBUTEVALUE, StringComparison.OrdinalIgnoreCase))));
                }
            }
            return optionPredicate;
        }

        /// <summary>
        /// Builds a predicate expression to filter EMS_RS_AWARD entities based on grant attribute filters.
        /// </summary>
        /// <param name="grantAttributeFilters"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private static Expression<Func<EMS_RS_AWARD, bool>> BuildAwardGrantAttributeFilterPredicate(Dictionary<string, List<string>> grantAttributeFilters, int companyId)
        {
            var awardpredicate = PredicateBuilder.True<EMS_RS_AWARD>();
            if (grantAttributeFilters != null)
            {
                foreach (var grantAttributeFilter in grantAttributeFilters.Where(grantAttributeFilter => grantAttributeFilter.Key.StartsWith("grantAttributeId")))
                {
                    long.TryParse(grantAttributeFilter.Key.Replace("grantAttributeId_", ""), out long grantAttributeId);
                    awardpredicate = awardpredicate.And(award => award.EMS_GRANT_ATTRIBUTE_RS_AWARDS.Any(mapping => mapping.GrantAttributeId == grantAttributeId && mapping.CompanyId == companyId && grantAttributeFilter.Value.Any(grantAttributeValue => grantAttributeValue.Equals(mapping.GrantAttributeValue, StringComparison.OrdinalIgnoreCase))));
                }
            }
            return awardpredicate;
        }

        /// <summary>
        /// Builds a predicate expression to filter BS__EMS_OPTION_GRANT entities based on grant attribute filters.
        /// </summary>
        /// <param name="grantAttributeFilters"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private static Expression<Func<BS__EMS_OPTION_GRANT, bool>> BuildOptionGrantAttributeFilterPredicate(Dictionary<string, List<string>> grantAttributeFilters, int companyId)
        {
            var optionPredicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            if (grantAttributeFilters != null)
            {
                foreach (var grantAttributeFilter in grantAttributeFilters.Where(grantAttributeFilter => grantAttributeFilter.Key.StartsWith("grantAttributeId")))
                {
                    long.TryParse(grantAttributeFilter.Key.Replace("grantAttributeId_", ""), out long grantAttributeId);
                    optionPredicate = optionPredicate.And(option => option.EMS_GRANT_ATTRIBUTE_OPTION_GRANTS.Any(mapping => mapping.GrantAttributeId == grantAttributeId && mapping.CompanyId == companyId && grantAttributeFilter.Value.Any(z => z.Equals(mapping.GrantAttributeValue, StringComparison.OrdinalIgnoreCase))));
                }
            }
            return optionPredicate;
        }

        [Trace]
        private void PopulateAwardDetails(IAward award, AwardAndOption entity, AwardEnumTranslator awardTranslator, PlanEnumTranslator planTranslator, bool longSharesEnabled, bool multicurrencyEnabled)
        {
            award.Id = entity.Id;
            award.GrantStatus = awardTranslator.TranslateGrantStatusWithShareBalance(entity.GrantStatus, entity.ShareBalance);
            award.AwardNumber = entity.AwardNumber;
            award.EquityHolder = entity.EquityHolder;
            award.CompanyId = entity.CompanyId.ToInt();
            award.PlanId = entity.PlanId.ToInt();
            award.PlanName = entity.PlanName;
            award.VestingScheduleId = entity.VestingScheduleId.ToInt();
            award.VestingTemplateId = entity.VestingTemplateId.ToInt();
            award.VestingTemplateName = entity.VestingTemplateName;
            award.AwardComment = entity.AwardComment;
            //TODO: please optimize code and test
            if (!string.IsNullOrEmpty(entity.EmployeeAwardAccountingMethod))
            {
                award.EmployeeAwardAccountingMethod =
                    awardTranslator.TranslateAccountingMethodWhenEmployee(entity.EmployeeAwardAccountingMethod);
            }
            if (entity.AccountingCreateDate != null) award.AccountingCreateDate = entity.AccountingCreateDate.Value;
            award.RetirementEligibilityDate = entity.RetirementEligibilityDate?.Date ??
                                              entity.EquityHolder.RetirementEligibilityDate?.Date;
            award.SystemEntryDate = entity.SystemEntryDate;
            award.GrantActionSetup = planTranslator.TranslateGrantActionSetup(entity.GrantActionSetup.ToInt());
            award.GrantActionStatus = awardTranslator.TranslateGrantActionStatus(entity.GrantActionStatus.ToInt());
            award.GrantActionDate = entity.GrantActionDate;
            award.GrantPackageCode = entity.GrantPackageCode;
            award.SpecialInstructions =
                awardTranslator.TranslateSpecialInstructions(entity.SpecialInstructions.ToInt());
            award.GrantDate = entity.GrantDate;
            award.VestingStartDate = entity.VestingStartDate;
            award.VestingStopDate = entity.VestingStopDate;
            award.ExpenseStartType = planTranslator.TranslateExpenseStartType(entity.ExpenseStartType);
            award.SuspenseEffectiveDate = entity.SuspenseEffectiveDate;
            award.SuspenseReleaseDate = entity.SuspenseReleaseDate;
            award.ShareBalance = entity.ShareBalance;
            award.CancelledShares = entity.CancelledShares;
            award.VisibleToParticipant = entity.VisibleToParticipant;
            award.SharesVested = entity.SharesVested;
            award.Prefix = entity.Prefix;
            award.Suffix = entity.Suffix;
            award.HasLongSharesLots = longSharesEnabled && entity.HasLongSharesLots;
            award.StockExchangeCurrency = multicurrencyEnabled ? entity.StockExchangeCurrency : null;
            HandleAwardTypes(entity, award, multicurrencyEnabled, awardTranslator, planTranslator);
        }

        [Trace]
        private void HandleAwardTypes(AwardAndOption entity, IAward award, bool multicurrencyEnabled, AwardEnumTranslator awardTranslator, PlanEnumTranslator planTranslator)
        {
            var stockOption = award as IStockOption;
            var restrictedAward = award as IRestrictedAward;
            var perfOption = award as IPerformanceStockOption;
            var perfAward = award as IPerformanceRestrictedAward;
            var piuAward = award as IProfitInterest;
            if (stockOption != null)
            {
                stockOption.GrantPrice = entity.GrantPrice.ToDecimal();
                if (multicurrencyEnabled && entity.GrantPriceInput.HasValue)
                {
                    stockOption.GrantPriceInput = new CurrencyInput()
                    {
                        Currency = entity.GrantPriceInputCurrency,
                        Value = entity.GrantPriceInput.Value
                    };
                }
                stockOption.SharesGranted = entity.SharesGranted.ToDecimal();
                stockOption.TransferIn = entity.TransferIn.ToDecimal() == 0 ? (decimal?)null : entity.TransferIn.ToDecimal();
                stockOption.TransferOut = entity.TransferOut.ToDecimal() == 0 ? (decimal?)null : entity.TransferOut.ToDecimal();
                stockOption.ExercisedShares = entity.ExercisedShares.ToDecimal();
                stockOption.Prefix = entity.Prefix;
                stockOption.Suffix = entity.Suffix;
                stockOption.ShareBalance = Math.Max(0,
                    stockOption.SharesGranted - stockOption.ExercisedShares - stockOption.CancelledShares);
                stockOption.ExerciseExpirationDate = entity.ExerciseExpirationDate;
                stockOption.ISO422ID = entity.ISO422ID;
                if (entity.OptionExpirationDate.HasValue)
                {
                    if (entity.ExerciseExpirationDate.HasValue)
                    {
                        stockOption.OptionExpirationDate =
                            new DateTime(Math.Min(entity.ExerciseExpirationDate.Value.Date.Ticks,
                                entity.OptionExpirationDate.Value.Ticks), DateTimeKind.Local);
                    }
                    else
                    {
                        stockOption.OptionExpirationDate = entity.OptionExpirationDate.Value;
                    }
                }
                if (stockOption is ISO iso)
                {
                    iso.RelatedISOSplitGrantPresent = entity.RelatedISOSplitGrantPresent;
                }
                stockOption.PlanProvisionOverride.AllowEarlyExercise = entity.SupportsEarlyExercise;
                stockOption.PlanProvisionOverride.RequireExerciseApproval = entity.ExerciseRequiresApproval;
                stockOption.ExercisableShares = entity.ExercisableShares ?? 0;
                stockOption.MarketPriceAtAward = entity.MarketPriceAtAward;
                stockOption.OriginalSharesGranted = entity.OriginalSharesGranted;
            }
            if (restrictedAward != null)
            {
                restrictedAward.MarketPriceAtAward = entity.MarketPriceAtAward.ToDecimal();
                restrictedAward.SharesGranted = entity.SharesGranted.ToDecimal();
                restrictedAward.TransferIn = entity.TransferIn.ToDecimal() == 0 ? (decimal?)null : entity.TransferIn.ToDecimal();
                restrictedAward.TransferOut = entity.TransferOut.ToDecimal() == 0 ? (decimal?)null : entity.TransferOut.ToDecimal();
                restrictedAward.SharesReleased = entity.SharesReleased.ToDecimal();
                restrictedAward.ReleaseDateAfterDeferral = entity.ReleaseDateAfterDeferral;
                restrictedAward.ReleaseAtTermination = entity.ReleaseAtTermination;
                restrictedAward.Opted83bElection = entity.Opted83bElection;
                restrictedAward.FilingDate83b = entity.FillingDate83b;
                if (entity.GrantPrice != null)
                {
                    restrictedAward.GrantPrice = entity.GrantPrice.ToDecimal();
                }
            }
            if (perfOption != null)
            {
                perfOption.TargetSharesGranted = entity.TargetSharesGranted;
                perfOption.PerformanceScheduleId = entity.PerfScheduleId.ToInt();
                perfOption.MinimumPerformanceFactor = entity.MinimumPerformanceFactor.ToDecimal();
                perfOption.MaximumPerformanceFactor = entity.MaximumPerformanceFactor.ToDecimal();
                perfOption.SharesWithheldForTaxes = entity.SharesWithheldForTaxes.ToDecimal();
                perfOption.ShareBalance = Math.Max(0,
                    perfOption.SharesGranted - perfOption.ExercisedShares.ToDecimal() - perfOption.CancelledShares);
                perfOption.PerformanceSchedule = entity.PerformanceSchedule;
                perfOption.PerformanceTreatmentType = awardTranslator.TranslatePerformanceTreatmentType(entity.PerfTreatmentTypeId.ToInt());
            }
            if (perfAward != null)
            {
                perfAward.TargetSharesGranted = entity.TargetSharesGranted;
                perfAward.MinimumPerformanceFactor = entity.MinimumPerformanceFactor.ToDecimal();
                perfAward.MaximumPerformanceFactor = entity.MaximumPerformanceFactor.ToDecimal();
                perfAward.SharesWithheldForTaxes = entity.SharesWithheldForTaxes.ToDecimal();
                perfAward.PerformanceSchedule = entity.PerformanceSchedule;
                perfAward.PerformanceTreatmentType = awardTranslator.TranslatePerformanceTreatmentType(entity.PerfTreatmentTypeId.ToInt());
                if (entity.GrantPrice != null)
                {
                    perfAward.GrantPrice = entity.GrantPrice.ToDecimal();
                }
                if (entity.PerfScheduleId != null)
                {
                    perfAward.PerformanceScheduleId = entity.PerfScheduleId.ToInt();
                }
            }
            if (piuAward != null)
            {
                piuAward.PiuDistributionMethod = planTranslator.TranslatePiuDistributionMethod(entity.PiuDistributionMethod);
                piuAward.PiuSharesRepurchased = entity.PiuSharesRespurchased.ToDecimal();
                if (entity.GrantPrice != null)
                {
                    piuAward.GrantPrice = entity.GrantPrice.ToDecimal();
                }
            }
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetGrantInfo"/>
        [Trace]
        public async Task<IList<BulkGrantInfo>> GetGrantInfo(long companyId, List<long> awardIds, List<long> optionIds)
        {

            // Fetch Option Entities
            var optionEntities = await context.BS__EMS_OPTION_GRANTS
                .AsNoTracking()
                .AsExpandable()
                .Where(option => optionIds.Contains((long)option.GRANTID) && option.COMPANYID == companyId)
                .Select(x => new BulkGrantInfo
                {
                    AccountingMethodCode = x.ACCOUNTINGMETHODCODE,
                    ReEligibilityDate = x.RETELIGIBILITYDATE,
                    AccountingCreateDate = x.CREATEDATE,
                    FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                    MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                    OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = x.GRANTNUMBER,
                    OptionId = (long)x.GRANTID,
                    ExpenseStartTypeCode = x.EXPENSINGSTARTDATEFLAG,
                    AmortizationMethodCode = x.POSTADOPTEXPALLOC ?? x.BS__EMS_STOCK_OPTION_PLAN.EXPENSEALLOCATIONMETHOD
                })
                .ToListAsync();

            // Fetch Award Entities
            var awardEntities = await context.EMS_RS_AWARDS
                .AsNoTracking()
                .AsExpandable()
                .Where(award => awardIds.Contains((long)award.RSAWARDID) && award.COMPANYID == companyId)
                .Select(x => new BulkGrantInfo
                {
                    AccountingMethodCode = x.ACCOUNTINGMETHODCODE,
                    ReEligibilityDate = x.RETELIGIBILITYDATE,
                    AccountingCreateDate = x.CREATEDATE,
                    FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                    MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                    OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = x.AWARDNUMBER,
                    AwardId = (long)x.RSAWARDID,
                    ExpenseStartTypeCode = x.EXPENSINGSTARTDATEFLAG,
                    AmortizationMethodCode = x.POSTADOPTEXPALLOC ?? x.BS__EMS_STOCK_OPTION_PLAN.EXPENSEALLOCATIONMETHOD
                })
                .ToListAsync();

            optionEntities.AddRange(awardEntities);

            return optionEntities.OrderByDescending(x => x.AccountingCreateDate).ToList();
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetCancellationExpenseTreatmentAsync."/>
        [Trace]
        public async Task<IList<CancellationExpenseTreatment>> GetCancellationExpenseTreatmentAsync(long companyId, long[] awardIds, long[] optionIds)
        {
            bool isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
            var optionEntities = await context.BS__EMS_OPTION_GRANTS
                    .Where(x => x.COMPANYID == companyId && optionIds.Contains((long)x.GRANTID))
                    .Join(context.EMS_OPTION_CANCELLATIONS
                    .Where(t => t.TRANSACTIONCODE.ToUpper().Equals(TRAN_CANA) || t.TRANSACTIONCODE.ToUpper().Equals(TRAN_CANC)),
                    opt => opt.GRANTID,
                    c => c.GRANTID,
                    (opt, c) => new
                    {
                        Option = opt,
                        cancellation = c
                    })
                    .AsNoTracking()
                    .AsExpandable()
                    .Select(x => new CancellationExpenseTreatment
                    {
                        CancellationId = x.cancellation.TRANSACTIONID,
                        VestDate = x.cancellation.VESTDATE,
                        TransanctionNumber = x.cancellation.CANCTRANSACTIONNUMBER,
                        ClientSequenceNumber = x.cancellation.CLIENTSEQUENCENO,
                        CancellationDate = x.cancellation.TRANSACTIONDATE,
                        SharesCancelled = x.cancellation.SHARESTRANSACTED,
                        TransactionCode = x.cancellation.TRANSACTIONCODE,
                        EffectiveDate = x.cancellation.ENTRYDATE,
                        FirstName = x.Option.EMS_EQUITYHOLDER.FIRSTNAME,
                        MiddleName = x.Option.EMS_EQUITYHOLDER.MIDDLENAME,
                        LastName = x.Option.EMS_EQUITYHOLDER.LASTNAME,
                        OwnerName = x.Option.EMS_EQUITYHOLDER.OWNERNAME,
                        EquityHolderCode = x.Option.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                        AsOfDate = x.cancellation.VESTASOFDATE,
                        GrantNumber = x.Option.GRANTNUMBER,
                        OptionId = (long)x.Option.GRANTID,

                    }).ToListAsync();

            var awardEntities = await context.EMS_RS_AWARDS
                .Where(x => x.COMPANYID == companyId && awardIds.Contains((long)x.RSAWARDID))
                .Join(context.EMS_RS_AWARD_CANCELLATIONS
                .Where(t => t.CANCELLATIONREASON.ToUpper().Equals(TRAN_CANA) || t.CANCELLATIONREASON.ToUpper().Equals(TRAN_CANC)),
                 award => award.RSAWARDID,
                  c => c.RSAWARDID,
                (opt, c) => new
                {
                    Award = opt,
                    cancellation = c
                })
                .AsNoTracking()
                .AsExpandable()
                .Select(x => new CancellationExpenseTreatment
                {
                    CancellationId = x.cancellation.RSCANCELLATIONID,
                    VestDate = x.cancellation.VESTDATE,
                    TransanctionNumber = x.cancellation.CANCTRANSACTIONNUMBER,
                    ClientSequenceNumber = x.cancellation.CLIENTSEQUENCENO,
                    CancellationDate = x.cancellation.CANCELLATIONDATE,
                    SharesCancelled = x.cancellation.SHARESCANCELLED,
                    CancellationReason = x.cancellation.CANCELLATIONREASON,
                    EffectiveDate = x.cancellation.ENTRYDATE,
                    IsPerformanceHybridEnabled = isPerformanceHybridEnabled,
                    IsAutoGenerated = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.Award.PERFSCHEDULEID).Max(y => y.AUTOGENERATED),
                    IsHybridModel = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.Award.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL),
                    DESharesCancelled = x.cancellation.EMS_DEU_CANCELLATION.Any(a => a.SHARESCANCELLED > 0) ? x.cancellation.EMS_DEU_CANCELLATION.Sum(a => a.SHARESCANCELLED) : 0,
                    AwardId = (long)x.Award.RSAWARDID,
                    FirstName = x.Award.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = x.Award.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = x.Award.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = x.Award.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = x.Award.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    AsOfDate = x.cancellation.VESTASOFDATE,
                    GrantNumber = x.Award.AWARDNUMBER,
                    RestrictedStockTypeCode = x.Award.RESTRICTEDSTOCKTYPECODE,
                    CancellationComment = x.cancellation.CANCELLATIONCOMMENT
                })
                .ToListAsync();

            optionEntities.AddRange(awardEntities);

            return optionEntities.OrderByDescending(x => x.AsOfDate).ToList();
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetExpenseOverrides"/>
        [Trace]
        public async Task<IList<BulkExpenseOverride>> GetExpenseOverrides(long companyId, List<long> awardIds, List<long> optionIds)
        {
            var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled((int)companyId);

            var optionEntities = await context.BS__EMS_OPTION_GRANTS
                .Where(x => x.COMPANYID == companyId && optionIds.Contains((int)x.GRANTID))
                .SelectMany(a => a.EMS_OPT_EXP_OVR.DefaultIfEmpty(),
                (opt, o) => new
                {
                    Option = opt,
                    Override = o
                })
                .AsNoTracking()
                .AsExpandable()
                .Select(x => new BulkExpenseOverride
                {
                    ExpenseToDate = x.Override.EXPENSETODATE,
                    AsOfDate = x.Override.ASOFDATE,
                    CommonEquivalentExpenseToDate = x.Override.CEEXPENSETODATE,
                    VestedExpense = x.Override.VESTEDEXPENSE,
                    FirstName = x.Option.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = x.Option.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = x.Option.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = x.Option.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = x.Option.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantId = (int)x.Option.GRANTID,
                    GrantType = AWARDTYPE_OPTION,
                    GrantNumber = x.Option.GRANTNUMBER,
                    Currency = multicurrencyEnabled ? x.Option.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY : null
                })
                .ToListAsync();

            var awardEntities = await context.EMS_RS_AWARDS
                .Where(x => x.COMPANYID == companyId && awardIds.Contains((int)x.RSAWARDID))
                .SelectMany(a => a.EMS_RS_EXP_OVR.DefaultIfEmpty(),
                (opt, o) => new
                {
                    Award = opt,
                    Override = o
                })
                .AsNoTracking()
                .AsExpandable()
                .Select(x => new BulkExpenseOverride
                {
                    ExpenseToDate = x.Override.EXPENSETODATE,
                    AsOfDate = x.Override.ASOFDATE,
                    CommonEquivalentExpenseToDate = x.Override.CEEXPENSETODATE,
                    VestedExpense = x.Override.VESTEDEXPENSE,
                    FirstName = x.Award.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = x.Award.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = x.Award.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = x.Award.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = x.Award.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantId = (int)x.Award.RSAWARDID,
                    GrantType = AWARDTYPE_RESTRICTION,
                    GrantNumber = x.Award.AWARDNUMBER,
                    Currency = multicurrencyEnabled ? x.Award.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY : null
                })
                .ToListAsync();

            optionEntities.AddRange(awardEntities);

            return optionEntities.OrderByDescending(x => x.AsOfDate).ToList();
        }



        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetServicePeriodOverridesAsync"/>
        [Trace]
        public async Task<IList<ServicePeriod>> GetServicePeriodOverridesAsync(long companyId, long[] awardIds, long[] optionIds)
        {
            var optionEntities = await context.BS__EMS_OPTION_GRANTS
                .AsNoTracking()
                .AsExpandable()
                .Where(optionGrant => optionGrant.COMPANYID == companyId && optionIds.Contains((long)optionGrant.GRANTID))
                 .LeftJoin(context.EMS_SERVICE_PERIOD_OVERRIDES.Where(servicePeriodOverride => servicePeriodOverride.AWARDTYPE.ToUpper().Equals(AWARDTYPE_OPTION)), Option => Option.GRANTID, Override => Override.AWARDID,
                    (Option, Override) => new { Option, Override }
                )
                 .Select(servicePeriod => new ServicePeriod
                 {
                     OptionId = (long)servicePeriod.Option.GRANTID,
                     OverrideId = (long)servicePeriod.Override.SERVICEPERIODOVERRIDEID,
                     FirstName = servicePeriod.Option.EMS_EQUITYHOLDER.FIRSTNAME,
                     MiddleName = servicePeriod.Option.EMS_EQUITYHOLDER.MIDDLENAME,
                     LastName = servicePeriod.Option.EMS_EQUITYHOLDER.LASTNAME,
                     OwnerName = servicePeriod.Option.EMS_EQUITYHOLDER.OWNERNAME,
                     EquityHolderCode = servicePeriod.Option.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                     GrantNumber = servicePeriod.Option.GRANTNUMBER,
                     AsOfDate = servicePeriod.Override.ASOFDATE,
                     BeginDate = servicePeriod.Override.SERVICEPERIODBEGINDATE,
                     EndDate = servicePeriod.Override.SERVICEPERIODENDDATE,
                     UnamortizedExpense = servicePeriod.Override.RECOGNIZEUNAMTEXP
                 })
                 .ToListAsync();


            var awardEntities = context.EMS_RS_AWARDS
                .AsNoTracking()
                .AsExpandable()
                 .Where(rsAward => rsAward.COMPANYID == companyId && awardIds.Contains((long)rsAward.RSAWARDID))
                 .LeftJoin(context.EMS_SERVICE_PERIOD_OVERRIDES.Where(servicePeriodOverride => servicePeriodOverride.AWARDTYPE.ToUpper().Equals(AWARDTYPE_RESTRICTION)), Award => Award.RSAWARDID, Override => Override.AWARDID,
                    (Award, Override) => new { Award, Override }
                )
                .Select(servicePeriod => new ServicePeriod
                {
                    AwardId = (long)servicePeriod.Award.RSAWARDID,
                    OverrideId = (long)servicePeriod.Override.SERVICEPERIODOVERRIDEID,
                    FirstName = servicePeriod.Award.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = servicePeriod.Award.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = servicePeriod.Award.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = servicePeriod.Award.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = servicePeriod.Award.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = servicePeriod.Award.AWARDNUMBER,
                    AsOfDate = servicePeriod.Override.ASOFDATE,
                    BeginDate = servicePeriod.Override.SERVICEPERIODBEGINDATE,
                    EndDate = servicePeriod.Override.SERVICEPERIODENDDATE,
                    UnamortizedExpense = servicePeriod.Override.RECOGNIZEUNAMTEXP
                });


            optionEntities.AddRange(awardEntities);

            return optionEntities.OrderBy(x => x.GrantNumber).ThenBy(x => x.AsOfDate).ToList();
        }


        /// <inheritdoc cref="IBulkAccountingUpdateRepository.AddExpenseOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> AddExpenseOverridesAsync(IList<BulkExpenseOverride> expenseOverrides, long companyId, int userId)
        {
            if (expenseOverrides is null)
                return ResultErrorFactory.GetErrorResult(InvalidExpenseOverride);

            var grantIds = expenseOverrides.Select(e => e.GrantId).ToList();
            var asOfDates = expenseOverrides.Select(e => e.AsOfDate).ToList();

            var expenseOverridesOptions = await context.EMS_OPT_EXP_OVR
                .Where(o => grantIds.Contains((int)o.GRANTID) && asOfDates.Contains(o.ASOFDATE))
                .AsExpandable().ToListAsync();

            var expenseOverridesAwards = await context.EMS_RS_EXP_OVR
                .Where(o => grantIds.Contains((int)o.RSAWARDID) && asOfDates.Contains(o.ASOFDATE))
                .AsExpandable().ToListAsync();

            var newOptionOverrides = new List<EMS_OPT_EXP_OVR>();
            var newRestrictionOverrides = new List<EMS_RS_EXP_OVR>();

            foreach (var newExpenseOverride in expenseOverrides)
            {
                ProcessExpenseOverride(newExpenseOverride, userId, expenseOverridesOptions, expenseOverridesAwards, newOptionOverrides, newRestrictionOverrides);
            }

            context.EMS_OPT_EXP_OVR.AddRange(newOptionOverrides);
            context.EMS_RS_EXP_OVR.AddRange(newRestrictionOverrides);

            var result = new SaveResult();
            result.RecordsChanged += await context.SaveChangesAsync();
            return result;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.DeleteExpenseOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> DeleteExpenseOverridesAsync(IList<BulkExpenseOverrideDelete> deleteExpenseOverrides, long companyId)
        {
            var rsGrantIds = deleteExpenseOverrides.Where(x => x.GrantType == AWARDTYPE_RESTRICTION).Select(x => x.GrantId);
            var rsAsOfDates = deleteExpenseOverrides.Where(x => x.GrantType == AWARDTYPE_RESTRICTION).Select(x => x.AsOfDate);
            var optGrantIds = deleteExpenseOverrides.Where(x => x.GrantType == AWARDTYPE_OPTION).Select(x => x.GrantId);
            var optAsOfDates = deleteExpenseOverrides.Where(x => x.GrantType == AWARDTYPE_OPTION).Select(x => x.AsOfDate);

            if (rsGrantIds.Any())
            {
                var rsExpenses = context.EMS_RS_EXP_OVR
                    .AsExpandable()
                    .Where(x => rsGrantIds.Contains((long)x.RSAWARDID) && rsAsOfDates.Contains(x.ASOFDATE) && x.EMS_RS_AWARD.COMPANYID == companyId);
                context.EMS_RS_EXP_OVR.RemoveRange(rsExpenses);
            }

            if (optGrantIds.Any())
            {
                var optExpenses = context.EMS_OPT_EXP_OVR
                    .AsExpandable()
                    .Where(x => optGrantIds.Contains((long)x.GRANTID) && optAsOfDates.Contains(x.ASOFDATE) && x.BS__EMS_OPTION_GRANT.COMPANYID == companyId);
                context.EMS_OPT_EXP_OVR.RemoveRange(optExpenses);
            }

            int recordsChanged = await context.SaveChangesAsync();
            return new SaveResult(recordsChanged);
        }


        [Trace]
        private void ProcessExpenseOverride(BulkExpenseOverride newExpenseOverride, int userId,
            List<EMS_OPT_EXP_OVR> expenseOverridesOptions, List<EMS_RS_EXP_OVR> expenseOverridesAwards,
            List<EMS_OPT_EXP_OVR> newOptionOverrides, List<EMS_RS_EXP_OVR> newRestrictionOverrides)
        {
            if (newExpenseOverride.GrantType == AWARDTYPE_OPTION)
            {
                ProcessOptionOverride(newExpenseOverride, userId, expenseOverridesOptions, newOptionOverrides);
            }
            else if (newExpenseOverride.GrantType == AWARDTYPE_RESTRICTION)
            {
                ProcessRestrictionOverride(newExpenseOverride, userId, expenseOverridesAwards, newRestrictionOverrides);
            }
        }

        [Trace]
        private void ProcessOptionOverride(BulkExpenseOverride newExpenseOverride, int userId,
            List<EMS_OPT_EXP_OVR> expenseOverridesOptions, List<EMS_OPT_EXP_OVR> newOptionOverrides)
        {
            var existingOverride = expenseOverridesOptions
                .FirstOrDefault(x => x.GRANTID == newExpenseOverride.GrantId && x.ASOFDATE == newExpenseOverride.AsOfDate);

            if (existingOverride == null)
            {
                newOptionOverrides.Add(CreateNewExpenseOverrideOption(newExpenseOverride, userId));
            }
            else
            {
                UpdateExpenseOverrideOption(newExpenseOverride, userId, existingOverride);
            }
        }

        [Trace]
        private void ProcessRestrictionOverride(BulkExpenseOverride newExpenseOverride, int userId,
            List<EMS_RS_EXP_OVR> expenseOverridesAwards, List<EMS_RS_EXP_OVR> newRestrictionOverrides)
        {
            var existingAwardOverride = expenseOverridesAwards
                .FirstOrDefault(x => x.RSAWARDID == newExpenseOverride.GrantId && x.ASOFDATE == newExpenseOverride.AsOfDate);

            if (existingAwardOverride == null)
            {
                newRestrictionOverrides.Add(CreateNewExpenseOverrideAward(newExpenseOverride, userId));
            }
            else
            {
                UpdateExpenseOverrideAward(newExpenseOverride, userId, existingAwardOverride);
            }
        }


        [Trace]
        private void UpdateExpenseOverrideAward(BulkExpenseOverride newExpenseOverride, int userId, EMS_RS_EXP_OVR existingExpenseOverrideAward)
        {
            existingExpenseOverrideAward.ASOFDATE = (DateTime)newExpenseOverride.AsOfDate;
            existingExpenseOverrideAward.CEEXPENSETODATE = newExpenseOverride.CommonEquivalentExpenseToDate;
            existingExpenseOverrideAward.EXPENSETODATE = newExpenseOverride.ExpenseToDate;
            existingExpenseOverrideAward.LASTMODDATETIME = DateTime.Now;
            existingExpenseOverrideAward.LASTMODUSERID = userId;
            existingExpenseOverrideAward.VESTEDEXPENSE = newExpenseOverride.VestedExpense;
        }

        [Trace]
        private EMS_RS_EXP_OVR CreateNewExpenseOverrideAward(BulkExpenseOverride newExpenseOverride, int userId)
        {
            EMS_RS_EXP_OVR awardOverrideEntity = new EMS_RS_EXP_OVR
            {
                ASOFDATE = (DateTime)newExpenseOverride.AsOfDate,
                CEEXPENSETODATE = newExpenseOverride.CommonEquivalentExpenseToDate,
                EXPENSETODATE = newExpenseOverride.ExpenseToDate,
                RSAWARDID = newExpenseOverride.GrantId,
                VESTEDEXPENSE = newExpenseOverride.VestedExpense,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId
            };
            return awardOverrideEntity;
        }

        [Trace]
        private void UpdateExpenseOverrideOption(BulkExpenseOverride newExpenseOverride, int userId, EMS_OPT_EXP_OVR existingExpenseOverrideOption)
        {
            existingExpenseOverrideOption.ASOFDATE = (DateTime)newExpenseOverride.AsOfDate;
            existingExpenseOverrideOption.CEEXPENSETODATE = newExpenseOverride.CommonEquivalentExpenseToDate;
            existingExpenseOverrideOption.EXPENSETODATE = newExpenseOverride.ExpenseToDate;
            existingExpenseOverrideOption.LASTMODDATETIME = DateTime.Now;
            existingExpenseOverrideOption.LASTMODUSERID = userId;
            existingExpenseOverrideOption.VESTEDEXPENSE = newExpenseOverride.VestedExpense;
        }

        [Trace]
        private EMS_OPT_EXP_OVR CreateNewExpenseOverrideOption(BulkExpenseOverride newExpenseOverride, int userId)
        {
            EMS_OPT_EXP_OVR optionOverrideEntity = new EMS_OPT_EXP_OVR
            {
                ASOFDATE = (DateTime)newExpenseOverride.AsOfDate,
                CEEXPENSETODATE = newExpenseOverride.CommonEquivalentExpenseToDate,
                EXPENSETODATE = newExpenseOverride.ExpenseToDate,
                GRANTID = newExpenseOverride.GrantId,
                VESTEDEXPENSE = newExpenseOverride.VestedExpense,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId
            };
            return optionOverrideEntity;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.UpdateGrantInfoAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateGrantInfoAsync(int companyId, BulkGrantInfoToUpdate bulkGrantInfoToUpdate, List<long> awardIds, List<long> optionIds)
        {
            if (bulkGrantInfoToUpdate == null)
            {
                return ResultErrorFactory.GetErrorResult();
            }

            // Use BulkAccountingEnumTranslator for enum translations
            string accountingMethodCode = BulkAccountingEnumTranslator.TranslateAccountingMethod(bulkGrantInfoToUpdate.AccountingMethod);
            string expenseStartTypeCode = BulkAccountingEnumTranslator.TranslateExpenseStartType(bulkGrantInfoToUpdate.ExpenseStartType);
            string amortizationMethodCode = BulkAccountingEnumTranslator.TranslateAmortizationMethod(bulkGrantInfoToUpdate.AmortizationMethod);

            var optionEntities = await context.BS__EMS_OPTION_GRANTS
                .Where(option => optionIds.Contains((long)option.GRANTID) && option.COMPANYID == companyId)
                .ToListAsync();

            foreach (var option in optionEntities)
            {
                SetOptionEntities(bulkGrantInfoToUpdate, accountingMethodCode, expenseStartTypeCode, amortizationMethodCode, option);
            }

            var awardEntities = await context.EMS_RS_AWARDS
                .Where(award => awardIds.Contains((long)award.RSAWARDID) && award.COMPANYID == companyId)
                .ToListAsync();

            foreach (var award in awardEntities)
            {
                SetAwardEntities(bulkGrantInfoToUpdate, accountingMethodCode, expenseStartTypeCode, amortizationMethodCode, award);
            }

            int recordsChanged = await context.SaveChangesAsync();
            return new SaveResult(recordsChanged);
        }

        [Trace]
        private static void SetAwardEntities(BulkGrantInfoToUpdate bulkGrantInfoToUpdate, string accountingMethodCode, string expenseStartTypeCode, string amortizationMethodCode, EMS_RS_AWARD award)
        {
            award.ACCOUNTINGMETHODCODE = accountingMethodCode ?? award.ACCOUNTINGMETHODCODE;
            award.RETELIGIBILITYDATE = bulkGrantInfoToUpdate.ReEligibilityDate ?? award.RETELIGIBILITYDATE;
            award.CREATEDATE = bulkGrantInfoToUpdate.AccountingCreateDate ?? award.CREATEDATE;
            award.EXPENSINGSTARTDATEFLAG = expenseStartTypeCode ?? award.EXPENSINGSTARTDATEFLAG;
            award.POSTADOPTEXPALLOC = amortizationMethodCode ?? award.POSTADOPTEXPALLOC;
        }

        [Trace]
        private static void SetOptionEntities(BulkGrantInfoToUpdate bulkGrantInfoToUpdate, string accountingMethodCode, string expenseStartTypeCode, string amortizationMethodCode, BS__EMS_OPTION_GRANT option)
        {
            option.ACCOUNTINGMETHODCODE = accountingMethodCode ?? option.ACCOUNTINGMETHODCODE;
            option.RETELIGIBILITYDATE = bulkGrantInfoToUpdate.ReEligibilityDate ?? option.RETELIGIBILITYDATE;
            option.CREATEDATE = bulkGrantInfoToUpdate.AccountingCreateDate ?? option.CREATEDATE;
            option.EXPENSINGSTARTDATEFLAG = expenseStartTypeCode ?? option.EXPENSINGSTARTDATEFLAG;
            option.POSTADOPTEXPALLOC = amortizationMethodCode ?? option.POSTADOPTEXPALLOC;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.UpdateCancellationExpenseTreatmentAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateCancellationExpenseTreatmentAsync( BulkCancellationExpenseTreatmentToUpdate bulkCancellationExpenseTreatmentToUpdate, List<long> cancellationIds)
        {
            if (bulkCancellationExpenseTreatmentToUpdate == null)
            {
                return ResultErrorFactory.GetErrorResult();
            }

            string expenseTreatment = BulkAccountingEnumTranslator.TranslateExpenseTreatment(bulkCancellationExpenseTreatmentToUpdate.ExpenseTreatment);
            if(expenseTreatment == null)
            {
                return ResultErrorFactory.GetErrorResult();
            }

            var option_cancellations = context.EMS_OPTION_CANCELLATIONS.Where(c => cancellationIds.Contains((long)c.TRANSACTIONID)).ToList(); 
            if (option_cancellations.Any()) {
                option_cancellations.ForEach(c => c.TRANSACTIONCODE = expenseTreatment); 
            }

            var award_cancellations = context.EMS_RS_AWARD_CANCELLATIONS.Where(c => cancellationIds.Contains((long)c.RSCANCELLATIONID)).ToList();
            if (award_cancellations.Any())
            {
                award_cancellations.ForEach(c => c.CANCELLATIONREASON = expenseTreatment);
            }
            int recordsChanged = await context.SaveChangesAsync();
            return new SaveResult(recordsChanged);
        }

        [Trace]
        private QueryFutureEnumerable<BS__LOOKUP_VALUE> RetrieveLookupAsFuture(LookupCategory category, int? companyId = null, List<string> values = null)
        {
            var lookup = (int)category;

            var q = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == lookup);
            if (companyId.HasValue) q = q.Where(a => a.COMPANYID == companyId);
            if (values != null && values.Count > 0) q = q.Where(a => values.Contains(a.VALUE));
            return q.Future();
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyIdFilter(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            if (filters.ContainsKey("id") && filters["id"].Count > 0)
            {
                var searchItems = filters["id"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.RSAWARDID));
            }
            return predicate;
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyEquityHolderFilters(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate, int companyId)
        {
            if (filters.ContainsKey("equityHolder.displayName") && filters["equityHolder.displayName"].Count > 0)
            {
                var searchItem = filters["equityHolder.displayName"].FirstOrDefault()?.ToLower();

                // if there is a comma, we will assume <lastname>, <firstname> pattern for the search, if there is a space we will assume <firstname> <lastname>
                var commaSeparatedSearch = searchItem.Split(',');
                var spaceSeparatedSearch = searchItem.Split(' ');
                if (commaSeparatedSearch.Length == 2)
                {
                    var firstName = commaSeparatedSearch[1].Trim();
                    var lastName = commaSeparatedSearch[0].Trim();
                    predicate = predicate.And(x => (x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(firstName) && x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(lastName))
                                                   || x.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem));
                }
                else if (spaceSeparatedSearch.Length == 2)
                {
                    var firstName = spaceSeparatedSearch[0].Trim();
                    var lastName = spaceSeparatedSearch[1].Trim();
                    predicate = predicate.And(x => (x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(firstName) && x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(lastName))
                                                   || x.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem));
                }
                else
                {
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem)
                                                   || x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem)
                                                   || x.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem));
                }

            }

            if (filters.ContainsKey("equityHolder.equityHolderCode") && filters["equityHolder.equityHolderCode"].Count > 0)
            {
                var searchItem = filters["equityHolder.equityHolderCode"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("equityHolder.equityHolderCompanyInfo.experienceGroup") && filters["equityHolder.equityHolderCompanyInfo.experienceGroup"].Count > 0)
            {
                var searchItem = filters["equityHolder.equityHolderCompanyInfo.experienceGroup"].ToList();
                var lookupId = RetrieveLookupAsFuture(LookupCategory.ExperienceGroup, companyId, searchItem);
                var allEquityHolderIds = lookupId.SelectMany(id => id.EMS_EQUITYHOLDER_LOOKUP_CATEG).Select(x => x.EQUITYHOLDERID).ToList();
                predicate = predicate.And(x => allEquityHolderIds.Contains(x.EQUITYHOLDERID ?? 0));
            }
            return predicate;
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyAwardNumberFilters(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            if (filters.ContainsKey("awardNumber") && filters["awardNumber"].Count > 0)
            {
                var searchItem = filters["awardNumber"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.AWARDNUMBER.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("prefix") && filters["prefix"].Count > 0)
            {
                var searchItem = filters["prefix"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => OracleFunctions.F_BS__EMS_FMT_AWARD_PREFIX(x.RSAWARDID).ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("suffix") && filters["suffix"].Count > 0)
            {
                var searchItem = filters["suffix"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => OracleFunctions.F_BS__EMS_FMT_AWARD_SUFFIX(x.RSAWARDID).ToLower().Contains(searchItem));
            }

            return predicate;
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyGrantDateFilter(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            if (filters.ContainsKey("grantDate") && filters["grantDate"].Count == 2)
            {
                var startDate = filters["grantDate"][0].ToDateTime().Date;
                var endDate = filters["grantDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.AWARDDATE >= startDate && x.AWARDDATE <= endDate);
            }
            return predicate;
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyGrantPriceandInputFilter(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            if (filters.ContainsKey("grantPrice") && filters["grantPrice"].Count > 0)
            {
                var searchItem = filters["grantPrice"].FirstOrDefault();

                string number = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(number))
                {
                    var searchNumber = number.ToDecimal();
                    predicate = predicate.And(x => x.GRANTPRICE == searchNumber
                                                 || (int)x.GRANTPRICE == searchNumber);
                }

                string letters = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                if (!string.IsNullOrEmpty(letters))
                {
                    predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(letters));
                }
            }

            if (filters.ContainsKey("grantPriceInput.value") && filters["grantPriceInput.value"].Count > 0)
            {
                predicate = PredicateBuilder.False<EMS_RS_AWARD>();
            }
            return predicate;
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyGrantStatusFilter(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate, int companyId, AwardEnumTranslator awardTrans, DateTime asOfDate)
        {
            if (filters.ContainsKey("grantStatus") && filters["grantStatus"].Any())
            {
                var searchItems = filters["grantStatus"].ToList();
                var grantStatuses = searchItems.Select(x => x.GetValueFromDescription<GrantStatus>());
                var statusCodes = grantStatuses
                    .Where(x => x != GrantStatus.Active && x != GrantStatus.Inactive)
                    .Select(x => awardTrans.TranslateGrantStatus(x))
                    .ToList();

                var containsActive = grantStatuses.Contains(GrantStatus.Active);
                var containsInactive = grantStatuses.Contains(GrantStatus.Inactive);

                predicate = predicate.And(BuildGrantStatusPredicate(containsActive, containsInactive, statusCodes, asOfDate));
            }

            return predicate;
        }
        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> BuildGrantStatusPredicate(bool containsActive, bool containsInactive, List<string> statusCodes, DateTime asOfDate)
        {
            return x =>
                (containsActive && OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.RSAWARDID, asOfDate) > 0 && x.STATUS != "P" && x.STATUS != "R") ||
                (containsInactive && OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.RSAWARDID, asOfDate) <= 0 && x.STATUS != "P" && x.STATUS != "R") ||
                statusCodes.Contains(x.STATUS);
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyMarketPriceAtAward(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            if (filters.ContainsKey("marketPriceAtAward") && filters["marketPriceAtAward"].Count > 0)
            {
                var searchItem = filters["marketPriceAtAward"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.MARKETPRICEATAWARD == searchItem);
            }
            return predicate;
        }
        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyTransferInOut(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            if (filters.ContainsKey("transferIn") && filters["transferIn"].Count > 0)
            {
                var searchItem = filters["transferIn"].FirstOrDefault().ToDecimal();

                predicate = predicate.And(x =>
                            (context.EMS_GRANT_TRANSFERS
                                .Where(t => t.AWARDID == x.RSAWARDID)
                                .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0m) == searchItem);
            }
            if (filters.ContainsKey("transferOut") && filters["transferOut"].Count > 0)
            {
                var searchItem = filters["transferOut"].FirstOrDefault().ToDecimal();

                predicate = predicate.And(x =>
                                (context.EMS_GRANT_TRANSFERS
                                    .Where(t => t.PARENTAWARDID == x.RSAWARDID)
                                    .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0m) == searchItem);
            }
            return predicate;
        }
        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplySharesGranted(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            if (filters.ContainsKey("sharesGranted") && filters["sharesGranted"].Count > 0)
            {
                var searchItem = filters["sharesGranted"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.SHARESORUNITSISSUED == searchItem);
            }
            return predicate;
        }
        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyPlanName(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            if (filters.ContainsKey("planName") && filters["planName"].Count > 0)
            {
                var searchItem = filters["planName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME.ToLower().Contains(searchItem));
            }
            return predicate;
        }
        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplySharesScheduledToVest(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate, DateTime asOfDate)
        {
            if (filters.ContainsKey("sharesScheduledToVest") && filters["sharesScheduledToVest"].Count > 0)
            {
                var searchItem = filters["sharesScheduledToVest"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_GET_SHARES_VESTED(x.RSAWARDID, "R", asOfDate, "Y", "N", "Y") == searchItem);
            }
            return predicate;
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplySharesReleased(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate, DateTime asOfDate)
        {
            if (filters.ContainsKey("sharesReleased") && filters["sharesReleased"].Count > 0)
            {
                var searchItem = filters["sharesReleased"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_RS_DIV_EQ_TOTAL_VESTED(x.RSAWARDID, asOfDate) == searchItem);
            }
            return predicate;
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyCancelledShares(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate, DateTime asOfDate)
        {
            if (filters.ContainsKey("cancelledShares") && filters["cancelledShares"].Count > 0)
            {
                var searchItem = filters["cancelledShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_RS_GET_SHARES_FORF(x.RSAWARDID, x.AWARDDATE.Value, asOfDate) == searchItem);
            }
            return predicate;
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyUnvestedShares(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate, DateTime asOfDate)
        {
            if (filters.ContainsKey("unvestedShares") && filters["unvestedShares"].Count > 0)
            {
                var searchItem = filters["unvestedShares"].FirstOrDefault().ToDecimal();
                predicate =
                    predicate.And(
                        x =>
                            OracleFunctions.F_EMS_GET_SHARES_VESTED(x.RSAWARDID, "R", asOfDate, "Y", "N", "Y") -
                            OracleFunctions.F_EMS_RS_SHARE_BALANCE(x.RSAWARDID, asOfDate, "N", "N") == searchItem);
            }
            return predicate;
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyEmployeeAwardAccountingMethod(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate, AwardEnumTranslator awardTrans)
        {
            if (filters.ContainsKey("employeeAwardAccountingMethod") && filters["employeeAwardAccountingMethod"].Count > 0)
            {
                var searchItem = filters["employeeAwardAccountingMethod"].FirstOrDefault();
                var item = searchItem.GetValueFromDescription<EmployeeAwardAccountingMethod>();
                var code = awardTrans.TranslateAccountingMethodWhenEmployee(item);
                predicate = predicate.And(x => x.ACCOUNTINGMETHODCODE == code);
            }
            return predicate;
        }
        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyEmployeeAwardAccountingMethod(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate, int companyId)
        {
            if (filters.ContainsKey("grantPackageCode") && filters["grantPackageCode"].Count > 0)
            {
                var searchItem = (filters["grantPackageCode"] as List<string>).Select(x => x.Trim().ToUpper()).ToList();
                var packageCodes =
                    context.BS__LOOKUP_VALUES.Where(y => searchItem.Contains(y.VALUE.Trim().ToUpper()) && y.COMPANYID == companyId)
                        .Select(y => y.LOOKUPID)
                        .ToList();
                var comparisonCodes = packageCodes.Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => comparisonCodes.Contains(x.GRANTPACKAGECODEID ?? 0));
            }
            return predicate;
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyGrantActionSetupandStatus(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate, AwardEnumTranslator awardTrans, PlanEnumTranslator planTrans)
        {
            if (filters.ContainsKey("grantActionSetup") && filters["grantActionSetup"].Count > 0)
            {
                var searchItem = filters["grantActionSetup"].FirstOrDefault();
                var item = searchItem.GetValueFromDescription<GrantActionSetup>();
                var code = planTrans.TranslateGrantActionSetup(item);
                predicate = predicate.And(x => x.GRANTACTIONSETUPCODE == code);
            }

            if (filters.ContainsKey("grantActionStatus") && filters["grantActionStatus"].Count > 0)
            {
                var searchItem = filters["grantActionStatus"].FirstOrDefault();
                var item = searchItem.GetValueFromDescription<GrantActionStatus>();
                var code = awardTrans.TranslateGrantActionStatus(item);
                predicate = predicate.And(x => x.GRANTACTIONSTATUSCODE == code);

            }
            return predicate;
        }
        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyShareBalance(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate, DateTime asOfDate)
        {
            if (filters.ContainsKey("shareBalance") && filters["shareBalance"].Count > 0)
            {
                var searchItem = filters["shareBalance"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.RSAWARDID, asOfDate) == searchItem);
            }


            return predicate;
        }
        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyExercisableShares(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate, DateTime asOfDate)
        {
            if (filters.ContainsKey("exercisableShares") && filters["exercisableShares"].Count > 0)
            {
                var searchItem = filters["exercisableShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_GET_EXERCISABLE_SHARES(x.RSAWARDID, asOfDate, "N") == searchItem);
            }
            return predicate;
        }
        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyAccountingCreateDate(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            if (filters.ContainsKey("accountingCreateDate") && filters["accountingCreateDate"].Count == 2)
            {
                var startDate = filters["accountingCreateDate"][0].ToDateTime().Date;
                var endDate = filters["accountingCreateDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.CREATEDATE >= startDate && x.CREATEDATE <= endDate);
            }

            return predicate;
        }
        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyRetirementEligibilityDate(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            if (filters.ContainsKey("retirementEligibilityDate") && filters["retirementEligibilityDate"].Count == 2)
            {
                var startDate = filters["retirementEligibilityDate"][0].ToDateTime().Date;
                var endDate = filters["retirementEligibilityDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.RETELIGIBILITYDATE >= startDate && x.RETELIGIBILITYDATE <= endDate);
            }

            return predicate;
        }
        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplySystemEntryDate(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            if (filters.ContainsKey("systemEntryDate") && filters["systemEntryDate"].Count == 2)
            {
                var startDate = filters["systemEntryDate"][0].ToDateTime().Date;
                var endDate = filters["systemEntryDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.SYSENTRYDATE >= startDate && x.SYSENTRYDATE <= endDate);
            }
            return predicate;
        }
        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> ApplyReleaseAtTermination(Dictionary<string, List<string>> filters, ref Expression<Func<EMS_RS_AWARD, bool>> predicate)
        {
            if (filters.ContainsKey("releaseAtTermination") && filters["releaseAtTermination"].Count > 0)
            {
                var searchItems = filters["releaseAtTermination"].ToList();
                var modifiedSearchItems = new List<string>();
                foreach (string item in searchItems)
                {
                    string newItem = item.Equals("Yes", StringComparison.InvariantCultureIgnoreCase) ? "Y" : "N";
                    modifiedSearchItems.Add(newItem);
                }
                predicate = predicate.And(x => modifiedSearchItems.Contains(x.RELEASEATTERMINATIONFLAG));

            }
            return predicate;
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> BuildAwardTypePredicate(List<string> awardTypeFilters, AwardEnumTranslator awardTrans)
        {
            decimal perfAwardTypeCode = awardTrans.TranslatePerformanceAwardType(PerformanceAwardType.Banking);
            var codes = awardTypeFilters
                .Select(item => awardTrans.TranslateAwardType(item.GetValueFromDescription<AwardType>(), ""))
                .Where(code => !new[] { AwardType.PSS.ToString(), AwardType.PSU.ToString(), AwardType.CPSU.ToString() }.Contains(code))
                .Distinct()
                .ToList();

            var predicateOr = PredicateBuilder.False<EMS_RS_AWARD>();

            foreach (var item in awardTypeFilters)
            {
                var awardType = item.GetValueFromDescription<AwardType>();
                var stockTypeCode = GetStockTypeCode(awardType);

                if (!string.IsNullOrWhiteSpace(stockTypeCode))
                {
                    predicateOr = predicateOr.Or(x => x.PERFAWARDTYPEID == perfAwardTypeCode && x.RESTRICTEDSTOCKTYPECODE == stockTypeCode &&
                                                       context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID)
                                                                                  .Max(y => y.AUTOGENERATED) == (awardType == AwardType.PSUB || awardType == AwardType.CPSUB || awardType == AwardType.PSSB ? "N" : "Y") && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID)
                                                                  .Max(y => y.HYBRIDMODEL) == (awardType == AwardType.PSUH || awardType == AwardType.CPSUH || awardType == AwardType.PSSH ? "Y" : "N")
                    );
                }
                if (codes.Any())
                {
                    predicateOr = predicateOr.Or(x => codes.Contains(x.RESTRICTEDSTOCKTYPECODE));
                }
            }

            return predicateOr;
        }

        [Trace]
        private string GetStockTypeCode(AwardType awardType)
        {
            if (awardType == AwardType.PSUM) return AwardType.PSU.ToString();
            if (awardType == AwardType.CPSUM) return AwardType.CPSU.ToString();
            if (awardType == AwardType.PSSM) return AwardType.PSS.ToString();
            if (awardType == AwardType.PSUB) return AwardType.PSU.ToString();
            if (awardType == AwardType.CPSUB) return AwardType.CPSU.ToString();
            if (awardType == AwardType.PSSB) return AwardType.PSS.ToString();
            if (awardType == AwardType.PSUH) return AwardType.PSU.ToString();
            if (awardType == AwardType.CPSUH) return AwardType.CPSU.ToString();
            if (awardType == AwardType.PSSH) return AwardType.PSS.ToString();

            return string.Empty;
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, bool>> BuildAwardFilterPredicate(Dictionary<string, List<string>> filters, int companyId)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();

            var awardTrans = new AwardEnumTranslator();
            var planTrans = new PlanEnumTranslator();
            var asOfDate = DateTime.Now.Date;

            predicate = ApplyIdFilter(filters, ref predicate);
            predicate = ApplyEquityHolderFilters(filters, ref predicate, companyId);
            predicate = ApplyAwardNumberFilters(filters, ref predicate);
            predicate = ApplyGrantDateFilter(filters, ref predicate);
            predicate = ApplyGrantPriceandInputFilter(filters, ref predicate);
            predicate = ApplyGrantStatusFilter(filters, ref predicate, companyId, awardTrans, asOfDate);
            predicate = ApplyMarketPriceAtAward(filters, ref predicate);
            predicate = ApplyTransferInOut(filters, ref predicate);
            predicate = ApplySharesGranted(filters, ref predicate);
            predicate = ApplyPlanName(filters, ref predicate);
            predicate = ApplySharesScheduledToVest(filters, ref predicate, asOfDate);
            predicate = ApplySharesReleased(filters, ref predicate, asOfDate);
            predicate = ApplyCancelledShares(filters, ref predicate, asOfDate);

            if (filters.ContainsKey("awardType") && filters["awardType"].Count > 0)
            {
                predicate = predicate.And(BuildAwardTypePredicate(filters["awardType"], awardTrans));
            }

            if (filters.ContainsKey("exercisedShares"))
            {
                // not for RS
                predicate = predicate.And(x => 1 == 2);//Do Not include RS Awards when looking for options
            }
            if (filters.ContainsKey("equityHolderId") && filters["equityHolderId"].Count > 0)
            {
                var searchItems = filters["equityHolderId"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.EQUITYHOLDERID.Value));
            }
            predicate = ApplyUnvestedShares(filters, ref predicate, asOfDate);
            predicate = ApplyEmployeeAwardAccountingMethod(filters, ref predicate, awardTrans);
            predicate = ApplyEmployeeAwardAccountingMethod(filters, ref predicate, companyId);
            predicate = ApplyGrantActionSetupandStatus(filters, ref predicate, awardTrans, planTrans);
            predicate = ApplyShareBalance(filters, ref predicate, asOfDate);
            predicate = ApplyExercisableShares(filters, ref predicate, asOfDate);
            predicate = ApplyAccountingCreateDate(filters, ref predicate);
            predicate = ApplyRetirementEligibilityDate(filters, ref predicate);
            predicate = ApplySystemEntryDate(filters, ref predicate);
            predicate = ApplyReleaseAtTermination(filters, ref predicate);
            if (filters.ContainsKey("specialInstructions") && filters["specialInstructions"].Count > 0)
            {
                var searchItem = filters["specialInstructions"].FirstOrDefault();
                var item = searchItem.GetValueFromDescription<SpecialInstructions>();
                var code = awardTrans.TranslateSpecialInstructions(item);
                predicate = predicate.And(x => x.SPECIALINSTRUCTIONSCODE == code);
            }
            if (filters.ContainsKey("expenseStartType") && filters["expenseStartType"].Count > 0)
            {
                var searchItem = filters["expenseStartType"].FirstOrDefault();
                var item = searchItem.GetValueFromDescription<ExpenseStartType>();
                var code = planTrans.TranslateExpenseStartType(item);
                predicate = predicate.And(x => x.EXPENSINGSTARTDATEFLAG == code);
            }
            if (filters.ContainsKey("vestingStartDate") && filters["vestingStartDate"].Count == 2)
            {
                var startDate = filters["vestingStartDate"][0].ToDateTime().Date;
                var endDate = filters["vestingStartDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.VESTINGSTARTDATE >= startDate && x.VESTINGSTARTDATE <= endDate);
            }
            if (filters.ContainsKey("awardSuspensionType") && filters["awardSuspensionType"].Count > 0)
            {
                var searchItem = filters["awardSuspensionType"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.SUSPENDVESTPROCESS == searchItem);
            }
            if (filters.ContainsKey("suspenseEffectiveDate") && filters["suspenseEffectiveDate"].Count == 2)
            {
                var startDate = filters["suspenseEffectiveDate"][0].ToDateTime().Date;
                var endDate = filters["suspenseEffectiveDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.SUSPENDEFFECTDATE >= startDate && x.SUSPENDEFFECTDATE <= endDate);
            }
            if (filters.ContainsKey("suspenseReleaseDate") && filters["suspenseReleaseDate"].Count == 2)
            {
                var startDate = filters["suspenseReleaseDate"][0].ToDateTime().Date;
                var endDate = filters["suspenseReleaseDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.SUSPENDRELEASEDATE >= startDate && x.SUSPENDRELEASEDATE <= endDate);
            }
            if (filters.ContainsKey("optionExpirationDate"))
            {
                // not for rs
                predicate = predicate.And(x => 1 == 2);//Do Not include RS Awards when looking for options
            }

            if (filters.ContainsKey("fmvAtGrant") && filters["fmvAtGrant"].Count > 0)
            {
                var searchItem = filters["fmvAtGrant"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.MARKETPRICEATAWARD == searchItem);
            }
            if (filters.ContainsKey("marketPrice") && filters["marketPrice"].Count > 0)
            {
                var searchItem = filters["marketPrice"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.MARKETPRICEATAWARD == searchItem);
            }
            if (filters.ContainsKey("supportsEarlyExercise"))
            {
                // not for rs
                predicate = predicate.And(x => 1 == 2);//Do Not include RS Awards when looking for options
            }
            if (filters.ContainsKey("exerciseRequiresApproval"))
            {
                // not for rs
                predicate = predicate.And(x => 1 == 2);//Do Not include RS Awards when looking for options
            }
            if (filters.ContainsKey("releaseDateAfterDeferral") && filters["releaseDateAfterDeferral"].Count == 2)
            {
                var startDate = filters["releaseDateAfterDeferral"][0].ToDateTime().Date;
                var endDate = filters["releaseDateAfterDeferral"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.RELEASEDATE >= startDate && x.RELEASEDATE <= endDate);
            }

            if (filters.ContainsKey("opted83bElection") && filters["opted83bElection"].Count > 0)
            {
                var searchItem = filters["opted83bElection"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                predicate = predicate.And(x => x.TAKE83BELECTION == searchItem);
            }
            if (filters.ContainsKey("filingDate83b") && filters["filingDate83b"].Count == 2)
            {
                var startDate = filters["filingDate83b"][0].ToDateTime().Date;
                var endDate = filters["filingDate83b"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.ELECTION83BFILINGDATE >= startDate && x.ELECTION83BFILINGDATE <= endDate);
            }
            if (filters.ContainsKey("performanceTreatmentType") && filters["performanceTreatmentType"].Count > 0)
            {
                var awardTranslator = new AwardEnumTranslator();
                var searchItem = awardTranslator.TranslatePerformanceTreatmentType(filters["performanceTreatmentType"].FirstOrDefault());
                predicate = predicate.And(x => x.PERFTREATMENTTYPEID == searchItem);
            }
            if (filters.ContainsKey("minimumPerformanceFactor") && filters["minimumPerformanceFactor"].Count > 0)
            {
                var searchItem = filters["minimumPerformanceFactor"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.EMS_RS_AWARD_BANKING.Min(y => (decimal?)y.MINPERFFACTOR) == searchItem);
            }
            if (filters.ContainsKey("maximumPerformanceFactor") && filters["maximumPerformanceFactor"].Count > 0)
            {
                var searchItem = filters["maximumPerformanceFactor"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.EMS_RS_AWARD_BANKING.Max(y => (decimal?)y.MAXPERFFACTOR) == searchItem);
            }
            if (filters.ContainsKey("performanceSchedule") && filters["performanceSchedule"].Count > 0)
            {
                var searchItem = filters["performanceSchedule"].FirstOrDefault();
                predicate = predicate.And(x => context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.SCHEDULENAME) == searchItem);
            }
            if (filters.ContainsKey("targetSharesGranted") && filters["targetSharesGranted"].Count > 0)
            {
                var searchItem = filters["targetSharesGranted"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.SHARESORUNITSISSUED == searchItem);
            }
            if (filters.ContainsKey("incrementalShares") && filters["incrementalShares"].Count > 0)
            {
                var searchItem = filters["incrementalShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_PERF_INCREMENTAL_SHARES(companyId, x.RSAWARDID, "R", asOfDate) == searchItem);
            }
            //Added by Raghu
            if (filters.ContainsKey("sharesVested") && filters["sharesVested"].Count > 0)
            {
                var searchItem = filters["sharesVested"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_RS_SHARES_VESTED(x.RSAWARDID, asOfDate) == searchItem);
            }
            if (filters.ContainsKey("sharesWithheldForTaxes"))
            {
                // seems like a dead field
            }
            if (filters.ContainsKey("finalPerformanceFactor"))
            {
                // not for grants
            }
            if (filters.ContainsKey("vestingTemplateName") && filters["vestingTemplateName"].Count > 0)
            {
                var searchItem = filters["vestingTemplateName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => context.BS__EMS_VESTING_TEMPLATES.Where(y => y.VESTINGTEMPLATEID == x.VESTINGTEMPLATEID).Select(y => y.VESTINGTEMPLATENAME.ToLower()).Any(y => y.Contains(searchItem)));
            }

            return predicate;
        }
        [Trace]
        private Expression<Func<BS__EMS_OPTION_GRANT, bool>> ApplyIdFilter(Dictionary<string, List<string>> filters, ref Expression<Func<BS__EMS_OPTION_GRANT, bool>> predicate)
        {
            if (filters.TryGetValue("id", out var ids) && ids.Any())
            {
                var searchItems = ids.Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.GRANTID));
            }
            return predicate;
        }

        [Trace]
        private Expression<Func<BS__EMS_OPTION_GRANT, bool>> ApplyEquityHolderIdFilter(Dictionary<string, List<string>> filters, ref Expression<Func<BS__EMS_OPTION_GRANT, bool>> predicate)
        {
            if (filters.TryGetValue("equityHolderId", out var ids) && ids.Any())
            {
                var searchItems = ids.Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.EQUITYHOLDERID.Value));
            }
            return predicate;
        }

        [Trace]
        private Expression<Func<BS__EMS_OPTION_GRANT, bool>> ApplyEquityHolderDisplayNameFilter(Dictionary<string, List<string>> filters, ref Expression<Func<BS__EMS_OPTION_GRANT, bool>> predicate)
        {
            if (filters.ContainsKey("equityHolder.displayName") && filters["equityHolder.displayName"].Count > 0)
            {
                var searchItem = filters["equityHolder.displayName"].FirstOrDefault()?.ToLower();

                // if there is a comma, we will assume <lastname>, <firstname> pattern for the search, if there is a space we will assume <firstname> <lastname>
                var commaSeparatedSearch = searchItem.Split(',');
                var spaceSeparatedSearch = searchItem.Split(' ');
                if (commaSeparatedSearch.Length == 2)
                {
                    var firstName = commaSeparatedSearch[1].Trim();
                    var lastName = commaSeparatedSearch[0].Trim();
                    predicate = predicate.And(x => (x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(firstName) && x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(lastName))
                                                   || x.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem));
                }
                else if (spaceSeparatedSearch.Length == 2)
                {
                    var firstName = spaceSeparatedSearch[0].Trim();
                    var lastName = spaceSeparatedSearch[1].Trim();
                    predicate = predicate.And(x => (x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(firstName) && x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(lastName))
                                                   || x.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem));
                }
                else
                {
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem)
                                                   || x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem)
                                                   || x.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem));
                }
            }
            return predicate;
        }

        [Trace]
        private Expression<Func<BS__EMS_OPTION_GRANT, bool>> ApplyEquityHolderCodeFilter(Dictionary<string, List<string>> filters, ref Expression<Func<BS__EMS_OPTION_GRANT, bool>> predicate)
        {
            if (filters.TryGetValue("equityHolder.equityHolderCode", out var codes) && codes.Any())
            {
                var searchItem = codes.First().ToLower();
                if (!string.IsNullOrEmpty(searchItem))
                {
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem));
                }
            }
            return predicate;
        }


        [Trace]
        private Expression<Func<BS__EMS_OPTION_GRANT, bool>> ApplyGrantStatusFilter(Dictionary<string, List<string>> filters, ref Expression<Func<BS__EMS_OPTION_GRANT, bool>> predicate, AwardEnumTranslator awardTrans, DateTime asOfDate)
        {
            if (!filters.TryGetValue("grantStatus", out var grantStatuses) || grantStatuses.Count == 0)
                return null;

            var items = grantStatuses.Select(x => x.GetValueFromDescription<GrantStatus>());
            var codes = items.Where(x => x != GrantStatus.Active && x != GrantStatus.Inactive)
                              .Select(x => awardTrans.TranslateGrantStatus(x));

            bool hasActive = items.Contains(GrantStatus.Active);
            bool hasInactive = items.Contains(GrantStatus.Inactive);

            if (hasActive && hasInactive)
            {
                predicate = predicate.And(x => (OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate) > 0 && x.STATUS != "P" && x.STATUS != "R") ||
                                               (OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate) <= 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
            }

            else if (hasInactive)
            {
                predicate = predicate.And(x => (OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate) <= 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
            }
            else if (hasActive)
            {
                predicate = predicate.And(x => (OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate) > 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
            }

            else
            {
                predicate = predicate.And(x => codes.Contains(x.STATUS));
            }

            return predicate;
        }


        [Trace]
        private Expression<Func<BS__EMS_OPTION_GRANT, bool>> ApplyActualSharesEarnedFilter(Dictionary<string, List<string>> filters, ref Expression<Func<BS__EMS_OPTION_GRANT, bool>> predicate, int companyId, DateTime asOfDate)
        {
            if (!filters.TryGetValue("actualSharesEarned", out var actualShares) || actualShares.Count == 0)
                return null;

            var searchItem = actualShares.First().ToDecimal();
            predicate = predicate.And(x =>
                OracleFunctions.F_BS__EMS_GRANT_VESTED_BALANCE(x.GRANTID, asOfDate) +
                OracleFunctions.F_EMS_PERF_INCREMENTAL_SHARES(companyId, x.GRANTID, "O", asOfDate) -
                OracleFunctions.F_WRAP_OPTION_SHARES_CANCELLED(x.GRANTID, asOfDate, "ALL") == searchItem);
            return predicate;
        }



        [Trace]
        private Expression<Func<BS__EMS_OPTION_GRANT, bool>> BuildOptionFilterPredicate(Dictionary<string, List<string>> filters, int companyId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            var awardTrans = new AwardEnumTranslator();
            var planTrans = new PlanEnumTranslator();
            var asOfDate = DateTime.Now.Date;
            var badExerCodes = new[] { "M", "P", "C" };
            var grantPriceInputSelector = GrantDal.GrantPriceInputSelector();
            var grantPriceInputCurrencySelector = GrantDal.GrantPriceInputCurrencySelector();

            predicate = ApplyIdFilter(filters, ref predicate);
            ApplyEquityHolderIdFilter(filters, ref predicate);
            ApplyEquityHolderDisplayNameFilter(filters, ref predicate);
            ApplyEquityHolderCodeFilter(filters, ref predicate);

            //grant/award number is modified with prefix and suffix
            if (filters.ContainsKey("awardNumber") && filters["awardNumber"].Count > 0)
            {
                //OracleFunctions.F_BS__EMS_FMT_GRANT_NUMBER(grant.GRANTID)
                var searchItem = filters["awardNumber"].FirstOrDefault();
                predicate = predicate.And(x => x.GRANTNUMBER.ToLower().Contains(searchItem.ToLower()));
            }
            if (filters.ContainsKey("prefix") && filters["prefix"].Count > 0)
            {
                //OracleFunctions.F_BS__EMS_FMT_GRANT_NUMBER(grant.GRANTID)
                var searchItem = filters["prefix"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => OracleFunctions.F_BS__EMS_FMT_GRANT_PREFIX(x.GRANTID).ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("suffix") && filters["suffix"].Count > 0)
            {
                //OracleFunctions.F_BS__EMS_FMT_GRANT_NUMBER(grant.GRANTID)
                var searchItem = filters["suffix"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => OracleFunctions.F_BS__EMS_FMT_GRANT_SUFFIX(x.GRANTID).ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("awardType") && filters["awardType"].Count > 0)
            {
                var searchItems = filters["awardType"].ToList();
                var codes = new List<string>();
                foreach (var item in searchItems)
                {
                    var code = awardTrans.TranslateAwardType(item.GetValueFromDescription<AwardType>(), "");
                    codes.Add(code);
                }
                predicate = predicate.And(x => codes.Contains(x.OPTIONTYPECODE));
            }
            if (filters.ContainsKey("grantDate") && filters["grantDate"].Count == 2)
            {
                var startDate = filters["grantDate"][0].ToDateTime().Date;
                var endDate = filters["grantDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.GRANTDATE >= startDate && x.GRANTDATE <= endDate);
            }
            if (filters.ContainsKey("grantPriceInput.value") && filters["grantPriceInput.value"].Count > 0)
            {
                var searchItem = filters["grantPriceInput.value"].FirstOrDefault();

                // Filter by price
                string number = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(number))
                {
                    var searchNumber = number.ToDecimal();
                    predicate = predicate.And(x => grantPriceInputSelector.Invoke(x) == searchNumber
                                           || (int)grantPriceInputSelector.Invoke(x) == searchNumber);
                }

                // Filter by currency code
                string letters = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                if (!string.IsNullOrEmpty(letters))
                {
                    predicate = predicate.And(x => grantPriceInputCurrencySelector.Invoke(x).StartsWith(letters));
                }
            }
            if (filters.ContainsKey("grantPrice") && filters["grantPrice"].Count > 0)
            {
                var searchItem = filters["grantPrice"].FirstOrDefault();

                // Filter by price
                string digits = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(digits))
                {
                    var searchNumber = digits.ToDecimal();
                    predicate = predicate.And(x => x.GRANTPRICE == searchNumber || (int)x.GRANTPRICE == searchNumber);
                }

                // Filter by currency code
                string letters = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                if (!string.IsNullOrEmpty(letters))
                {
                    predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(letters));
                }
            }
            if (filters.ContainsKey("equityHolder.equityHolderCompanyInfo.experienceGroup") && filters["equityHolder.equityHolderCompanyInfo.experienceGroup"].Count > 0)
            {
                var searchItem = filters["equityHolder.equityHolderCompanyInfo.experienceGroup"].ToList();
                var lookupId = RetrieveLookupAsFuture(LookupCategory.ExperienceGroup, companyId, searchItem);
                var allEquityHolderIds = lookupId.SelectMany(id => id.EMS_EQUITYHOLDER_LOOKUP_CATEG).Select(x => x.EQUITYHOLDERID).ToList();
                predicate = predicate.And(x => allEquityHolderIds.Contains(x.EQUITYHOLDERID ?? 0));
            }
            ApplyGrantStatusFilter(filters, ref predicate, awardTrans, asOfDate);
            if (filters.ContainsKey("marketPriceAtAward") && filters["marketPriceAtAward"].Count > 0)
            {
                var searchItem = filters["marketPriceAtAward"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.MARKETPRICEATAWARD == searchItem);
            }
            if (filters.ContainsKey("sharesGranted") && filters["sharesGranted"].Count > 0)
            {
                var searchItem = filters["sharesGranted"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.SHARESGRANTED == searchItem);
            }
            if (filters.ContainsKey("transferIn") && filters["transferIn"].Count > 0)
            {
                var searchItem = filters["transferIn"].FirstOrDefault().ToDecimal();

                predicate = predicate.And(x => (context.EMS_GRANT_TRANSFERS.Where(t => t.OPTIONID == x.GRANTID).Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0m) == searchItem);
            }
            if (filters.ContainsKey("transferOut") && filters["transferOut"].Count > 0)
            {
                var searchItem = filters["transferOut"].FirstOrDefault().ToDecimal();

                predicate = predicate.And(x =>
                    (context.EMS_GRANT_TRANSFERS
                        .Where(t => t.PARENTOPTIONID == x.GRANTID)
                        .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0m) == searchItem);
            }
            if (filters.ContainsKey("planName") && filters["planName"] != null && filters["planName"].Count > 0)
            {
                var searchItem = filters["planName"].FirstOrDefault()?.ToLower();
                if (!string.IsNullOrEmpty(searchItem))
                {
                    predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME.ToLower().Contains(searchItem));
                }
            }
            if (filters.ContainsKey("sharesScheduledToVest") && filters["sharesScheduledToVest"].Count > 0)
            {
                var searchItem = filters["sharesScheduledToVest"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.SHARESGRANTED == searchItem);
            }
            if (filters.ContainsKey("exercisedShares") && filters["exercisedShares"].Count > 0)
            {
                var searchStr = filters["exercisedShares"].FirstOrDefault();
                decimal? searchItem;
                if (searchStr.ToDecimal() == 0)
                {
                    searchItem = null;
                }
                else
                {
                    searchItem = searchStr.ToDecimal();
                }

                predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_EXERCISE.Where(y => !badExerCodes.Contains(y.STATUS) && y.TRANSCODE == "EXER").Sum(y => y.SHARESEXERCISED) == searchItem);
            }
            if (filters.ContainsKey("sharesReleased"))
            {
                // not for grants
                predicate = predicate.And(x => 1 == 2);//Do Not include options when looking for RS Awards
            }
            if (filters.ContainsKey("cancelledShares") && filters["cancelledShares"].Count > 0)
            {
                var searchItem = filters["cancelledShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_WRAP_OPTION_SHARES_CANCELLED(x.GRANTID, asOfDate, "ALL") == searchItem);
            }
            if (filters.ContainsKey("unvestedShares") && filters["unvestedShares"].Count > 0)
            {
                var searchItem = filters["unvestedShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => (x.SHARESGRANTED - OracleFunctions.F_BS__EMS_GRANT_VESTED_BALANCE(x.GRANTID, asOfDate)) == searchItem);
            }
            if (filters.ContainsKey("shareBalance") && filters["shareBalance"].Count > 0)
            {
                var searchItem = filters["shareBalance"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate) == searchItem);
            }
            if (filters.ContainsKey("exercisableShares") && filters["exercisableShares"].Count > 0)
            {
                var searchItem = filters["exercisableShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_GET_EXERCISABLE_SHARES(x.GRANTID, asOfDate, "N") == searchItem);
            }
            if (filters.ContainsKey("employeeAwardAccountingMethod") && filters["employeeAwardAccountingMethod"].Count > 0)
            {
                var searchItem = filters["employeeAwardAccountingMethod"].FirstOrDefault();
                var item = searchItem.GetValueFromDescription<EmployeeAwardAccountingMethod>();
                var code = awardTrans.TranslateAccountingMethodWhenEmployee(item);
                predicate = predicate.And(x => x.ACCOUNTINGMETHODCODE == code);
            }
            if (filters.ContainsKey("accountingCreateDate") && filters["accountingCreateDate"].Count == 2)
            {
                var startDate = filters["accountingCreateDate"][0].ToDateTime().Date;
                var endDate = filters["accountingCreateDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.CREATEDATE >= startDate && x.CREATEDATE <= endDate);
            }
            if (filters.ContainsKey("retirementEligibilityDate") && filters["retirementEligibilityDate"].Count == 2)
            {
                var startDate = filters["retirementEligibilityDate"][0].ToDateTime().Date;
                var endDate = filters["retirementEligibilityDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.RETELIGIBILITYDATE >= startDate && x.RETELIGIBILITYDATE <= endDate);
            }
            if (filters.ContainsKey("systemEntryDate") && filters["systemEntryDate"].Count == 2)
            {
                var startDate = filters["systemEntryDate"][0].ToDateTime().Date;
                var endDate = filters["systemEntryDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.SYSENTRYDATE >= startDate && x.SYSENTRYDATE <= endDate);
            }
            if (filters.ContainsKey("grantActionSetup") && filters["grantActionSetup"].Count > 0)
            {
                var searchItem = filters["grantActionSetup"].FirstOrDefault();
                var item = searchItem.GetValueFromDescription<GrantActionSetup>();
                var code = planTrans.TranslateGrantActionSetup(item);
                predicate = predicate.And(x => x.GRANTACTIONSETUPCODE == code);
            }
            if (filters.ContainsKey("grantPackageCode") && filters["grantPackageCode"].Count > 0)
            {
                var searchItem = (filters["grantPackageCode"] as List<string>).Select(x => x.Trim().ToUpper()).ToList();
                var packageCodes =
                    context.BS__LOOKUP_VALUES.Where(y => searchItem.Contains(y.VALUE.Trim().ToUpper()) && y.COMPANYID == companyId)
                        .Select(y => y.LOOKUPID)
                        .ToList();
                var comparisonCodes = packageCodes.Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => comparisonCodes.Contains(x.GRANTPACKAGECODEID ?? 0));
            }
            if (filters.ContainsKey("grantActionStatus") && filters["grantActionStatus"].Count > 0)
            {
                var searchItem = filters["grantActionStatus"].FirstOrDefault();
                var item = searchItem.GetValueFromDescription<GrantActionStatus>();
                var code = awardTrans.TranslateGrantActionStatus(item);
                predicate = predicate.And(x => x.GRANTACTIONSTATUSCODE == code);

            }
            if (filters.ContainsKey("specialInstructions") && filters["specialInstructions"].Count > 0)
            {
                var searchItem = filters["specialInstructions"].FirstOrDefault();
                var item = searchItem.GetValueFromDescription<SpecialInstructions>();
                var code = awardTrans.TranslateSpecialInstructions(item);
                predicate = predicate.And(x => x.SPECIALINSTRUCTIONSCODE == code);
            }
            if (filters.ContainsKey("expenseStartType") && filters["expenseStartType"].Count > 0)
            {
                var searchItem = filters["expenseStartType"].FirstOrDefault();
                var item = searchItem.GetValueFromDescription<ExpenseStartType>();
                var code = planTrans.TranslateExpenseStartType(item);
                predicate = predicate.And(x => x.EXPENSINGSTARTDATEFLAG == code);
            }
            if (filters.ContainsKey("vestingStartDate") && filters["vestingStartDate"].Count == 2)
            {
                var startDate = filters["vestingStartDate"][0].ToDateTime().Date;
                var endDate = filters["vestingStartDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.VESTINGSTARTDATE >= startDate && x.VESTINGSTARTDATE <= endDate);
            }
            if (filters.ContainsKey("awardSuspensionType"))
            {
                // not for grants
                predicate = predicate.And(x => 1 == 2);//Do Not include options when looking for RS Awards 
            }
            if (filters.ContainsKey("suspenseEffectiveDate"))
            {
                // not for grants
                predicate = predicate.And(x => 1 == 2);//Do Not include options when looking for RS Awards
            }
            if (filters.ContainsKey("suspenseReleaseDate"))
            {
                // not for grants
                predicate = predicate.And(x => 1 == 2);//Do Not include options when looking for RS Awards
            }
            if (filters.ContainsKey("optionExpirationDate") && filters["optionExpirationDate"].Count == 2)
            {
                var startDate = filters["optionExpirationDate"][0].ToDateTime().Date;
                var endDate = filters["optionExpirationDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.EXPIRATIONDATE >= startDate && x.EXPIRATIONDATE <= endDate);
            }
            if (filters.ContainsKey("exerciseExpirationDate") && filters["exerciseExpirationDate"].Count == 2)
            {
                var startDate = filters["exerciseExpirationDate"][0].ToDateTime().Date;
                var endDate = filters["exerciseExpirationDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.SHARESEXPIREDDATE >= startDate && x.SHARESEXPIREDDATE <= endDate);
            }
            if (filters.ContainsKey("fmvAtGrant") && filters["fmvAtGrant"].Count > 0)
            {
                var searchItem = filters["fmvAtGrant"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.MARKETPRICEATAWARD == searchItem);
            }
            if (filters.ContainsKey("marketPrice") && filters["marketPrice"].Count > 0)
            {
                var searchItem = filters["marketPrice"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.MARKETPRICEATAWARD == searchItem);
            }
            if (filters.ContainsKey("planProvisionOverride.allowEarlyExercise") && filters["planProvisionOverride.allowEarlyExercise"].Count > 0)
            {
                var searchItem = filters["planProvisionOverride.allowEarlyExercise"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                predicate = predicate.And(x => x.ALLOWEARLYEXERCISE == searchItem);
            }
            if (filters.ContainsKey("planProvisionOverride.requireExerciseApproval") && filters["planProvisionOverride.requireExerciseApproval"].Count > 0)
            {
                var searchItem = filters["planProvisionOverride.requireExerciseApproval"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                predicate = predicate.And(x => x.REQUIREEXERCISEAPPROVAL == searchItem);
            }
            if (filters.ContainsKey("releaseDateAfterDeferral"))
            {
                // not for grants
                predicate = predicate.And(x => 1 == 2);//Do Not include options when looking for RS Awards
            }
            if (filters.ContainsKey("releaseAtTermination"))
            {
                // not for grants
                predicate = predicate.And(x => 1 == 2);//Do Not include options when looking for RS Awards
            }
            if (filters.ContainsKey("opted83bElection"))
            {
                // not for grants
                predicate = predicate.And(x => 1 == 2);//Do Not include options when looking for RS Awards
            }
            if (filters.ContainsKey("filingDate83b"))
            {
                // not for grants
                predicate = predicate.And(x => 1 == 2);//Do Not include options when looking for RS Awards
            }
            if (filters.ContainsKey("performanceTreatmentType") && filters["performanceTreatmentType"].Count > 0)
            {
                var awardTranslator = new AwardEnumTranslator();
                var searchItem = awardTranslator.TranslatePerformanceTreatmentType(filters["performanceTreatmentType"].FirstOrDefault());
                predicate = predicate.And(x => x.PERFTREATMENTTYPEID == searchItem);
            }
            if (filters.ContainsKey("minimumPerformanceFactor") && filters["minimumPerformanceFactor"].Count > 0)
            {
                var searchItem = filters["minimumPerformanceFactor"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.EMS_RS_AWARD_BANKING.Min(y => (decimal?)y.MINPERFFACTOR) == searchItem);
            }
            if (filters.ContainsKey("maximumPerformanceFactor") && filters["maximumPerformanceFactor"].Count > 0)
            {
                var searchItem = filters["maximumPerformanceFactor"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.EMS_RS_AWARD_BANKING.Max(y => (decimal?)y.MAXPERFFACTOR) == searchItem);
            }
            if (filters.ContainsKey("performanceSchedule") && filters["performanceSchedule"].Count > 0)
            {
                var searchItem = filters["performanceSchedule"].FirstOrDefault();
                predicate = predicate.And(x => context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.SCHEDULENAME) == searchItem);
            }
            if (filters.ContainsKey("targetSharesGranted") && filters["targetSharesGranted"].Count > 0)
            {
                var searchItem = filters["targetSharesGranted"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.SHARESGRANTED == searchItem);
            }
            if (filters.ContainsKey("incrementalShares") && filters["incrementalShares"].Count > 0)
            {
                var searchItem = filters["incrementalShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_PERF_INCREMENTAL_SHARES(companyId, x.GRANTID, "O", asOfDate) == searchItem);
            }
            ApplyActualSharesEarnedFilter(filters, ref predicate, companyId, asOfDate);
            if (filters.ContainsKey("sharesVested") && filters["sharesVested"].Count > 0)
            {
                var searchItem = filters["sharesVested"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_GET_SHARES_VESTED(x.GRANTID, "O", asOfDate, "Y", "N", "Y") == searchItem);
            }
            if (filters.ContainsKey("sharesWithheldForTaxes"))
            {
                // seems like a dead field
            }
            if (filters.ContainsKey("finalPerformanceFactor"))
            {
                // not for grants
            }
            if (filters.ContainsKey("vestingTemplateName"))
            {
                var searchItem = filters["vestingTemplateName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => context.BS__EMS_VESTING_TEMPLATES.Where(y => y.VESTINGTEMPLATEID == x.VESTINGTEMPLATEID).Select(y => y.VESTINGTEMPLATENAME.ToLower()).Any(y => y.Contains(searchItem)));
            }

            return predicate;
        }
        [Trace]
        private IQueryable<AwardAndOption> GetStockOptionEntities(Expression<Func<BS__EMS_OPTION_GRANT, bool>> predicate, DateTime asOfDate)
        {
            var grantPriceInputSelector = GrantDal.GrantPriceInputSelector();
            var grantPriceInputCurrencySelector = GrantDal.GrantPriceInputCurrencySelector();
            var badExerCodes = new[] { "M", "P", "C" };
            var entities =
                context.BS__EMS_OPTION_GRANTS.AsExpandable().Where(predicate).Select(x => new AwardAndOption()
                {
                    Id = (int)x.GRANTID,
                    AwardType = x.OPTIONTYPECODE,
                    GrantStatus = x.STATUS,
                    AwardNumber = x.GRANTNUMBER,
                    EquityHolder = new EquityHolder()
                    {
                        Id = (int)x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                        FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                        MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                        LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                        OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                        EquityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                        NickName = x.EMS_EQUITYHOLDER.NICKNAME,
                        EmailAddress = x.EMS_EQUITYHOLDER.EMAILADDRESS,
                        ReferenceField = x.EMS_EQUITYHOLDER.REFERENCEFIELD,
                        RetirementEligibilityDate = x.EMS_EQUITYHOLDER.RETELIGIBILITYDATE,
                        DateOfBirth = x.EMS_EQUITYHOLDER.DATEOFBIRTH,
                        TransferAgentAccountNumber = x.EMS_EQUITYHOLDER.TRANSFERAGENTACCOUNTNUMBER,
                        Comments = x.EMS_EQUITYHOLDER.PARTICIPANTCOMMENT,
                    },
                    CompanyId = x.COMPANYID,
                    PlanId = x.STOCKOPTIONPLANID,
                    ExpenseStartType = x.EXPENSINGSTARTDATEFLAG,
                    PerfAwardTypeCode = null,
                    PerfTreatmentTypeId = x.PERFTREATMENTTYPEID,
                    PerfScheduleId = x.PERFSCHEDULEID,
                    PlanName = x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME,
                    VestingScheduleId = x.VESTINGSCHEDULEID,
                    VestingTemplateId = x.VESTINGTEMPLATEID,
                    VestingTemplateName = context.BS__EMS_VESTING_TEMPLATES.Where(y => y.VESTINGTEMPLATEID == x.VESTINGTEMPLATEID)
                                                                           .Select(y => y.VESTINGTEMPLATENAME).FirstOrDefault(),
                    AwardComment = x.GRANTCOMMENT,
                    EmployeeAwardAccountingMethod = x.ACCOUNTINGMETHODCODE,
                    AccountingCreateDate = x.CREATEDATE,
                    RetirementEligibilityDate = x.RETELIGIBILITYDATE,
                    SystemEntryDate = x.SYSENTRYDATE.Value,
                    GrantActionSetup = x.GRANTACTIONSETUPCODE,
                    GrantActionStatus = x.GRANTACTIONSTATUSCODE,
                    GrantActionDate = x.GRANTACTIONACCEPTBYDATE,
                    GrantPackageCode = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.GRANTPACKAGECODEID).Max(y => y.VALUE),
                    SpecialInstructions = x.SPECIALINSTRUCTIONSCODE,
                    GrantDate = x.GRANTDATE.Value,
                    VestingStartDate = x.VESTINGSTARTDATE.Value,
                    VestingStopDate = x.VESTINGSTOPDATE,
                    SuspenseEffectiveDate = null,
                    SuspenseReleaseDate = null,
                    LinkedCancelledGrantId = x.CANCELLEDAWARDID,
                    LinkedReGrantId = x.REGRANTAWARDID,
                    ShareBalance = OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate),
                    CancelledShares = OracleFunctions.F_WRAP_OPTION_SHARES_CANCELLED(x.GRANTID, asOfDate, "ALL"),
                    VisibleToParticipant = x.SHOWPENDINGONPARTICIPANTPORTAL == "Y",
                    AutoGenerated = false,
                    GrantPrice = x.GRANTPRICE,
                    GrantPriceInput = grantPriceInputSelector.Invoke(x),
                    GrantPriceInputCurrency = grantPriceInputCurrencySelector.Invoke(x),
                    StockExchangeCurrency = x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY,
                    SharesGranted = x.SHARESGRANTED.Value,
                    TransferOut = context.EMS_GRANT_TRANSFERS
                       .Where(t => t.PARENTOPTIONID == x.GRANTID)
                       .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0,

                    TransferIn = context.EMS_GRANT_TRANSFERS
                        .Where(t => t.OPTIONID == x.GRANTID)
                        .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0,
                    MarketPriceAtAward = OracleFunctions.F_WRAP_GET_MARKET_PRICE(
                        x.GRANTDATE.Value,
                        x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANID,
                        "LASTKNOWNGOOD",
                        0),
                    SharesVested = OracleFunctions.F_EMS_GET_SHARES_VESTED(x.GRANTID, "O", asOfDate, "Y", "N", "Y"),
                    ExercisedShares = (decimal?)
                        x.BS__EMS_STOCK_OPTION_EXERCISE.Where(y => !badExerCodes.Contains(y.STATUS) && y.TRANSCODE == "EXER" && y.EXERCISEDATE <= asOfDate).Sum(y => y.SHARESEXERCISED),
                    SharesReleased = null,
                    ExercisableShares = OracleFunctions.F_EMS_GET_EXERCISABLE_SHARES(x.GRANTID, asOfDate, "Y"),
                    OptionExpirationDate = x.EXPIRATIONDATE,
                    ExerciseExpirationDate = x.SHARESEXPIREDDATE,
                    FmvAtGrant = null,
                    MarketPrice = null,
                    SupportsEarlyExercise = x.ALLOWEARLYEXERCISE == "Y",
                    ExerciseRequiresApproval = x.REQUIREEXERCISEAPPROVAL == "Y",
                    ReleaseDateAfterDeferral = null,
                    ReleaseAtTermination = false,
                    Opted83bElection = false,
                    FillingDate83b = null,
                    MinimumPerformanceFactor = (decimal?)context.EMS_PERF_SEGMENT_METRICS.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID.Value)
                    .Max(y => y.MINPERFFACTOR),
                    MaximumPerformanceFactor = (decimal?)context.EMS_PERF_SEGMENT_METRICS.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID.Value)
                    .Min(y => y.MAXPERFFACTOR),
                    PerformanceSchedule = x.PERFSCHEDULEID.HasValue
                    ? context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID)
                        .Max(y => y.SCHEDULENAME)
                    : "",
                    TargetSharesGranted = x.SHARESGRANTED ?? 0,
                    IncrementalShares = (decimal?)OracleFunctions.F_EMS_PERF_INCREMENTAL_SHARES(x.COMPANYID.Value, x.GRANTID, "O", asOfDate),
                    ActualSharesEarned = null,
                    Prefix = x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRPREFIXLOCATION.Equals("P") ? x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRPREFIX ?? "" : context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Where(a => a.STOCKOPTIONPLANID == x.STOCKOPTIONPLANID && a.OPTIONTYPECODE == x.OPTIONTYPECODE).Max(a => a.GRANTNBRPREFIX) ?? "",
                    Suffix = x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRSUFFIXLOCATION.Equals("P") ? x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRSUFFIX ?? "" : context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Where(a => a.STOCKOPTIONPLANID == x.STOCKOPTIONPLANID && a.OPTIONTYPECODE == x.OPTIONTYPECODE).Max(a => a.GRANTNBRSUFFIX) ?? "",
                    OriginalSharesGranted = x.ORIGINALSHARESGRANTED,
                    PiuDistributionMethod = null,
                    PiuSharesRespurchased = null,
                    HasLongSharesLots = (
                        from soe in x.BS__EMS_STOCK_OPTION_EXERCISE
                        join lot in context.EMS_LONG_SHARES_LOTS on soe.EXERCISEID equals lot.EXERCISEID
                        select lot.LOTID
                    ).Any(),
                    RelatedISOSplitGrantPresent = context.BS__EMS_OPTION_GRANTS.Any(
                        s => x.OPTIONTYPECODE == "I"
                          && x.SHARESGRANTED != x.ORIGINALSHARESGRANTED
                          && s.GRANTNUMBER == x.GRANTNUMBER + "N"
                          && s.COMPANYID == x.COMPANYID),
                    ISO422ID = x.ISO422ID,
                    TransferData = context.EMS_GRANT_TRANSFERS.Where(y => y.OPTIONID == x.GRANTID).Select(y => new TransferData
                    {
                        TransferId = y.TRANSFERID,
                        TransactionId = y.TRANSACTIONID,
                        CancellationTranNumber = y.CANCELLATIONTRANNUMBER,
                        ParentOptionId = y.PARENTOPTIONID
                    }).FirstOrDefault()
                });
            return entities;
        }

        [Trace]
        private IQueryable<AwardAndOption> GetRestrictedAwardEntities(Expression<Func<EMS_RS_AWARD, bool>> predicate, DateTime asOfDate)
        {
            var entities = context.EMS_RS_AWARDS.AsExpandable().Where(predicate).Select(x => new AwardAndOption()
            {
                Id = (int)x.RSAWARDID,
                AwardType = x.RESTRICTEDSTOCKTYPECODE,
                GrantStatus = x.STATUS,
                AwardNumber = x.AWARDNUMBER,
                EquityHolder = new EquityHolder()
                {
                    Id = (int)x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                    FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    NickName = x.EMS_EQUITYHOLDER.NICKNAME,
                    EmailAddress = x.EMS_EQUITYHOLDER.EMAILADDRESS,
                    ReferenceField = x.EMS_EQUITYHOLDER.REFERENCEFIELD,
                    RetirementEligibilityDate = x.EMS_EQUITYHOLDER.RETELIGIBILITYDATE,
                    DateOfBirth = x.EMS_EQUITYHOLDER.DATEOFBIRTH,
                    TransferAgentAccountNumber = x.EMS_EQUITYHOLDER.TRANSFERAGENTACCOUNTNUMBER,
                    Comments = x.EMS_EQUITYHOLDER.PARTICIPANTCOMMENT,
                },
                CompanyId = x.COMPANYID,
                PlanId = x.STOCKOPTIONPLANID,
                ExpenseStartType = x.EXPENSINGSTARTDATEFLAG,
                PerfAwardTypeCode = x.PERFAWARDTYPEID,
                PerfTreatmentTypeId = x.PERFTREATMENTTYPEID,
                PlanName = x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME,
                VestingScheduleId = x.VESTINGSCHEDULEID,
                VestingTemplateId = x.VESTINGTEMPLATEID,
                VestingTemplateName = context.BS__EMS_VESTING_TEMPLATES.Where(y => y.VESTINGTEMPLATEID == x.VESTINGTEMPLATEID)
                                                                           .Select(y => y.VESTINGTEMPLATENAME).FirstOrDefault(),
                AwardComment = x.AWARDCOMMENT,
                EmployeeAwardAccountingMethod = x.ACCOUNTINGMETHODCODE,
                AccountingCreateDate = x.CREATEDATE,
                RetirementEligibilityDate = x.RETELIGIBILITYDATE,
                SystemEntryDate = x.SYSENTRYDATE.Value,
                GrantActionSetup = x.GRANTACTIONSETUPCODE,
                GrantActionStatus = x.GRANTACTIONSTATUSCODE,
                GrantActionDate = x.GRANTACTIONACCEPTBYDATE,
                GrantPackageCode =
                    context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.GRANTPACKAGECODEID).Max(y => y.VALUE),
                SpecialInstructions = x.SPECIALINSTRUCTIONSCODE,
                GrantDate = x.AWARDDATE.Value,
                VestingStartDate = x.VESTINGSTARTDATE.Value,
                VestingStopDate = x.VESTINGSTOPDATE,
                SuspenseEffectiveDate = null,
                SuspenseReleaseDate = null,
                LinkedCancelledGrantId = x.CANCELLEDAWARDID,
                LinkedReGrantId = x.REGRANTAWARDID,
                PerfScheduleId = x.PERFSCHEDULEID,
                //ShareBalance = OracleFunctions.F_EMS_RS_SHARE_BALANCE(x.RSAWARDID, asOfDate, "N", "N"),
                ShareBalance = OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.RSAWARDID, asOfDate),
                CancelledShares = OracleFunctions.F_EMS_RS_GET_SHARES_FORF(x.RSAWARDID, x.AWARDDATE.Value, asOfDate),
                VisibleToParticipant = x.SHOWPENDINGONPARTICIPANTPORTAL == "Y",
                AutoGenerated =
                    context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID)
                        .Max(y => y.AUTOGENERATED) == "Y",
                GrantPrice = x.RESTRICTEDSTOCKTYPECODE == "PIU" ? x.GRANTPRICE : null,
                GrantPriceInput = default,
                GrantPriceInputCurrency = default,
                StockExchangeCurrency = x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY,
                SharesGranted = x.SHARESORUNITSISSUED,
                TransferOut = context.EMS_GRANT_TRANSFERS
                       .Where(t => t.PARENTAWARDID == x.RSAWARDID)
                       .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0,

                TransferIn = context.EMS_GRANT_TRANSFERS
                        .Where(t => t.AWARDID == x.RSAWARDID)
                        .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0,
                MarketPriceAtAward = x.MARKETPRICEATAWARD,
                //SharesVested = (decimal?)OracleFunctions.F_EMS_GET_SHARES_VESTED(x.RSAWARDID, "R", asOfDate, "Y", "N", "Y"),
                SharesVested = (decimal?)OracleFunctions.F_EMS_RS_SHARES_VESTED(x.RSAWARDID, asOfDate),
                ExercisedShares = null,
                SharesReleased = OracleFunctions.F_EMS_RS_DIV_EQ_TOTAL_VESTED(x.RSAWARDID, asOfDate),
                ExercisableShares = null,
                OptionExpirationDate = null,
                ExerciseExpirationDate = null,
                FmvAtGrant = null,
                MarketPrice = null,
                SupportsEarlyExercise = false,
                ExerciseRequiresApproval = false,
                ReleaseDateAfterDeferral = x.RELEASEDATE,
                ReleaseAtTermination = x.RELEASEATTERMINATIONFLAG == "Y",
                Opted83bElection = x.TAKE83BELECTION == "Y",
                FillingDate83b = x.ELECTION83BFILINGDATE,
                MinimumPerformanceFactor = x.MINIMUMPOSSIBLEMULTIPLIER,
                MaximumPerformanceFactor = x.MAXIMUMPOSSIBLEMULTIPLIER,
                PerformanceSchedule = x.PERFSCHEDULEID.HasValue
                    ? context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID)
                        .Max(y => y.SCHEDULENAME)
                    : "",
                TargetSharesGranted = x.SHARESORUNITSISSUED ?? 0,
                IncrementalShares = (decimal?)OracleFunctions.F_EMS_PERF_INCREMENTAL_SHARES(x.COMPANYID.Value, x.RSAWARDID, "R", asOfDate),
                ActualSharesEarned = null,
                Prefix = x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRPREFIXLOCATION.Equals("P") ? x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRPREFIX ?? "" : context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Where(a => a.STOCKOPTIONPLANID == x.STOCKOPTIONPLANID && a.OPTIONTYPECODE == x.RESTRICTEDSTOCKTYPECODE).Max(a => a.GRANTNBRPREFIX) ?? "",
                Suffix = x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRSUFFIXLOCATION.Equals("P") ? x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRSUFFIX ?? "" : context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Where(a => a.STOCKOPTIONPLANID == x.STOCKOPTIONPLANID && a.OPTIONTYPECODE == x.RESTRICTEDSTOCKTYPECODE).Max(a => a.GRANTNBRSUFFIX) ?? "",
                OriginalSharesGranted = null,
                PiuDistributionMethod = x.PIUDISTRIBUTIONMETHOD,
                PiuSharesRespurchased = x.RESTRICTEDSTOCKTYPECODE == "PIU" ? OracleFunctions.F_EMS_PIU_SHARES_REPURCHASED(x.RSAWARDID, asOfDate) : (decimal?)null,
                HasLongSharesLots = (
                    from award in context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                    join taxableEvent in context.EMS_RS_TAXABLE_EVENTS on award.RSAWARDID equals taxableEvent.RSAWARDID
                    join lot in context.EMS_LONG_SHARES_LOTS on taxableEvent.RSTAXABLEEVENTID equals lot.RSTAXABLEEVENTID
                    select award.RSAWARDID
                ).Any(id => id == x.RSAWARDID),
                RelatedISOSplitGrantPresent = false,
                TransferData = context.EMS_GRANT_TRANSFERS.Where(y => y.AWARDID == x.RSAWARDID).Select(y => new TransferData
                {
                    TransferId = y.TRANSFERID,
                    TransactionId = y.TRANSACTIONID,
                    CancellationTranNumber = y.CANCELLATIONTRANNUMBER,
                    ParentAwardId = y.PARENTAWARDID
                }).FirstOrDefault()
            });
            return entities;
        }

        [Trace]
        private Expression<Func<AwardAndOption, object>> GetSortExpression(string sortCol)
        {
            switch (sortCol)
            {
                case "equityHolder.equityHolderCode":
                    return x => new { x.EquityHolder.EquityHolderCode };
                case "equityHolder.displayName":
                    return x => new { x.EquityHolder.LastName };
                case "awardNumber":
                    return x => new { x.AwardNumber };
                case "awardType":
                    return x => new { x.AwardType };
                case "grantDate":
                    return x => new { x.GrantDate };
                case "grantPrice":
                    return x => new { x.GrantPrice };
                case "grantPriceInput.value":
                    return x => new { x.GrantPriceInput };
                case "grantStatus":
                    return x => new { x.GrantStatus };
                case "marketPriceAtAward":
                    return x => new { x.MarketPriceAtAward };
                case "sharesGranted":
                    return x => new { x.SharesGranted };
                case "planName":
                    return x => new { x.PlanName };
                case "sharesScheduledToVest":
                    return x => new { x.SharesScheduledToVest };
                case "exercisedShares":
                    return x => new { x.ExercisedShares };
                case "sharesReleased":
                    return x => new { x.SharesReleased };
                case "cancelledShares":
                    return x => new { x.CancelledShares };
                case "shareBalance":
                    return x => new { x.ShareBalance };
                case "transferIn":
                    return x => new { x.TransferIn };
                case "transferOut":
                    return x => new { x.TransferOut };
                case "exercisableShares":
                    return x => new { x.ExercisableShares };
                case "employeeAwardAccountingMethod":
                    return x => new { x.EmployeeAwardAccountingMethod };
                case "accountingCreateDate":
                    return x => new { x.AccountingCreateDate };
                case "retirementEligibilityDate":
                    return x => new { x.RetirementEligibilityDate };
                case "systemEntryDate":
                    return x => new { x.SystemEntryDate };
                case "grantActionSetup":
                    return x => new { x.GrantActionSetup };
                case "grantPackageCode":
                    return x => new { x.GrantPackageCode };
                case "grantActionStatus":
                    return x => new { x.GrantActionStatus };
                case "specialInstructions":
                    return x => new { x.SpecialInstructions };
                case "expenseStartType":
                    return x => new { x.ExpenseStartType };
                case "vestingStartDate":
                    return x => new { x.VestingStartDate };
                case "optionExpirationDate":
                    return x => new { x.OptionExpirationDate };
                case "fmvAtGrant":
                    return x => new { x.FmvAtGrant };
                case "marketPrice":
                    return x => new { x.MarketPrice };
                case "supportsEarlyExercise":
                    return x => new { x.SupportsEarlyExercise };
                case "exerciseRequiresApproval":
                    return x => new { x.ExerciseRequiresApproval };
                case "releaseDateAfterDeferral":
                    return x => new { x.ReleaseDateAfterDeferral };
                case "releaseAtTermination":
                    return x => new { x.ReleaseAtTermination };
                case "opted83bElection":
                    return x => new { x.Opted83bElection };
                case "filingDate83b":
                    return x => new { x.FillingDate83b };
                case "performanceType":
                    return x => new { x.PerfAwardTypeCode };
                case "minimumPerformanceFactor":
                    return x => new { x.MinimumPerformanceFactor };
                case "maximumPerformanceFactor":
                    return x => new { x.MaximumPerformanceFactor };
                case "performanceSchedule":
                    return x => new { x.PerformanceSchedule };
                case "targetSharesGranted":
                    return x => new { x.TargetSharesGranted };
                case "incrementalShares":
                    return x => new { x.IncrementalShares };
                case "actualSharesEarned":
                    return x => new { x.ActualSharesEarned };
                case "companyId":
                    return x => new { x.CompanyId };
                case "prefix":
                    return x => new { x.Prefix };
                case "suffix":
                    return x => new { x.Suffix };
                case "vestingTemplateName":
                    return x => new { x.VestingTemplateName };
                default:
                    return x => new { x.Id }; // Default case if no match
            }
        }


        [Trace]
        private string ParseAwardAndOptionsSortColumn(string sortCol)
        {
            // translate JS column defs to EF anon projection sort keys
            var sortColumnMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { "equityHolder.displayName", "EquityHolder.LastName" },
        { "equityHolder.equityHolderCode", "EquityHolder.EquityHolderCode" },
        { "awardNumber", "AwardNumber" },
        { "awardType", "AwardType" },
        { "grantDate", "GrantDate" },
        { "grantPrice", "GrantPrice" },
        { "grantPriceInput.value", "GrantPriceInput" },
        { "grantStatus", "GrantStatus" },
        { "marketPriceAtAward", "Id" },
        { "sharesGranted", "SharesGranted" },
        { "planName", "PlanName" },
        { "sharesScheduledToVest", "Id" },
        { "exercisedShares", "ExercisedShares" },
        { "sharesReleased", "Id" },
        { "cancelledShares", "CancelledShares" },
        { "unvestedShares", "Id" },
        { "shareBalance", "ShareBalance" },
        { "exercisableShares", "ExercisableShares" },
        { "employeeAwardAccountingMethod", "AccountingMethodCode" },
        { "accountingCreateDate", "CreateDate" },
        { "retirementEligibilityDate", "RetireEligDate" },
        { "systemEntryDate", "SysEntryDate" },
        { "grantActionSetup", "GrantSetupCode" },
        { "grantPackageCode", "GrantPackageCode" },
        { "grantActionStatus", "GrantActionStatusCode" },
        { "specialInstructions", "SpecialInstructionsCode" },
        { "expenseStartType", "ExpenseStartDateFlag" },
        { "vestingStartDate", "VestingStartDate" },
        { "awardSuspensionType", "Id" },
        { "suspenseEffectiveDate", "Id" },
        { "suspenseReleaseDate", "Id" },
        { "optionExpirationDate", "ExpirationDate" },
        { "fmvAtGrant", "Id" },
        { "marketPrice", "Id" },
        { "supportsEarlyExercise", "AllowEarlyExercise" },
        { "exerciseRequiresApproval", "RequireExerApproval" },
        { "releaseDateAfterDeferral", "Id" },
        { "releaseAtTermination", "Id" },
        { "opted83bElection", "Id" },
        { "filingDate83b", "Id" },
        { "performanceType", "Id" },
        { "minimumPerformanceFactor", "MinPerfFactor" },
        { "maximumPerformanceFactor", "MaxPerfFactor" },
        { "performanceSchedule", "PerfSchedule" },
        { "targetSharesGranted", "SharesGranted" },
        { "incrementalShares", "IncShares" },
        { "actualSharesEarned", "Id" },
        { "sharesWithheldForTaxes", "Id" },
        { "finalPerformanceFactor", "Id" },
        { "vestingTemplateName", "VestingTemplateName" },
        { "exerciseExpirationDate", "ExerciseExpirationDate" }
    };
            // Use the dictionary to find the mapping; return "Id" if not found
            return sortColumnMap.TryGetValue(sortCol, out var mappedValue) ? mappedValue : "Id";

        }
        [Trace]
        private bool IsLongSharesEnabled(int companyId)
        {
            var features = context.EMS_FEATURES
                .AsNoTracking()
                .SelectMany(f => f.EMS_FEATURE_PARTNER)
                .SelectMany(fp => fp.EMS_FEATURE_PARTNER_ISSUER)
                .Where(fpi => fpi.COMPANYID == companyId)
                .Join(
                    context.EMS_COMPANY_EXTENDED.Where(ce => ce.COMPANYID == companyId),
                    fpi => fpi.COMPANYID,
                    ce => ce.COMPANYID,
                    (fpi, ce) => new
                    {
                        fpi.EMS_FEATURE_PARTNER.EMS_FEATURE.FEATURECODE,
                        PartnerEnabled = fpi.EMS_FEATURE_PARTNER.ENABLED,
                        IssuerEnabled = fpi.ENABLED,
                        ce.PPT_PRT_SHOWLONGSHARES
                    })
                .ToList();

            return features.Any(f => "Y".Equals(f.PartnerEnabled, StringComparison.OrdinalIgnoreCase) &&
                                     "Y".Equals(f.IssuerEnabled, StringComparison.OrdinalIgnoreCase) &&
                                     "Y".Equals(f.PPT_PRT_SHOWLONGSHARES, StringComparison.OrdinalIgnoreCase) &&
                                     f.FEATURECODE.Equals("longshares", StringComparison.OrdinalIgnoreCase));
        }

        [Trace]
        public async Task<ISaveResult> CreateServiceOverridesAsync(IList<ServicePeriod> servicePeriodOverride, int userId, int companyId)
        {

            if (servicePeriodOverride == null) return ResultErrorFactory.GetErrorResult(InvalidServicePeriodOverrides);

            var optionIds = servicePeriodOverride.Where(sp => sp.OptionId != null).Select(sp => sp.OptionId).ToList();
            var awardIds = servicePeriodOverride.Where(sp => sp.AwardId != null).Select(sp => sp.AwardId).ToList();
            var asOfDates = servicePeriodOverride.Select(sp => sp.AsOfDate).ToList();
            var grantIds = optionIds.Concat(awardIds);

            var options = await context.BS__EMS_OPTION_GRANTS.Where(g => optionIds.Contains((long)g.GRANTID) && g.COMPANYID == companyId).ToListAsync();
            var awards = await context.EMS_RS_AWARDS.Where(g => awardIds.Contains((long)g.RSAWARDID) && g.COMPANYID == companyId).ToListAsync();

            var existingServicePeriodOverrides = await context.EMS_SERVICE_PERIOD_OVERRIDES.Where(s => grantIds.Contains((long)s.AWARDID)
                                                                                        && asOfDates.Contains(s.ASOFDATE)).ToListAsync();

            foreach (var sp in servicePeriodOverride)
            {
                var grantId = (sp.AwardId ?? sp.OptionId);
                var awardType = sp.AwardId != null ? AWARDTYPE_RESTRICTION : AWARDTYPE_OPTION;
                var equityHolderId = awardType == AWARDTYPE_OPTION ? options.Where(g => g.GRANTID == grantId).FirstOrDefault()?.EQUITYHOLDERID : awards.Where(g => g.RSAWARDID == grantId).FirstOrDefault()?.EQUITYHOLDERID;


                if (equityHolderId != null)
                {

                    var servicePeriod = existingServicePeriodOverrides.Where(s => s.AWARDID == grantId
                                                                                    && s.ASOFDATE == sp.AsOfDate
                                                                                    && s.AWARDTYPE == awardType
                                                                                    && s.EQUITYHOLDERID == equityHolderId).FirstOrDefault();
                    await ProcessServicePeriodOverride(equityHolderId, grantId, awardType, sp, servicePeriod, userId);

                }
            }

            var result = new SaveResult();
            result.RecordsChanged += await context.SaveChangesAsync();
            return result;

        }

        [Trace]
        private async Task ProcessServicePeriodOverride(decimal? equityHolderId, long? grantId, string awardType, ServicePeriod sp, EMS_SERVICE_PERIOD_OVERRIDE servicePeriod, int userId)
        {
            if (servicePeriod == null)
            {
                var overrideId = (await context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_SVC_PERIOD_OVERRIDE.NEXTVAL FROM DUAL").FirstOrDefaultAsync()).ToInt();
                EMS_SERVICE_PERIOD_OVERRIDE entity = new EMS_SERVICE_PERIOD_OVERRIDE
                {
                    SERVICEPERIODOVERRIDEID = overrideId,
                    EQUITYHOLDERID = equityHolderId,
                    AWARDID = grantId,
                    AWARDTYPE = awardType,
                    SERVICEPERIODBEGINDATE = sp.BeginDate,
                    SERVICEPERIODENDDATE = sp.EndDate,
                    LASTMODDATETIME = System.DateTime.Now,
                    LASTMODUSERID = userId,
                    SOURCE_FLAG = "O",
                    ASOFDATE = sp.AsOfDate ?? System.DateTime.Now.Date,
                    RECOGNIZEUNAMTEXP = sp.UnamortizedExpense
                };
                context.EMS_SERVICE_PERIOD_OVERRIDES.Add(entity);
            }
            else
            {
                servicePeriod.SERVICEPERIODBEGINDATE = sp.BeginDate;
                servicePeriod.SERVICEPERIODENDDATE = sp.EndDate;
                servicePeriod.LASTMODDATETIME = System.DateTime.Now;
                servicePeriod.LASTMODUSERID = userId;
                servicePeriod.RECOGNIZEUNAMTEXP = sp.UnamortizedExpense;
            }
        }

    }
}
