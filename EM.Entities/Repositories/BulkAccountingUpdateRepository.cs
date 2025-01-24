using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Plans.Enums;
using EM.Entities.Awards;
using EM.Entities.DataAccess;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using LinqKit;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using EM.Entities.Lookups;
using Z.EntityFramework.Plus;
using System.Threading.Tasks;
using EM.BusinessLogic.BulkAccountingUpdate;
using Superpower.Model;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with Bulk Accounting Updates DB operations
    /// </summary>
    public class BulkAccountingUpdateRepository : SessionInfoRepository, IBulkAccountingUpdateRepository
    {
        private readonly IFeatureRepository _featureRepository;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;

        public BulkAccountingUpdateRepository(IOracleContext databaseContext, IFeatureRepository featureRepository, IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository) : base(databaseContext)
        {

            _featureRepository = featureRepository;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
        }
        /// <inheritdoc cref="IBulkAccountingUpdateRepository.CountAllRestrictedAwards"/>
        [Trace]
        public int CountAllRestrictedAwards(int userId, int companyId, Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            var restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);

            if (filters != null)
            {
                var filterPredicate = BuildAwardFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            var count = context.EMS_RS_AWARDS.AsExpandable().Where(predicate).Count();
            return count;
        }
        /// <inheritdoc cref="IBulkAccountingUpdateRepository.CountAllOptions"/>
        [Trace]
        public int CountAllOptions(int userId, int companyId, Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            var restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);

            if (filters != null)
            {
                var filterPredicate = BuildOptionFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            var count = context.BS__EMS_OPTION_GRANTS.AsExpandable().Where(predicate).Count();
            return count;
        }
        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetExperienceGroup"/>
        [Trace]
        public BulkAccounting GetExperienceGroup(int companyId)
        {
            var q = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 20); //for experience Group
            if (companyId > 0) q = q.Where(a => a.COMPANYID == companyId);

            var experienceGroups = q.Future().ToDictionary(x => (int)x.LOOKUPID, x => x.VALUE);
            var bulkAccounting = new BulkAccounting
            {
                ExperienceGroups = experienceGroups
            };
            return bulkAccounting;

        }
        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetEquityHolderExperience"/>
        [Trace]
        public string GetEquityHolderExperience(decimal equityHolderId, DateTime asOfDate)
        {
            return context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                             x.ASOFDATE ==
                                             context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                                 y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup
                                                 && y.ASOFDATE <= asOfDate).Max(y => y.ASOFDATE) &&
                                             x.EQUITYHOLDERID == equityHolderId &&
                                             x.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup).Max(x => x.BS__LOOKUP_VALUE.VALUE);
        }
        /// <inheritdoc cref="IBulkAccountingUpdateRepository.AwardAndOptionsList"/>
        [Trace]
        public List<IAward> AwardAndOptionsList(int userId, int companyId, int pageSize, int grantsLoaded, int awardsLoaded,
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
                var awardFilterPredicate = BuildAwardFilterPredicate(filters, companyId);
                awardsPredicate = awardsPredicate.And(awardFilterPredicate);
                var optionsFilterPredicate = BuildOptionFilterPredicate(filters, companyId);
                optionsPredicate = optionsPredicate.And(optionsFilterPredicate);
            }

            var stockOptions = GetStockOptionEntities(optionsPredicate, asOfDate);
            var awards = GetRestrictedAwardEntities(awardsPredicate, asOfDate);
            //var query = stockOptions.Union(awards);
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
                var experienceGroup = entity.EquityHolder.EquityHolderCompanyInfo.ExperienceGroup = GetEquityHolderExperience(entity.EquityHolder.Id, asOfDate);
                var perfAwardType = awardTranslator.TranslatePerformanceAwardType(entity.PerfAwardTypeCode.ToInt());
                var awardType = awardTranslator.TranslateAwardType(entity.AwardType);
                var award = awardOptionFactory.Construct(awardType, perfAwardType, entity.AutoGenerated);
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
                                    entity.OptionExpirationDate.Value.Ticks));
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
                awardAndOptions.Add(award);
            }

            return awardAndOptions;
        }

        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetGrantInfo"/>
        [Trace]
        public async Task<IList<BulkGrantInfo>> GetGrantInfo(int companyId, List<int> awardIds, List<int> optionIds)
        {
            var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);

            // Fetch Option Entities
            var optionEntities = await context.BS__EMS_OPTION_GRANTS
                .AsNoTracking()
                .Where(option => optionIds.Contains((int)option.GRANTID) && option.COMPANYID == companyId)
                .Select(x => new BulkGrantInfo
                {
                    AccountingMethodCode = x.ACCOUNTINGMETHODCODE,
                    RetEligibilityDate = x.RETELIGIBILITYDATE != null ? x.RETELIGIBILITYDATE : (DateTime?)null,
                    AccountingCreateDate = x.CREATEDATE != null ? x.CREATEDATE : (DateTime?)null,
                    FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                    MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                    OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                    GrantNumber = x.GRANTNUMBER,
                    ExpenseStartTypeCode = x.BS__EMS_STOCK_OPTION_PLAN.EXPENSINGSTARTDATEFLAG,
                })
                .ToListAsync();

            // Fetch Award Entities
            var awardEntities = await context.EMS_RS_AWARDS
                .AsNoTracking()
                .AsExpandable()
                .Where(award => awardIds.Contains((int)award.RSAWARDID) && award.COMPANYID == companyId)
                .Select(x => new BulkGrantInfo
                {
                    AccountingMethodCode = x.ACCOUNTINGMETHODCODE,
                    RetEligibilityDate = x.RETELIGIBILITYDATE != null ? x.RETELIGIBILITYDATE : (DateTime?)null,
                    AccountingCreateDate = x.CREATEDATE != null ? x.CREATEDATE : (DateTime?)null,
                    FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                    MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                    OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = x.AWARDNUMBER,
                    ExpenseStartTypeCode = x.BS__EMS_STOCK_OPTION_PLAN.EXPENSINGSTARTDATEFLAG,
                })
                .ToListAsync();

            optionEntities.AddRange(awardEntities);

            return optionEntities.OrderByDescending(x => x.AccountingCreateDate).ToList();
        }


        /// <inheritdoc cref="IBulkAccountingUpdateRepository.GetExpenseOverrides"/>
        [Trace]
        public async Task<IList<BulkExpenseOverride>> GetExpenseOverrides(int companyId, List<int> awardIds, List<int> optionIds)
        {
            var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
            var optionEntities = await context.BS__EMS_OPTION_GRANTS
                .Where(grant => optionIds.Contains((int)grant.GRANTID) && grant.COMPANYID == companyId)
                .LeftJoin(
                    context.EMS_OPT_EXP_OVR,
                    grant => grant.GRANTID,
                    option => option.GRANTID,
                    (grant, option) => new { grant, option }
                )
                .Select(result => new BulkExpenseOverride
                {
                    ExpenseToDate = result.option != null ? result.option.EXPENSETODATE : (decimal?)null,
                    AsOfDate = result.option != null ? result.option.ASOFDATE : (DateTime?)null,
                    CommonEquivalentExpenseToDate = result.option != null ? result.option.CEEXPENSETODATE : (decimal?)null,
                    VestedExpense = result.option != null ? result.option.VESTEDEXPENSE : (decimal?)null,
                    FirstName = result.grant.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = result.grant.EMS_EQUITYHOLDER.LASTNAME,
                    MiddleName = result.grant.EMS_EQUITYHOLDER.MIDDLENAME,
                    OwnerName = result.grant.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = result.grant.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = result.grant.GRANTNUMBER,
                    GrantId = (int)result.grant.GRANTID,
                    Currency = multicurrencyEnabled ? result.grant.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY : null
                })
                .ToListAsync();
            var awardEntities = await context.EMS_RS_AWARDS
                .Where(grant => awardIds.Contains((int)grant.RSAWARDID) && grant.COMPANYID == companyId)
                .LeftJoin(
                    context.EMS_RS_EXP_OVR,
                    grant => grant.RSAWARDID,
                    option => option.RSAWARDID,
                    (grant, option) => new { grant, option }
                )
                .Select(result => new BulkExpenseOverride
                {
                    ExpenseToDate = result.option != null ? result.option.EXPENSETODATE : (decimal?)null,
                    AsOfDate = result.option != null ? result.option.ASOFDATE : (DateTime?)null,
                    CommonEquivalentExpenseToDate = result.option != null ? result.option.CEEXPENSETODATE : (decimal?)null,
                    VestedExpense = result.option != null ? result.option.VESTEDEXPENSE : (decimal?)null,
                    FirstName = result.grant.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = result.grant.EMS_EQUITYHOLDER.LASTNAME,
                    MiddleName = result.grant.EMS_EQUITYHOLDER.MIDDLENAME,
                    OwnerName = result.grant.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = result.grant.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = result.grant.AWARDNUMBER,
                    GrantId = (int)result.grant.RSAWARDID,
                    Currency = multicurrencyEnabled ? result.grant.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY : null
                })
                .ToListAsync();

            optionEntities.AddRange(awardEntities);

            return optionEntities.OrderByDescending(x => x.AsOfDate).ToList();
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
        private Expression<Func<EMS_RS_AWARD, bool>> BuildAwardFilterPredicate(Dictionary<string, List<string>> filters, int companyId)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();

            var awardTrans = new AwardEnumTranslator();
            var planTrans = new PlanEnumTranslator();
            var asOfDate = DateTime.Now.Date;

            if (filters.ContainsKey("id") && filters["id"].Count > 0)
            {
                var searchItems = filters["id"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.RSAWARDID));
            }

            if (filters.ContainsKey("equityHolderId") && filters["equityHolderId"].Count > 0)
            {
                var searchItems = filters["equityHolderId"].Select(x => x.ToDecimal()).ToList();
                predicate =
                    predicate.And(x => searchItems.Contains(x.EQUITYHOLDERID.Value));
            }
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
            //award number is same as grantNumberWithPrefixAndSuffix (replaced with awardNumber)for Restriced awards/performance restricted awards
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
            if (filters.ContainsKey("awardType") && filters["awardType"].Count > 0)
            {
                var searchItems = filters["awardType"].ToList();
                var codes = new List<string>();
                foreach (var item in searchItems)
                {
                    var code = awardTrans.TranslateAwardType(item.GetValueFromDescription<AwardType>(), "");
                    if (!codes.Contains(code) && !new[] { "PSS", "PSU", "CPSU" }.Contains(code)) codes.Add(code);
                }

                var predicateOr = PredicateBuilder.False<EMS_RS_AWARD>();
                foreach (var item in searchItems)
                {
                    if (codes.Any())
                    {
                        predicateOr = predicateOr.Or(x => codes.Contains(x.RESTRICTEDSTOCKTYPECODE));
                    }
                    if (item.GetValueFromDescription<AwardType>() == AwardType.PSUM)
                    {
                        predicateOr = predicateOr.Or(x => x.PERFAWARDTYPEID == 2 && x.RESTRICTEDSTOCKTYPECODE == "PSU" && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "Y");
                    }
                    if (item.GetValueFromDescription<AwardType>() == AwardType.CPSUM)
                    {
                        predicateOr = predicateOr.Or(x => x.PERFAWARDTYPEID == 2 && x.RESTRICTEDSTOCKTYPECODE == "CPSU" && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "Y");
                    }
                    if (item.GetValueFromDescription<AwardType>() == AwardType.PSSM)
                    {
                        predicateOr = predicateOr.Or(x => x.PERFAWARDTYPEID == 2 && x.RESTRICTEDSTOCKTYPECODE == "PSS" && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "Y");
                    }
                    if (item.GetValueFromDescription<AwardType>() == AwardType.PSUB)
                    {
                        predicateOr = predicateOr.Or(x => x.PERFAWARDTYPEID == 2 && x.RESTRICTEDSTOCKTYPECODE == "PSU" && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "N");
                    }
                    if (item.GetValueFromDescription<AwardType>() == AwardType.CPSUB)
                    {
                        predicateOr = predicateOr.Or(x => x.PERFAWARDTYPEID == 2 && x.RESTRICTEDSTOCKTYPECODE == "CPSU" && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "N");
                    }
                    if (item.GetValueFromDescription<AwardType>() == AwardType.PSSB)
                    {
                        predicateOr = predicateOr.Or(x => x.PERFAWARDTYPEID == 2 && x.RESTRICTEDSTOCKTYPECODE == "PSS" && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "N");
                    }
                }

                predicate = predicate.And(predicateOr);

            }
            if (filters.ContainsKey("grantDate") && filters["grantDate"].Count == 2)
            {
                var startDate = filters["grantDate"][0].ToDateTime().Date;
                var endDate = filters["grantDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.AWARDDATE >= startDate && x.AWARDDATE <= endDate);
            }
            if (filters.ContainsKey("grantPrice") && filters["grantPrice"].Count > 0)
            {
                var searchItem = filters["grantPrice"].FirstOrDefault();

                // Filter by price
                string number = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(number))
                {
                    var searchNumber = number.ToDecimal();
                    predicate = predicate.And(x => x.GRANTPRICE == searchNumber
                                                || (int)x.GRANTPRICE == searchNumber);
                }

                // Filter by currency code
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
            if (filters.ContainsKey("grantStatus") && filters["grantStatus"].Count > 0)
            {
                var searchItems = filters["grantStatus"].ToList();
                var items = searchItems.Select(x => x.GetValueFromDescription<GrantStatus>());
                var codes = items.Where(x => x != GrantStatus.Active && x != GrantStatus.Inactive).Select(x => awardTrans.TranslateGrantStatus(x));

                // WI#27492 - we want to show statuses based on combination of data - not just the status code (w/out actually changing data in the DB)
                if (!items.Contains(GrantStatus.Active) && !items.Contains(GrantStatus.Inactive))
                {
                    predicate = predicate.And(x => codes.Contains(x.STATUS));
                }
                else if (!items.Contains(GrantStatus.Active) && items.Contains(GrantStatus.Inactive))
                {
                    predicate = predicate.And(x => (OracleFunctions.F_EMS_RS_SHARE_BALANCE(x.RSAWARDID, asOfDate, "N", "N") <= 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
                }
                else if (items.Contains(GrantStatus.Active) && !items.Contains(GrantStatus.Inactive))
                {
                    predicate = predicate.And(x => (OracleFunctions.F_EMS_RS_SHARE_BALANCE(x.RSAWARDID, asOfDate, "N", "N") > 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
                }
                else if (items.Contains(GrantStatus.Active) && items.Contains(GrantStatus.Inactive))
                {
                    predicate = predicate.And(x => (OracleFunctions.F_EMS_RS_SHARE_BALANCE(x.RSAWARDID, asOfDate, "N", "N") > 0 && x.STATUS != "P" && x.STATUS != "R") ||
                                                   (OracleFunctions.F_EMS_RS_SHARE_BALANCE(x.RSAWARDID, asOfDate, "N", "N") <= 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
                }
            }
            if (filters.ContainsKey("marketPriceAtAward") && filters["marketPriceAtAward"].Count > 0)
            {
                var searchItem = filters["marketPriceAtAward"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.MARKETPRICEATAWARD == searchItem);
            }
            if (filters.ContainsKey("sharesGranted") && filters["sharesGranted"].Count > 0)
            {
                var searchItem = filters["sharesGranted"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.SHARESORUNITSISSUED == searchItem);
            }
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
            if (filters.ContainsKey("planName") && filters["planName"].Count > 0)
            {
                var searchItem = filters["planName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("sharesScheduledToVest") && filters["sharesScheduledToVest"].Count > 0)
            {
                var searchItem = filters["sharesScheduledToVest"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_GET_SHARES_VESTED(x.RSAWARDID, "R", asOfDate, "Y", "N", "Y") == searchItem);
            }
            if (filters.ContainsKey("exercisedShares"))
            {
                // not for RS
                predicate = predicate.And(x => 1 == 2);//Do Not include RS Awards when looking for options
            }
            if (filters.ContainsKey("sharesReleased") && filters["sharesReleased"].Count > 0)
            {
                var searchItem = filters["sharesReleased"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_RS_DIV_EQ_TOTAL_VESTED(x.RSAWARDID, asOfDate) == searchItem);
            }
            if (filters.ContainsKey("cancelledShares") && filters["cancelledShares"].Count > 0)
            {
                var searchItem = filters["cancelledShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_RS_GET_SHARES_FORF(x.RSAWARDID, x.AWARDDATE.Value, asOfDate) == searchItem);
            }
            if (filters.ContainsKey("unvestedShares") && filters["unvestedShares"].Count > 0)
            {
                var searchItem = filters["unvestedShares"].FirstOrDefault().ToDecimal();
                predicate =
                    predicate.And(
                        x =>
                            OracleFunctions.F_EMS_GET_SHARES_VESTED(x.RSAWARDID, "R", asOfDate, "Y", "N", "Y") -
                            OracleFunctions.F_EMS_RS_SHARE_BALANCE(x.RSAWARDID, asOfDate, "N", "N") == searchItem);
            }
            if (filters.ContainsKey("shareBalance") && filters["shareBalance"].Count > 0)
            {
                var searchItem = filters["shareBalance"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.RSAWARDID, asOfDate) == searchItem);
            }
            if (filters.ContainsKey("exercisableShares") && filters["exercisableShares"].Count > 0)
            {
                var searchItem = filters["exercisableShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_EMS_GET_EXERCISABLE_SHARES(x.RSAWARDID, asOfDate, "N") == searchItem);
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
            if (filters.ContainsKey("exerciseExpirationDate") && filters["exerciseExpirationDate"].Count == 2)
            {
                var startDateString = filters["exerciseExpirationDate"][0];
                var endDateString = filters["exerciseExpirationDate"][1];

                if (DateTime.TryParse(startDateString, out DateTime startDate)
                    || DateTime.TryParse(endDateString, out DateTime endDate))
                {
                    // Do not include RS Awards when looking for options
                    predicate = predicate.And(x => false);
                }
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
            if (filters.ContainsKey("actualSharesEarned") && filters["actualSharesEarned"].Count > 0)
            {
                var searchItem = filters["actualSharesEarned"].FirstOrDefault().ToDecimal();
                predicate =
                    predicate.And(
                        x =>
                            OracleFunctions.F_BS__EMS_GRANT_VESTED_BALANCE(x.RSAWARDID, asOfDate) +
                            OracleFunctions.F_EMS_PERF_INCREMENTAL_SHARES(companyId, x.RSAWARDID, "R", asOfDate) -
                            OracleFunctions.F_WRAP_OPTION_SHARES_CANCELLED(x.RSAWARDID, asOfDate, "ALL") == searchItem);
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
            if (filters.ContainsKey("vestingTemplateName"))
            {
                var searchItem = filters["vestingTemplateName"].FirstOrDefault().ToLower();
                predicate = predicate.And(x => context.BS__EMS_VESTING_TEMPLATES.Where(y => y.VESTINGTEMPLATEID == x.VESTINGTEMPLATEID).Select(y => y.VESTINGTEMPLATENAME.ToLower()).Any(y => y.Contains(searchItem)));
            }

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

            if (filters.ContainsKey("id") && filters["id"].Count > 0)
            {
                var searchItems = filters["id"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.GRANTID));
            }

            if (filters.ContainsKey("equityHolderId") && filters["equityHolderId"].Count > 0)
            {
                var searchItems = filters["equityHolderId"].Select(x => x.ToDecimal()).ToList();
                predicate =
                    predicate.And(x => searchItems.Contains(x.EQUITYHOLDERID.Value));
            }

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
            if (filters.ContainsKey("grantStatus") && filters["grantStatus"].Count > 0)
            {
                var searchItems = filters["grantStatus"].ToList();
                var items = searchItems.Select(x => x.GetValueFromDescription<GrantStatus>());
                var codes = items.Where(x => x != GrantStatus.Active && x != GrantStatus.Inactive).Select(x => awardTrans.TranslateGrantStatus(x));

                // WI#27492 - we want to show statuses based on combination of data - not just the status code (w/out actually changing data in the DB)
                if (!items.Contains(GrantStatus.Active) && !items.Contains(GrantStatus.Inactive))
                {
                    predicate = predicate.And(x => codes.Contains(x.STATUS));
                }
                else if (!items.Contains(GrantStatus.Active) && items.Contains(GrantStatus.Inactive))
                {
                    predicate = predicate.And(x => (OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate) <= 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
                }
                else if (items.Contains(GrantStatus.Active) && !items.Contains(GrantStatus.Inactive))
                {
                    predicate = predicate.And(x => (OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate) > 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
                }
                else if (items.Contains(GrantStatus.Active) && items.Contains(GrantStatus.Inactive))
                {
                    predicate = predicate.And(x => (OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate) > 0 && x.STATUS != "P" && x.STATUS != "R") ||
                                                   (OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate) <= 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
                }
            }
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

                predicate = predicate.And(x =>
                    (context.EMS_GRANT_TRANSFERS
                        .Where(t => t.OPTIONID == x.GRANTID)
                        .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0m) == searchItem);
            }
            if (filters.ContainsKey("transferOut") && filters["transferOut"].Count > 0)
            {
                var searchItem = filters["transferOut"].FirstOrDefault().ToDecimal();

                predicate = predicate.And(x =>
                    (context.EMS_GRANT_TRANSFERS
                        .Where(t => t.PARENTOPTIONID == x.GRANTID)
                        .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0m) == searchItem);
            }
            if (filters.ContainsKey("planName") && filters["planName"].Count > 0)
            {
                var searchItem = filters["planName"].FirstOrDefault().ToLower();
                predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME.ToLower().Contains(searchItem));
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
            if (filters.ContainsKey("actualSharesEarned") && filters["actualSharesEarned"].Count > 0)
            {
                var searchItem = filters["actualSharesEarned"].FirstOrDefault().ToDecimal();
                predicate =
                    predicate.And(
                        x =>
                            OracleFunctions.F_BS__EMS_GRANT_VESTED_BALANCE(x.GRANTID, asOfDate) +
                            OracleFunctions.F_EMS_PERF_INCREMENTAL_SHARES(companyId, x.GRANTID, "O", asOfDate) -
                            OracleFunctions.F_WRAP_OPTION_SHARES_CANCELLED(x.GRANTID, asOfDate, "ALL") == searchItem);
            }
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
                var searchItem = filters["vestingTemplateName"].FirstOrDefault().ToLower();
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
            Expression<Func<AwardAndOption, object>> sortExpression = x => new { x.Id };
            if (sortCol == "equityHolder.equityHolderCode") sortExpression = x => new { x.EquityHolder.EquityHolderCode };
            if (sortCol == "equityHolder.displayName") sortExpression = x => new { x.EquityHolder.LastName };
            if (sortCol == "awardNumber") sortExpression = x => new { x.AwardNumber };
            if (sortCol == "awardType") sortExpression = x => new { x.AwardType };
            if (sortCol == "grantDate") sortExpression = x => new { x.GrantDate };
            if (sortCol == "grantPrice") sortExpression = x => new { x.GrantPrice };
            if (sortCol == "grantPriceInput.value") sortExpression = x => new { x.GrantPriceInput };
            if (sortCol == "grantStatus") sortExpression = x => new { x.GrantStatus };
            if (sortCol == "marketPriceAtAward") sortExpression = x => new { x.MarketPriceAtAward };
            if (sortCol == "sharesGranted") sortExpression = x => new { x.SharesGranted };
            if (sortCol == "planName") sortExpression = x => new { x.PlanName };
            if (sortCol == "sharesScheduledToVest") sortExpression = x => new { x.SharesScheduledToVest };
            if (sortCol == "exercisedShares") sortExpression = x => new { x.ExercisedShares };
            if (sortCol == "sharesReleased") sortExpression = x => new { x.SharesReleased };
            if (sortCol == "cancelledShares") sortExpression = x => new { x.CancelledShares };
            if (sortCol == "shareBalance") sortExpression = x => new { x.ShareBalance };
            if (sortCol == "transferIn") sortExpression = x => new { x.TransferIn };
            if (sortCol == "transferOut") sortExpression = x => new { x.TransferOut };
            if (sortCol == "exercisableShares") sortExpression = x => new { x.ExercisableShares };
            if (sortCol == "employeeAwardAccountingMethod") sortExpression = x => new { x.EmployeeAwardAccountingMethod };
            if (sortCol == "accountingCreateDate") sortExpression = x => new { x.AccountingCreateDate };
            if (sortCol == "retirementEligibilityDate") sortExpression = x => new { x.RetirementEligibilityDate };
            if (sortCol == "systemEntryDate") sortExpression = x => new { x.SystemEntryDate };
            if (sortCol == "grantActionSetup") sortExpression = x => new { x.GrantActionSetup };
            if (sortCol == "grantPackageCode") sortExpression = x => new { x.GrantPackageCode };
            if (sortCol == "grantActionStatus") sortExpression = x => new { x.GrantActionStatus };
            if (sortCol == "specialInstructions") sortExpression = x => new { x.SpecialInstructions };
            if (sortCol == "expenseStartType") sortExpression = x => new { x.ExpenseStartType };
            if (sortCol == "vestingStartDate") sortExpression = x => new { x.VestingStartDate };
            if (sortCol == "optionExpirationDate") sortExpression = x => new { x.OptionExpirationDate };
            if (sortCol == "fmvAtGrant") return sortExpression = x => new { x.FmvAtGrant };
            if (sortCol == "marketPrice") return sortExpression = x => new { x.MarketPrice };
            if (sortCol == "supportsEarlyExercise") sortExpression = x => new { x.SupportsEarlyExercise };
            if (sortCol == "exerciseRequiresApproval") sortExpression = x => new { x.ExerciseRequiresApproval };
            if (sortCol == "releaseDateAfterDeferral") sortExpression = x => new { x.ReleaseDateAfterDeferral };
            if (sortCol == "releaseAtTermination") sortExpression = x => new { x.ReleaseAtTermination };
            if (sortCol == "opted83bElection") sortExpression = x => new { x.Opted83bElection };
            if (sortCol == "filingDate83b") sortExpression = x => new { x.FillingDate83b };
            if (sortCol == "performanceType") sortExpression = x => new { x.PerfAwardTypeCode };
            if (sortCol == "minimumPerformanceFactor") sortExpression = x => new { x.MinimumPerformanceFactor };
            if (sortCol == "maximumPerformanceFactor") sortExpression = x => new { x.MaximumPerformanceFactor };
            if (sortCol == "performanceSchedule") sortExpression = x => new { x.PerformanceSchedule };
            if (sortCol == "targetSharesGranted") sortExpression = x => new { x.TargetSharesGranted };
            if (sortCol == "incrementalShares") sortExpression = x => new { x.IncrementalShares };
            if (sortCol == "actualSharesEarned") sortExpression = x => new { x.ActualSharesEarned };
            if (sortCol == "companyId") sortExpression = x => new { x.CompanyId };
            if (sortCol == "prefix") sortExpression = x => new { x.Prefix };
            if (sortCol == "suffix") sortExpression = x => new { x.Suffix };
            if (sortCol == "vestingTemplateName") sortExpression = x => new { x.VestingTemplateName };
            if (sortCol == "exerciseExpirationDate") sortExpression = x => new { x.ExerciseExpirationDate };

            return sortExpression;

        }
        [Trace]
        private string ParseAwardAndOptionsSortColumn(string sortCol)
        {
            // translate JS column defs to EF anon projection sort keys
            if (sortCol == "equityHolder.displayName") return "EquityHolder.LastName";
            if (sortCol == "equityHolder.equityHolderCode") return "EquityHolder.EquityHolderCode";
            if (sortCol == "awardNumber") return "AwardNumber";
            if (sortCol == "awardType") return "AwardType";
            if (sortCol == "grantDate") return "GrantDate";
            if (sortCol == "grantPrice") return "GrantPrice";
            if (sortCol == "grantPriceInput.value") return "GrantPriceInput";
            if (sortCol == "grantStatus") return "OptionStatus";
            if (sortCol == "marketPriceAtAward") return "Id";
            if (sortCol == "sharesGranted") return "SharesGranted";
            if (sortCol == "planName") return "PlanName";
            if (sortCol == "sharesScheduledToVest") return "Id";
            if (sortCol == "exercisedShares") return "ExercisedShares";
            if (sortCol == "sharesReleased") return "Id";
            if (sortCol == "cancelledShares") return "CancelledShares";
            if (sortCol == "unvestedShares") return "Id";
            if (sortCol == "shareBalance") return "ShareBalance";
            if (sortCol == "exercisableShares") return "ExercisableShares";
            if (sortCol == "employeeAwardAccountingMethod") return "AccountingMethodCode";
            if (sortCol == "accountingCreateDate") return "CreateDate";
            if (sortCol == "retirementEligibilityDate") return "RetireEligDate";
            if (sortCol == "systemEntryDate") return "SysEntryDate";
            if (sortCol == "grantActionSetup") return "GrantSetupCode";
            if (sortCol == "grantPackageCode") return "GrantPackageCode";
            if (sortCol == "grantActionStatus") return "GrantActionStatusCode";
            if (sortCol == "specialInstructions") return "SpecialInstructionsCode";
            if (sortCol == "expenseStartType") return "ExpenseStartDateFlag";
            if (sortCol == "vestingStartDate") return "VestingStartDate";
            if (sortCol == "awardSuspensionType") return "Id";
            if (sortCol == "suspenseEffectiveDate") return "Id";
            if (sortCol == "suspenseReleaseDate") return "Id";
            if (sortCol == "optionExpirationDate") return "ExpirationDate";
            if (sortCol == "fmvAtGrant") return "Id";
            if (sortCol == "marketPrice") return "Id";
            if (sortCol == "supportsEarlyExercise") return "AllowEarlyExercise";
            if (sortCol == "exerciseRequiresApproval") return "RequireExerApproval";
            if (sortCol == "releaseDateAfterDeferral") return "Id";
            if (sortCol == "releaseAtTermination") return "Id";
            if (sortCol == "opted83bElection") return "Id";
            if (sortCol == "filingDate83b") return "Id";
            if (sortCol == "performanceType") return "Id";
            if (sortCol == "minimumPerformanceFactor") return "MinPerfFactor";
            if (sortCol == "maximumPerformanceFactor") return "MaxPerfFactor";
            if (sortCol == "performanceSchedule") return "PerfSchedule";
            if (sortCol == "targetSharesGranted") return "SharesGranted";
            if (sortCol == "incrementalShares") return "IncShares";
            if (sortCol == "actualSharesEarned") return "Id";
            if (sortCol == "sharesWithheldForTaxes") return "Id";
            if (sortCol == "finalPerformanceFactor") return "Id";
            if (sortCol == "vestingTemplateName") return "VestingTemplateName";
            if (sortCol == "exerciseExpirationDate") return "ExerciseExpirationDate";
            return "Id";
        }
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

    }
}
