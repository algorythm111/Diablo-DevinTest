using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Termination;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Awards;
using EM.DTO.Plans.Enums;
using EM.Entities.Accounting;
using EM.Entities.Awards;
using EM.Entities.Connectors;
using EM.Entities.DataAccess;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Lookups;
using EM.Entities.Plans;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;

namespace EM.Entities.Repositories
{
    public class AwardRepository : SessionInfoRepository, IAwardRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<AwardRepository>();
        private readonly object lockObj = new object();
        private readonly IEquityHolderRepository _equityHolderRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly ICompanyPlanRuleRepository _companyPlanRuleRepository;
        private readonly IGrantAttributeMappingRepository _grantAttributeMappingRepository;
        private readonly AwardEnumTranslator _awardEnumTranslator;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;
        private static readonly string truths = "Y|N|true|false";
        private Expression<Func<EMS_EQUITYHOLDER, bool>> restrictionPredicate;
        private const string AWARDTYPE_OPTION = "O";
        private const string AWARDTYPE_AWARD = "R";
        private readonly IGrantNumberRepository _grantNumberRepository;
        private const string InvalidSPOMetric = "Invalid Metric entered in Service Period Overrides.";
        private const string InvalidSPOPerformanceCycle = "Invalid Performance Cycle entered in Service Period Overrides.";
        private const string InvalidFVOMetric = "Invalid Metric entered in Fair value Overrides.";
        private const string InvalidFVOPerformanceCycle = "Invalid Performance Cycle entered in Fair value Overrides.";
        private const string InvalidCustomExpensingDates = "Invalid Custom Expensing Dates.";


        public AwardRepository(
            IOracleContext databaseContext,
            IEquityHolderRepository equityHolderRepository,
            IFeatureRepository featureRepository,
            AwardEnumTranslator awardEnumTranslator,
            ICompanyPlanRuleRepository companyPlanRuleRepository,
            IGrantAttributeMappingRepository grantAttributeMappingRepository,
            IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository,
            IGrantNumberRepository grantNumberRepository) : base(databaseContext)
        {
            _equityHolderRepository = equityHolderRepository;
            _featureRepository = featureRepository;
            _awardEnumTranslator = awardEnumTranslator;
            _companyPlanRuleRepository = companyPlanRuleRepository;
            _grantAttributeMappingRepository = grantAttributeMappingRepository;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
            _grantNumberRepository = grantNumberRepository;
        }

        [Trace]
        public void VoidPendingGrants(int companyId, int equityHolderId, int userId)
        {
            var grantIds =
                context.BS__EMS_OPTION_GRANTS.Where(
                        x => x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId && x.STATUS == "P")
                    .Select(x => x.GRANTID)
                    .ToList();

            foreach (var id in grantIds)
            {
                var userParams = new[]
                {
                    new OracleParameter("InTableName", OracleDbType.Varchar2).Value = "BS__EMS_OPTION_GRANT",
                    new OracleParameter("InRefColName", OracleDbType.Varchar2).Value = "GRANTID",
                    new OracleParameter("InKeyValue", OracleDbType.Varchar2).Value = id,
                    new OracleParameter("InUserID", OracleDbType.Decimal).Value = userId,
                };
                context.Database.ExecuteSqlCommand(
                    "BEGIN pkg_Ems_Delete_By_Key.Main(InTableName => :InTableName,InRefColName => :InRefColName,InKeyValue => :InKeyValue,InUserID => :InUserID); END;",
                    userParams);
            }
        }

        [Trace]
        public void ForfeitOptions(int equityHolderId, DateTime terminationDate, int userId)
        {
            // looks like unreachable code in EMSRulesEngine.vb line 934
            throw new NotImplementedException();
            //var userParams = new[]
            //{
            //    new OracleParameter("InEquityHolderID", OracleDbType.Decimal).Value = equityHolderId,
            //    new OracleParameter("InTerminationDate", OracleDbType.Date).Value = terminationDate,
            //    new OracleParameter("InUserID", OracleDbType.Decimal).Value = userId,
            //};
            //context.Database.ExecuteSqlCommand("BEGIN SP_EMS_FORFEIT_OPTIONS(InEquityHolderID => :InEquityHolderID,InTerminationDate => :InTerminationDate,InUserID => :InUserID); END;", userParams);
        }

        [Trace]
        public void ForfeitAwards(int companyId, int equityHolderId, DateTime terminationDate)
        {
            // looks like unreachable code in EMSRulesEngine.vb line 934
            throw new NotImplementedException();
            //var userParams = new[]
            //{
            //    new OracleParameter("InCompanyID", OracleDbType.Decimal).Value = companyId,
            //    new OracleParameter("InEquityHolderID", OracleDbType.Decimal).Value = equityHolderId,
            //    new OracleParameter("InTerminationDate", OracleDbType.Date).Value = terminationDate,
            //};
            //context.Database.ExecuteSqlCommand("BEGIN SP_EMS_TERM_RSA_CANCEL(InCompanyID => :InCompanyID,InEquityHolderID => :InEquityHolderID,InTerminationDate => :InTerminationDate); END;", userParams);
        }

        [Trace]
        public void ConvertActiveISOs(int equityHolderId, DateTime asOfDate)
        {
            var statusCodes = new List<string> { "P", "A" };
            var entities =
                context.BS__EMS_OPTION_GRANTS.Where(
                    x =>
                        x.EQUITYHOLDERID == equityHolderId && x.GRANTDATE > asOfDate.Date && x.OPTIONTYPECODE == "I" &&
                        statusCodes.Contains(x.STATUS));
            foreach (var entity in entities)
            {
                entity.OPTIONTYPECODE = "N";
            }

            context.SaveChanges();
        }

        //Added by Raghu
        [Trace]
        public int GetActiveISOs(int equityHolderId)
        {
            var statusCodes = new List<string> { "P", "A" };
            var count =
                context.BS__EMS_OPTION_GRANTS.Count(
                    x => x.EQUITYHOLDERID == equityHolderId && x.OPTIONTYPECODE == "I" && statusCodes.Contains(x.STATUS));
            return count;
        }

        [Trace]
        public int GetExpiringOptionsCount(int companyId, DateTime searchStart, DateTime searchEnd)
        {
            var count =
                context.BS__EMS_OPTION_GRANTS.Count(
                    x => x.COMPANYID == companyId && x.EXPIRATIONDATE >= searchStart && x.EXPIRATIONDATE <= searchEnd);
            return count;
        }

        [Trace]
        public int GetVestingAwardsCount(int companyId, DateTime searchStart, DateTime searchEnd)
        {
            var count =
                context.EMS_RS_AWARDS.Count(
                    x => x.COMPANYID == companyId && x.VESTINGSTOPDATE >= searchStart && x.VESTINGSTOPDATE <= searchEnd);

            return count;
        }

        [Trace]
        public List<IStockOption> GetAllStockOptions(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, string sortColumn = "Id", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            var sort = ParseOptionSortColumn(sortColumn);

            if (filters != null)
            {
                var filterPredicate = BuildOptionFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var options = QueryStockOptions<IStockOption>(companyId, pageSize, page, predicate, null, sort, sortDescending);
            return options;
        }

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

        [Trace]
        public List<IRestrictedAward> GetAllRestrictedAwards(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, string sortColumn = "Id", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            var sort = ParseRSSortColumn(sortColumn);

            if (filters != null)
            {
                var filterPredicate = BuildAwardFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var awards = QueryRestrictedAwards<IRestrictedAward>(companyId, pageSize, page, predicate, null, sort, sortDescending);
            return awards;
        }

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

        [Trace]
        public List<IRestrictedAward> GetRestrictedAwards(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.PERFAWARDTYPEID == 0); // non-perf only

            var sort = ParseRSSortColumn(sortColumn);

            if (filters != null)
            {
                var filterPredicate = BuildAwardFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var awards = QueryRestrictedAwards<IRestrictedAward>(companyId, pageSize, page, predicate, null, sort, sortDescending);
            return awards;
        }

        [Trace]
        public IRestrictedAward GetRestrictedAward(int companyId, int awardId)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.PERFAWARDTYPEID == 0); // non-perf only
            predicate = predicate.And(x => x.RSAWARDID == awardId);

            var awards = QueryRestrictedAwards<IRestrictedAward>(companyId, 1, 1, predicate, awardId);
            return awards.FirstOrDefault();
        }

        [Trace]
        public IRestrictedAward GetRestrictedAwardForCancellation(int companyId, int awardId, DateTime cancellationDate)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.PERFAWARDTYPEID == 0); // non-perf only
            predicate = predicate.And(x => x.RSAWARDID == awardId);

            var awards = QueryRestrictedAwards<IRestrictedAward>(companyId, 1, 1, predicate, awardId, cancellationDate: cancellationDate);
            return awards.FirstOrDefault();
        }

        [Trace]
        public List<IPerformanceRestrictedAward> GetPerformanceRestrictedAwards(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.PERFAWARDTYPEID != 0); // perf only

            var sort = ParseRSSortColumn(sortColumn);

            if (filters != null)
            {
                var filterPredicate = BuildAwardFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var awards = QueryRestrictedAwards<IPerformanceRestrictedAward>(companyId, pageSize, page, predicate, null, sort, sortDescending);
            return awards;
        }

        [Trace]
        public IPerformanceRestrictedAward GetPerformanceRestrictedAward(int companyId, int awardId)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.PERFAWARDTYPEID != 0); // perf only
            predicate = predicate.And(x => x.RSAWARDID == awardId);

            var awards = QueryRestrictedAwards<IPerformanceRestrictedAward>(companyId, 1, 1, predicate, awardId);
            return awards.FirstOrDefault();
        }

        [Trace]
        public ISaveResult UpdateDatePerformanceFactorApplied(BasicVestingSegment vestingSegment, int userId)
        {
            List<BasicVestingSegment> vestingSegments = new List<BasicVestingSegment>();
            var result = new SaveResult();
            try
            {
                var entity = context.BS__EMS_VESTING_SCHED_SEGMENTS
                    .FirstOrDefault(a => a.VESTINGSCHEDULEID == vestingSegment.Id && a.SEGMENTID == vestingSegment.SegmentNumber
                    && a.ASOFDATE == context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(c => c.VESTINGSCHEDULEID == vestingSegment.Id).Max(b => b.ASOFDATE));

                if (entity != null)
                {
                    entity.DATEPERFORMANCEFACTORAPPLIED = vestingSegment.DatePerformanceFactorApplied?.Date;
                    entity.LASTMODUSERID = userId;
                    entity.LASTMODDATETIME = DateTime.Now;
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Problem saving performance cycle segment - date performance factor applied. {ExceptionMessage}", ex.Message);
                result.Errors.Add("Problem saving performance cycle segment.");
            }
            return result;
        }

        [Trace]
        public IRestrictedAward GetPerformanceRestrictedAwardForCancellation(int companyId, int awardId, DateTime cancellationDate)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.PERFAWARDTYPEID != 0); // non-perf only
            predicate = predicate.And(x => x.RSAWARDID == awardId);

            var awards = QueryRestrictedAwards<IPerformanceRestrictedAward>(companyId, 1, 1, predicate, awardId, cancellationDate: cancellationDate);
            return awards.FirstOrDefault();
        }

        [Trace]
        public List<IStockOption> GetStockOptions(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            var badTypes = new[] { "PNQ" };
            predicate = predicate.And(x => !badTypes.Contains(x.OPTIONTYPECODE)); // non-perf only

            var sort = ParseOptionSortColumn(sortColumn);

            if (filters != null)
            {
                var filterPredicate = BuildOptionFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var options = QueryStockOptions<IStockOption>(companyId, pageSize, page, predicate, null, sort, sortDescending);
            return options;
        }

        [Trace]
        public IStockOption GetStockOption(int companyId, int awardId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            var badTypes = new[] { "PNQ" };
            predicate = predicate.And(x => !badTypes.Contains(x.OPTIONTYPECODE)); // non-perf only
            predicate = predicate.And(x => x.GRANTID == awardId);

            var options = QueryStockOptions<IStockOption>(companyId, 1, 1, predicate, awardId);
            return options.FirstOrDefault();
        }

        [Trace]
        public List<IPerformanceStockOption> GetPerformanceStockOptions(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.OPTIONTYPECODE == "PNQ"); // perf only

            var sort = ParseOptionSortColumn(sortColumn);

            if (filters != null)
            {
                var filterPredicate = BuildOptionFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var options = QueryStockOptions<IPerformanceStockOption>(companyId, pageSize, page, predicate, null, sort, sortDescending);
            return options;
        }

        [Trace]
        public List<IPerformanceStockOption> GetPerformanceStockOptionVestedEvents(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.OPTIONTYPECODE == "PNQ"); // perf only

            var sort = ParseOptionSortColumn(sortColumn);

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            if (filters != null)
            {
                var filterPredicate = BuildOptionFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            predicate = predicate.And(x => context.BS__EMS_VESTING_SCHED_SEGMENTS.Any(y =>
                y.VESTINGSCHEDULEID == x.VESTINGSCHEDULEID && y.DATEPERFORMANCEFACTORAPPLIED.HasValue && y.ASOFDATE ==
                context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(z => z.VESTINGSCHEDULEID == y.VESTINGSCHEDULEID)
                    .Max(z => z.ASOFDATE)));

            var options = QueryStockOptions<IPerformanceStockOption>(companyId, pageSize, page, predicate, null, sort, sortDescending, loadVestDateForPnq: true);
            return options;
        }

        [Trace]
        public int CountPerformanceStockOptionVestedEvents(int companyId,
            Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.OPTIONTYPECODE == "PNQ"); // perf only

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            if (filters != null)
            {
                var filterPredicate = BuildOptionFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            predicate = predicate.And(x => context.BS__EMS_VESTING_SCHED_SEGMENTS.Any(y =>
                y.VESTINGSCHEDULEID == x.VESTINGSCHEDULEID && y.DATEPERFORMANCEFACTORAPPLIED.HasValue && y.ASOFDATE ==
                context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(z => z.VESTINGSCHEDULEID == y.VESTINGSCHEDULEID)
                    .Max(z => z.ASOFDATE)));

            var count = context.BS__EMS_OPTION_GRANTS.AsExpandable().Where(predicate).Count();
            return count;
        }

        [Trace]
        public IPerformanceStockOption GetPerformanceStockOption(int companyId, int awardId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.OPTIONTYPECODE == "PNQ"); // perf only
            predicate = predicate.And(x => x.GRANTID == awardId);

            var options = QueryStockOptions<IPerformanceStockOption>(companyId, 1, 1, predicate, awardId);
            return options.FirstOrDefault();

        }

        [Trace]
        public List<IStockOption> GetStockOptionsForEquityHolder(int companyId, int equityHolderId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.EQUITYHOLDERID == equityHolderId);
            predicate = predicate.And(x => x.STATUS == "A");

            var options = QueryStockOptions<IStockOption>(companyId, 10000, 1, predicate, null, "Id", false, true);
            return options;
        }

        [Trace]
        public int CountOptions(int companyId, Dictionary<string, List<string>> filters = null, bool useFilterCount = false)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            var badTypes = new[] { "PNQ" };
            predicate = predicate.And(x => !badTypes.Contains(x.OPTIONTYPECODE)); // non-perf only

            if (useFilterCount && filters != null)
            {
                var filterPredicate = BuildOptionFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.BS__EMS_OPTION_GRANTS.AsExpandable().Where(predicate).Count();
            return count;
        }

        [Trace]
        public int CountPerformanceOptions(int companyId, Dictionary<string, List<string>> filters = null, bool useFilterCount = false)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.OPTIONTYPECODE == "PNQ"); // perf only

            if (useFilterCount && filters != null)
            {
                var filterPredicate = BuildOptionFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.BS__EMS_OPTION_GRANTS.AsExpandable().Where(predicate).Count();
            return count;
        }

        [Trace]
        public int CountRestrictedAwards(int companyId, Dictionary<string, List<string>> filters = null, bool useFilterCount = false)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.PERFAWARDTYPEID == 0); // non-perf only

            if (useFilterCount && filters != null)
            {
                var filterPredicate = BuildAwardFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.EMS_RS_AWARDS.AsExpandable().Where(predicate).Count();
            return count;
        }

        [Trace]
        public int CountPerformanceRestrictedAwards(int companyId, Dictionary<string, List<string>> filters = null, bool useFilterCount = false)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.PERFAWARDTYPEID != 0); // perf only

            if (useFilterCount && filters != null)
            {
                var filterPredicate = BuildAwardFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.EMS_RS_AWARDS.AsExpandable().Where(predicate).Count();
            return count;
        }

        [Trace]
        public ISaveResult CreateStockOption(int companyId, int userId, IStockOption model)
        {
            var result = PersistStockOption(model, companyId, userId, true);
            return result;
        }

        [Trace]
        public ISaveResult UpdateStockOption(int companyId, int userId, IStockOption model)
        {
            var result = PersistStockOption(model, companyId, userId, false);
            return result;
        }

        [Trace]
        public ISaveResult DeleteStockOption(int companyId, int awardId, int userId = 0)
        {
            Log.Information("Deleting Options with Grant Id - {grantId}", awardId);
            var result = new SaveResult();
            var existingEntity =
                context.BS__EMS_OPTION_GRANTS.FirstOrDefault(x => x.GRANTID == awardId && x.COMPANYID == companyId);
            if (existingEntity != null)
            {
                var grantType = existingEntity.OPTIONTYPECODE;

                if (existingEntity.REGRANTAWARDID != null)
                {
                    var grantNumber =
                        context.Database.SqlQuery<string>(
                            $"select F_BS__EMS_FMT_GRANT_NUMBER({existingEntity.GRANTID}) from dual").First();
                    result.Warnings.Add($"Grant number {grantNumber} cannot be deleted as this has already been cancelled and replaced with a new grant.");
                    result.CreatedIds.Add(awardId);
                }
                else
                {
                    var equityHolderId = existingEntity.EQUITYHOLDERID.ToInt();
                    if (grantType == "I" || grantType == "N")
                    {
                        string msg = ISO422AutoAdjustment(awardId, companyId, userId, equityHolderId);
                        if (msg.ToUpper() == "ISO" || msg.ToUpper() == "NQSO")
                        {
                            result.Warnings.Add("For ID: " + existingEntity.EMS_EQUITYHOLDER.EQUITYHOLDERCODE + ": IRC 422(d) non - compliance detected.");
                            result.CreatedIds.Add(0); // using 0 to differentiate if it is ISO or NQSO case
                        }
                    }
                    Log.Information("Deleting Options with Grant Id - {grantId}", awardId);
                    context.BS__EMS_OPTION_GRANTS.Remove(existingEntity);
                    if (existingEntity.OPTIONTYPECODE.ToString() == "N" && existingEntity.ISO422ID != null)
                    {
                        var existingISOEntity =
                            context.BS__EMS_OPTION_GRANTS.FirstOrDefault(x => x.GRANTID == existingEntity.ISO422ID && x.COMPANYID == companyId);
                        if (existingISOEntity != null)
                        {
                            Log.Information(
                                "Deleting Options with Grant Id - {grantId}. Deleting Denpending Iso Adjusted ISO with grant Id - {isoAdjustedgrantId}. Also unwinding any modified grants.",
                                awardId, existingISOEntity.GRANTID);

                            // unwind modification if this is a re-grant
                            this.UnwindModification((int)existingISOEntity.GRANTID, "O");
                            context.BS__EMS_OPTION_GRANTS.Remove(existingISOEntity);
                        }
                    }
                    result.RecordsChanged = context.SaveChanges();
                }
            }



            return result;
        }

        [Trace]
        public IAwardCancelResult CancelStockOption(int companyId, int awardId, int userId, DateTime cancelDate,
            decimal shareBalance)
        {
            var result = new AwardCancelResult();
            // refer to option_grant_detail.aspx.vb line 908 for cancel logic

            try
            {
                // first, torch existing cancellation records.
                var torched =
                    context.EMS_OPTION_CANCELLATIONS.Where(
                        x =>
                            x.GRANTID == awardId && x.TRANSACTIONCODE == "CANT" &&
                            x.BS__EMS_OPTION_GRANT.COMPANYID == companyId);
                context.EMS_OPTION_CANCELLATIONS.RemoveRange(torched);
                context.SaveChanges();

                // Create cancellation records
                var userParams = new[]
                {
                    new OracleParameter("p_grantid", OracleDbType.Decimal).Value = awardId,
                    new OracleParameter("p_transactiondate", OracleDbType.Date).Value = cancelDate.Date,
                    new OracleParameter("p_sharestransacted", OracleDbType.Decimal).Value = shareBalance,
                    new OracleParameter("p_transactioncode", OracleDbType.Varchar2).Value = "CANT",
                    new OracleParameter("p_entrydate", OracleDbType.Date).Value = cancelDate.Date,
                    new OracleParameter("p_clientsequenceno", OracleDbType.Varchar2).Value = DBNull.Value,
                    new OracleParameter("p_cancellationcomment", OracleDbType.Varchar2).Value = DBNull.Value,
                    new OracleParameter("p_lastmoduserid", OracleDbType.Decimal).Value = userId,
                };
                context.Database.ExecuteSqlCommand(
                    "BEGIN PKG_EMS_OPTION_CANCELLATION.CREATE_OPTION_CANCELLATIONS(p_grantid => :p_grantid,p_transactiondate => :p_transactiondate,p_sharestransacted => :p_sharestransacted,p_transactioncode => :p_transactioncode,p_entrydate => :p_entrydate,p_clientsequenceno => :p_clientsequenceno,p_cancellationcomment => :p_cancellationcomment,p_lastmoduserid => :p_lastmoduserid); END;",
                    userParams);

                // swap the flag
                var entity = context.BS__EMS_OPTION_GRANTS.First(x => x.GRANTID == awardId && x.COMPANYID == companyId);
                entity.STATUS = "C"; // oracle for "cancelled"
                context.SaveChanges();
                result.CancelledShares = shareBalance;

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to cancel option");
                result.Errors.Add("Unable to cancel grant");
            }

            return result;
        }

        [Trace]
        public IAwardCancelResult CancelStockOption(int companyId, int awardId, int userId, Cancellation cancellation)
        {
            var result = new AwardCancelResult();

            using (var trans = context.Database.BeginTransaction())
            {

                var option = context.BS__EMS_OPTION_GRANTS.FirstOrDefault(a => a.GRANTID == awardId && a.COMPANYID == companyId);

                if (option == null)
                {
                    Log.Error("Unable to find option. Cancellation failed.");
                    result.Errors.Add("Unable to find option. Cancellation failed");
                    return result;
                }

                var transactionNumber = context.EMS_OPTION_CANCELLATIONS
                    .Where(a => a.BS__EMS_OPTION_GRANT.COMPANYID == companyId).Max(a => a.CANCTRANSACTIONNUMBER);

                if (!transactionNumber.HasValue) transactionNumber = 0;
                transactionNumber = transactionNumber + 1;

                var awardEnumTranslator = new AwardEnumTranslator();

                var isEnhancedAccountingFeatureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnhancedAccounting, companyId).Enabled;
                //vesting segment
                cancellation.VestingSegments.Where(a => a.CancelShares > 0).OrderBy(a => a.VestDate).ToList().ForEach(c =>
                {
                    var key = context.Database.SqlQuery<int>("select seq_ems_option_cancellations.nextval from dual").First();
                    var cancelEntity = new EMS_OPTION_CANCELLATION();
                    cancelEntity.TRANSACTIONID = key;
                    cancelEntity.GRANTID = awardId;
                    cancelEntity.TRANSACTIONDATE = cancellation.CancellationDate.Date;
                    cancelEntity.SHARESTRANSACTED = c.CancelShares;
                    cancelEntity.TRANSACTIONCODE = cancellation.CancellationDate >= c.VestDate ? "EXP" : awardEnumTranslator.TranslateCancellationReason(c.CancellationReason ?? CancellationReason.Termination, c.ExpenseTreatment);
                    cancelEntity.TRANSACTIONCODE = c.CancellationReason == CancellationReason.Transfer ? awardEnumTranslator.TranslateCancellationReason(CancellationReason.Transfer) : cancelEntity.TRANSACTIONCODE;                   // Prioritizing Transfers over other forms of cancellation
                    cancelEntity.EXPENSETREATMENTCODE = isEnhancedAccountingFeatureEnabled ? awardEnumTranslator.TranslateCancellationReasonCode(c.CancellationReason, c.ExpenseTreatment) : null;
                    cancelEntity.ENTRYDATE = cancellation.EffectiveDate.Date;
                    cancelEntity.CLIENTSEQUENCENO = null;
                    cancelEntity.LASTMODDATETIME = DateTime.Now;
                    cancelEntity.LASTMODUSERID = userId;
                    cancelEntity.VESTDATE = c.VestDate;
                    cancelEntity.VESTASOFDATE = cancellation.VestingAsOfdate;
                    cancelEntity.CANCTRANSACTIONNUMBER = transactionNumber;
                    cancelEntity.CANCELLATIONCOMMENT = "Manual Cancellation";
                    cancelEntity.SYSENTRYDATE = DateTime.Now;

                    context.EMS_OPTION_CANCELLATIONS.Add(cancelEntity);

                });

                //save changes
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    result.CancelledShares = cancellation.TotalUnitsCancelled + cancellation.TotalUnitsAlreadyCancelled;
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    if (ex is System.Data.Entity.Validation.DbEntityValidationException)
                    {
                        var dbvalidationEx = ex as System.Data.Entity.Validation.DbEntityValidationException;
                        if (dbvalidationEx != null && dbvalidationEx.EntityValidationErrors.Any())
                        {
                            dbvalidationEx.EntityValidationErrors.ToList().ForEach(validationResult =>
                            {
                                validationResult.ValidationErrors.ToList().ForEach(validationError =>
                                {
                                    Log.Error(ex, "Unable to cancel stock option - {ValidationErrorMessage}", validationError.ErrorMessage);
                                    result.Errors.Add($"Unable to cancel stock option - {validationError.ErrorMessage}");
                                });
                            });
                        }
                    }
                    else
                    {
                        Log.Error(ex, "Unable to cancel stock option");
                        result.Errors.Add("Unable to cancel stock option");
                    }
                    trans.Rollback();
                }

            }

            return result;
        }

        [Trace]
        private IAwardCancelResult CancelOption(int companyId, int awardId, int userId, Cancellation cancellation, out decimal? cancellationTransactionId)
        {
            var result = new AwardCancelResult();
            var option = context.BS__EMS_OPTION_GRANTS.FirstOrDefault(a => a.GRANTID == awardId && a.COMPANYID == companyId);
            cancellationTransactionId = 0;
            if (option == null)
            {
                Log.Error("Unable to find option. Cancellation failed.");
                result.Errors.Add("Unable to find option. Cancellation failed");
                return result;
            }

            var transactionNumber = context.EMS_OPTION_CANCELLATIONS
                .Where(a => a.BS__EMS_OPTION_GRANT.COMPANYID == companyId).Max(a => a.CANCTRANSACTIONNUMBER);

            if (!transactionNumber.HasValue) transactionNumber = 0;
            transactionNumber = transactionNumber + 1;
            cancellationTransactionId = transactionNumber;
            var awardEnumTranslator = new AwardEnumTranslator();

            //vesting segment
            cancellation.VestingSegments.Where(a => a.CancelShares > 0).OrderBy(a => a.VestDate).ToList().ForEach(c =>
            {
                var key = context.Database.SqlQuery<int>("select seq_ems_option_cancellations.nextval from dual").First();
                var cancelEntity = new EMS_OPTION_CANCELLATION();
                cancelEntity.TRANSACTIONID = key;
                cancelEntity.GRANTID = awardId;
                cancelEntity.TRANSACTIONDATE = cancellation.CancellationDate.Date;
                cancelEntity.SHARESTRANSACTED = c.CancelShares;
                cancelEntity.TRANSACTIONCODE = cancellation.CancellationDate >= c.VestDate ? "EXP" : awardEnumTranslator.TranslateCancellationReason(c.CancellationReason ?? CancellationReason.Termination, c.ExpenseTreatment);
                cancelEntity.TRANSACTIONCODE = c.CancellationReason == CancellationReason.Transfer ? awardEnumTranslator.TranslateCancellationReason(CancellationReason.Transfer) : cancelEntity.TRANSACTIONCODE;                   // Prioritizing Transfers over other forms of cancellation
                cancelEntity.ENTRYDATE = cancellation.EffectiveDate.Date;
                cancelEntity.CLIENTSEQUENCENO = null;
                cancelEntity.LASTMODDATETIME = DateTime.Now;
                cancelEntity.LASTMODUSERID = userId;
                cancelEntity.VESTDATE = c.VestDate;
                cancelEntity.VESTASOFDATE = cancellation.VestingAsOfdate;
                cancelEntity.CANCTRANSACTIONNUMBER = transactionNumber;
                cancelEntity.CANCELLATIONCOMMENT = "Manual Cancellation";
                cancelEntity.SYSENTRYDATE = DateTime.Now;

                context.EMS_OPTION_CANCELLATIONS.Add(cancelEntity);

            });

            //save changes
            try
            {
                result.RecordsChanged += context.SaveChanges();
                result.CancelledShares = cancellation.TotalUnitsCancelled + cancellation.TotalUnitsAlreadyCancelled;
            }
            catch (Exception ex)
            {
                if (ex is System.Data.Entity.Validation.DbEntityValidationException)
                {
                    var dbvalidationEx = ex as System.Data.Entity.Validation.DbEntityValidationException;
                    if (dbvalidationEx != null && dbvalidationEx.EntityValidationErrors.Any())
                    {
                        dbvalidationEx.EntityValidationErrors.ToList().ForEach(validationResult =>
                        {
                            validationResult.ValidationErrors.ToList().ForEach(validationError =>
                            {
                                Log.Error(ex, "Unable to cancel stock option - {ValidationErrorMessage}", validationError.ErrorMessage);
                                result.Errors.Add($"Unable to cancel stock option - {validationError.ErrorMessage}");
                            });
                        });
                    }
                }
                else
                {
                    Log.Error(ex, "Unable to cancel stock option");
                    result.Errors.Add("Unable to cancel stock option");
                }
            }
            return result;
        }

        [Trace]
        public List<StockOptionCancellation> GetStockOptionCancellationDetails(int companyId, int awardId)
        {
            var entities =
                context.EMS_OPTION_CANCELLATIONS.Where(
                    x => x.GRANTID == awardId && x.BS__EMS_OPTION_GRANT.COMPANYID == companyId).Select(x => new
                    {
                        Id = x.TRANSACTIONID,
                        x.TRANSACTIONDATE,
                        x.CLIENTSEQUENCENO,
                        x.CANCELLATIONCOMMENT,
                        x.ENTRYDATE,
                        x.SHARESTRANSACTED,
                        x.SYSENTRYDATE,
                        x.CANCTRANSACTIONNUMBER,
                        x.VESTASOFDATE,
                        x.VESTDATE,
                        x.TRANSACTIONCODE,
                        x.EXPENSETREATMENTCODE,
                    }).OrderBy(a => a.TRANSACTIONDATE).ThenBy(a => a.VESTDATE).ToList();

            var cancellations = new List<StockOptionCancellation>();
            var trans = new AwardEnumTranslator();

            entities.ForEach(entity =>
            {
                var cancel = new StockOptionCancellation();
                cancel.Id = entity.Id.ToInt();
                cancel.CancellationDate = entity.TRANSACTIONDATE;
                cancel.ClientSequenceNumber = entity.CLIENTSEQUENCENO ?? "";
                cancel.Comment = entity.CANCELLATIONCOMMENT ?? "";
                cancel.EffectiveDate = entity.ENTRYDATE;
                cancel.SharesCancelled = entity.SHARESTRANSACTED ?? 0;
                cancel.SystemEntryDate = entity.SYSENTRYDATE;
                cancel.TransanctionNumber = entity.CANCTRANSACTIONNUMBER ?? 0;
                cancel.VestDateAsOfDateForCancelledShares = entity.VESTASOFDATE;
                cancel.VestDateForCancelledShares = entity.VESTDATE;
                cancel.CancellationReason = trans.TranslateCancellationReason(entity.TRANSACTIONCODE, entity.CANCELLATIONCOMMENT);
                cancel.ExpenseTreatment = trans.TranslateExpenseTreatment(entity.TRANSACTIONCODE, entity.EXPENSETREATMENTCODE);
                cancellations.Add(cancel);
            });
            return cancellations;
        }

        [Trace]
        public ISaveResult CreatePerformanceStockOption(int companyId, int userId, IPerformanceStockOption model)
        {
            var result = PersistStockOption(model, companyId, userId, true);
            return result;
        }

        [Trace]
        public ISaveResult UpdatePerformanceStockOption(int companyId, int userId, IPerformanceStockOption model)
        {
            var result = PersistStockOption(model, companyId, userId, false);
            return result;
        }

        [Trace]
        public ISaveResult DeletePerformanceStockOption(int companyId, int awardId)
        {
            UnwindModification(awardId, "O");

            var result = new SaveResult();

            // as of 7-1-2016, this works the same as deleting a regular option. This may change.
            var existingEntity =
                context.BS__EMS_OPTION_GRANTS.FirstOrDefault(x => x.GRANTID == awardId && x.COMPANYID == companyId);

            if (existingEntity != null)
            {
                if (existingEntity.REGRANTAWARDID != null)
                {
                    var grantNumber =
                        context.Database.SqlQuery<string>(
                            $"select F_BS__EMS_FMT_GRANT_NUMBER({existingEntity.GRANTID}) from dual").First();
                    result.Warnings.Add(
                        $"Grant number {grantNumber} cannot be deleted as this has already been cancelled and replaced with a new grant.");
                    result.CreatedIds.Add(awardId);
                }
                else
                {
                    context.BS__EMS_OPTION_GRANTS.Remove(existingEntity);
                }
            }

            result.RecordsChanged = context.SaveChanges();
            return result;
        }

        [Trace]
        public ISaveResult CreateRestrictedAward(int companyId, int userId, IRestrictedAward model)
        {
            var result = PersistRestrictedAward(model, companyId, userId, true);
            return result;
        }

        [Trace]
        public ISaveResult UpdateRestrictedAward(int companyId, int userId, IRestrictedAward model)
        {
            var result = PersistRestrictedAward(model, companyId, userId, false);
            return result;
        }

        [Trace]
        public ISaveResult DeleteTransferRecord(decimal transferId, int companyId)
        {
            var result = new SaveResult();
            var data = context.EMS_GRANT_TRANSFERS.FirstOrDefault(x => x.TRANSFERID == transferId && x.COMPANYID == companyId);
            if (data != null)
            {
                context.EMS_GRANT_TRANSFERS.Remove(data);
            }
            result.RecordsChanged = context.SaveChanges();
            return result;
        }

        [Trace]
        public ISaveResult DeleteRestrictedAward(int companyId, int awardId)
        {

            var result = new SaveResult();

            var existingEntity =
                context.EMS_RS_AWARDS.FirstOrDefault(x => x.RSAWARDID == awardId && x.COMPANYID == companyId);

            if (existingEntity != null)
            {
                if (existingEntity.REGRANTAWARDID != null)
                {
                    var awardNumber =
                        context.Database.SqlQuery<string>(
                            $"select F_BS__EMS_FMT_AWARD_NUMBER({existingEntity.RSAWARDID}) from dual").First();
                    result.Warnings.Add(
                        $"Grant number {awardNumber} cannot be deleted as this has already been cancelled and replaced with a new grant.");
                    result.CreatedIds.Add(awardId);
                }
                else
                {
                    context.EMS_RS_AWARDS.Remove(existingEntity);
                }
            }

            result.RecordsChanged = context.SaveChanges();
            return result;
        }

        [Trace]
        public IAwardCancelResult CancelRestrictedAward(int companyId, int awardId, int roleId, int userId,
            DateTime cancelDate, decimal sharesToCancel, decimal shareBalance)
        {
            var result = new AwardCancelResult();
            // refer to rs_shares_forfeited.aspx.vb line 450

            try
            {

                // fire the cancellation
                var userParams = new[]
                {
                    new OracleParameter("InRSAwardID", OracleDbType.Decimal).Value = awardId,
                    new OracleParameter("InSharesCancelled", OracleDbType.Decimal).Value = sharesToCancel,
                    new OracleParameter("InExistingShares", OracleDbType.Decimal).Value = shareBalance,
                    new OracleParameter("InLastModUserID", OracleDbType.Decimal).Value = userId,
                    new OracleParameter("InLastModRoleID", OracleDbType.Decimal).Value = roleId,
                    new OracleParameter("InCompanyFirmID", OracleDbType.Decimal).Value = 0,
                    // it's zero when role ID = 4 or 22
                    new OracleParameter("InEmpSalesRepID", OracleDbType.Decimal).Value = userId,
                    // it's the user ID when role ID = 4 or 22
                    new OracleParameter("InCancellationDate", OracleDbType.Date).Value = cancelDate.Date,
                    new OracleParameter("InDEUCancelFlag", OracleDbType.Varchar2).Value = "M",
                };
                context.Database.ExecuteSqlCommand(
                    "BEGIN SP_EMS_RS_AWARD_CANCEL(InRSAwardID => :InRSAwardID,InSharesCancelled => :InSharesCancelled,InExistingShares => :InExistingShares,InLastModUserID => :InLastModUserID,InLastModRoleID => :InLastModRoleID,InCompanyFirmID => :InCompanyFirmID,InEmpSalesRepID => :InEmpSalesRepID,InCancellationDate => :InCancellationDate,InDEUCancelFlag => :InDEUCancelFlag); END;",
                    userParams);
                result.CancelledShares = sharesToCancel;

                var award = context.EMS_RS_AWARDS.Where(a => a.RSAWARDID == awardId).Select(a => new
                {
                    SharesGranted = a.SHARESORUNITSISSUED,
                    Vested = OracleFunctions.F_WRAP_VESTED_LESS_CANCELLED(a.RSAWARDID, DateTime.Now),
                    Released = OracleFunctions.F_EMS_RS_DIV_EQ_TOTAL_VESTED(a.RSAWARDID, DateTime.Now),
                    SharesCancelled = a.EMS_RS_AWARD_CANCELLATION.Any() ? a.EMS_RS_AWARD_CANCELLATION.Sum(cancellation => cancellation.SHARESCANCELLED) : 0
                }).FirstOrDefault();

                if (award != null && award.SharesCancelled.HasValue)
                {
                    if (award.Vested + award.SharesCancelled >= award.SharesGranted)
                    {
                        var entity = context.EMS_RS_AWARDS.First(x => x.RSAWARDID == awardId && x.COMPANYID == companyId);
                        entity.STATUS = "C"; // oracle for cancelled
                        context.SaveChanges();
                    }
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to cancel award");
                result.Errors.Add("Unable to cancel award");
            }

            return result;
        }

        [Trace]
        public IAwardCancelResult CancelRestrictedAward(int companyId, int awardId, int roleId, int userId,
            Cancellation cancellation)
        {
            var result = new AwardCancelResult();

            using (var trans = context.Database.BeginTransaction())
            {

                var award = context.EMS_RS_AWARDS.FirstOrDefault(
                    a => a.RSAWARDID == awardId && a.COMPANYID == companyId);

                if (award == null)
                {
                    Log.Error("Unable to find award. Cancellation failed.");
                    result.Errors.Add("Unable to find award. Cancellation failed");
                    return result;
                }

                var transactionNumber = context.EMS_RS_AWARD_CANCELLATIONS.Where(a => a.EMS_RS_AWARD.COMPANYID == companyId)
                    .Max(a => a.CANCTRANSACTIONNUMBER);

                if (!transactionNumber.HasValue) transactionNumber = 0;
                transactionNumber = transactionNumber + 1;

                var trackCancellationIds = new List<KeyValuePair<DateTime?, decimal>>();
                var trackCancellationReasons = new Dictionary<DateTime, string>();

                //vesting segment
                var awardEnumTranslator = new AwardEnumTranslator();
                var isEnhancedAccountingFeatureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnhancedAccounting, companyId).Enabled;

                cancellation.VestingSegments.Where(a => a.CancelShares > 0).OrderBy(a => a.VestDate).ToList().ForEach(c =>
                {
                    var key = context.GetSequence("seq_ems_rs_award_cancellation").GetNextVal();
                    var cancelEntity = new EMS_RS_AWARD_CANCELLATION();
                    cancelEntity.RSCANCELLATIONID = key;
                    cancelEntity.RSAWARDID = awardId;
                    cancelEntity.CANCELLATIONDATE = cancellation.CancellationDate.Date;
                    cancelEntity.SHARESCANCELLED = c.CancelShares;
                    cancelEntity.DESHARESCANCELLED = 0;
                    var cancellationReason = awardEnumTranslator.TranslateCancellationReason(c.CancellationReason ?? CancellationReason.Termination, c.ExpenseTreatment);
                    cancelEntity.CANCELLATIONREASON = cancellationReason;
                    cancelEntity.EXPENSETREATMENTCODE = isEnhancedAccountingFeatureEnabled ? awardEnumTranslator.TranslateCancellationReasonCode(c.CancellationReason, c.ExpenseTreatment) : null;
                    cancelEntity.ENTRYDATE = cancellation.EffectiveDate.Date;
                    cancelEntity.CLIENTSEQUENCENO = null;
                    cancelEntity.LASTMODDATETIME = DateTime.Now;
                    cancelEntity.LASTMODUSERID = userId;
                    cancelEntity.VESTDATE = c.VestDate;
                    cancelEntity.VESTASOFDATE = cancellation.VestingAsOfdate;
                    cancelEntity.CANCTRANSACTIONNUMBER = transactionNumber;
                    cancelEntity.CANCELLATIONCOMMENT = "Manual Cancellation";
                    cancelEntity.SYSENTRYDATE = DateTime.Now;

                    context.EMS_RS_AWARD_CANCELLATIONS.Add(cancelEntity);

                    trackCancellationIds.Add(new KeyValuePair<DateTime?, decimal>(c.VestDate, key));
                    trackCancellationReasons.Add(c.VestDate, cancellationReason == "CANT" ? "T" : cancellationReason);

                });

                var trackDeusCancellations = new Dictionary<DateTime, decimal>();
                cancellation.DeuCancellations.ForEach(deu =>
                {
                    var deulist = deu.VestingSegments.LeftJoin(trackCancellationIds, segs => new { A = (DateTime?)segs.VestDate }, trackIds => new { A = trackIds.Key }, (seglist, trackIds) => new { seglist, trackIds })
                        .Where(s => s.seglist.CancelShares > 0 || s.seglist.CancelCash > 0).ToList();

                    deulist.ForEach(segment =>
                    {
                        if (segment.trackIds.Key == null)
                        {
                            if (!trackDeusCancellations.Any(s => s.Key == segment.seglist.VestDate))
                            {
                                var rSCancellationId = context.GetSequence("seq_ems_rs_award_cancellation").GetNextVal();
                                var cancelEntity = new EMS_RS_AWARD_CANCELLATION();
                                cancelEntity.RSCANCELLATIONID = rSCancellationId;
                                cancelEntity.RSAWARDID = awardId;
                                cancelEntity.CANCELLATIONDATE = cancellation.CancellationDate.Date;
                                cancelEntity.SHARESCANCELLED = 0;
                                cancelEntity.DESHARESCANCELLED = 0;
                                cancelEntity.CANCELLATIONREASON = "CANC";
                                cancelEntity.ENTRYDATE = cancellation.EffectiveDate.Date;
                                cancelEntity.CLIENTSEQUENCENO = null;
                                cancelEntity.LASTMODDATETIME = DateTime.Now;
                                cancelEntity.LASTMODUSERID = userId;
                                cancelEntity.VESTDATE = segment.seglist.VestDate;
                                cancelEntity.VESTASOFDATE = cancellation.VestingAsOfdate;
                                cancelEntity.CANCTRANSACTIONNUMBER = transactionNumber;
                                cancelEntity.CANCELLATIONCOMMENT = "Manual Cancellation";
                                cancelEntity.SYSENTRYDATE = DateTime.Now;

                                context.EMS_RS_AWARD_CANCELLATIONS.Add(cancelEntity);

                                trackDeusCancellations.Add(segment.seglist.VestDate, rSCancellationId);
                            }
                        }

                        var key = context.GetSequence("seq_ems_deu_cancellation").GetNextVal();
                        var deuCancellation = new EMS_DEU_CANCELLATION();
                        deuCancellation.DEUCANCELLATIONID = key;
                        deuCancellation.CANCELLATIONDATE = cancellation.CancellationDate.Date;
                        deuCancellation.SHARESCANCELLED = segment.seglist.CancelShares; // only for stock, set cashdeucancelled 0
                        deuCancellation.CASHDEUCANCELLED = segment.seglist.CancelCash; // only for cash accrued, set sharescancelled 0
                        deuCancellation.DEUINTERESTCANCELLED = segment.seglist.CancelCashInterest; // only for cash accrued
                        deuCancellation.LASTMODDATETIME = DateTime.Now;
                        deuCancellation.LASTMODUSERID = userId;
                        deuCancellation.DIVEQUIVALENTSID = deu.Id;
                        deuCancellation.CANCELLATIONREASON = segment.trackIds.Key == null ? "T" : trackCancellationReasons[segment.seglist.VestDate];
                        deuCancellation.VESTDATE = segment.seglist.VestDate.Date;
                        deuCancellation.VESTASOFDATE = cancellation.VestingAsOfdate.Date;
                        deuCancellation.RSCANCELLATIONID = segment.trackIds.Key == null ? trackDeusCancellations[segment.seglist.VestDate] : segment.trackIds.Value;
                        context.EMS_DEU_CANCELLATIONS.Add(deuCancellation);
                    });
                });


                var securityEnumTranslator = new SecurityEnumTranslator();

                if (new[]
                {
                    awardEnumTranslator.TranslateAwardType(AwardType.RSA, "EMS_AWARD_TYPE"),
                    awardEnumTranslator.TranslateAwardType(AwardType.RSP, "EMS_AWARD_TYPE"),
                    awardEnumTranslator.TranslateAwardType(AwardType.PSS, "")
                }.Contains(award.RESTRICTEDSTOCKTYPECODE))
                {

                    var activeSecurityIssue = context.BS__EMS_SECURITY_ISSUES.FirstOrDefault(a =>
                        a.RSAWARDID == award.RSAWARDID && a.COMPANYID == companyId && a.STATUS == "A" &&
                        new[] { "S", "N", "E", "R" }.Contains(a.ISSUETYPECODE) && a.SECURITYISSUEID ==
                        context.BS__EMS_SECURITY_ISSUES
                            .Where(b => b.RSAWARDID == award.RSAWARDID && b.COMPANYID == companyId && b.STATUS == "A" &&
                                        new[] { "S", "N", "E", "R" }.Contains(b.ISSUETYPECODE))
                            .Max(b => b.SECURITYISSUEID));

                    if (activeSecurityIssue != null)
                    {
                        //update active security issue to repurchase
                        activeSecurityIssue.STATUS =
                            securityEnumTranslator.TranslateIssueStatus(IssueStatus.Repurchased);
                        activeSecurityIssue.CANCELLATIONDATE = cancellation.CancellationDate.Date;
                        activeSecurityIssue.LASTMODDATETIME = DateTime.Now;
                        activeSecurityIssue.LASTMODROLEID = roleId;
                        activeSecurityIssue.LASTMODCOMPANYFIRMID = 0;
                        activeSecurityIssue.LASTMODEMPSALESREPID = userId;
                        activeSecurityIssue.LASTMODUSERID = userId;


                        var treasuryInformation = context.BS__EMS_SECURITY_ISSUES
                            .Where(a => a.SECURITYISSUEID == activeSecurityIssue.SECURITYISSUEID).Select(a => new
                            {
                                a.BS__EMS_SECURITIES.SECURITYTYPELOOKUPID,
                                a.BS__EMS_SECURITIES.BS__EMS_COMPANY.TREASSTOCKACCTMETHOD,
                                a.TREASURYSHARES,
                                SharePrice = OracleFunctions.F_EMS_GET_SPLIT_FACTOR(a.SECURITYID, a.ISSUEDATE,
                                    cancellation.CancellationDate)
                            }).FirstOrDefault();

                        var treasuryShares = (decimal)0;
                        var costBasis = (decimal)0;
                        if (treasuryInformation != null)
                        {

                            var treasuryStockAccountMethod = treasuryInformation.TREASSTOCKACCTMETHOD ?? string.Empty;
                            var residualSharePrice = treasuryInformation.SharePrice == 0 || treasuryInformation.SharePrice == null ? 0 : Math.Round((double)(activeSecurityIssue.SHAREPRICE / treasuryInformation.SharePrice), 0);

                            var existingPrice = (decimal?)0;
                            if (activeSecurityIssue.TREASURYSHARES > 0)
                            {

                                var p1 = new OracleParameter("securityId", activeSecurityIssue.SECURITYID);
                                var p2 = new OracleParameter("securityIssueId", activeSecurityIssue.SECURITYISSUEID);
                                var p3 = new OracleParameter("existingTreasuryShares",
                                    activeSecurityIssue.TREASURYSHARES);
                                var parameters = new object[] { p1, p2, p3 };

                                existingPrice = context.Database
                                    .SqlQuery<decimal?>(
                                        $"select nvl(round(F_BS__EMS_GET_COST_BASIS(:securityId, :securityIssueId, :existingTreasuryShares), 4), 0) from dual",
                                        parameters).First();
                            }

                            if (!treasuryStockAccountMethod.Equals(
                                    TreasuryStockAcctMethodTranslator.TranslateTreasuryStock(TreasuryStockAcctMethod
                                        .ConstructiveRetirement)) && treasuryInformation.SECURITYTYPELOOKUPID == 12)
                            {
                                treasuryShares = cancellation.TotalUnitsCancelled;
                                costBasis = existingPrice ?? 0;
                            }

                            //create repurchase transaction
                            var repurchaseIssue = new BS__EMS_SECURITY_ISSUE();
                            var repurchaseIssueKey = context.GetSequence("seq_bs__ems_security_issue").GetNextVal();
                            repurchaseIssue.SECURITYISSUEID = repurchaseIssueKey;
                            repurchaseIssue.SECURITYID = activeSecurityIssue.SECURITYID;
                            repurchaseIssue.EQUITYHOLDERID = activeSecurityIssue.EQUITYHOLDERID;
                            repurchaseIssue.RSAWARDID = awardId;
                            repurchaseIssue.COMPANYID = companyId;
                            repurchaseIssue.NUMBEROFSHARES = cancellation.TotalUnitsCancelled;
                            repurchaseIssue.SHAREPRICE = 0;
                            repurchaseIssue.ISSUEDATE = cancellation.CancellationDate.Date;
                            repurchaseIssue.STATUS = securityEnumTranslator.TranslateIssueStatus(IssueStatus.Active);
                            repurchaseIssue.ISSUETYPECODE =
                                securityEnumTranslator.TranslateIssueType(IssueType.Purchase);
                            repurchaseIssue.TREASURYSHARES = treasuryShares;
                            repurchaseIssue.COSTBASIS = costBasis;
                            repurchaseIssue.CANCELLATIONREFERENCEID = activeSecurityIssue.SECURITYISSUEID;
                            repurchaseIssue.LASTMODDATETIME = DateTime.Now;
                            repurchaseIssue.LASTMODROLEID = roleId;
                            repurchaseIssue.LASTMODCOMPANYFIRMID = 0;
                            repurchaseIssue.LASTMODEMPSALESREPID = userId;
                            repurchaseIssue.RSCANCELLATIONID = 0;
                            repurchaseIssue.LASTMODUSERID = userId;

                            context.BS__EMS_SECURITY_ISSUES.Add(repurchaseIssue);

                            //create residual if any
                            var shareBalance = activeSecurityIssue.NUMBEROFSHARES - cancellation.TotalUnitsCancelled;
                            if (shareBalance > 0)
                            {
                                var security = context.BS__EMS_SECURITIES.First(a =>
                                    a.SECURITYID == activeSecurityIssue.SECURITYID);
                                var nextCertificateNumber = security?.NEXTCERTIFICATENUMBER ?? 1;


                                if (!treasuryStockAccountMethod.Equals(
                                        TreasuryStockAcctMethodTranslator.TranslateTreasuryStock(TreasuryStockAcctMethod
                                            .ConstructiveRetirement)) &&
                                    treasuryInformation.SECURITYTYPELOOKUPID == 12 && cancellation.TotalUnitsCancelled <
                                    treasuryInformation.TREASURYSHARES)
                                {
                                    treasuryShares = treasuryInformation.TREASURYSHARES.GetValueOrDefault() -
                                                     cancellation.TotalUnitsCancelled;
                                }
                                else
                                {
                                    treasuryShares = 0;
                                }

                                var residualIssue = new BS__EMS_SECURITY_ISSUE();
                                var residualIssueKey = context.GetSequence("seq_bs__ems_security_issue").GetNextVal();
                                residualIssue.SECURITYISSUEID = residualIssueKey;
                                residualIssue.SECURITYID = activeSecurityIssue.SECURITYID;

                                residualIssue.EQUITYHOLDERID = activeSecurityIssue.EQUITYHOLDERID;
                                residualIssue.RSAWARDID = awardId;
                                residualIssue.COMPANYID = companyId;
                                residualIssue.CERTIFICATENUMBER = nextCertificateNumber;
                                residualIssue.NUMBEROFSHARES = shareBalance;
                                residualIssue.SHAREPRICE =
                                    (decimal?)(treasuryInformation.SharePrice == 0 ||
                                                treasuryInformation.SharePrice == null
                                        ? 0
                                        : Math.Round(
                                            (double)(activeSecurityIssue.SHAREPRICE / treasuryInformation.SharePrice),
                                            0));
                                residualIssue.ISSUEDATE = cancellation.CancellationDate.Date;
                                residualIssue.STATUS = securityEnumTranslator.TranslateIssueStatus(IssueStatus.Active);
                                residualIssue.EXERCISEID = activeSecurityIssue.EXERCISEID;
                                residualIssue.WARRANTID = activeSecurityIssue.WARRANTID;
                                residualIssue.ISSUETYPECODE =
                                    securityEnumTranslator.TranslateIssueType(IssueType.RestrictedStock);
                                residualIssue.TREASURYSHARES = treasuryShares;
                                residualIssue.COSTBASIS = costBasis;
                                residualIssue.CANCELLATIONREFERENCEID = activeSecurityIssue.SECURITYISSUEID;
                                residualIssue.LASTMODDATETIME = DateTime.Now;
                                residualIssue.LASTMODROLEID = roleId;
                                residualIssue.LASTMODCOMPANYFIRMID = 0;
                                residualIssue.LASTMODEMPSALESREPID = userId;
                                residualIssue.RSCANCELLATIONID = 0;
                                residualIssue.LASTMODUSERID = userId;

                                context.BS__EMS_SECURITY_ISSUES.Add(residualIssue);
                            }
                        }

                    }
                }

                //set cancellation status
                if (award.SHARESORUNITSISSUED <=
                    cancellation.TotalUnitsCancelled + cancellation.TotalUnitsAlreadyCancelled)
                {
                    award.STATUS = "C";
                }

                //save changes
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    result.CancelledShares = cancellation.TotalUnitsCancelled + cancellation.TotalUnitsAlreadyCancelled;
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    if (ex is System.Data.Entity.Validation.DbEntityValidationException)
                    {
                        var dbvalidationEx = ex as System.Data.Entity.Validation.DbEntityValidationException;
                        if (dbvalidationEx != null && dbvalidationEx.EntityValidationErrors.Any())
                        {
                            dbvalidationEx.EntityValidationErrors.ToList().ForEach(validationResult =>
                            {
                                validationResult.ValidationErrors.ToList().ForEach(validationError =>
                                {
                                    Log.Error(ex, "Unable to cancel award - {ValidationErrorMessage}", validationError.ErrorMessage);
                                    result.Errors.Add($"Unable to cancel award - {validationError.ErrorMessage}");
                                });
                            });
                        }
                    }
                    else
                    {
                        Log.Error(ex, "Unable to cancel award");
                        result.Errors.Add("Unable to cancel award");
                    }
                    trans.Rollback();
                }
            }

            return result;

        }

        private IAwardCancelResult CancelAward(int companyId, int awardId, int roleId, int userId,
            Cancellation cancellation, out decimal? cancellationTransactionId)
        {
            var result = new AwardCancelResult();
            cancellationTransactionId = 0;
            var award = context.EMS_RS_AWARDS.FirstOrDefault(
                a => a.RSAWARDID == awardId && a.COMPANYID == companyId);

            if (award == null)
            {
                Log.Error("Unable to find award. Cancellation failed.");
                result.Errors.Add("Unable to find award. Cancellation failed");
                return result;
            }

            var transactionNumber = context.EMS_RS_AWARD_CANCELLATIONS.Where(a => a.EMS_RS_AWARD.COMPANYID == companyId)
                .Max(a => a.CANCTRANSACTIONNUMBER);

            if (!transactionNumber.HasValue) transactionNumber = 0;
            transactionNumber = transactionNumber + 1;
            cancellationTransactionId = transactionNumber;
            var trackCancellationIds = new List<KeyValuePair<DateTime?, decimal>>();
            var trackCancellationReasons = new Dictionary<DateTime, string>();

            //vesting segment
            var awardEnumTranslator = new AwardEnumTranslator();
            cancellation.VestingSegments.Where(a => a.CancelShares > 0).OrderBy(a => a.VestDate).ToList().ForEach(c =>
            {
                var key = context.GetSequence("seq_ems_rs_award_cancellation").GetNextVal();
                var cancelEntity = new EMS_RS_AWARD_CANCELLATION();
                cancelEntity.RSCANCELLATIONID = key;
                cancelEntity.RSAWARDID = awardId;
                cancelEntity.CANCELLATIONDATE = cancellation.CancellationDate.Date;
                cancelEntity.SHARESCANCELLED = c.CancelShares;
                cancelEntity.DESHARESCANCELLED = 0;
                var cancellationReason = awardEnumTranslator.TranslateCancellationReason(c.CancellationReason ?? CancellationReason.Termination, c.ExpenseTreatment);
                cancelEntity.CANCELLATIONREASON = cancellationReason;
                cancelEntity.ENTRYDATE = cancellation.EffectiveDate.Date;
                cancelEntity.CLIENTSEQUENCENO = null;
                cancelEntity.LASTMODDATETIME = DateTime.Now;
                cancelEntity.LASTMODUSERID = userId;
                cancelEntity.VESTDATE = c.VestDate;
                cancelEntity.VESTASOFDATE = cancellation.VestingAsOfdate;
                cancelEntity.CANCTRANSACTIONNUMBER = transactionNumber;
                cancelEntity.CANCELLATIONCOMMENT = "Manual Cancellation";
                cancelEntity.SYSENTRYDATE = DateTime.Now;

                context.EMS_RS_AWARD_CANCELLATIONS.Add(cancelEntity);

                trackCancellationIds.Add(new KeyValuePair<DateTime?, decimal>(c.VestDate, key));
                trackCancellationReasons.Add(c.VestDate, cancellationReason == "CANT" ? "T" : cancellationReason);

            });

            var trackDeusCancellations = new Dictionary<DateTime, decimal>();
            cancellation.DeuCancellations.ForEach(deu =>
            {
                var deulist = deu.VestingSegments.LeftJoin(trackCancellationIds, segs => new { A = (DateTime?)segs.VestDate }, trackIds => new { A = trackIds.Key }, (seglist, trackIds) => new { seglist, trackIds })
                    .Where(s => s.seglist.CancelShares > 0 || s.seglist.CancelCash > 0).ToList();

                deulist.ForEach(segment =>
                {
                    if (segment.trackIds.Key == null)
                    {
                        if (!trackDeusCancellations.Any(s => s.Key == segment.seglist.VestDate))
                        {
                            var rSCancellationId = context.GetSequence("seq_ems_rs_award_cancellation").GetNextVal();
                            var cancelEntity = new EMS_RS_AWARD_CANCELLATION();
                            cancelEntity.RSCANCELLATIONID = rSCancellationId;
                            cancelEntity.RSAWARDID = awardId;
                            cancelEntity.CANCELLATIONDATE = cancellation.CancellationDate.Date;
                            cancelEntity.SHARESCANCELLED = 0;
                            cancelEntity.DESHARESCANCELLED = 0;
                            var cancellationReason = cancellation.VestingSegments.First(x => x.VestDate == segment.seglist.VestDate).CancellationReason == CancellationReason.Transfer ? awardEnumTranslator.TranslateCancellationReason(CancellationReason.Transfer) : "CANC";
                            cancelEntity.CANCELLATIONREASON = cancellationReason;
                            cancelEntity.ENTRYDATE = cancellation.EffectiveDate.Date;
                            cancelEntity.CLIENTSEQUENCENO = null;
                            cancelEntity.LASTMODDATETIME = DateTime.Now;
                            cancelEntity.LASTMODUSERID = userId;
                            cancelEntity.VESTDATE = segment.seglist.VestDate;
                            cancelEntity.VESTASOFDATE = cancellation.VestingAsOfdate;
                            cancelEntity.CANCTRANSACTIONNUMBER = transactionNumber;
                            cancelEntity.CANCELLATIONCOMMENT = "Manual Cancellation";
                            cancelEntity.SYSENTRYDATE = DateTime.Now;

                            context.EMS_RS_AWARD_CANCELLATIONS.Add(cancelEntity);

                            trackDeusCancellations.Add(segment.seglist.VestDate, rSCancellationId);
                        }
                    }

                    var key = context.GetSequence("seq_ems_deu_cancellation").GetNextVal();
                    var deuCancellation = new EMS_DEU_CANCELLATION();
                    deuCancellation.DEUCANCELLATIONID = key;
                    deuCancellation.CANCELLATIONDATE = cancellation.CancellationDate.Date;
                    deuCancellation.SHARESCANCELLED = segment.seglist.CancelShares; // only for stock, set cashdeucancelled 0
                    deuCancellation.CASHDEUCANCELLED = segment.seglist.CancelCash; // only for cash accrued, set sharescancelled 0
                    deuCancellation.DEUINTERESTCANCELLED = segment.seglist.CancelCashInterest; // only for cash accrued
                    deuCancellation.LASTMODDATETIME = DateTime.Now;
                    deuCancellation.LASTMODUSERID = userId;
                    deuCancellation.DIVEQUIVALENTSID = deu.Id;
                    deuCancellation.CANCELLATIONREASON = segment.trackIds.Key == null ? "T" : trackCancellationReasons[segment.seglist.VestDate];
                    deuCancellation.VESTDATE = segment.seglist.VestDate.Date;
                    deuCancellation.VESTASOFDATE = cancellation.VestingAsOfdate.Date;
                    deuCancellation.RSCANCELLATIONID = segment.trackIds.Key == null ? trackDeusCancellations[segment.seglist.VestDate] : segment.trackIds.Value;
                    context.EMS_DEU_CANCELLATIONS.Add(deuCancellation);
                });
            });


            var securityEnumTranslator = new SecurityEnumTranslator();

            if (new[]
            {
                    awardEnumTranslator.TranslateAwardType(AwardType.RSA, "EMS_AWARD_TYPE"),
                    awardEnumTranslator.TranslateAwardType(AwardType.RSP, "EMS_AWARD_TYPE"),
                    awardEnumTranslator.TranslateAwardType(AwardType.PSS, "")
                }.Contains(award.RESTRICTEDSTOCKTYPECODE))
            {

                var activeSecurityIssue = context.BS__EMS_SECURITY_ISSUES.FirstOrDefault(a =>
                    a.RSAWARDID == award.RSAWARDID && a.COMPANYID == companyId && a.STATUS == "A" &&
                    new[] { "S", "N", "E", "R" }.Contains(a.ISSUETYPECODE) && a.SECURITYISSUEID ==
                    context.BS__EMS_SECURITY_ISSUES
                        .Where(b => b.RSAWARDID == award.RSAWARDID && b.COMPANYID == companyId && b.STATUS == "A" &&
                                    new[] { "S", "N", "E", "R" }.Contains(b.ISSUETYPECODE))
                        .Max(b => b.SECURITYISSUEID));

                if (activeSecurityIssue != null)
                {
                    //update active security issue to repurchase
                    activeSecurityIssue.STATUS =
                        securityEnumTranslator.TranslateIssueStatus(IssueStatus.Repurchased);
                    activeSecurityIssue.CANCELLATIONDATE = cancellation.CancellationDate.Date;
                    activeSecurityIssue.LASTMODDATETIME = DateTime.Now;
                    activeSecurityIssue.LASTMODROLEID = roleId;
                    activeSecurityIssue.LASTMODCOMPANYFIRMID = 0;
                    activeSecurityIssue.LASTMODEMPSALESREPID = userId;
                    activeSecurityIssue.LASTMODUSERID = userId;


                    var treasuryInformation = context.BS__EMS_SECURITY_ISSUES
                        .Where(a => a.SECURITYISSUEID == activeSecurityIssue.SECURITYISSUEID).Select(a => new
                        {
                            a.BS__EMS_SECURITIES.SECURITYTYPELOOKUPID,
                            a.BS__EMS_SECURITIES.BS__EMS_COMPANY.TREASSTOCKACCTMETHOD,
                            a.TREASURYSHARES,
                            SharePrice = OracleFunctions.F_EMS_GET_SPLIT_FACTOR(a.SECURITYID, a.ISSUEDATE,
                                cancellation.CancellationDate)
                        }).FirstOrDefault();

                    var treasuryShares = (decimal)0;
                    var costBasis = (decimal)0;
                    if (treasuryInformation != null)
                    {

                        var treasuryStockAccountMethod = treasuryInformation.TREASSTOCKACCTMETHOD ?? string.Empty;
                        var residualSharePrice = treasuryInformation.SharePrice == 0 || treasuryInformation.SharePrice == null ? 0 : Math.Round((double)(activeSecurityIssue.SHAREPRICE / treasuryInformation.SharePrice), 0);

                        var existingPrice = (decimal?)0;
                        if (activeSecurityIssue.TREASURYSHARES > 0)
                        {

                            var p1 = new OracleParameter("securityId", activeSecurityIssue.SECURITYID);
                            var p2 = new OracleParameter("securityIssueId", activeSecurityIssue.SECURITYISSUEID);
                            var p3 = new OracleParameter("existingTreasuryShares",
                                activeSecurityIssue.TREASURYSHARES);
                            var parameters = new object[] { p1, p2, p3 };

                            existingPrice = context.Database
                                .SqlQuery<decimal?>(
                                    $"select nvl(round(F_BS__EMS_GET_COST_BASIS(:securityId, :securityIssueId, :existingTreasuryShares), 4), 0) from dual",
                                    parameters).First();
                        }

                        if (!treasuryStockAccountMethod.Equals(
                                TreasuryStockAcctMethodTranslator.TranslateTreasuryStock(TreasuryStockAcctMethod
                                    .ConstructiveRetirement)) && treasuryInformation.SECURITYTYPELOOKUPID == 12)
                        {
                            treasuryShares = cancellation.TotalUnitsCancelled;
                            costBasis = existingPrice ?? 0;
                        }

                        //create repurchase transaction
                        var repurchaseIssue = new BS__EMS_SECURITY_ISSUE();
                        var repurchaseIssueKey = context.GetSequence("seq_bs__ems_security_issue").GetNextVal();
                        repurchaseIssue.SECURITYISSUEID = repurchaseIssueKey;
                        repurchaseIssue.SECURITYID = activeSecurityIssue.SECURITYID;
                        repurchaseIssue.EQUITYHOLDERID = activeSecurityIssue.EQUITYHOLDERID;
                        repurchaseIssue.RSAWARDID = awardId;
                        repurchaseIssue.COMPANYID = companyId;
                        repurchaseIssue.NUMBEROFSHARES = cancellation.TotalUnitsCancelled;
                        repurchaseIssue.SHAREPRICE = 0;
                        repurchaseIssue.ISSUEDATE = cancellation.CancellationDate.Date;
                        repurchaseIssue.STATUS = securityEnumTranslator.TranslateIssueStatus(IssueStatus.Active);
                        repurchaseIssue.ISSUETYPECODE =
                            securityEnumTranslator.TranslateIssueType(IssueType.Purchase);
                        repurchaseIssue.TREASURYSHARES = treasuryShares;
                        repurchaseIssue.COSTBASIS = costBasis;
                        repurchaseIssue.CANCELLATIONREFERENCEID = activeSecurityIssue.SECURITYISSUEID;
                        repurchaseIssue.LASTMODDATETIME = DateTime.Now;
                        repurchaseIssue.LASTMODROLEID = roleId;
                        repurchaseIssue.LASTMODCOMPANYFIRMID = 0;
                        repurchaseIssue.LASTMODEMPSALESREPID = userId;
                        repurchaseIssue.RSCANCELLATIONID = 0;
                        repurchaseIssue.LASTMODUSERID = userId;

                        context.BS__EMS_SECURITY_ISSUES.Add(repurchaseIssue);

                        //create residual if any
                        var shareBalance = activeSecurityIssue.NUMBEROFSHARES - cancellation.TotalUnitsCancelled;
                        if (shareBalance > 0)
                        {
                            var security = context.BS__EMS_SECURITIES.First(a =>
                                a.SECURITYID == activeSecurityIssue.SECURITYID);
                            var nextCertificateNumber = security?.NEXTCERTIFICATENUMBER ?? 1;


                            if (!treasuryStockAccountMethod.Equals(
                                    TreasuryStockAcctMethodTranslator.TranslateTreasuryStock(TreasuryStockAcctMethod
                                        .ConstructiveRetirement)) &&
                                treasuryInformation.SECURITYTYPELOOKUPID == 12 && cancellation.TotalUnitsCancelled <
                                treasuryInformation.TREASURYSHARES)
                            {
                                treasuryShares = treasuryInformation.TREASURYSHARES.GetValueOrDefault() -
                                                 cancellation.TotalUnitsCancelled;
                            }
                            else
                            {
                                treasuryShares = 0;
                            }

                            var residualIssue = new BS__EMS_SECURITY_ISSUE();
                            var residualIssueKey = context.GetSequence("seq_bs__ems_security_issue").GetNextVal();
                            residualIssue.SECURITYISSUEID = residualIssueKey;
                            residualIssue.SECURITYID = activeSecurityIssue.SECURITYID;

                            residualIssue.EQUITYHOLDERID = activeSecurityIssue.EQUITYHOLDERID;
                            residualIssue.RSAWARDID = awardId;
                            residualIssue.COMPANYID = companyId;
                            residualIssue.CERTIFICATENUMBER = nextCertificateNumber;
                            residualIssue.NUMBEROFSHARES = shareBalance;
                            residualIssue.SHAREPRICE =
                                (decimal?)(treasuryInformation.SharePrice == 0 ||
                                            treasuryInformation.SharePrice == null
                                    ? 0
                                    : Math.Round(
                                        (double)(activeSecurityIssue.SHAREPRICE / treasuryInformation.SharePrice),
                                        0));
                            residualIssue.ISSUEDATE = cancellation.CancellationDate.Date;
                            residualIssue.STATUS = securityEnumTranslator.TranslateIssueStatus(IssueStatus.Active);
                            residualIssue.EXERCISEID = activeSecurityIssue.EXERCISEID;
                            residualIssue.WARRANTID = activeSecurityIssue.WARRANTID;
                            residualIssue.ISSUETYPECODE =
                                securityEnumTranslator.TranslateIssueType(IssueType.RestrictedStock);
                            residualIssue.TREASURYSHARES = treasuryShares;
                            residualIssue.COSTBASIS = costBasis;
                            residualIssue.CANCELLATIONREFERENCEID = activeSecurityIssue.SECURITYISSUEID;
                            residualIssue.LASTMODDATETIME = DateTime.Now;
                            residualIssue.LASTMODROLEID = roleId;
                            residualIssue.LASTMODCOMPANYFIRMID = 0;
                            residualIssue.LASTMODEMPSALESREPID = userId;
                            residualIssue.RSCANCELLATIONID = 0;
                            residualIssue.LASTMODUSERID = userId;

                            context.BS__EMS_SECURITY_ISSUES.Add(residualIssue);
                        }
                    }

                }
            }

            //set cancellation status
            if (award.SHARESORUNITSISSUED <=
                cancellation.TotalUnitsCancelled + cancellation.TotalUnitsAlreadyCancelled)
            {
                award.STATUS = "C";
            }

            //save changes
            try
            {
                result.RecordsChanged += context.SaveChanges();
                result.CancelledShares = cancellation.TotalUnitsCancelled + cancellation.TotalUnitsAlreadyCancelled;
            }
            catch (Exception ex)
            {
                if (ex is System.Data.Entity.Validation.DbEntityValidationException)
                {
                    var dbvalidationEx = ex as System.Data.Entity.Validation.DbEntityValidationException;
                    if (dbvalidationEx != null && dbvalidationEx.EntityValidationErrors.Any())
                    {
                        dbvalidationEx.EntityValidationErrors.ToList().ForEach(validationResult =>
                        {
                            validationResult.ValidationErrors.ToList().ForEach(validationError =>
                            {
                                Log.Error(ex, "Unable to cancel award - {ValidationErrorMessage}", validationError.ErrorMessage);
                                result.Errors.Add($"Unable to cancel award - {validationError.ErrorMessage}");
                            });
                        });
                    }
                }
                else
                {
                    Log.Error(ex, "Unable to cancel award");
                    result.Errors.Add("Unable to cancel award");
                }
            }

            return result;

        }

        /// <summary>
        /// update the restricted award and performance restricted award cancellation details
        /// </summary>
        /// <param name="id"></param>
        /// <param name="basicCancellation"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult UpdateAwardCancellationDetails(int id, BasicCancellation basicCancellation, int userId)
        {
            var result = new SaveResult();

            if (basicCancellation.CancellationDate > basicCancellation.EffectiveDate)
            {
                Log.Warning("Effective date - {EffectiveDate:d} should be greater than or equal to Cancellation date - {CancellationDate:d}.", basicCancellation.EffectiveDate, basicCancellation.CancellationDate);
                result.Errors.Add($"Effective date - {basicCancellation.EffectiveDate.ToShortDateString()} should be greater than or equal to Cancellation date - {basicCancellation.CancellationDate.ToShortDateString()}.");
                return result;
            }

            using (var trans = context.Database.BeginTransaction())
            {
                var cancellations = context.EMS_RS_AWARD_CANCELLATIONS.Where(a => a.RSAWARDID == id && a.RSCANCELLATIONID == basicCancellation.Id).ToList();

                cancellations.ForEach(cancellation =>
                {
                    cancellation.CLIENTSEQUENCENO = basicCancellation.ClientSequenceNumber;
                    cancellation.ENTRYDATE = basicCancellation.EffectiveDate;
                    cancellation.LASTMODDATETIME = DateTime.Now;
                    cancellation.LASTMODUSERID = userId;
                });

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error updating restricted awards cancellation details for the award id - {AwardId} and cancellation id = {CancellationId}.", id, basicCancellation.Id);
                    result.Errors.Add("Error updating restricted awards cancellation details.");
                    trans.Rollback();
                }
            }
            return result;
        }

        /// <summary>
        /// update the option and performance option cancellation details
        /// </summary>
        /// <param name="id"></param>
        /// <param name="basicCancellation"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult UpdateOptionCancellationDetails(int id, BasicCancellation basicCancellation, int userId)
        {
            var result = new SaveResult();

            if (basicCancellation.CancellationDate > basicCancellation.EffectiveDate)
            {
                Log.Warning("Effective date - {EffectiveDate:d} should be greater than or equal to Cancellation date - {CancellationDate:d}.", basicCancellation.EffectiveDate, basicCancellation.CancellationDate);
                result.Errors.Add($"Effective date - {basicCancellation.EffectiveDate.ToShortDateString()} should be greater than or equal to Cancellation date - {basicCancellation.CancellationDate.ToShortDateString()}.");
                return result;
            }

            using (var trans = context.Database.BeginTransaction())
            {
                var cancellations = context.EMS_OPTION_CANCELLATIONS.Where(a => a.GRANTID == id && a.TRANSACTIONID == basicCancellation.Id).ToList();

                cancellations.ForEach(cancellation =>
                {
                    cancellation.CLIENTSEQUENCENO = basicCancellation.ClientSequenceNumber;
                    cancellation.ENTRYDATE = basicCancellation.EffectiveDate;
                    cancellation.LASTMODDATETIME = DateTime.Now;
                    cancellation.LASTMODUSERID = userId;
                });

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error updating options cancellation details for grant id - {GrantId} and cancellation id = {CancellationId}.", id, basicCancellation.Id);
                    result.Errors.Add("Error updating options cancellation details.");
                    trans.Rollback();
                }
            }
            return result;
        }

        [Trace]
        public List<RestrictedAwardRepurchase> GetRestrictedAwardRepurchases(int companyId, int awardId)
        {
            var entities = context.EMS_STOCK_REPURCHASES.Where(
                x => x.RSAWARDID == awardId && x.EMS_RS_AWARD.COMPANYID == companyId).Select(x => new
                {
                    x.ID,
                    x.RSAWARDID,
                    x.ASOFDATE,
                    x.REPURCHASEDATE,
                    x.SHARESREPURCHASED,
                    x.VESTDATE,
                    x.REPURCHASEPRICE
                }).OrderBy(a => a.REPURCHASEDATE).ToList();

            var repurchases = new List<RestrictedAwardRepurchase>();
            entities.ForEach(entity =>
            {
                repurchases.Add(new RestrictedAwardRepurchase
                {
                    Id = entity.ID.ToInt(),
                    RsAwardId = entity.RSAWARDID,
                    AsOfDate = entity.ASOFDATE,
                    RepurchaseDate = entity.REPURCHASEDATE,
                    SharesRepurchased = entity.SHARESREPURCHASED,
                    VestDate = entity.VESTDATE,
                    RepurchasePrice = entity.REPURCHASEPRICE
                });
            });
            return repurchases;
        }

        [Trace]
        public List<RestrictedAwardCancellation> GetRestrictedAwardCancellationDetails(int companyId, int awardId)
        {
            bool isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
            var awardDetails = context.EMS_RS_AWARDS.Where(x => x.RSAWARDID == awardId).Select(x => new { x.PERFSCHEDULEID, x.RESTRICTEDSTOCKTYPECODE }).FirstOrDefault();
            var awardSubType = "";
            if (awardDetails.RESTRICTEDSTOCKTYPECODE.ToUpper() == "PSU")
            {
                var isAutoGenerated = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == awardDetails.PERFSCHEDULEID).Max(y => y.AUTOGENERATED);
                var isHybridModel = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == awardDetails.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL);
                if (isAutoGenerated == "N" && isHybridModel == "N")
                    awardSubType = "PSUB";
                else if (isAutoGenerated == "N" && isHybridModel == "Y")
                    awardSubType = "PSUH";
            }

            var entities =
                context.EMS_RS_AWARD_CANCELLATIONS.Where(
                    x => x.RSAWARDID == awardId && x.EMS_RS_AWARD.COMPANYID == companyId).Select(x => new
                    {
                        Id = x.RSCANCELLATIONID,
                        x.CANCELLATIONDATE,
                        x.CLIENTSEQUENCENO,
                        x.CANCELLATIONCOMMENT,
                        x.ENTRYDATE,
                        x.SHARESCANCELLED,
                        x.SYSENTRYDATE,
                        x.CANCTRANSACTIONNUMBER,
                        x.VESTASOFDATE,
                        x.VESTDATE,
                        DESHARESCANCELLED = x.EMS_DEU_CANCELLATION,
                        x.CANCELLATIONREASON,
                        x.EXPENSETREATMENTCODE,
                    }).OrderBy(a => a.CANCELLATIONDATE).ThenBy(a => a.VESTDATE).ToList();

            var cancellations = new List<RestrictedAwardCancellation>();
            var trans = new AwardEnumTranslator();

            entities.ForEach(entity =>
            {
                var cancel = new RestrictedAwardCancellation();
                cancel.Id = entity.Id.ToInt();
                cancel.CancellationDate = entity.CANCELLATIONDATE;
                cancel.ClientSequenceNumber = entity.CLIENTSEQUENCENO ?? "";
                cancel.Comment = entity.CANCELLATIONCOMMENT ?? "";
                cancel.EffectiveDate = entity.ENTRYDATE;
                cancel.SharesCancelled = entity.SHARESCANCELLED ?? 0;
                cancel.SystemEntryDate = entity.SYSENTRYDATE.Value;
                cancel.TransanctionNumber = entity.CANCTRANSACTIONNUMBER ?? 0;
                cancel.VestDateAsOfDateForCancelledShares = entity.VESTASOFDATE;
                cancel.VestDateForCancelledShares = entity.VESTDATE;
                var deusCancelled = entity.DESHARESCANCELLED.Any(a => a.SHARESCANCELLED > 0) ? entity.DESHARESCANCELLED.Sum(a => a.SHARESCANCELLED) : 0;
                cancel.DEUsCancelled = (awardSubType == "PSUB" || awardSubType == "PSUH") && entity.CANCELLATIONCOMMENT != "Manual Cancellation" ? (isPerformanceHybridEnabled ? deusCancelled : 0) : deusCancelled;
                cancel.DEUsCashCancelled = entity.DESHARESCANCELLED.Any(a => a.CASHDEUCANCELLED > 0 || a.DEUINTERESTCANCELLED > 0) ? entity.DESHARESCANCELLED.Sum(a => a.CASHDEUCANCELLED + a.DEUINTERESTCANCELLED) : 0;
                cancel.CancellationReason = trans.TranslateCancellationReason(entity.CANCELLATIONREASON);
                cancel.ExpenseTreatment = trans.TranslateExpenseTreatment(entity.CANCELLATIONREASON, entity.EXPENSETREATMENTCODE);

                if (cancel.CancellationReason == CancellationReason.Performance)
                {
                    var perfomanceCancelledCash = GetPerfomanceCancelledCash(companyId, awardId, cancel.CancellationDate);

                    cancel.DEUsCashCancelled += perfomanceCancelledCash;
                }
                cancellations.Add(cancel);
            });
            return cancellations;
        }

        [Trace]
        private decimal GetPerfomanceCancelledCash(int companyId, int awardId, DateTime date)
        {
            var entity =
                (from vestingSegments in context.BS__EMS_VESTING_SCHED_SEGMENTS
                 from divEquivalents in context.EMS_DIV_EQUIVALENTS
                 where vestingSegments.VESTINGSCHEDULEID == divEquivalents.VESTINGSCHEDULEID
                    && divEquivalents.EMS_RS_AWARD.COMPANYID == companyId
                    && divEquivalents.RSAWARDID == awardId
                    && vestingSegments.VESTDATE == date
                    && divEquivalents.ISINPREVIEW == "N"
                 group vestingSegments by vestingSegments.PERFORMANCEFACTOR into newGroup
                 select new
                 {
                     TargetCash = newGroup.Sum(_ => _.CASHDEU),
                     ActualPerformanceFactor = newGroup.Key
                 }).FirstOrDefault();

            if (entity == null || entity.ActualPerformanceFactor >= 100)
                return 0;
            else
            {
                var performanceFactorCash = GetPerformanceFactorCash(entity.ActualPerformanceFactor, entity.TargetCash);
                return performanceFactorCash.CancelledCash;
            }
        }

        [Trace]
        public ISaveResult CreatePerformanceRestrictedAward(int companyId, int userId, IPerformanceRestrictedAward model)
        {
            var result = PersistRestrictedAward(model, companyId, userId, true);
            return result;
        }

        [Trace]
        public ISaveResult UpdatePerformanceRestrictedAward(int companyId, int userId, IPerformanceRestrictedAward model)
        {
            var result = PersistRestrictedAward(model, companyId, userId, false);
            return result;
        }

        [Trace]
        public ISaveResult DeletePerformanceRestrictedAward(int companyId, int awardId)
        {
            var result = new SaveResult();

            var existingEntity =
                context.EMS_RS_AWARDS.FirstOrDefault(x => x.RSAWARDID == awardId && x.COMPANYID == companyId);

            if (existingEntity != null)
            {
                if (existingEntity.REGRANTAWARDID != null)
                {
                    var awardNumber =
                        context.Database.SqlQuery<string>(
                            $"select F_BS__EMS_FMT_AWARD_NUMBER({existingEntity.RSAWARDID}) from dual").First();
                    result.Warnings.Add(
                        $"Grant number {awardNumber} cannot be deleted as this has already been cancelled and replaced with a new grant.");
                    result.CreatedIds.Add(awardId);
                }
                else
                {
                    bool isHybrid = context.EMS_RS_PERFHYBRID_SCHEDULES
                     .Any(h => h.PERFSCHEDULEID == existingEntity.PERFSCHEDULEID);

                    if (isHybrid)
                    {
                        DeleteHybridSchedules((int)existingEntity.PERFSCHEDULEID);
                    }

                    context.EMS_RS_AWARDS.Remove(existingEntity);
                }
            }

            result.RecordsChanged = context.SaveChanges();
            return result;
        }

        [Trace]
        public void UnwindModification(int awardId, string awardTableCode)
        {
            // award table code should be O or R
            var p1 = new OracleParameter("in_regrantawardid", awardId);
            var p2 = new OracleParameter("in_regrantawardtype", awardTableCode);

            var parameters = new object[] { p1, p2 };

            context.Database.ExecuteSqlCommand(
                "BEGIN pkg_ems_modification.sp_unwind_modification(in_regrantawardid => :in_regrantawardid,in_regrantawardtype => :in_regrantawardtype);END;",
                parameters);

        }

        [Trace]
        public void DeleteDivPayment(int companyId, int awardId)
        {
            var p1 = new OracleParameter("inCompanyId", companyId);
            var p2 = new OracleParameter("InRSAwardid", awardId);

            var parameters = new object[] { p1, p2 };

            context.Database.ExecuteSqlCommand(
                "BEGIN pkg_ems_deu.SP_Delete_DivPayment(inCompanyId => :inCompanyId,InRSAwardid => :InRSAwardid);END;",
                parameters);
        }

        [Trace]
        public string ISO422AutoAdjustment(int awardId, int companyId, int userId, int equityHolderId = 0)
        {
            equityHolderId = equityHolderId != 0 ? equityHolderId :
                context.BS__EMS_OPTION_GRANTS.Where(x => x.GRANTID == awardId)
                    .Select(x => x.EQUITYHOLDERID)
                    .FirstOrDefault().ToInt();

            var p1 = new OracleParameter("InCompanyID", companyId);
            var p2 = new OracleParameter("InEquityHolderID", equityHolderId);
            var p3 = new OracleParameter("InUserID", userId);
            var p4 = new OracleParameter("OutMsg", OracleDbType.Varchar2, 5);
            p4.Direction = ParameterDirection.Output;
            var parameters = new object[] { p1, p2, p3, p4 };

            context.Database.ExecuteSqlCommand(
                "BEGIN SP_EMS_AUTO_422_ISO_ADJ_ALL(InCompanyID => :InCompanyID,InEquityHolderID => :InEquityHolderID,InUserID => :InUserID,OutMsg => :OutMsg);END;",
                parameters);
            string outMessage = "";
            if (p4.Value != null) outMessage = p4.Value.ToString();
            // if the message is ISO or NQSO, it indicates IRS 422(d) non-compliance
            return outMessage;
        }

        [Trace]
        public string ISO422Adjustment(int awardId, int companyId, int userId)
        {
            var equityHolderId =
                context.BS__EMS_OPTION_GRANTS.Where(x => x.GRANTID == awardId)
                    .Select(x => x.EQUITYHOLDERID)
                    .FirstOrDefault();

            var p1 = new OracleParameter("InCompanyID", companyId);
            var p2 = new OracleParameter("InEquityHolderID", equityHolderId);
            var p3 = new OracleParameter("InGrantID", awardId);
            var p4 = new OracleParameter("InUserID", userId);
            var p5 = new OracleParameter("OutMsg", OracleDbType.Varchar2, 5);
            p5.Direction = ParameterDirection.Output;
            var parameters = new object[] { p1, p2, p3, p4, p5 };

            context.Database.ExecuteSqlCommand(
                "BEGIN SP_EMS_AUTO_422_ISO_ADJ_GR(InCompanyID => :InCompanyID,InEquityHolderID => :InEquityHolderID,InGrantID => :InGrantID,InUserID => :InUserID,OutMsg => :OutMsg);END;",
                parameters);
            string outMessage = "";
            if (p5.Value != null) outMessage = p5.Value.ToString();
            // if the message is ISO or NQSO, it indicates IRS 422(d) non-compliance
            return outMessage;
        }

        [Trace]
        public string ManualISO422Adjustment(int awardId, int companyId, int userId)
        {
            // this should only be needed if we're fixing bad existing data
            // see option_grant_detail.aspx.vb line 2301
            var equityHolderId =
                context.BS__EMS_OPTION_GRANTS.Where(x => x.GRANTID == awardId)
                    .Select(x => x.EQUITYHOLDERID)
                    .FirstOrDefault();
            var grantStatus =
                context.BS__EMS_OPTION_GRANTS.Where(x => x.GRANTID == awardId && x.COMPANYID == companyId)
                    .Select(x => x.STATUS).FirstOrDefault();
            //if (grantStatus != "A")
            //{
            //    return "Please activate the grant before processing splits.";
            //}
            // first see if splitting the award is needed
            var p1 = new OracleParameter("InGrantID", awardId);
            var p2 = new OracleParameter("InUserID", userId);
            var p3 = new OracleParameter("InEquityHolderID", equityHolderId);
            var p4 = new OracleParameter("InCheckMode", "Y");
            var p5 = new OracleParameter("OutMsg", OracleDbType.Varchar2, 5);
            p5.Direction = ParameterDirection.Output;
            var parameters = new object[] { p1, p2, p3, p4, p5 };

            context.Database.ExecuteSqlCommand(
                "BEGIN SP_EMS_422_ISO_ADJUSTMENT_GR(InGrantID => :InGrantID,InUserID => :InUserID,InEquityHolderID => :InEquityHolderID,InCheckMode => :InCheckMode,OutMsg => :OutMsg);END;",
                parameters);
            string outMessage = "";
            if (p5.Value != null) outMessage = p5.Value.ToString();
            var firstValidatinMsg = outMessage;

            // splitting IS needed, so go do that
            if (outMessage.ToUpper() == "ISO" || outMessage.ToUpper() == "NQSO")
            {
                p1 = new OracleParameter("InGrantID", awardId);
                p2 = new OracleParameter("InUserID", userId);
                p3 = new OracleParameter("InEquityHolderID", equityHolderId);
                p4 = new OracleParameter("InCheckMode", "N");
                p5 = new OracleParameter("OutMsg", OracleDbType.Varchar2, 5);
                p5.Direction = ParameterDirection.Output;
                parameters = new object[] { p1, p2, p3, p4, p5 };

                context.Database.ExecuteSqlCommand(
                    "BEGIN SP_EMS_422_ISO_ADJUSTMENT_GR(InGrantID => :InGrantID,InUserID => :InUserID,InEquityHolderID => :InEquityHolderID,InCheckMode => :InCheckMode,OutMsg => :OutMsg);END;",
                    parameters);

            }
            if (firstValidatinMsg.ToUpper() == "ISO" || firstValidatinMsg.ToUpper() == "NQSO")
            {
                return "Shares have been appropriately allocated to conform to IRC Section 422 vesting limits.";
            }
            return "This award does not need to be split at this time.";
        }

        [Trace]
        public void LinkModifiedStockOption(int originalAwardId, string originalAwardType, int newAwardId, DateTime modificationDate)
        {
            var p1 = new OracleParameter("in_cancelledawardid", originalAwardId);
            var p2 = new OracleParameter("in_cancelledawardtype", originalAwardType);
            var p3 = new OracleParameter("in_regrantawardid", newAwardId);
            var p4 = new OracleParameter("in_regrantawardtype", "O");
            var p5 = new OracleParameter("in_modificationdate", modificationDate);
            var p6 = new OracleParameter("in_type", "A");
            var parameters = new object[] { p1, p2, p3, p4, p5, p6 };

            context.Database.ExecuteSqlCommand(
                "BEGIN pkg_ems_modification.sp_link_modified_grants(in_cancelledawardid => :in_cancelledawardid,in_cancelledawardtype => :in_cancelledawardtype,in_regrantawardid => :in_regrantawardid,in_regrantawardtype => :in_regrantawardtype,in_modificationdate => :in_modificationdate,in_type => :in_type);END;",
                parameters);
        }

        [Trace]
        public decimal GetNextTransactionId()
        {
            var nextTransactionId = context.Database.SqlQuery<decimal>("select SEQ_TRANSACTION_ID_TRANSFERS.nextval from dual").FirstOrDefault();
            return nextTransactionId;
        }

        [Trace]
        public void LinkModifiedRestrictedAward(int originalAwardId, string originalAwardType, int newAwardId, DateTime modificationDate)
        {
            var p1 = new OracleParameter("in_cancelledawardid", originalAwardId);
            var p2 = new OracleParameter("in_cancelledawardtype", originalAwardType);
            var p3 = new OracleParameter("in_regrantawardid", newAwardId);
            var p4 = new OracleParameter("in_regrantawardtype", "R");
            var p5 = new OracleParameter("in_modificationdate", modificationDate);
            var parameters = new object[] { p1, p2, p3, p4, p5 };

            context.Database.ExecuteSqlCommand(
                "BEGIN pkg_ems_modification.sp_link_modified_grants(in_cancelledawardid => :in_cancelledawardid,in_cancelledawardtype => :in_cancelledawardtype,in_regrantawardid => :in_regrantawardid,in_regrantawardtype => :in_regrantawardtype,in_modificationdate => :in_modificationdate);END;",
                parameters);
        }

        [Trace]
        public void CreateVestingSchedules(int awardId, int userId, string targetCode)
        {
            // targetCode magic strings are GRT (grant), SAR, RSA, RS
            var p1 = new OracleParameter("InScheduleTarget", targetCode);
            var p2 = new OracleParameter("InTargetID", awardId);
            var p3 = new OracleParameter("InUserID", userId);

            var parameters = new object[] { p1, p2, p3 };

            context.Database.ExecuteSqlCommand(
                "BEGIN SP_EMS__CREATE_VESTING_SCHED(InScheduleTarget => :InScheduleTarget,InTargetID => :InTargetID,InUserID => :InUserID);END;",
                parameters);

        }

        [Trace]
        public void CreateOptionPerformanceSchedules(int awardId, int userId, decimal minPossibleMultiplier,
            decimal maxPossibleMultiplier, int performanceScheduleId)
        {
            // this whole method seems to be some half baked MPTV thingy for PNQ's in legacy.
            var metricName =
                context.EMS_PERF_SCHEDULES.Where(x => x.PERFSCHEDULEID == performanceScheduleId)
                    .Select(x => x.SCHEDULENAME)
                    .FirstOrDefault();


            var p1 = new OracleParameter("InAwardID", awardId);
            var p2 = new OracleParameter("InAwardGroup", "O");
            var p3 = new OracleParameter("Inlastmoduserid", userId);
            var p4 = new OracleParameter("InMinfactor", minPossibleMultiplier);
            var p5 = new OracleParameter("InMaxfactor", maxPossibleMultiplier);
            var p6 = new OracleParameter("InMetricName", metricName);
            var parameters = new object[] { p1, p2, p3, p4, p5, p6 };

            // create the performance schedules
            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_RS_AWARD.AutoCreatePerformanceSchedule(InAwardID => :InAwardID,InAwardGroup => :InAwardGroup,Inlastmoduserid => :Inlastmoduserid,InMinfactor => :InMinfactor,InMaxfactor => :InMaxfactor,InMetricName => :InMetricName);END;",
                parameters);

            p1 = new OracleParameter("minperffactor", minPossibleMultiplier);
            p2 = new OracleParameter("maxperffactor", maxPossibleMultiplier);
            p3 = new OracleParameter("metricname", metricName);
            p4 = new OracleParameter("grantid", awardId);
            parameters = new object[] { p1, p2, p3, p4 };
            var cmd = new StringBuilder();
            cmd.Append("update bs__ems_option_grant g set g.perfscheduleid = ");
            cmd.Append(
                " (select s.perfscheduleid from ems_perf_schedule s, ems_perf_segment_metric m where VESTINGTEMPLATEID = g.vestingtemplateid and s.perfscheduleid = m.perfscheduleid and m.minperffactor = :minperffactor and m.maxperffactor = :maxperffactor and m.metricname = :metricname group by s.perfscheduleid) ");
            cmd.Append(" where g.grantid = :grantid ");

            // add the performance schedule ID
            context.Database.ExecuteSqlCommand(cmd.ToString(), parameters);
        }

        [Trace]
        public void CreateRestrictedAwardPerformanceSchedules(int awardId, int userId, decimal minPossibleMultiplier,
            decimal maxPossibleMultiplier, string metricName)
        {
            var p1 = new OracleParameter("InAwardID", awardId);
            var p2 = new OracleParameter("InAwardGroup", "R");
            var p3 = new OracleParameter("Inlastmoduserid", userId);
            var p4 = new OracleParameter("InMinfactor", minPossibleMultiplier);
            var p5 = new OracleParameter("InMaxfactor", maxPossibleMultiplier);
            var p6 = new OracleParameter("InMetricName", metricName);
            var parameters = new[] { p1, p2, p3, p4, p5, p6 };

            // create the performance schedules
            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_RS_AWARD.AutoCreatePerformanceSchedule(InAwardID => :InAwardID,InAwardGroup => :InAwardGroup,Inlastmoduserid => :Inlastmoduserid,InMinfactor => :InMinfactor,InMaxfactor => :InMaxfactor,InMetricName => :InMetricName);END;",
                parameters);
        }

        /// <summary>
        /// create banking records for performance option. PNQ
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="userId"></param>
        /// <param name="performanceScheduleId"></param>
        [Trace]
        public void CreateOptionBankingSchedule(int awardId, int userId)
        {
            // create the banking schedule
            var p1 = new OracleParameter("InGrantID", awardId);
            var p2 = new OracleParameter("InUserID", userId);
            var parameters = new object[] { p1, p2 };
            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_PERF_OPTIONS.CREATE_BANKING_SCHEDULE(InGrantID => :InGrantID,InUserID => :InUserID);END;",
                parameters);
        }

        /// <summary>
        /// create banking records for performance award. PSSB, PSUB, CPSUB
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="userId"></param>
        [Trace]
        public void CreateRestrictedAwardBankingSchedule(int awardId, int userId)
        {

            // create the banking schedule
            var p1 = new OracleParameter("INRSAWARDID", awardId);
            var p2 = new OracleParameter("INUSERID", userId);
            var parameters = new object[] { p1, p2 };
            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_RS_AWARD.CREATE_BANKING_SCHEDULE(INRSAWARDID => :INRSAWARDID,INUSERID => :INUSERID);END;",
                parameters);
        }

        /// <summary>
        /// update hybrid banking records for performance award. PSSB, PSUB, CPSUB
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="userId"></param>
        [Trace]
        public void UpdateHybridAwardBankingSchedule(int awardId, int userId)
        {

            // create the banking schedule
            var p1 = new OracleParameter("INRSAWARDID", awardId);
            var p2 = new OracleParameter("INUSERID", userId);
            var parameters = new object[] { p1, p2 };
            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_RS_AWARD.UPDATE_HYBRID_BANKING_SCHEDULE(INRSAWARDID => :INRSAWARDID,INUSERID => :INUSERID);END;",
                parameters);
        }

        [Trace]
        public void UpdateOptionFairValueOverride(int companyId, int userId, int awardId,
            OptionFairValueOverride optionOverride)
        {
            var p1 = new OracleParameter("InOptFVID", DBNull.Value);
            var p2 = new OracleParameter("InGrantID", awardId);
            var p3 = new OracleParameter("InAsOfDate", optionOverride.AsOfDate);
            var p4 = new OracleParameter("InFairValue", DBNull.Value);
            var p5 = new OracleParameter("InVolatilityRate", DBNull.Value);
            var p6 = new OracleParameter("InPricingTerm", DBNull.Value);
            var p7 = new OracleParameter("InMarketPriceAtGrant", DBNull.Value);
            var p8 = new OracleParameter("InRiskFreeInterestRate", DBNull.Value);
            var p9 = new OracleParameter("InDividendRate", DBNull.Value);
            var p10 = new OracleParameter("InAsFiltered", "N");
            var p11 = new OracleParameter("InCompanyID", companyId);
            var p12 = new OracleParameter("InUserID", userId);
            var p13 = new OracleParameter("InTrancheEndDate", DBNull.Value);
            var p14 = new OracleParameter("OutUpdateCnt", OracleDbType.Int32, 1);
            p14.Direction = ParameterDirection.Output;
            var p15 = new OracleParameter("InAccountingStandard", optionOverride.AccountingStandard);

            if (optionOverride.FairValue.HasValue) p4.Value = optionOverride.FairValue;
            if (optionOverride.VolatilityRate.HasValue) p5.Value = optionOverride.VolatilityRate;
            if (optionOverride.PricingTerm.HasValue) p6.Value = optionOverride.PricingTerm;
            if (optionOverride.MarketPriceAtGrant.HasValue) p7.Value = optionOverride.MarketPriceAtGrant;
            if (optionOverride.RiskFreeInterestRate.HasValue) p8.Value = optionOverride.RiskFreeInterestRate;
            if (optionOverride.DividendRate.HasValue) p9.Value = optionOverride.DividendRate;
            if (optionOverride.TrancheEndDate.HasValue) p13.Value = optionOverride.TrancheEndDate;


            if (optionOverride.Id > 0) p1.Value = optionOverride.Id;

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, p13, p14, p15 };
            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_OVERRIDES.SP_SAVE_OPT_FV(InOptFVID => :InOptFVID,InGrantID => :InGrantID,InAsOfDate => :InAsOfDate,InFairValue => :InFairValue," +
                "InVolatilityRate => :InVolatilityRate,InPricingTerm => :InPricingTerm,InMarketPriceAtGrant => :InMarketPriceAtGrant," +
                "InRiskFreeInterestRate => :InRiskFreeInterestRate,InDividendRate => :InDividendRate,InAsFiltered => :InAsFiltered,InCompanyID => :InCompanyID," +
                "InUserID => :InUserID, InTrancheEndDate => :InTrancheEndDate, OutUpdateCnt => :OutUpdateCnt, InAccountingStandard => :InAccountingStandard);END;",
                parameters);
        }

        [Trace]
        public void UpdateOptionExpenseOverride(int companyId, int userId, int awardId, ExpenseOverride expOverride)
        {
            var p1 = new OracleParameter("InGrantID", awardId);
            var p2 = new OracleParameter("InAsOfDate", expOverride.AsOfDate?.Date);
            var p3 = new OracleParameter("InCEExpenseToDate", DBNull.Value);
            var p4 = new OracleParameter("InExpenseToDate", DBNull.Value);
            var p5 = new OracleParameter("InVestedExpense", DBNull.Value);
            var p6 = new OracleParameter("InAsFiltered", "N");
            var p7 = new OracleParameter("InCompanyID", companyId);
            var p8 = new OracleParameter("InUserID", userId);
            var p9 = new OracleParameter("OutUpdateCnt", OracleDbType.Int32, 1);

            p9.Direction = ParameterDirection.Output;
            if (expOverride.CommonEquivalentExpenseToDate.HasValue)
                p3.Value = expOverride.CommonEquivalentExpenseToDate;
            if (expOverride.ExpenseToDate.HasValue) p4.Value = expOverride.ExpenseToDate;
            if (expOverride.VestedExpense.HasValue) p5.Value = expOverride.VestedExpense;

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9 };

            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_OVERRIDES.SP_SAVE_OPT_EXP(InGrantID => :InGrantID,InAsOfDate => :InAsOfDate,InCEExpenseToDate => :InCEExpenseToDate,InExpenseToDate => :InExpenseToDate,InVestedExpense => :InVestedExpense,InAsFiltered => :InAsFiltered,InCompanyID => :InCompanyID,InUserID => :InUserID,OutUpdateCnt => :OutUpdateCnt);END;",
                parameters);
        }

        [Trace]
        public void UpdateOptionForfeitureOverride(int companyId, int userId, int awardId,
            ForfeitureRateOverride forfOverride)
        {
            var p1 = new OracleParameter("InForfeitureExpPctID", DBNull.Value);
            var p2 = new OracleParameter("InAsOfDate", forfOverride.AsOfDate);
            var p3 = new OracleParameter("InExperienceGroupID", DBNull.Value);
            // intentionally null since leaving it out of the UI
            var p4 = new OracleParameter("InVestingYears", DBNull.Value);
            var p5 = new OracleParameter("InStatForfPct", DBNull.Value);
            var p6 = new OracleParameter("InForfeiturePct", DBNull.Value);
            var p7 = new OracleParameter("InAllExpGroups", DBNull.Value);
            var p8 = new OracleParameter("InAllVestingYrs", DBNull.Value);
            var p9 = new OracleParameter("InBeginDate", forfOverride.BeginDate);
            var p10 = new OracleParameter("InAwardID", awardId);
            var p11 = new OracleParameter("InAsFiltered", "N");
            var p12 = new OracleParameter("InCompanyID", companyId);
            var p13 = new OracleParameter("InUserID", userId);
            var p14 = new OracleParameter("InPerfScheduleId", DBNull.Value);
            var p15 = new OracleParameter("InSegmentMetricId", DBNull.Value);
            var p16 = new OracleParameter("InVestingDate", forfOverride.VestingDate);
            var p17 = new OracleParameter("OutUpdateCnt", OracleDbType.Int32, 1);

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, p13, p14, p15, p16, p17 };
            p17.Direction = ParameterDirection.Output;
            if (forfOverride.Id > 0) p1.Value = forfOverride.Id;

            int lookupCatId = (int)LookupCategory.ExperienceGroup;
            if (!string.IsNullOrEmpty(forfOverride.ExperienceGroup))
            {
                p3.Value = context.BS__LOOKUP_VALUES.Where(
                        x =>
                            x.COMPANYID == companyId && x.LOOKUPCATEGORYID == lookupCatId &&
                            x.DESCRIPTION == forfOverride.ExperienceGroup)
                    .Select(x => x.LOOKUPID).Single();
            }

            if (forfOverride.VestingYears.HasValue) p4.Value = forfOverride.VestingYears;
            if (forfOverride.StatisticalForfeiturePercentage.HasValue)
                p5.Value = forfOverride.StatisticalForfeiturePercentage;
            if (forfOverride.ForfeiturePercentage.HasValue) p6.Value = forfOverride.ForfeiturePercentage;
            if (forfOverride.AllExperienceGroups.HasValue)
                p7.Value = forfOverride.AllExperienceGroups.Value ? "Y" : "N";
            if (forfOverride.AllVestingYears.HasValue) p8.Value = forfOverride.AllVestingYears.Value ? "Y" : "N";
            if (forfOverride.BeginDate.HasValue) p9.Value = forfOverride.BeginDate;
            if (forfOverride.PerformanceCycle?.Id > 0)
                p14.Value = forfOverride.PerformanceCycle.Id;
            if (forfOverride.PerformanceMetric?.Id > 0)
                p15.Value = forfOverride.PerformanceMetric.Id;

            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_OVERRIDES.SP_SAVE_OPT_FORF(InForfeitureExpPctID => :InForfeitureExpPctID,InAsOfDate => :InAsOfDate,InExperienceGroupID => :InExperienceGroupID," +
                "InVestingYears => :InVestingYears,InStatForfPct => :InStatForfPct,InForfeiturePct => :InForfeiturePct,InAllExpGroups => :InAllExpGroups,InAllVestingYrs => :InAllVestingYrs," +
                "InBeginDate => :InBeginDate,InAwardID => :InAwardID,InAsFiltered => :InAsFiltered,InCompanyID => :InCompanyID,InUserID => :InUserID," +
                "InPerfScheduleId => :InPerfScheduleId,InSegmentMetricId => :InSegmentMetricId,InVestingDate => :InVestingDate, OutUpdateCnt => :OutUpdateCnt);END;",
                parameters);
        }

        [Trace]
        public void UpdateOptionServicePeriodOverride(int companyId, int userId, int awardId,
            ServicePeriodOverride spoOverride, bool isNewTransfer = false)
        {
            var p1 = new OracleParameter("InSPOID", DBNull.Value);
            var p2 = new OracleParameter("InGrantID", awardId);
            var p3 = new OracleParameter("InAwardType", "O");
            var p4 = new OracleParameter("InAsOfDate", spoOverride.AsOfDate);
            var p5 = new OracleParameter("InSPBeginDate", spoOverride.ServicePeriodBeginDate);

            // If spoOverride.RecognizeUnamortizedExpenseStraightline then calculate
            // spoOverride.ServicePeriodBeginDate using the F_GET_SPO_BEGINDATE function

            if (spoOverride.RecognizeUnamortizedExpenseStraightline && !isNewTransfer)
            {
                var spoBeginDate = GetServicePeriodOverrideBeginDate(awardId, "O",
                    spoOverride.AsOfDate, spoOverride.ServicePeriodEndDate);
                p5.Value = spoBeginDate ?? p5.Value;
            }

            var p6 = new OracleParameter("InSPEndDate", spoOverride.ServicePeriodEndDate);
            var p7 = new OracleParameter("InAsFiltered", "N");
            var p8 = new OracleParameter("InCompanyID", companyId);
            var p9 = new OracleParameter("InUserID", userId);
            var p10 = new OracleParameter("InRecogUnAmtExpFlag",
                spoOverride.RecognizeUnamortizedExpenseStraightline ? "Y" : "N");
            var vestingDateParam = new OracleParameter("InVestingDate", spoOverride.VestingDate);
            var perfScheduleIdParam = new OracleParameter("InPerfScheduleId", DBNull.Value);
            var segmentMetricIdParam = new OracleParameter("InSegmentMetricId", DBNull.Value);
            var updateCountParam = new OracleParameter("OutUpdateCnt", OracleDbType.Int32, 1)
            {
                Direction = ParameterDirection.Output
            };

            if (spoOverride.Id > 0)
            {
                p1.Value = spoOverride.Id;
            }

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, vestingDateParam, perfScheduleIdParam, segmentMetricIdParam, updateCountParam };

            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_OVERRIDES.SP_SAVE_SPO(InSPOID => :InSPOID,InGrantID => :InGrantID,InAwardType => :InAwardType,InAsOfDate => :InAsOfDate,InSPBeginDate => :InSPBeginDate,InSPEndDate => :InSPEndDate,InAsFiltered => :InAsFiltered,InCompanyID => :InCompanyID,InUserID => :InUserID,InRecogUnAmtExpFlag => :InRecogUnAmtExpFlag,InVestingDate => :InVestingDate,InPerfScheduleId => :InPerfScheduleId,InSegmentMetricId => :InSegmentMetricId,OutUpdateCnt => :OutUpdateCnt);END;",
                parameters);
        }

        [Trace]
        private List<string> ValidateFairValueOverrides(int companyId, List<AwardFairValueOverride> fvoOverrides)
        {
            var result = new List<string>();

            var performanceCycleIds = fvoOverrides
                .Where(o => o.PerformanceCycle != null)
                .Select(o => (decimal)o.PerformanceCycle.Id)
                .Distinct()
                .ToList();

            var performanceMetricIds = fvoOverrides
                .Where(o => o.PerformanceMetric != null)
                .Select(o => (decimal)o.PerformanceMetric.Id)
                .Distinct()
                .ToList();

            if (performanceCycleIds.Any())
            {
                var validPerfCycleIds = context.EMS_PERF_SCHEDULES
                    .Where(x => x.COMPANYID == companyId && performanceCycleIds.Contains(x.PERFSCHEDULEID))
                    .Select(x => x.PERFSCHEDULEID)
                    .ToList();

                var arePerfCycleIdsValid = validPerfCycleIds.Count == performanceCycleIds.Count;

                // Add errors for each invalid PerformanceCycle ID
                if (!arePerfCycleIdsValid)
                    result.Add(InvalidFVOPerformanceCycle);
            }

            if (performanceMetricIds.Any())
            {
                var validPerfMetricIds = context.EMS_PERF_SEGMENT_METRICS
                    .Where(x => performanceMetricIds.Contains(x.SEGMENTMETRICID))
                    .Select(x => x.SEGMENTMETRICID)
                    .ToList();

                var arePerfMetricIdsValid = validPerfMetricIds.Count == performanceMetricIds.Count;

                // Add errors for each invalid PerformanceCycle ID
                if (!arePerfMetricIdsValid)
                    result.Add(InvalidFVOMetric);
            }

            return result;
        }

        [Trace]
        public void UpdateRSFairValueOverride(int companyId, int userId, int awardId,
            AwardFairValueOverride awardOverride)
        {
            var p1 = new OracleParameter("InRsFVID", DBNull.Value);
            var p2 = new OracleParameter("InAwardID", awardId);
            var p3 = new OracleParameter("InAsOfDate", awardOverride.AsOfDate);
            var p4 = new OracleParameter("InFairValue", DBNull.Value);
            var p5 = new OracleParameter("InFairMarketValue", DBNull.Value);
            var p6 = new OracleParameter("InPurchasePrice", DBNull.Value);
            var p7 = new OracleParameter("InTrancheDate", DBNull.Value);
            var p8 = new OracleParameter("InAsFiltered", "N");
            var p9 = new OracleParameter("InCompanyID", companyId);
            var p10 = new OracleParameter("InUserID", userId);
            var p11 = new OracleParameter("OutUpdateCnt", OracleDbType.Int32, 1);
            var p12 = new OracleParameter("InAccountingStandard", awardOverride.AccountingStandard);
            var perfScheduleIdParam = new OracleParameter("InPerfScheduleId", DBNull.Value);
            var segmentMetricIdParam = new OracleParameter("InSegmentMetricId", DBNull.Value);

            p11.Direction = ParameterDirection.Output;

            if (awardOverride.Id > 0) p1.Value = awardOverride.Id;
            if (awardOverride.FairValue.HasValue) p4.Value = awardOverride.FairValue;
            if (awardOverride.FairMarketValue.HasValue) p5.Value = awardOverride.FairMarketValue;
            if (awardOverride.PurchasePrice.HasValue) p6.Value = awardOverride.PurchasePrice;
            if (awardOverride.TrancheDate.HasValue) p7.Value = awardOverride.TrancheDate;

            if (awardOverride.PerformanceCycle?.Id > 0)
                perfScheduleIdParam.Value = awardOverride.PerformanceCycle.Id;
            if (awardOverride.PerformanceMetric?.Id > 0)
                segmentMetricIdParam.Value = awardOverride.PerformanceMetric.Id;


            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, perfScheduleIdParam, segmentMetricIdParam };
            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_OVERRIDES.SP_SAVE_AWD_FV(InRsFVID => :InRsFVID,InAwardID => :InAwardID,InAsOfDate => :InAsOfDate,InFairValue => :InFairValue," +
                "InFairMarketValue => :InFairMarketValue,InPurchasePrice => :InPurchasePrice,InTrancheDate => :InTrancheDate,InAsFiltered => :InAsFiltered," +
                "InCompanyID => :InCompanyID,InUserID => :InUserID,OutUpdateCnt => :OutUpdateCnt, InAccountingStandard => :InAccountingStandard, InPerfScheduleId => :InPerfScheduleId, InSegmentMetricId => :InSegmentMetricId);END;",
                parameters);
        }

        [Trace]
        public void UpdateRSExpenseOverride(int companyId, int userId, int awardId, ExpenseOverride expOverride)
        {
            var p1 = new OracleParameter("InAwardID", awardId);
            var p2 = new OracleParameter("InAsOfDate", expOverride.AsOfDate);
            var p3 = new OracleParameter("InCEExpenseToDate", DBNull.Value);
            var p4 = new OracleParameter("InExpenseToDate", DBNull.Value);
            var p5 = new OracleParameter("InVestedExpense", DBNull.Value);
            var p6 = new OracleParameter("InAsFiltered", "N");
            var p7 = new OracleParameter("InCompanyID", companyId);
            var p8 = new OracleParameter("InUserID", userId);
            var p9 = new OracleParameter("OutUpdateCnt", OracleDbType.Int32, 1);

            p9.Direction = ParameterDirection.Output;
            if (expOverride.CommonEquivalentExpenseToDate.HasValue)
                p3.Value = expOverride.CommonEquivalentExpenseToDate;
            if (expOverride.ExpenseToDate.HasValue) p4.Value = expOverride.ExpenseToDate;
            if (expOverride.VestedExpense.HasValue) p5.Value = expOverride.VestedExpense;

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9 };

            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_OVERRIDES.SP_SAVE_AWD_EXP(InAwardID => :InAwardID,InAsOfDate => :InAsOfDate,InCEExpenseToDate => :InCEExpenseToDate,InExpenseToDate => :InExpenseToDate,InVestedExpense => :InVestedExpense,InAsFiltered => :InAsFiltered,InCompanyID => :InCompanyID,InUserID => :InUserID,OutUpdateCnt => :OutUpdateCnt);END;",
                parameters);
        }

        [Trace]
        public void UpdateRSForfeitureOverride(int companyId, int userId, int awardId,
            ForfeitureRateOverride forfOverride)
        {
            var p1 = new OracleParameter("InForfeitureExpPctID", DBNull.Value);
            var p2 = new OracleParameter("InAsOfDate", forfOverride.AsOfDate);
            var p3 = new OracleParameter("InExperienceGroupID", forfOverride.ExperienceGroup);
            var p4 = new OracleParameter("InVestingYears", DBNull.Value);
            var p5 = new OracleParameter("InStatForfPct", DBNull.Value);
            var p6 = new OracleParameter("InForfeiturePct", DBNull.Value);
            var p7 = new OracleParameter("InAllExpGroups", DBNull.Value);
            var p8 = new OracleParameter("InAllVestingYrs", DBNull.Value);
            var p9 = new OracleParameter("InBeginDate", forfOverride.BeginDate);
            var p10 = new OracleParameter("InAwardID", awardId);
            var p11 = new OracleParameter("InAsFiltered", "N");
            var p12 = new OracleParameter("InCompanyID", companyId);
            var p13 = new OracleParameter("InUserID", userId);
            var p14 = new OracleParameter("InPerfScheduleId", DBNull.Value);
            var p15 = new OracleParameter("InSegmentMetricId", DBNull.Value);
            var p16 = new OracleParameter("InVestingDate", forfOverride.VestingDate);
            var p17 = new OracleParameter("OutUpdateCnt", OracleDbType.Int32, 1);
            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, p13, p14, p15, p16, p17 };
            p17.Direction = ParameterDirection.Output;
            if (forfOverride.Id > 0) p1.Value = forfOverride.Id;

            int lookupCatId = (int)LookupCategory.ExperienceGroup;
            if (!string.IsNullOrEmpty(forfOverride.ExperienceGroup))
            {
                p3.Value = context.BS__LOOKUP_VALUES.Where(
                        x =>
                            x.COMPANYID == companyId && x.LOOKUPCATEGORYID == lookupCatId &&
                            x.DESCRIPTION == forfOverride.ExperienceGroup)
                    .Select(x => x.LOOKUPID).Single();
            }

            if (forfOverride.VestingYears.HasValue) p4.Value = forfOverride.VestingYears;
            if (forfOverride.StatisticalForfeiturePercentage.HasValue)
                p5.Value = forfOverride.StatisticalForfeiturePercentage;
            if (forfOverride.ForfeiturePercentage.HasValue) p6.Value = forfOverride.ForfeiturePercentage;
            if (forfOverride.AllExperienceGroups.HasValue)
                p7.Value = forfOverride.AllExperienceGroups.Value ? "Y" : "N";
            if (forfOverride.AllVestingYears.HasValue) p8.Value = forfOverride.AllVestingYears.Value ? "Y" : "N";
            if (forfOverride.BeginDate.HasValue) p9.Value = forfOverride.BeginDate;
            if (forfOverride.PerformanceCycle?.Id > 0)
                p14.Value = forfOverride.PerformanceCycle.Id;
            if (forfOverride.PerformanceMetric?.Id > 0)
                p15.Value = forfOverride.PerformanceMetric.Id;

            context.Database.ExecuteSqlCommand(
                 "BEGIN PKG_EMS_OVERRIDES.SP_SAVE_AWD_FORF(InForfeitureExpPctID => :InForfeitureExpPctID,InAsOfDate => :InAsOfDate,InExperienceGroupID => :InExperienceGroupID,InVestingYears => :InVestingYears,InStatForfPct => :InStatForfPct,InForfeiturePct => :InForfeiturePct,InAllExpGroups => :InAllExpGroups,InAllVestingYrs => :InAllVestingYrs,InBeginDate => :InBeginDate,InAwardID => :InAwardID,InAsFiltered => :InAsFiltered,InCompanyID => :InCompanyID,InUserID => :InUserID,InPerfScheduleId => :InPerfScheduleId,InSegmentMetricId => :InSegmentMetricId,InVestingDate => :InVestingDate,OutUpdateCnt => :OutUpdateCnt);END;",
                parameters);
        }

        [Trace]
        private List<string> ValidateServicePeriodOverrides(int companyId, List<ServicePeriodOverride> servicePeriodOverrides)
        {
            var result = new List<string>();

            var performanceCycleIds = servicePeriodOverrides
                .Where(o => o.PerformanceCycle != null)
                .Select(o => (decimal)o.PerformanceCycle.Id)
                .Distinct()
                .ToList();

            var performanceMetricIds = servicePeriodOverrides
                .Where(o => o.PerformanceMetric != null)
                .Select(o => (decimal)o.PerformanceMetric.Id)
                .Distinct()
                .ToList();

            if (performanceCycleIds.Any())
            {
                var validPerfCycleIds = context.EMS_PERF_SCHEDULES
                    .Where(x => x.COMPANYID == companyId && performanceCycleIds.Contains(x.PERFSCHEDULEID))
                    .Select(x => x.PERFSCHEDULEID)
                    .ToList();

                var arePerfCycleIdsValid = validPerfCycleIds.Count == performanceCycleIds.Count;

                // Add errors for each invalid PerformanceCycle ID
                if (!arePerfCycleIdsValid)
                    result.Add(InvalidSPOPerformanceCycle);
            }

            if (performanceMetricIds.Any())
            {
                var validPerfMetricIds = context.EMS_PERF_SEGMENT_METRICS
                    .Where(x => performanceMetricIds.Contains(x.SEGMENTMETRICID))
                    .Select(x => x.SEGMENTMETRICID)
                    .ToList();

                var arePerfMetricIdsValid = validPerfMetricIds.Count == performanceMetricIds.Count;

                // Add errors for each invalid PerformanceCycle ID
                if (!arePerfMetricIdsValid)
                    result.Add(InvalidSPOMetric);
            }

            return result;
        }

        private List<string> ValidateForfeitureRateOverrides(int companyId, List<ForfeitureRateOverride> forfeitureRateOverrides)
        {
            var result = new List<string>();

            var performanceCycleIds = forfeitureRateOverrides
                .Where(o => o.PerformanceCycle != null)
                .Select(o => (decimal)o.PerformanceCycle.Id)
                .Distinct()
                .ToList();

            var performanceMetricIds = forfeitureRateOverrides
                .Where(o => o.PerformanceMetric != null)
                .Select(o => (decimal)o.PerformanceMetric.Id)
                .Distinct()
                .ToList();

            if (performanceCycleIds.Any())
            {
                var validPerfCycleIds = context.EMS_PERF_SCHEDULES
                    .Where(x => x.COMPANYID == companyId && performanceCycleIds.Contains(x.PERFSCHEDULEID))
                    .Select(x => x.PERFSCHEDULEID)
                    .ToList();

                var arePerfCycleIdsValid = validPerfCycleIds.Count == performanceCycleIds.Count;

                // Add errors for each invalid PerformanceCycle ID
                if (!arePerfCycleIdsValid)
                    result.Add(InvalidSPOPerformanceCycle);
            }

            if (performanceMetricIds.Any())
            {
                var validPerfMetricIds = context.EMS_PERF_SEGMENT_METRICS
                    .Where(x => performanceMetricIds.Contains(x.SEGMENTMETRICID))
                    .Select(x => x.SEGMENTMETRICID)
                    .ToList();

                var arePerfMetricIdsValid = validPerfMetricIds.Count == performanceMetricIds.Count;

                // Add errors for each invalid PerformanceCycle ID
                if (!arePerfMetricIdsValid)
                    result.Add(InvalidSPOMetric);
            }

            return result;
        }

        [Trace]
        public void UpdateRSServicePeriodOverride(int companyId, int userId, int awardId,
            ServicePeriodOverride spoOverride, bool isNewTransfer = false)
        {
            var p1 = new OracleParameter("InSPOID", DBNull.Value);
            var p2 = new OracleParameter("InGrantID", awardId);
            var p3 = new OracleParameter("InAwardType", "R");
            var p4 = new OracleParameter("InAsOfDate", spoOverride.AsOfDate);
            var p5 = new OracleParameter("InSPBeginDate", spoOverride.ServicePeriodBeginDate);

            if (spoOverride.RecognizeUnamortizedExpenseStraightline && !isNewTransfer)
            {
                var spoBeginDate = GetServicePeriodOverrideBeginDate(awardId, "R", spoOverride.AsOfDate,
                    spoOverride.ServicePeriodEndDate);
                p5.Value = spoBeginDate ?? p5.Value;
            }

            var p6 = new OracleParameter("InSPEndDate", spoOverride.ServicePeriodEndDate);
            var p7 = new OracleParameter("InAsFiltered", "N");
            var p8 = new OracleParameter("InCompanyID", companyId);
            var p9 = new OracleParameter("InUserID", userId);
            var p10 = new OracleParameter("InRecogUnAmtExpFlag",
                spoOverride.RecognizeUnamortizedExpenseStraightline ? "Y" : "N");
            var vestingDateParam = new OracleParameter("InVestingDate", spoOverride.VestingDate);
            var perfScheduleIdParam = new OracleParameter("InPerfScheduleId", DBNull.Value);
            var segmentMetricIdParam = new OracleParameter("InSegmentMetricId", DBNull.Value);
            var updateCountParam = new OracleParameter("OutUpdateCnt", OracleDbType.Int32, 1)
            {
                Direction = ParameterDirection.Output
            };
            if (spoOverride.Id > 0)
            {
                p1.Value = spoOverride.Id;
            }

            if (spoOverride.PerformanceCycle?.Id > 0)
                perfScheduleIdParam.Value = spoOverride.PerformanceCycle.Id;
            if (spoOverride.PerformanceMetric?.Id > 0)
                segmentMetricIdParam.Value = spoOverride.PerformanceMetric.Id;

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, vestingDateParam, perfScheduleIdParam, segmentMetricIdParam, updateCountParam };

            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_OVERRIDES.SP_SAVE_SPO(InSPOID => :InSPOID,InGrantID => :InGrantID,InAwardType => :InAwardType,InAsOfDate => :InAsOfDate,InSPBeginDate => :InSPBeginDate,InSPEndDate => :InSPEndDate,InAsFiltered => :InAsFiltered,InCompanyID => :InCompanyID,InUserID => :InUserID,InRecogUnAmtExpFlag => :InRecogUnAmtExpFlag,InVestingDate => :InVestingDate,InPerfScheduleId => :InPerfScheduleId,InSegmentMetricId => :InSegmentMetricId,OutUpdateCnt => :OutUpdateCnt);END;",
                parameters);
        }

        [Trace]
        public void DeleteOptionFairValueOverride(int overrideId, int companyId)
        {
            var entity =
                context.EMS_OPTION_FAIR_VALUE_DETAILS.FirstOrDefault(
                    x => x.OPTFVID == overrideId && x.BS__EMS_OPTION_GRANT.COMPANYID == companyId);
            context.EMS_OPTION_FAIR_VALUE_DETAILS.Remove(entity);
        }

        [Trace]
        public void DeleteOptionExpenseOverride(int awardId, DateTime? asOfDate, int companyId)
        {
            var compareDate = asOfDate?.Date;
            var entity =
                context.EMS_OPT_EXP_OVR.FirstOrDefault(
                    x =>
                        x.GRANTID == awardId && x.ASOFDATE == compareDate &&
                        x.BS__EMS_OPTION_GRANT.COMPANYID == companyId);
            context.EMS_OPT_EXP_OVR.Remove(entity);
        }

        [Trace]
        public void DeleteOptionForfeitureOverride(int overrideId, int companyId)
        {
            var entity =
                context.EMS_FORFEITURE_EXP_PERCENTAGES.FirstOrDefault(
                    x => x.FORFEITUREEXPPCTID == overrideId && x.COMPANYID == companyId);
            context.EMS_FORFEITURE_EXP_PERCENTAGES.Remove(entity);
        }

        [Trace]
        public void DeleteOptionServicePeriodOverride(int overrideId, int companyId)
        {
            var entity =
                context.EMS_SERVICE_PERIOD_OVERRIDES.FirstOrDefault(
                    x => x.SERVICEPERIODOVERRIDEID == overrideId && x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            context.EMS_SERVICE_PERIOD_OVERRIDES.Remove(entity);
        }

        [Trace]
        public void DeleteRSFairValueOverride(int overrideId, int companyId)
        {
            var entity =
                context.EMS_RS_FAIR_VALUE_DETAILS.FirstOrDefault(
                    x => x.RSFVID == overrideId && x.EMS_RS_AWARD.COMPANYID == companyId);
            context.EMS_RS_FAIR_VALUE_DETAILS.Remove(entity);
            context.SaveChanges();
        }

        [Trace]
        public void DeleteRSExpenseOverride(int awardId, DateTime? asOfDate, int companyId)
        {
            var compareDate = asOfDate?.Date;
            var entity =
                context.EMS_RS_EXP_OVR.FirstOrDefault(
                    x => x.RSAWARDID == awardId && x.ASOFDATE == compareDate && x.EMS_RS_AWARD.COMPANYID == companyId);
            context.EMS_RS_EXP_OVR.Remove(entity);
            context.SaveChanges();
        }

        [Trace]
        public void DeleteRSForfeitureOverride(int overrideId, int companyId)
        {
            var entity =
                context.EMS_FORFEITURE_EXP_PERCENTAGES.FirstOrDefault(
                    x => x.FORFEITUREEXPPCTID == overrideId && x.COMPANYID == companyId);
            context.EMS_FORFEITURE_EXP_PERCENTAGES.Remove(entity);
            context.SaveChanges();
        }

        [Trace]
        public void DeleteRSServicePeriodOverride(int overrideId, int companyId)
        {
            var entity =
                context.EMS_SERVICE_PERIOD_OVERRIDES.FirstOrDefault(
                    x => x.SERVICEPERIODOVERRIDEID == overrideId && x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            context.EMS_SERVICE_PERIOD_OVERRIDES.Remove(entity);
            context.SaveChanges();
        }

        /// <summary>
        /// update performance factor for restricted award
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="minimumPerformanceFactor"></param>
        /// <param name="maximumPerformanceFactor"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult UpdatePerformanceFactor(int awardId, decimal? minimumPerformanceFactor, decimal? maximumPerformanceFactor, int userId)
        {
            var result = new SaveResult();

            var bankingRecords = context.EMS_RS_AWARD_BANKING.Where(a => a.RSAWARDID == awardId && a.DATEPROCESSED == null).ToList();
            if (bankingRecords.Any())
            {
                var sql = @"begin
                                  -- Call the procedure
                                  pkg_ems_rs_award.update_banking_perf_factor(inrsawardid => :inrsawardid,
                                                                              inminperformancefactor => :inminperformancefactor,
                                                                              inmaxperformancefactor => :inmaxperformancefactor,
                                                                              inuserid => :inuserid);
                                end;";

                var p1 = new OracleParameter("inrsawardid", awardId);
                var p2 = new OracleParameter("inminperformancefactor", minimumPerformanceFactor);
                var p3 = new OracleParameter("inmaxperformancefactor", maximumPerformanceFactor);
                var p4 = new OracleParameter("inuserid", awardId);

                var parameters = new object[] { p1, p2, p3, p4 };

                try
                {
                    context.Database.ExecuteSqlCommand(sql, parameters);
                }
                catch (Exception ex)
                {
                    Log.Error(ex,
                        string.Format(
                            "Grant Updated. But unable to update performance factor for banking records for restricted award with awardId={0}",
                            awardId));
                    result.Warnings.Add("Grant updated, but unable to update performace factor the banking records.");
                }
            }

            return result;
        }

        [Trace]
        public AwardOptions GetAwardOptions(int companyId)
        {
            var options = new AwardOptions();

            var grantPackageCodes =
                context.BS__LOOKUP_VALUES.Where(
                        x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode)
                    .Select(x => new
                    {
                        id = x.LOOKUPID,
                        value = x.VALUE
                    });
            foreach (var entity in grantPackageCodes.ToList())
            {
                options.GrantPackageCodes.Add(entity.id.ToInt(), entity.value);
            }

            options.Plans = context.BS__EMS_STOCK_OPTION_PLANS.Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId)
                .Select(x => new AwardPlan
                {
                    Id = x.STOCKOPTIONPLANID,
                    Name = x.STOCKOPTIONPLANNAME,
                    EnablePiu = x.ENABLEPIU,
                    HasRules = context.BS__EMS_PLAN_COMPANY_RULE
                                .Any(a => a.STOCKOPTIONPLANID == x.STOCKOPTIONPLANID),
                    VestRoundingRule = x.VESTROUNDING,
                    PerfRoundingRule = context.EMS_ROUNDINGS.Where(y => y.STOCKOPTIONPLANID == x.STOCKOPTIONPLANID && y.ROUNDINGPURPOSECODE == 15).Select(y => y.RULE).DefaultIfEmpty("Down").FirstOrDefault()
                }).ToList();

            var perfSchedules =
                context.EMS_PERF_SCHEDULES.Where(x => x.COMPANYID == companyId && x.AUTOGENERATED == "N")
                    .Select(x => new
                    {
                        Id = x.PERFSCHEDULEID,
                        ScheduleName = x.SCHEDULENAME,
                        StockOptionPlanIds = x.EMS_PERF_SCHEDULE_2_PLAN.Select(a => new
                        {
                            StockOptionPlanId = (int)a.STOCKOPTIONPLANID,
                            StockOptionPlanName = a.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME
                        }),
                        RSAward = context.EMS_RS_AWARDS.Where(a => a.PERFSCHEDULEID == x.PERFSCHEDULEID && a.COMPANYID == companyId).ToList(),
                        PerformanceBanking = context.EMS_RS_AWARDS.Where(a => a.PERFSCHEDULEID == x.PERFSCHEDULEID && a.COMPANYID == companyId)
                                            .Join(context.EMS_RS_AWARD_BANKING, award => award.RSAWARDID, banking => banking.RSAWARDID,
                                            (award, banking) => banking).ToList(),
                        PerformanceOption = context.BS__EMS_OPTION_GRANTS
                                            .Where(a => a.PERFSCHEDULEID == x.PERFSCHEDULEID && a.COMPANYID == companyId).ToList(),
                        HybridBanking = context.EMS_RS_PERFHYBRID_SCHEDULES.Where(
                                a => a.PERFSCHEDULEID == x.PERFSCHEDULEID).ToList(),
                        ApplyToHybridModel = x.APPLYTOHYBRIDMODEL,
                    });
            foreach (var entity in perfSchedules.ToList())
            {
                var performanceCycleParameter = new PerformanceCycleParameter()
                {
                    Id = entity.Id.ToInt(),
                    CycleScheduleName = entity.ScheduleName,
                    ApplyToHybridModel = entity.ApplyToHybridModel == "Y"
                };

                entity.StockOptionPlanIds.ToList()
                .ForEach(
                    a => performanceCycleParameter.StockOptionPlans.Add(a.StockOptionPlanId, a.StockOptionPlanName));
                performanceCycleParameter.IsAssignedToGrant = entity.PerformanceBanking.Any() || entity.RSAward.Any() ||
                                                              entity.PerformanceOption.Any() || entity.HybridBanking.Any();
                performanceCycleParameter.PerformanceCycleSegments = GetPerformanceCycleSegmentsForCycles(performanceCycleParameter.Id);
                options.PerformanceSchedules.Add(performanceCycleParameter);
            }

            options.VestingTemplates = GetVestingTemplates(companyId);

            options.AwardLabels =
                context.BS__LOOKUP_VALUES.Where(
                        x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.AwardLabel)
                    .Select(x => x.VALUE)
                    .ToList();

            options.GrantFields = GetGrantFields(companyId);

            return options;
        }

        [Trace]
        public List<ISODisqualifyingDisposition> GetISODisqualifyingDispositions(int companyId, int grantId)
        {
            var entities =
                context.EMS_ISO_DD.Where(x => x.BS__EMS_OPTION_GRANT.COMPANYID == companyId && x.GRANTID == grantId)
                    .Select(x => new
                    {
                        Id = x.ISODDID,
                        x.DISPOSITIONNUMBER,
                        x.DISQUALIFYINGDISPOSITIONDATE,
                        x.MARKETPRICEONDDDATE,
                        x.NUMBEROFSHARES,
                        SeqNo = (decimal?)x.BS__EMS_STOCK_OPTION_EXERCISE.EXERCISESEQUENCENO,
                        x.CLIENTDISPOSITIONNUM,
                        x.SOURCE,
                        x.TAXABLEGAIN,
                        x.TRANSACTIONAMOUNT,
                        x.FMVATEXERCISEDATE,
                        ExerDate = (DateTime?)x.BS__EMS_STOCK_OPTION_EXERCISE.EXERCISEDATE,
                        ExerId = (decimal?)x.BS__EMS_STOCK_OPTION_EXERCISE.EXERCISEID
                    });

            var isodds = new List<ISODisqualifyingDisposition>();
            var awardTranslator = new AwardEnumTranslator();
            foreach (var entity in entities.ToList())
            {
                var isodd = new ISODisqualifyingDisposition();
                isodd.Id = entity.Id.ToInt();
                isodd.DispositionNumber = entity.DISPOSITIONNUMBER?.ToInt() ?? 0;
                isodd.DispositionDate = entity.DISQUALIFYINGDISPOSITIONDATE;
                isodd.MarketPriceOnDispositionDate = entity.MARKETPRICEONDDDATE ?? 0;
                isodd.SharesDisposed = entity.NUMBEROFSHARES ?? 0;
                isodd.ExerciseSequenceNumber = entity.SeqNo.ToInt();
                isodd.ExerciseId = entity.ExerId.ToInt();
                isodd.ClientDispositionNumber = entity.CLIENTDISPOSITIONNUM ?? "";
                isodd.Source = awardTranslator.TranslateISODispositionSource(entity.SOURCE ?? "Other");
                isodd.OrdinaryIncome = entity.TAXABLEGAIN ?? 0;
                isodd.TransactionAmount = entity.TRANSACTIONAMOUNT ?? 0;
                isodd.ExerciseDate = entity.ExerDate;
                isodd.FairMarketValueOnExercise = entity.FMVATEXERCISEDATE ?? 0;

                isodds.Add(isodd);
            }
            return isodds.OrderBy(x => x.DispositionNumber).ToList();
        }

        [Trace]
        public List<DividendEquivalent> GetDividendEquivalents(int companyId, int awardId)
        {
            var entities =
                context.EMS_DIV_EQUIVALENTS.Where(x => x.EMS_RS_AWARD.COMPANYID == companyId && x.RSAWARDID == awardId && x.ISINPREVIEW == "N")
                    .Select(x => new
                    {
                        Id = x.DIVEQUIVALENTSID,
                        AwardId = x.RSAWARDID,
                        SeqNo = x.DESEQUENCENUMBER,
                        x.DIVDATE,
                        CashValue = x.DIVIDEND,
                        FMV = x.EMS_DIV_EQUIV_PAYMENT.FMV,
                        PaymentDate = x.EMS_DIV_EQUIV_PAYMENT.PAYMENTDATE,
                        CashPayRate = x.EMS_DIV_EQUIV_PAYMENT.CASHPAYMENTRATE,
                        SharePayRate = x.EMS_DIV_EQUIV_PAYMENT.SHAREPAYMENTRATE,
                        PayType = x.EMS_DIV_EQUIV_PAYMENT.DIVEQUIV,
                        SharesAwarded = x.NRSHARES,
                        SharesCancelled = OracleFunctions.F_WRAP_DEU_CANCELLED(x.DIVEQUIVALENTSID, null),
                        Unvested = x.UNVESTEDUNITS,
                        ResidualAmount = x.RESIDUALAMOUNT,
                        PreviousResidualAmount = x.PREVIOUSRESIDUALAMOUNT,
                        ResidualShare = x.RESIDUALSHARE
                    });

            var translator = new AwardEnumTranslator();
            var divequivs = new List<DividendEquivalent>();
            bool enableDividendProcessingNextgen = _featureRepository.IsFeatureEnabled(FeatureCode.EnableDividendProcessingNextgen, companyId).Enabled;

            bool enableResidualCarryForward = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId)
                          .Select(x => x.ENABLERESIDUALCARRYFORWARD).FirstOrDefault() == "Y";

            foreach (var entity in entities.ToList())
            {
                var divequiv = new DividendEquivalent();
                divequiv.Id = entity.Id.ToInt();
                divequiv.AwardId = entity.AwardId.ToInt();
                divequiv.SequenceNumber = entity.SeqNo.ToInt();
                divequiv.CashValue = entity.CashValue ?? 0;
                divequiv.FairMarketValue = entity.FMV ?? 0;
                divequiv.PaymentDate = entity.PaymentDate;
                divequiv.PayoutType = translator.TranslateDividendEquivalentType(entity.PayType);
                divequiv.RecordDate = entity.DIVDATE.Value;
                divequiv.SharesAwarded = entity.SharesAwarded ?? 0;
                divequiv.SharesCancelled = entity.SharesCancelled;
                if (enableDividendProcessingNextgen && enableResidualCarryForward)
                {
                    divequiv.ResidualAmount = entity.ResidualAmount;
                    divequiv.AccumulatedResidualAmount = entity.ResidualShare > 0 ? entity.ResidualAmount : (entity.ResidualAmount + entity.PreviousResidualAmount);
                }
                divequiv.UnvestedAwardSharesOnRecordDate = entity.Unvested ?? 0;
                divequiv.PaymentRate = divequiv.PayoutType == DividendEquivalentType.Cash || divequiv.PayoutType == DividendEquivalentType.CashAccrued
                    ? entity.CashPayRate.ToDecimal()
                    : entity.SharePayRate.ToDecimal();
                divequivs.Add(divequiv);
            }
            return divequivs;
        }

        [Trace]
        public IEnumerable<DividendEquivalentCashAccrued> GetDividendEquivalentsCashAccrued(int companyId, int awardId)
        {
            var entities = (
                from vestingSegments in context.BS__EMS_VESTING_SCHED_SEGMENTS
                from divEquivalents in context.EMS_DIV_EQUIVALENTS
                from divEquivalentPayment in context.EMS_DIV_EQUIV_PAYMENTS
                where vestingSegments.VESTINGSCHEDULEID == divEquivalents.VESTINGSCHEDULEID
                && divEquivalents.DIVEQUIVPAYMENTID == divEquivalentPayment.DIVEQUIVPAYMENTID
                && divEquivalents.EMS_RS_AWARD.COMPANYID == companyId
                && divEquivalents.RSAWARDID == awardId
                && divEquivalentPayment.DIVEQUIV == "A"
                && divEquivalents.ISINPREVIEW == "N"
                select new
                {
                    Id = divEquivalents.DIVEQUIVALENTSID,
                    RecordDate = divEquivalents.DIVDATE,
                    PaymentDate = divEquivalents.EMS_DIV_EQUIV_PAYMENT.PAYMENTDATE,
                    VestDate = vestingSegments.VESTDATE,
                    TargetCash = vestingSegments.CASHDEU,
                    ActualPerformanceFactor = vestingSegments.PERFORMANCEFACTOR
                }).OrderBy(_ => _.Id).ThenBy(_ => _.VestDate);

            var segments = new List<DividendEquivalentCashAccrued>();

            foreach (var entity in entities)
            {
                var performanceFactorCash = GetPerformanceFactorCash(entity.ActualPerformanceFactor, entity.TargetCash);

                var item = new DividendEquivalentCashAccrued()
                {
                    Id = entity.Id.ToInt(),
                    RecordDate = entity.RecordDate,
                    PaymentDate = entity.PaymentDate,
                    VestDate = entity.VestDate,
                    TargetCash = entity.TargetCash,
                    ActualPerformanceFactor = entity.ActualPerformanceFactor,
                    CancelledCash = performanceFactorCash.CancelledCash,
                    IncrementalCash = performanceFactorCash.IncrementalCash,
                    EarnedCash = performanceFactorCash.EarnedCash
                };

                segments.Add(item);
            }

            return segments;
        }

        [Trace]
        public PerformanceFactorCash GetPerformanceFactorCash(decimal performanceFactor, decimal targetCash)
        {
            var p1 = new OracleParameter("InTargetCash", targetCash);
            var p2 = new OracleParameter("InPerformanceFactor", performanceFactor);
            var p3 = new OracleParameter("OutCancelledCash", OracleDbType.Decimal, ParameterDirection.Output);
            var p4 = new OracleParameter("OutIncrementalCash", OracleDbType.Decimal, ParameterDirection.Output);
            var p5 = new OracleParameter("OutEarnedCash", OracleDbType.Decimal, ParameterDirection.Output);

            var parameters = new object[] { p1, p2, p3, p4, p5 };

            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_DEU.SP_Calc_DEU_CancIncrEarned(InTargetCash => :InTargetCash,InPerformanceFactor => :InPerformanceFactor,OutCancelledCash => :OutCancelledCash,OutIncrementalCash => :OutIncrementalCash,OutEarnedCash => :OutEarnedCash);END;",
                parameters);

            return new PerformanceFactorCash()
            {
                CancelledCash = p3.Value.ToDecimal(),
                IncrementalCash = p4.Value.ToDecimal(),
                EarnedCash = p5.Value.ToDecimal()
            };
        }

        [Trace]
        public string GetTransferNextGrantNumber(int planId, AwardType awardType, int userId, int companyId)
        {
            decimal getNextNumber = 0;
            using (OracleContext contextNextNum = new OracleContext())
            {
                if (_grantNumberRepository.IsCompanyLevelGrantNumber(companyId))
                {
                    using (var transactionnextNum = contextNextNum.Database.BeginTransaction())
                    {

                        var nextGrantNum = contextNextNum.BS__EMS_COMPANY_GRANT_NEXT_NUMS
                        .Where(x => x.COMPANYID == companyId).OrderByDescending(x => x.COMPANYID)
                        .ThenByDescending(x => x.NEXTNUMBER)
                        .FirstOrDefault();
                        if (nextGrantNum != null)
                        {
                            nextGrantNum.NEXTNUMBER = nextGrantNum.NEXTNUMBER + 1;
                            nextGrantNum.LASTMODDATETIME = DateTime.Now;
                            nextGrantNum.LASTMODUSERID = userId;
                            contextNextNum.SaveChanges();
                            transactionnextNum.Commit();
                            getNextNumber = nextGrantNum.NEXTNUMBER;
                        }

                    }
                }
                else
                {
                    using (var transactionnextNum = contextNextNum.Database.BeginTransaction())
                    {
                        var nextGrantNum = contextNextNum.BS__EMS_OPTION_GRANT_NEXT_NUMS
                        .Where(x => x.STOCKOPTIONPLANID == planId && x.OPTIONTYPECODE.ToUpper() == "PLAN")
                        .OrderByDescending(x => x.STOCKOPTIONPLANID)
                        .ThenByDescending(x => x.NEXTNUMBER)
                        .FirstOrDefault();
                        if (nextGrantNum != null)
                        {
                            nextGrantNum.NEXTNUMBER = nextGrantNum.NEXTNUMBER + 1;
                            nextGrantNum.LASTMODDATETIME = DateTime.Now;
                            nextGrantNum.LASTMODUSERID = userId;
                            contextNextNum.SaveChanges();
                            transactionnextNum.Commit();
                            getNextNumber = nextGrantNum.NEXTNUMBER;
                        }

                    }
                }
            }
            return getNextNumber.ToString();
        }

        [Trace]
        public string GetNextGrantNumber(int planId, AwardType awardType, int userId, int companyId)
        {
            var nextNum = "";

            if (awardType.IsOptionGrant() || awardType.IsRestrictedAward())
            {
                var trans = new AwardEnumTranslator();
                string awardCode = trans.TranslateAwardType(awardType, "BS__EMS_OPTION_GRANT_NEXT_NUM");
                nextNum = _grantNumberRepository.GetNextGrantNumber(planId, userId, companyId, awardCode);
            }
            else
            {
                nextNum = context.Database.SqlQuery<decimal>(
                    "select nvl(max(F_EMS_TO_NUMBER(awardnumber)), 0) + 1 from ems_rs_award where companyid = :companyid",
                        companyId).FirstOrDefault().ToString();
            }

            return nextNum;
        }

        [Trace]
        public ISaveResult DeleteISODisqualifyingDisposition(int isoddid)
        {
            try
            {
                var p1 = new OracleParameter("InISODDID", isoddid);
                var parameters = new object[] { p1 };
                context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_ISO_DD.DeleteISODD(InISODDID => :InISODDID);END;",
                    parameters);

                var result = new SaveResult();
                result.RecordsChanged++;
                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to create ISODD");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unable to create ISO disqualifying disposition");
                return errResult;
            }
        }

        [Trace]
        public ISaveResult CreateISODisqualifyingDisposition(int companyId, int awardId, int userId,
            ISODisqualifyingDisposition isodd)
        {
            var result = new SaveResult();
            // see iso_dd_popup.ascx.vb line 160
            try
            {
                var awardTranslator = new AwardEnumTranslator();
                var p1 = new OracleParameter("InGrantID", awardId);
                var p2 = new OracleParameter("InDispositionDate", isodd.DispositionDate);
                var p3 = new OracleParameter("InMarketPriceOnDispDate", isodd.MarketPriceOnDispositionDate);
                var p4 = new OracleParameter("InSharesDisposed", isodd.SharesDisposed);
                var p5 = new OracleParameter("InExerciseID", DBNull.Value);
                var p6 = new OracleParameter("InClientDispositionNum", DBNull.Value);
                var p7 = new OracleParameter("InSource", awardTranslator.TranslateISODispositionSource(isodd.Source));
                var p8 = new OracleParameter("InOrdinaryIncome", DBNull.Value);
                var p9 = new OracleParameter("InTransactionAmount", DBNull.Value);
                var p10 = new OracleParameter("InLastModUserID", userId);
                var p11 = new OracleParameter("OutMsg", OracleDbType.Double);
                p11.Direction = ParameterDirection.Output;

                if (isodd.ExerciseSequenceNumber > 0)
                    p5.Value =
                        context.BS__EMS_STOCK_OPTION_EXERCISES.Where(
                                x => x.GRANTID == awardId && x.EXERCISESEQUENCENO == isodd.ExerciseSequenceNumber)
                            .Select(x => x.EXERCISEID)
                            .First();
                if (!string.IsNullOrEmpty(isodd.ClientDispositionNumber)) p6.Value = isodd.ClientDispositionNumber;
                if (isodd.OrdinaryIncome > 0) p8.Value = isodd.OrdinaryIncome;
                if (isodd.TransactionAmount > 0) p9.Value = isodd.TransactionAmount;

                var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11 };

                context.Database.ExecuteSqlCommand(
                    "BEGIN PKG_EMS_ISO_DD.CreateISODD(InGrantID => :InGrantID,InDispositionDate => :InDispositionDate,InMarketPriceOnDispDate => :InMarketPriceOnDispDate,InSharesDisposed => :InSharesDisposed,InExerciseID => :InExerciseID,InClientDispositionNum => :InClientDispositionNum,InSource => :InSource,InOrdinaryIncome => :InOrdinaryIncome,InTransactionAmount => :InTransactionAmount,InLastModUserID => :InLastModUserID,OutMsg => :OutMsg);END;",
                    parameters);

                // read the output
                var value = p11.Value.ToDecimal();
                if (value == 0) result.RecordsChanged++;
                if (value == 1)
                {
                    result.AddError("Disposition cannot be earlier than grant date.");
                }
                if (value == 2)
                {
                    result.AddError("Shares disposed cannot be more than shares available.");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to create ISODD");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unable to create ISO disqualifying disposition");
                return errResult;
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateISODisqualifyingDisposition(int companyId, int userId,
            ISODisqualifyingDisposition isodd)
        {
            var result = new SaveResult();
            // see iso_dd_popup.ascx.vb line 205
            try
            {
                var awardTranslator = new AwardEnumTranslator();
                var p1 = new OracleParameter("InISODDID", isodd.Id);
                var p2 = new OracleParameter("InDispositionDate", isodd.DispositionDate);
                var p3 = new OracleParameter("InMarketPriceOnDispDate", isodd.MarketPriceOnDispositionDate);
                var p4 = new OracleParameter("InSharesDisposed", isodd.SharesDisposed);
                var p5 = new OracleParameter("InExerciseID", DBNull.Value);
                var p6 = new OracleParameter("InClientDispositionNum", DBNull.Value);
                var p7 = new OracleParameter("InSource", awardTranslator.TranslateISODispositionSource(isodd.Source));
                var p8 = new OracleParameter("InOrdinaryIncome", DBNull.Value);
                var p9 = new OracleParameter("InTransactionAmount", DBNull.Value);
                var p10 = new OracleParameter("InLastModUserID", userId);
                var p11 = new OracleParameter("OutMsg", OracleDbType.Double);
                p11.Direction = ParameterDirection.Output;

                if (isodd.ExerciseSequenceNumber > 0) p5.Value = isodd.ExerciseSequenceNumber; // not ID on purpose
                if (!string.IsNullOrEmpty(isodd.ClientDispositionNumber)) p6.Value = isodd.ClientDispositionNumber;
                if (isodd.OrdinaryIncome > 0) p8.Value = isodd.OrdinaryIncome;
                if (isodd.TransactionAmount > 0) p9.Value = isodd.TransactionAmount;

                var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11 };

                context.Database.ExecuteSqlCommand(
                    "BEGIN PKG_EMS_ISO_DD.UpdateISODD(InISODDID => :InISODDID,InDispositionDate => :InDispositionDate,InMarketPriceOnDispDate => :InMarketPriceOnDispDate,InSharesDisposed => :InSharesDisposed,InExerciseID => :InExerciseID,InClientDispositionNum => :InClientDispositionNum,InSource => :InSource,InOrdinaryIncome => :InOrdinaryIncome,InTransactionAmount => :InTransactionAmount,InLastModUserID => :InLastModUserID,OutMsg => :OutMsg);END;",
                    parameters);

                // read the output
                var value = p11.Value.ToDecimal();
                if (value == 0) result.RecordsChanged++;
                if (value == 1)
                {
                    result.AddError("Disposition cannot be earlier than grant date.");
                }
                if (value == 2)
                {
                    result.AddError("Shares disposed cannot be more than shares available.");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to update ISODD");
                var errResult = new SaveResult();
                errResult.Errors.Add("Unable to update ISO disqualifying disposition");
                return errResult;
            }
            return result;
        }

        [Trace]
        public PerformanceCycleParameter GetPerformanceCycleParameter(int companyId, int performanceScheduleId)
        {
            var perfcycle = QueryPerformanceCycleParameters(companyId, performanceScheduleId).FirstOrDefault();

            perfcycle.PerformanceCycleSegments =
                GetPerformanceCycleSegmentsForCycles(performanceScheduleId);

            return perfcycle;

        }

        [Trace]
        public List<PerformanceCycleParameter> GetPerformanceCycleParameters(int companyId)
        {
            return QueryPerformanceCycleParameters(companyId, null);
        }

        [Trace]
        public ISaveResult DeletePerformanceCycleParameter(int companyId, int performanceCycleId)
        {
            var result = new SaveResult();
            var entity =
                context.EMS_PERF_SCHEDULES.FirstOrDefault(
                    x => x.PERFSCHEDULEID == performanceCycleId && x.COMPANYID == companyId);
            try
            {
                context.EMS_PERF_SCHEDULES.Remove(entity);
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Database error while deleting the performance cycle parameter: {ExceptionMessage}", ex.Message);
                result.Errors.Add("Database error while deleting the performance cycle parameter");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteHybridSchedules(int performanceScheduleId)
        {
            var result = new SaveResult();

            try
            {
                var oldHybridSchedules = context.EMS_RS_PERFHYBRID_SCHEDULES
                    .Where(p => p.PERFSCHEDULEID == performanceScheduleId)
                    .ToList();

                if (oldHybridSchedules.Any())
                {
                    context.EMS_RS_PERFHYBRID_SCHEDULES.RemoveRange(oldHybridSchedules);
                    result.RecordsChanged += context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Database error while deleting hybrid schedules: {ExceptionMessage}", ex.Message);
                result.Errors.Add("Database error while deleting hybrid schedules");
            }
            return result;
        }

        [Trace]
        public ISaveResult SavePerformanceCycleParameter(PerformanceCycleParameter performanceCycleParameter,
            int companyId, int userId, bool createNew)
        {
            var result = new SaveResult();
            try
            {
                if (createNew)
                {

                    var entity = new EMS_PERF_SCHEDULE();
                    var awardEnumTranslator = new AwardEnumTranslator();
                    var key =
                        context.Database.SqlQuery<long>("SELECT SEQ_EMS_PERF_SCHEDULE.nextval from dual")
                            .FirstOrDefault();
                    entity.PERFSCHEDULEID = key;
                    entity.COMPANYID = companyId;
                    entity.SCHEDULENAME = performanceCycleParameter.CycleScheduleName;
                    entity.PERFAWARDTYPEID =
                        awardEnumTranslator.TranslatePerformanceAwardType(performanceCycleParameter.PerformanceAwardType);
                    entity.PERFSCHEDULENUM =
                        context.EMS_PERF_SCHEDULES.Where(x => x.COMPANYID == companyId).Max(x => x.PERFSCHEDULENUM) + 1 ??
                        1;
                    entity.LASTMODDATETIME = DateTime.Now;
                    entity.LASTMODUSERID = userId;
                    entity.PERFCYCLESTARTDATE = performanceCycleParameter.UseGrantDateForCycleStartFlag == "Y"
                        ? null
                        : performanceCycleParameter.CycleStartDate;
                    entity.USEGRANTDATEFORCYCLESTARTFLAG = performanceCycleParameter.UseGrantDateForCycleStartFlag;
                    entity.AUTOGENERATED = "N"; // this is the default value 
                    entity.HYBRIDMODEL = performanceCycleParameter.IsHybridModel ? "Y" : "N";
                    entity.APPLYTOHYBRIDMODEL = performanceCycleParameter.ApplyToHybridModel ? "Y" : "N";
                    context.EMS_PERF_SCHEDULES.Add(entity);

                    foreach (var plan in performanceCycleParameter.StockOptionPlans)
                    {
                        var planEntity = new EMS_PERF_SCHEDULE_2_PLAN();
                        planEntity.PERFSCHEDULEID = key;
                        planEntity.STOCKOPTIONPLANID = plan.Key;
                        planEntity.LASTMODDATETIME = DateTime.Now;
                        planEntity.LASTMODUSERID = userId;
                        context.EMS_PERF_SCHEDULE_2_PLANS.Add(planEntity);
                    }

                    var awardTranslator = new AwardEnumTranslator();
                    var isPerformanceHybridModel = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;

                    performanceCycleParameter.PerformanceCycleSegments.ForEach(
                        performanceCycleSegment =>
                        {
                            if (performanceCycleParameter.IsHybridModel && isPerformanceHybridModel)
                            {

                                var perfHybridSchedule = new EMS_RS_PERFHYBRID_SCHEDULE();
                                perfHybridSchedule.PERFSCHEDULEID = key;
                                perfHybridSchedule.PARENTPERFSCHEDULEID = performanceCycleSegment.PerformanceScheduleId;
                                perfHybridSchedule.CYCLENUMBER = performanceCycleSegment.CycleNumber;
                                perfHybridSchedule.CYCLESTARTDATE = performanceCycleSegment.CycleBeginDate;
                                context.EMS_RS_PERFHYBRID_SCHEDULES.Add(perfHybridSchedule);
                            }

                            performanceCycleSegment.PerformanceMetricSegments.ForEach(
                                cycleMetric =>
                                {
                                    var cycleEntity = new EMS_PERF_SEGMENT_METRIC();
                                    cycleEntity.SEGMENTMETRICID =
                                        context.Database.SqlQuery<long>(
                                                "SELECT SEQ_EMS_PERF_SEGMENT_METRIC.nextval from dual")
                                            .FirstOrDefault();
                                    cycleEntity.PERFSCHEDULEID = key;
                                    cycleEntity.UNIQUECYCLEID = performanceCycleSegment.CycleNumber;
                                    cycleEntity.UNIQUEMETRICID = cycleMetric.MetricNumber;
                                    cycleEntity.METRICNAME = cycleMetric.MetricName;
                                    cycleEntity.PERCENTOFSHARESGRANTED = performanceCycleSegment.PercentSharesGranted;
                                    cycleEntity.MINPERFFACTOR = cycleMetric.MinimumPerformanceFactor;
                                    cycleEntity.MAXPERFFACTOR = cycleMetric.MaximumPerformanceFactor;
                                    cycleEntity.ACTUALPERFFACTOR = cycleMetric.ActualPerformanceFactor;
                                    cycleEntity.TIMEQUANTITY = performanceCycleSegment.Time.ToDecimal();
                                    cycleEntity.TIMEUNIT = awardEnumTranslator.TranslateLongTimeUnit(performanceCycleSegment.Unit);
                                    cycleEntity.PERCENTOFCYCLESHARES = cycleMetric.PercentOfCycleSegmentShares;
                                    cycleEntity.PERFTREATMENTTYPEID = awardTranslator.TranslatePerformanceTreatmentType(cycleMetric.PerformanceTreatmentType);
                                    cycleEntity.LASTMODDATETIME = DateTime.Now;
                                    cycleEntity.LASTMODUSERID = userId;
                                    context.EMS_PERF_SEGMENT_METRICS.Add(cycleEntity);
                                });
                        });

                    try
                    {
                        result.RecordsChanged += context.SaveChanges();
                        result.CreatedIds.Add(entity.PERFSCHEDULEID.ToInt());
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to save performance cycle parameter");
                        result.Errors.Add("Database error during save operation");

                    }
                }

                else
                {
                    var perfSchedule = context.EMS_PERF_SCHEDULES.FirstOrDefault(sch => sch.PERFSCHEDULEID == performanceCycleParameter.Id);
                    perfSchedule.APPLYTOHYBRIDMODEL = performanceCycleParameter.ApplyToHybridModel ? "Y" : "N";
                    var awardTranslator = new AwardEnumTranslator();
                    performanceCycleParameter.PerformanceCycleSegments.ForEach(
                        performanceCycleSegment => performanceCycleSegment.PerformanceMetricSegments.ForEach(
                            metricSegement =>
                            {
                                var entity =
                                    context.EMS_PERF_SEGMENT_METRICS.FirstOrDefault(
                                        a => a.SEGMENTMETRICID == metricSegement.Id);

                                if (entity != null)
                                {
                                    entity.MINPERFFACTOR = metricSegement.MinimumPerformanceFactor;
                                    entity.MAXPERFFACTOR = metricSegement.MaximumPerformanceFactor;
                                    entity.PERFTREATMENTTYPEID = awardTranslator.TranslatePerformanceTreatmentType(metricSegement.PerformanceTreatmentType);
                                }
                            }));

                    context.SaveChanges();

                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Problem saving performance cycle parameter. {ExceptionMessage}", ex.Message);
                result.Errors.Add("Problem saving performance cycle parameter.");
            }
            return result;
        }

        [Trace]
        public Dictionary<int, string> GetStockOptionPlansForCycle(int companyId)
        {
            var entities =
                context.BS__EMS_STOCK_OPTION_PLANS.Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId)
                    .Select(x => new
                    {
                        Id = x.STOCKOPTIONPLANID,
                        Name = x.STOCKOPTIONPLANNAME
                    });

            var stockOptionPlansForCycle = new Dictionary<int, string>();
            entities.ToList().ForEach(a => stockOptionPlansForCycle.Add(a.Id.ToInt(), a.Name));

            return stockOptionPlansForCycle;

        }

        [Trace]
        public ISaveResult ActivatePendingGrant(int awardId, int companyId, int userId, bool validationRequired = false)
        {
            var result = new SaveResult();

            if (validationRequired)
            {
                var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
                var restrictionFilterPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionFilterPredicate.Invoke(x.EMS_EQUITYHOLDER));

                var valid =
                    context.BS__EMS_OPTION_GRANTS
                    .AsExpandable()
                    .Where(predicate)
                    .Any(x => x.COMPANYID == companyId && x.STATUS == "P" && x.GRANTID == awardId);

                if (!valid)
                {
                    result.AddError("Unable to activate grant");
                    return result;
                }
            }

            try
            {
                var p1 = new OracleParameter("in_companyid", companyId);
                var p2 = new OracleParameter("in_awardid", awardId);
                var p3 = new OracleParameter("in_awardTable", "O");
                var p4 = new OracleParameter("in_userid", userId);
                var parameters = new object[] { p1, p2, p3, p4 };
                context.Database.ExecuteSqlCommand(
                    "BEGIN sp_ems_activate_award(in_companyid => :in_companyid,in_awardid => :in_awardid,in_awardTable => :in_awardTable,in_userid => :in_userid);END;",
                    parameters);
                result.RecordsChanged++;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to activate grant: {GrantId}", awardId);
                result.AddError("Unable to activate grant");
            }
            return result;
        }

        [Trace]
        public ISaveResult ActivateAllPendingGrant(int companyId, int userId)
        {
            var result = new SaveResult();
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            var restrictionFilterPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionFilterPredicate.Invoke(x.EMS_EQUITYHOLDER));

            var ids =
                context.BS__EMS_OPTION_GRANTS.AsExpandable().Where(predicate).Where(x => x.COMPANYID == companyId && x.STATUS == "P")
                    .Select(x => x.GRANTID)
                    .ToList();
            foreach (var id in ids)
            {
                var res = ActivatePendingGrant(id.ToInt(), companyId, userId, false);
                result.MergeResults(res);
            }
            return result;
        }

        [Trace]
        public ISaveResult ActivatePendingRS(int awardId, int companyId, int userId, bool validationRequired = false)
        {
            var result = new SaveResult();

            if (validationRequired)
            {
                var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
                var restrictionFilterPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionFilterPredicate.Invoke(x.EMS_EQUITYHOLDER));

                var valid =
                    context.EMS_RS_AWARDS
                    .AsExpandable()
                    .Where(predicate)
                    .Any(x => x.COMPANYID == companyId && x.STATUS == "P" && x.RSAWARDID == awardId);

                if (!valid)
                {
                    result.AddError("Unable to activate award");
                    return result;
                }
            }

            try
            {
                var p1 = new OracleParameter("in_companyid", companyId);
                var p2 = new OracleParameter("in_awardid", awardId);
                var p3 = new OracleParameter("in_awardTable", "R");
                var p4 = new OracleParameter("in_userid", userId);
                var parameters = new object[] { p1, p2, p3, p4 };
                context.Database.ExecuteSqlCommand(
                    "BEGIN sp_ems_activate_award(in_companyid => :in_companyid,in_awardid => :in_awardid,in_awardTable => :in_awardTable,in_userid => :in_userid);END;",
                    parameters);
                result.RecordsChanged++;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to activate award: {AwardId}", awardId);
                result.AddError("Unable to activate award");
            }
            return result;
        }

        public ISaveResult[] ActivatePendingRsAwards(IEnumerable<int> awardIds, int companyId, int userId)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            var restrictionFilterPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionFilterPredicate.Invoke(x.EMS_EQUITYHOLDER));

            var ids =
                context.EMS_RS_AWARDS.AsExpandable().Where(predicate).Where(x => x.COMPANYID == companyId && x.STATUS == "P" &&
                awardIds.Any(y => y == x.RSAWARDID))
                    .Select(x => (int)x.RSAWARDID)
                    .ToList();
            return ids.Select(x => ActivatePendingRS(x, companyId, userId, false)).ToArray();
        }

        [Trace]
        public ISaveResult ActivateAllPendingRS(int companyId, int userId)
        {
            var result = new SaveResult();
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            var restrictionFilterPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionFilterPredicate.Invoke(x.EMS_EQUITYHOLDER));
            var ids =
                context.EMS_RS_AWARDS.AsExpandable().Where(predicate)
                    .Select(x => x.RSAWARDID)
                    .ToList();
            foreach (var id in ids)
            {
                var res = ActivatePendingRS(id.ToInt(), companyId, userId, false);
                result.MergeResults(res);
            }

            return result;
        }

        /// <summary>
        /// get market price for a plan on a asof date
        /// </summary>
        /// <param name="planId"></param>
        /// <param name="asOfDate"></param>
        /// <param name="priceType"></para>
        /// <returns></returns>
        [Trace]
        public decimal GetMarketPrice(int planId, DateTime asOfDate, string priceType = "LASTKNOWNGOOD")
        {
            var p1 = new OracleParameter("grantDate", asOfDate);
            var p2 = new OracleParameter("planId", planId);
            var p3 = new OracleParameter("fmvType", priceType);

            var parameters = new object[] { p1, p2, p3 };

            var marketPrices = context.Database.SqlQuery<decimal>(
                "select pkg_ems_securities.f_get_market_price(:grantdate, :planid, :fmvtype) as marketprice from dual",
                parameters);

            // for ESPP
            if (marketPrices == null && priceType == "EGRANTPRICE")
            {
                return 0;
            }

            if (!marketPrices.Any()) return -1;
            return marketPrices.FirstOrDefault();
        }

        /// <summary>
        /// get iso grant pri ce
        /// </summary>
        /// <param name="equityHolder"></param>
        /// <param name="grantPrice"></param>
        /// <param name="marketPrice"></param>
        /// <returns></returns>
        [Trace]
        public decimal GetIsoGrantPrice(EquityHolder equityHolder, decimal grantPrice, decimal marketPrice)
        {
            if (equityHolder.EquityHolderCompanyInfo.IsOver10PercentOwner)
            {
                return marketPrice * 1.1m; //apply 10% more than market price
            }
            else
            {
                return grantPrice;
            }
        }

        [Trace]
        public Dictionary<string, string> GetModificationLinks(int awardId, string awardType)
        {
            Dictionary<string, string> modificationLinks = new Dictionary<string, string>();
            var p1 = new OracleParameter("in_awardid", awardId);
            var p2 = new OracleParameter("in_awardtype", awardType);
            var p3 = new OracleParameter("out_cancelledawardnumber", OracleDbType.Varchar2, 100);
            var p4 = new OracleParameter("out_regrantawardnumber", OracleDbType.Varchar2, 100);
            p3.Direction = ParameterDirection.Output;
            p4.Direction = ParameterDirection.Output;
            var parameters = new object[] { p1, p2, p3, p4 };

            context.Database.ExecuteSqlCommand(
                "BEGIN pkg_ems_modification.sp_get_modification_grants(in_awardid => :in_awardid, in_awardtype => :in_awardType, out_cancelledawardnumber => :out_cancelledawardnumber, out_regrantawardnumber=>:out_regrantawardnumber);END;",
                parameters);

            modificationLinks.Add("CancelledAwardNumber", p3.Value.ToString());
            modificationLinks.Add("RegrantAwardNumber", p4.Value.ToString());

            return modificationLinks;
        }

        [Trace]
        public decimal GetExerciseableShares(int awardId, DateTime asOfDate)
        {
            var entity =
                context.BS__EMS_OPTION_GRANTS.Where(x => x.GRANTID == awardId)
                    .Select(x => OracleFunctions.F_EMS_GET_EXERCISABLE_SHARES(awardId, asOfDate, "N"))
                    .FirstOrDefault();
            return entity ?? 0;
        }

        [Trace]
        private Dictionary<int, List<string>> GetGrantFields(int companyId)
        {
            var result = new Dictionary<int, List<string>>();

            result.Add(1, (from code in context.EMS_AWARD_GRANT_CODES
                           where code.GRANTCODE1 != null && code.COMPANYID == companyId
                           select code.GRANTCODE1).Distinct().ToList());

            return result;
        }

        [Trace]
        private List<PerformanceCycleParameter> QueryPerformanceCycleParameters(int companyId, int? performanceScheduleId)
        {
            var performanceCycleParameters = new List<PerformanceCycleParameter>();
            var performanceTypeTranslator = new AwardEnumTranslator();
            var predicate = PredicateBuilder.True<EMS_PERF_SCHEDULE>();
            predicate = predicate.And(x => x.AUTOGENERATED == "N");
            predicate = predicate.And(x => x.HYBRIDMODEL == "N");
            predicate = predicate.And(x => x.COMPANYID == companyId);

            if (performanceScheduleId.HasValue)
            {
                predicate = predicate.And(x => x.PERFSCHEDULEID == performanceScheduleId);
            }

            var entities = context.EMS_PERF_SCHEDULES.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.PERFSCHEDULEID,
                CycleScheduleName = x.SCHEDULENAME,
                ScheduleNumber = x.PERFSCHEDULENUM,
                PerformanceAwardTypeId = x.EMS_PERFORMANCE_AWARD_TYPE.PERFAWARDTYPEID,
                CycleStartDate = x.PERFCYCLESTARTDATE,
                UseGrantDateForCycleStartFlag = x.USEGRANTDATEFORCYCLESTARTFLAG,
                StockOptionPlanIds = x.EMS_PERF_SCHEDULE_2_PLAN.Select(a => new
                {
                    StockOptionPlanId = (int)a.STOCKOPTIONPLANID,
                    StockOptionPlanName = a.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME
                }),
                RSAward =
                context.EMS_RS_AWARDS.Where(a => a.PERFSCHEDULEID == x.PERFSCHEDULEID && a.COMPANYID == companyId)
                    .ToList(),
                PerformanceBanking =
                context.EMS_RS_AWARDS.Where(a => a.PERFSCHEDULEID == x.PERFSCHEDULEID && a.COMPANYID == companyId)
                    .Join(context.EMS_RS_AWARD_BANKING, award => award.RSAWARDID, banking => banking.RSAWARDID,
                        (award, banking) => banking).ToList(),
                PerformanceOption =
                context.BS__EMS_OPTION_GRANTS.Where(
                    a => a.PERFSCHEDULEID == x.PERFSCHEDULEID && a.COMPANYID == companyId).ToList(),
                HybridBanking =
                context.EMS_RS_PERFHYBRID_SCHEDULES.Where(
                    a => a.PERFSCHEDULEID == x.PERFSCHEDULEID || a.PARENTPERFSCHEDULEID == x.PERFSCHEDULEID).ToList(),
                ApplyToHybridModel = x.APPLYTOHYBRIDMODEL,
            });

            foreach (var entity in entities.ToList())
            {
                var performanceCycleParameter = new PerformanceCycleParameter
                {
                    Id = entity.Id.ToInt(),
                    CycleScheduleName = entity.CycleScheduleName,
                    ScheduleNumber = entity.ScheduleNumber.ToInt(),
                    PerformanceAwardType =
                        performanceTypeTranslator.TranslatePerformanceAwardType(entity.PerformanceAwardTypeId.ToInt()),
                    CycleStartDate = entity.CycleStartDate,
                    UseGrantDateForCycleStartFlag = entity.UseGrantDateForCycleStartFlag,
                    ApplyToHybridModel = entity.ApplyToHybridModel == "Y"
                };
                entity.StockOptionPlanIds.ToList()
                    .ForEach(
                        a => performanceCycleParameter.StockOptionPlans.Add(a.StockOptionPlanId, a.StockOptionPlanName));
                performanceCycleParameter.IsAssignedToGrant = entity.PerformanceBanking.Any() || entity.RSAward.Any() ||
                                                              entity.PerformanceOption.Any() || entity.HybridBanking.Any();
                performanceCycleParameters.Add(performanceCycleParameter);
            }

            return performanceCycleParameters;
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
                //predicate = predicate.And(x => OracleFunctions.F_BS__EMS_FMT_GRANT_NUMBER(x.GRANTID).ToLower().Contains(searchItem));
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
                        .Where(t => t.PARENTOPTIONID == x.GRANTID && t.TRANSFERDATE <= asOfDate)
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
                if (filters["shareBalance"].Count == 2 && filters["shareBalance"][0]?.Trim() == ">")
                {
                    var searchItem = filters["shareBalance"][1]?.Trim().ToDecimal();
                    predicate = predicate.And(x => OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate) > searchItem);
                }
                else
                {
                    var searchItem = filters["shareBalance"].FirstOrDefault().ToDecimal();
                    predicate = predicate.And(x => OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate) == searchItem);
                }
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
            if (filters.ContainsKey("doNotExpense") && filters["doNotExpense"].Count > 0)
            {
                var searchItem = filters["doNotExpense"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                predicate = predicate.And(x => x.DONOTEXPENSE == searchItem);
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
            if (filters.ContainsKey("vestedUnreleased") && filters["vestedUnreleased"].Count > 0)
            {
                predicate = PredicateBuilder.False<BS__EMS_OPTION_GRANT>();
            }

            return predicate;
        }

        [Trace]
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
                        predicateOr = predicateOr.Or(x => x.PERFAWARDTYPEID == 2 && x.RESTRICTEDSTOCKTYPECODE == "PSU" && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "N"
                            && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL) == "N");
                    }
                    if (item.GetValueFromDescription<AwardType>() == AwardType.CPSUB)
                    {
                        predicateOr = predicateOr.Or(x => x.PERFAWARDTYPEID == 2 && x.RESTRICTEDSTOCKTYPECODE == "CPSU" && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "N"
                            && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL) == "N");
                    }
                    if (item.GetValueFromDescription<AwardType>() == AwardType.PSSB)
                    {
                        predicateOr = predicateOr.Or(x => x.PERFAWARDTYPEID == 2 && x.RESTRICTEDSTOCKTYPECODE == "PSS" && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "N"
                            && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL) == "N");
                    }
                    if (item.GetValueFromDescription<AwardType>() == AwardType.PSUH)
                    {
                        predicateOr = predicateOr.Or(x => x.PERFAWARDTYPEID == 2 && x.RESTRICTEDSTOCKTYPECODE == "PSU" && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "N"
                            && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL) == "Y");
                    }
                    if (item.GetValueFromDescription<AwardType>() == AwardType.CPSUH)
                    {
                        predicateOr = predicateOr.Or(x => x.PERFAWARDTYPEID == 2 && x.RESTRICTEDSTOCKTYPECODE == "CPSU" && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "N"
                            && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL) == "Y");
                    }
                    if (item.GetValueFromDescription<AwardType>() == AwardType.PSSH)
                    {
                        predicateOr = predicateOr.Or(x => x.PERFAWARDTYPEID == 2 && x.RESTRICTEDSTOCKTYPECODE == "PSS" && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "N"
                            && context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL) == "Y");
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
                    //predicate = predicate.And(x => (OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.RSAWARDID, asOfDate) <= 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
                }
                else if (items.Contains(GrantStatus.Active) && !items.Contains(GrantStatus.Inactive))
                {
                    predicate = predicate.And(x => (OracleFunctions.F_EMS_RS_SHARE_BALANCE(x.RSAWARDID, asOfDate, "N", "N") > 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
                    //predicate = predicate.And(x => (OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.RSAWARDID, asOfDate) > 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
                }
                else if (items.Contains(GrantStatus.Active) && items.Contains(GrantStatus.Inactive))
                {
                    predicate = predicate.And(x => (OracleFunctions.F_EMS_RS_SHARE_BALANCE(x.RSAWARDID, asOfDate, "N", "N") > 0 && x.STATUS != "P" && x.STATUS != "R") ||
                                                   (OracleFunctions.F_EMS_RS_SHARE_BALANCE(x.RSAWARDID, asOfDate, "N", "N") <= 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
                    //predicate = predicate.And(x => (OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.RSAWARDID, asOfDate) > 0 && x.STATUS != "P" && x.STATUS != "R") ||
                    //                               (OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.RSAWARDID, asOfDate) <= 0 && x.STATUS != "P" && x.STATUS != "R") || codes.Contains(x.STATUS));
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
                        .Where(t => t.PARENTAWARDID == x.RSAWARDID && t.TRANSFERDATE <= asOfDate)
                        .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0m) == searchItem);
            }
            if (filters.ContainsKey("planName") && filters["planName"].Count > 0)
            {
                var searchItem = filters["planName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("doNotExpense") && filters["doNotExpense"].Count > 0)
            {
                var searchItem = filters["doNotExpense"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                predicate = predicate.And(x => x.DONOTEXPENSE == searchItem);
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
                if (filters["shareBalance"].Count == 2 && filters["shareBalance"][0]?.Trim() == ">")
                {
                    var searchItem = filters["shareBalance"][1]?.Trim().ToDecimal();
                    predicate = predicate.And(x => OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.RSAWARDID, asOfDate) > searchItem);
                }
                else
                {
                    var searchItem = filters["shareBalance"].FirstOrDefault().ToDecimal();
                    //predicate = predicate.And(x => OracleFunctions.F_EMS_RS_SHARE_BALANCE(x.RSAWARDID, asOfDate, "N", "N") == searchItem);
                    predicate = predicate.And(x => OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.RSAWARDID, asOfDate) == searchItem);
                }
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
                //predicate = predicate.And(x => OracleFunctions.F_EMS_GET_SHARES_VESTED(x.RSAWARDID, "R", asOfDate, "Y", "N", "Y") == searchItem);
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
            if (filters.ContainsKey("vestedUnreleased"))
            {
                var searchString = filters["vestedUnreleased"].FirstOrDefault();
                if (decimal.TryParse(searchString, out decimal searchValue))
                {
                    predicate = predicate.And(x => new[] { "A", "U" }.Contains(x.RESTRICTEDSTOCKTYPECODE) &&
                        searchValue == OracleFunctions.F_EMS_RS_SHARES_VESTED(x.RSAWARDID, asOfDate) -
                            OracleFunctions.F_EMS_RS_DIV_EQ_TOTAL_VESTED(x.RSAWARDID, asOfDate)
                    );
                }
            }

            return predicate;
        }

        [Trace]
        private DateTime? GetServicePeriodOverrideBeginDate(int grantId, string awardType,
            DateTime? asOfDate, DateTime endDate)
        {
            if (!asOfDate.HasValue) { return null; }

            const string asOfDateParameter = "SPOASOFDATE";
            const string awardTypeParameter = "AWARDTYPE";
            const string endDateParameter = "SPOENDDATE";
            const string grantIdParameter = "GRANTID";

            var commandText = $"SELECT F_GET_SPO_BEGINDATE(:{grantIdParameter}, :{awardTypeParameter}, " +
                              $":{asOfDateParameter}, :{endDateParameter}) FROM DUAL";

            var queryResult = context.Database.SqlQuery<DateTime>(commandText,
                new[]
                {
                    new OracleParameter(grantIdParameter, grantId),
                    new OracleParameter(awardTypeParameter, awardType),
                    new OracleParameter(asOfDateParameter, asOfDate.Value),
                    new OracleParameter(endDateParameter, endDate)
                });

            return queryResult.Any() ? queryResult.FirstOrDefault() : (DateTime?)null;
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
            if (sortCol == "doNotExpense") sortExpression = x => new { x.DoNotExpense };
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
            if (sortCol == "vestedUnreleased") sortExpression = x => new { x.VestedUnreleased };

            return sortExpression;
        }

        [Trace]
        private string ParseOptionSortColumn(string sortCol)
        {
            // translate JS column defs to EF anon projection sort keys
            if (sortCol == "equityHolder.displayName") return "EquityHolder.LastName";
            if (sortCol == "equityHolder.equityHolderCode") return "EquityHolder.EquityHolderCode";
            if (sortCol == "awardNumber") return "AwardNumber";
            if (sortCol == "awardType") return "AwardType";
            if (sortCol == "grantDate") return "GrantDate";
            if (sortCol == "grantPrice") return "PriceAtGrant";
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
            if (sortCol == "vestingTemplateName") return "VestingTemplateName";
            if (sortCol == "exerciseExpirationDate") return "ExerciseExpirationDate";
            return "Id";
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

        [Trace]
        private string ParseRSSortColumn(string sortCol)
        {
            if (sortCol == "equityHolder.displayName") return "EquityHolder.LastName";
            if (sortCol == "equityHolder.equityHolderCode") return "EquityHolder.EquityHolderCode";
            if (sortCol == "awardNumber") return "AwardNumber";
            if (sortCol == "awardType") return "AwardType";
            if (sortCol == "grantDate") return "AwardDate";
            if (sortCol == "grantPrice") return "PriceAtGrant";
            if (sortCol == "grantStatus") return "AwardStatus";
            if (sortCol == "marketPriceAtAward") return "PriceAtGrant";
            if (sortCol == "sharesGranted") return "SharesIssues";
            if (sortCol == "planName") return "PlanName";
            if (sortCol == "sharesScheduledToVest") return "SharesIssues";
            if (sortCol == "exercisedShares") return "Id";
            if (sortCol == "sharesReleased") return "SharesReleased";
            if (sortCol == "cancelledShares") return "CancelledShares";
            if (sortCol == "unvestedShares") return "Id";
            if (sortCol == "shareBalance") return "ShareBalance";
            if (sortCol == "exercisableShares") return "Id";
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
            if (sortCol == "awardSuspensionType") return "SuspensionTypeFlag";
            if (sortCol == "suspenseEffectiveDate") return "SuspendEffectiveDate";
            if (sortCol == "suspenseReleaseDate") return "SuspendReleaseDate";
            if (sortCol == "optionExpirationDate") return "Id";
            if (sortCol == "fmvAtGrant") return "MarketPriceAtAward";
            if (sortCol == "marketPrice") return "MarketPriceAtAward";
            if (sortCol == "supportsEarlyExercise") return "Id";
            if (sortCol == "exerciseRequiresApproval") return "Id";
            if (sortCol == "releaseDateAfterDeferral") return "ReleaseDate";
            if (sortCol == "releaseAtTermination") return "ReleaseAtTerm";
            if (sortCol == "opted83bElection") return "Take83bElection";
            if (sortCol == "filingDate83b") return "FilingDate83b";
            if (sortCol == "performanceType") return "Id";
            if (sortCol == "minimumPerformanceFactor") return "MinPerfFactor";
            if (sortCol == "maximumPerformanceFactor") return "MaxPerfFactor";
            if (sortCol == "performanceSchedule") return "PerfSchedule";
            if (sortCol == "targetSharesGranted") return "SharesGranted";
            if (sortCol == "incrementalShares") return "IncShares";
            if (sortCol == "actualSharesEarned") return "Id";
            if (sortCol == "sharesWithheldForTaxes") return "SharesWithheldForTaxes";
            if (sortCol == "finalPerformanceFactor") return "Id";
            if (sortCol == "vestingTemplateName") return "VestingTemplateName";
            return "Id";
        }

        [Trace]
        private ISaveResult PersistStockOption(IStockOption model, int companyId, int userId, bool createNew)
        {
            if (model.TransferData != null && createNew)
            {
                var grantAttributes = _grantAttributeMappingRepository.GetAllOptionGrantAttributeLabels(model.CompanyId.ToInt(), model.TransferData.ParentOptionId.ToInt());
                model.GrantAttributes = grantAttributes.Where(item => item.Value != null).ToList();
                if (model.AwardType == AwardType.PNQ)
                {
                    var pnqaward = GetPerformanceStockOption(companyId, model.TransferData.ParentOptionId.ToInt());
                    UpdateOptionOverrides(pnqaward, model);
                }
                else
                {
                    var award = GetStockOption(companyId, model.TransferData.ParentOptionId.ToInt());
                    UpdateOptionOverrides(award, model);
                }

            }
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                BS__EMS_OPTION_GRANT entity;
                if (createNew)
                {
                    var key = context.Database.SqlQuery<long>("SELECT SEQ_BS__EMS_OPTION_GRANT.NEXTVAL FROM DUAL")
                            .First()
                            .ToInt();

                    // Query used to determine if the equity holder associated with this grant has mobility
                    // taxation enabled or not and what tax group they have set as their default (if any)
                    var query = context.EMS_EQUITYHOLDERS
                        .AsNoTracking()
                        .Where(e => e.EQUITYHOLDERID == model.EquityHolder.Id)
                        .Select(e => new
                        {
                            EquityHolderMobilityTaxEnabled = e.EMS_EQUITYHOLDER_DATA
                                .Where(ed => ed.ASOFDATE <= DateTime.Now)
                                .OrderByDescending(ed => ed.ASOFDATE)
                                .Select(ed => ed.FLAGTAXMOBILITYGROUP)
                                .FirstOrDefault(),
                            EquityHolderTaxGroupLookupId = e.TAXGROUPLOOKUPID == 0 ? null : e.TAXGROUPLOOKUPID
                        })
                        .Single();

                    entity = new BS__EMS_OPTION_GRANT();

                    entity.GRANTID = key;
                    // Mobility settings - default to equityholder's settings
                    entity.MOBILITYENABLED = query.EquityHolderMobilityTaxEnabled;
                    entity.MOBILITYSETTING = 1;
                    entity.TAXGROUPLOOKUPID = query.EquityHolderTaxGroupLookupId;

                    entity.PERFTREATMENTTYPEID = 0;
                    entity.SYSENTRYDATE = DateTime.Now;
                    entity.TREATASPERFAWARD = "N";
                    entity.EXPIRATIONDATE = model.OptionExpirationDate != DateTime.MinValue ? model.OptionExpirationDate : GetGrantExpirationDate(model.GrantDate, model.AwardType, model.PlanId);
                    context.BS__EMS_OPTION_GRANTS.Add(entity);
                }
                else
                {
                    bool isDuplicateGrantNumber = context.BS__EMS_OPTION_GRANTS
                        .Include(company => company.BS__EMS_COMPANY.COMPLEVELGRANTNUMGENFLAG)
                        .Any(grant => grant.COMPANYID == companyId
                        && grant.BS__EMS_COMPANY.COMPLEVELGRANTNUMGENFLAG == "Y"
                        && grant.GRANTNUMBER == model.AwardNumber
                        && grant.GRANTID != model.Id);
                    bool isAwardExists = context.EMS_RS_AWARDS.Include(company => company.BS__EMS_COMPANY.COMPLEVELGRANTNUMGENFLAG)
                        .Any(award => award.AWARDNUMBER == model.AwardNumber && award.COMPANYID == companyId && award.BS__EMS_COMPANY.COMPLEVELGRANTNUMGENFLAG == "Y");

                    entity = context.BS__EMS_OPTION_GRANTS
                        .Include(x => x.EMS_OPTION_TERM_PROVISION)
                        .FirstOrDefault(x => x.GRANTID == model.Id && x.COMPANYID == companyId);

                    if (entity == null)
                    {
                        result.Errors.Add("Cannot locate award");
                        return result;
                    }
                    else if (isDuplicateGrantNumber || isAwardExists)
                    {
                        result.Errors.Add("Grant Number already exists.");
                        return result;
                    }

                    // Mobility settings
                    entity.MOBILITYENABLED = model.MobilityEnabled ? "Y" : "N";
                    entity.MOBILITYSETTING = model.MobilitySetting;
                    // Map TaxGroup to TAXGROUPLOOKUPID
                    entity.TAXGROUPLOOKUPID = context.BS__LOOKUP_VALUES
                         .Where(x => x.VALUE == model.TaxGroup && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.TaxGroup)
                         .Select(x => (int?)x.LOOKUPID)
                         .FirstOrDefault();
                    MapAndPersistMobilityTaxItems(entity, model.MobilityTaxItems);
                }

                var awardTranslator = new AwardEnumTranslator();
                var planTranslator = new PlanEnumTranslator();
                var accountingTranslator = new AccountingEnumTranslator();
                var stockOptionPlanIdChanged = entity.STOCKOPTIONPLANID != model.PlanId;
                var awardDateChanged = entity.GRANTDATE != model.GrantDate.Date;

                entity.STOCKOPTIONPLANID = model.PlanId;
                entity.OPTIONTYPECODE = awardTranslator.TranslateAwardType(model.AwardType, "BS__EMS_OPTION_GRANT");
                entity.COMPANYID = companyId;
                entity.EQUITYHOLDERID = model.EquityHolder.Id;
                if (model.VestingScheduleId > 0)
                {
                    entity.VESTINGSCHEDULEID = model.VestingScheduleId;
                }
                else
                {
                    entity.VESTINGSCHEDULEID = null;
                    // we null this first for creation because these get created via trigger
                }
                entity.VESTINGTEMPLATEID = model.VestingTemplateId;
                if (model.TransferData != null && createNew && entity.VESTINGTEMPLATEID == 0)
                {
                    var vestingTemplate = GetVestingTemplates(companyId).FirstOrDefault();
                    if (vestingTemplate != null)
                        entity.VESTINGTEMPLATEID = vestingTemplate.Id;
                }
                entity.GRANTNUMBER = model.AwardNumber;
                entity.GRANTDATE = model.GrantDate.Date;
                entity.CREATEDATE = model.AccountingCreateDate.Date;
                entity.VESTINGSTARTDATE = model.VestingStartDate.Date;
                entity.VESTINGSTOPDATE = model.VestingStopDate;
                entity.SHARESGRANTED = model.SharesGranted;

                if (model.AwardType == AwardType.ISO)
                {
                    var marketPrice = GetMarketPrice(model.PlanId, model.GrantDate);
                    if (createNew)
                    {
                        model.GrantPrice = GetIsoGrantPrice(model.EquityHolder, model.GrantPrice, marketPrice);
                    }
                    else
                    {
                        var equityHolder = _equityHolderRepository.FindById(model.EquityHolder.Id, companyId,
                            model.GrantDate);
                        if (equityHolder != null && equityHolder.EquityHolderCompanyInfo.IsOver10PercentOwner)
                        {
                            var grantPrice = GetIsoGrantPrice(equityHolder, model.GrantPrice, marketPrice);
                            model.GrantPrice = model.GrantPrice <= grantPrice ? grantPrice : model.GrantPrice;
                        }
                    }
                }

                entity.GRANTPRICE = model.GrantPrice;

                if (model.AwardType != AwardType.CSAR && model.AwardType != AwardType.SSAR && _featureRepository.IsMulticurrencyEnabled(companyId))
                {
                    entity.GRANTPRICEINPUT = model.GrantPriceInput?.Value;
                    entity.GRANTPRICEINPUTCURRENCY = model.GrantPriceInput?.Currency;
                    entity.EXCHANGERATE = model.GrantPriceInput?.ExchangeRate;
                }

                if (createNew) entity.MARKETPRICEATAWARD = null;
                entity.PRICINGTERM = 0;
                if (!createNew) entity.EXPIRATIONDATE = model.OptionExpirationDate.Date;
                entity.PRICINGTERM = null; // appears to be a dead field in the database

                // WI#27492 - Inactive is not a DB status.. only used from UI.  We don't want to persist it so leave the current status in-tact
                if (model.GrantStatus != GrantStatus.Inactive)
                {
                    entity.STATUS = awardTranslator.TranslateGrantStatus(model.GrantStatus);
                }

                entity.ALLOWEARLYEXERCISE = model.PlanProvisionOverride.AllowEarlyExercise ? "Y" : "N";
                entity.REQUIREEXERCISEAPPROVAL = model.PlanProvisionOverride.RequireExerciseApproval ? "Y" : "N";
                entity.ACCOUNTINGMETHODCODE =
                    awardTranslator.TranslateAccountingMethodWhenEmployee(model.EmployeeAwardAccountingMethod);
                entity.GRANTCOMMENT = model.AwardComment;
                entity.ACCELERATEVESTOVERRIDE = model.PlanProvisionOverride.AccelerateVesting ? "Y" : "N";
                entity.ACCELERATEVESTADDITIONALYEARS = model.PlanProvisionOverride.AccelerateCalendarYears;
                entity.RETELIGIBILITYDATE = model.RetirementEligibilityDate?.Date;
                entity.RULEUID = model.RetirementEligibilityDate?.Date != null && model.RuleUid != 0 ? model.RuleUid : null;
                entity.GRANTACTIONSETUPCODE = planTranslator.TranslateGrantActionSetup(model.GrantActionSetup);
                entity.GRANTPACKAGECODEID =
                    context.BS__LOOKUP_VALUES.Where(x => x.VALUE == model.GrantPackageCode && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode)
                        .Select(x => x.LOOKUPID)
                        .FirstOrDefault();
                var grantActionStatusCode = awardTranslator.TranslateGrantActionStatus(model.GrantActionStatus);
                if (grantActionStatusCode != entity.GRANTACTIONSTATUSCODE)
                {
                    entity.GRANTACTIONSTATUSCODE = grantActionStatusCode;
                    if (!createNew)
                    {
                        entity.GRANTACTIONCHANGEUSERID = userId;
                        entity.GRANTACTIONCHANGEDATETIME = DateTime.Now;
                    }
                }
                entity.SPECIALINSTRUCTIONSCODE = awardTranslator.TranslateSpecialInstructions(model.SpecialInstructions);
                if (model.TransferData == null)
                    entity.ORIGINALSHARESGRANTED = entity.ISO422ID == null ? model.SharesGranted : model.OriginalSharesGranted;
                else
                    entity.ORIGINALSHARESGRANTED = 0;
                entity.ORIGINALGRANTPRICE = model.GrantPrice;
                entity.RETURNEXERCISESTOBROKERFLAG = model.ShowReturnExerciseToBroker ? (model.ReturnExerciseToBroker ? "Y" : "N") : "N";
                entity.EXPENSINGSTARTDATEFLAG = planTranslator.TranslateExpenseStartType(model.ExpenseStartType);
                entity.GRANTACTIONACCEPTBYDATE = model.GrantActionDate?.Date;
                if (createNew) entity.SHOWPENDINGONPARTICIPANTPORTAL = "N";
                entity.LASTMODUSERID = userId;
                entity.LASTMODEMPSALESREPID = userId;
                entity.LASTMODCOMPANYFIRMID = 0;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.FORFEITUREMETHOD = accountingTranslator.TranslateForfeitureMethod(model.ForfeitureMethod) == "Y" ? "" : accountingTranslator.TranslateForfeitureMethod(model.ForfeitureMethod);
                entity.CUSTOMEXPENSINGDATEFLAG = model.UseCustomExpensingDate ? "Y" : "N";
                entity.DONOTEXPENSE = model.DoNotExpense ? "Y" : "N";
                entity.STRAIGHTLINEMETHOD = model.StraightLineExpensingMethod;
                entity.POSTADOPTEXPALLOC = model.ExpenseAllocation;
                entity.ISTRANSFEREDGRANT = model.TransferData != null ? "Y" : "N";

                // ISO specific
                string taxNQSOFlag = "N";
                if (model.AwardType == AwardType.ISO)
                {
                    taxNQSOFlag = ((ISO)model).TaxAsNQSO ? "Y" : "N";
                }
                entity.ISOEXERCISETAXEDASNQSOFLAG = taxNQSOFlag;

                // PNQ specific
                if (model.AwardType == AwardType.PNQ)
                {
                    entity.PERFTREATMENTTYPEID = awardTranslator.TranslatePerformanceTreatmentType(
                        ((IPerformanceAward)model).PerformanceTreatmentType);
                }

                var perfAward = model as IPerformanceAward;
                if (perfAward != null)
                {
                    entity.PERFSCHEDULEID = perfAward.PerformanceScheduleId;
                }

                // persist what we have so far to get an id
                result.RecordsChanged += context.SaveChanges();
                result.CreatedIds.Add(entity.GRANTID.ToInt());
                model.Id = result.CreatedIds.First();

                // update termination configs
                var termConfigs = FilterTerminationConfigs(companyId, model.PlanProvisionOverride.TerminationOverrides);
                UpdateTerminationActions(entity, termConfigs);
                UpdateTerminationExerciseExpiration(entity, termConfigs);
                if (model.TransferData != null)
                {
                    model.TransferData.OptionId = model.Id;
                }
                bool retirementEligibilityRuleEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnableRetirementEligibilityRule, companyId).Enabled;
                if (retirementEligibilityRuleEnabled)
                {
                    var recaldate = _companyPlanRuleRepository.GetCalculatedGrantREDate(model.PlanId, model.Id, false, false);
                    bool isReblank = false;

                    if ((stockOptionPlanIdChanged || awardDateChanged) && (model.RuleUid.HasValue || model.RetirementEligibilityDate == null)) //RE RE-Calculate if any of these is changed 
                    {
                        if (recaldate != null)
                        {
                            entity.RETELIGIBILITYDATE = recaldate.Item1;
                            entity.RULEUID = recaldate.Item2;
                            entity.RULEUIDLASTMODDATETIME = DateTime.Now;
                        }
                        else
                        {
                            isReblank = true;
                        }
                    }
                    if (entity.RETELIGIBILITYDATE != null && entity.RULEUID != null)
                    {
                        if (recaldate == null || (recaldate != null && entity.RETELIGIBILITYDATE.Value.Date != recaldate.Item1.Value.Date && entity.RULEUID != recaldate.Item2))
                        {
                            isReblank = true;
                        }
                    }
                    if (isReblank)
                    {
                        entity.RETELIGIBILITYDATE = null;
                        entity.RULEUID = null;
                        result.Warnings.Add("Retirement Eligibility Date is blank.");
                    }
                    entity.RULEUID = entity.RULEUID == 0 ? null : entity.RULEUID;
                }

                // save award labels
                var existingLabels =
                    context.EMS_AWARD_LABELS.Where(x => x.GRANTORAWARDID == entity.GRANTID && x.AWARDTYPE == "O");
                context.EMS_AWARD_LABELS.RemoveRange(existingLabels);
                foreach (var label in model.AwardLabels)
                {
                    var newLabel = new EMS_AWARD_LABEL();
                    newLabel.AWARDTYPE = "O";
                    newLabel.GRANTORAWARDID = entity.GRANTID;
                    newLabel.LASTMODDATETIME = DateTime.Now;
                    newLabel.LASTMODUSERID = userId;
                    newLabel.LOOKUPID =
                        context.BS__LOOKUP_VALUES.Where(x => x.VALUE == label && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.AwardLabel)
                            .Select(x => x.LOOKUPID)
                            .FirstOrDefault();
                    context.EMS_AWARD_LABELS.Add(newLabel);
                }

                if (!createNew)
                {
                    result = (SaveResult)_grantAttributeMappingRepository.UpdateGrantAttributeMapping(model, userId, companyId);
                    if (result != null && !result.Successful)
                    {
                        trans.Rollback();
                        return result;
                    }
                }
                else if (createNew && model.TransferData != null)
                {
                    var inheritGrantAttrfromParentGrantResult = new SaveResult();
                    inheritGrantAttrfromParentGrantResult = (SaveResult)_grantAttributeMappingRepository.UpdateGrantAttributeMapping(model, userId, companyId);
                    if (inheritGrantAttrfromParentGrantResult != null && !inheritGrantAttrfromParentGrantResult.Successful)
                    {
                        trans.Rollback();
                        result.Warnings.Add(model.TransferData?.TransactionId.ToString());
                        return inheritGrantAttrfromParentGrantResult;
                    }
                }
                // save overrides
                if (!createNew || (createNew && model.TransferData != null))
                {
                    try
                    {
                        #region override deletes

                        //get fair value overrides for delete
                        var existingFairValueOverrideIds = GetOptionFairValueOverrideIdsForDelete(model.Id,
                            model.FairValueOverrides.Where(a => a.Id > 0).Select(a => (decimal)a.Id).ToList());
                        //deleting - fair value overrides
                        foreach (var id in existingFairValueOverrideIds)
                        {
                            DeleteOptionFairValueOverride(id, companyId);
                        }

                        //delete - expense override
                        var existingOpEx = GetOptionExpenseOverrides(model.Id);
                        foreach (var ovr in existingOpEx)
                        {
                            DeleteOptionExpenseOverride(model.Id, ovr.AsOfDate?.Date, companyId);
                        }

                        //get forfeiture rate overrides for delete
                        var existingForfeitureOverrideIds = GetForfeitureOverrideIdsForDelete(companyId, model.Id,
                            model.ForfeitureRateOverrides.Where(a => a.Id > 0).Select(a => (decimal)a.Id).ToList());
                        foreach (var id in existingForfeitureOverrideIds)
                        {
                            DeleteOptionForfeitureOverride(id, companyId);
                        }

                        //delete existing service period override ids
                        var existingServicePeriodOverrideIds = GetOptionServicePeriodOverrideIdsForDelete(model.Id,
                            model.ServicePeriodOverrides.Where(a => a.Id > 0).Select(a => (decimal)a.Id).ToList());
                        foreach (var id in existingServicePeriodOverrideIds)
                        {
                            DeleteOptionServicePeriodOverride(id, companyId);
                        }

                        context.SaveChanges();

                        #endregion override deletes

                        #region override updates

                        //add - fair value overrides
                        foreach (var fvo in model.FairValueOverrides)
                        {
                            UpdateOptionFairValueOverride(companyId, userId, model.Id, fvo);
                        }

                        //add expense override
                        foreach (var eo in model.ExpenseOverrides)
                        {
                            UpdateOptionExpenseOverride(companyId, userId, model.Id, eo);
                        }

                        //adding - forfeiture rate overrides 
                        foreach (var fro in model.ForfeitureRateOverrides)
                        {
                            UpdateOptionForfeitureOverride(companyId, userId, model.Id, fro);
                        }

                        //add service period overrides
                        foreach (var spo in model.ServicePeriodOverrides)
                        {
                            UpdateOptionServicePeriodOverride(companyId, userId, model.Id, spo, createNew && model.TransferData != null);
                        }

                        #endregion override updates

                        #region Ems Custom Expensing Dates
                        //get custom expensing dates for delete
                        var existingEmsCustomExpensingDatesIds = GetCustomExpensingDatesIdsForDeleteOption(model.Id,
                            model.CustomExpensingDates.Where(a => a.CedId > 0).Select(a => (decimal)a.CedId).ToList());
                        //deleting - custom expensing dates
                        foreach (var id in existingEmsCustomExpensingDatesIds)
                        {
                            DeleteCustomExpensingDates(id, companyId);
                        }
                        //add - custom expensing dates
                        foreach (var ced in model.CustomExpensingDates.Where(c => c.CedId == 0))
                        {
                            CreateCustomExpensingDatesOption(companyId, model.Id, ced);
                        }
                        #endregion Ems Custom Expensing Dates


                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        Log.Error(ex, "Unable to save new award");
                        result.Errors.Add("Error creating overrides");
                        result.Warnings.Add(model.TransferData?.TransactionId.ToString());
                        return result;
                    }
                    UpdateGrantCodes(model, userId, companyId);
                }

                // cancel/replace grant specific. Link the modified grant
                if (model.GrantIdModified > 0)
                {
                    LinkModifiedStockOption(model.GrantIdModified, model.GrantTypeModified, model.Id, model.GrantDate);
                }

                //Update next grant number 
                decimal number;
                if (decimal.TryParse(model.AwardNumber, out number))
                {
                    var gnnEntity = context.BS__EMS_OPTION_GRANT_NEXT_NUMS.First(x => x.STOCKOPTIONPLANID == model.PlanId && x.OPTIONTYPECODE == "Plan");
                    if (number >= gnnEntity.NEXTNUMBER)
                        gnnEntity.NEXTNUMBER = number + 1;
                }

                try
                {
                    if (createNew && model.TransferData != null)
                    {
                        decimal? cancellationTransactionId;
                        var validateCancelResult = model.TransferData.Cancellation.Validate();
                        if (validateCancelResult.IsValid)
                        {
                            var cancelRes = CancelOption(companyId, model.TransferData.ParentOptionId.ToInt(), userId, model.TransferData.Cancellation, out cancellationTransactionId);
                            model.TransferData.CancellationTranNumber = cancellationTransactionId;
                        }
                        else
                        {
                            trans.Rollback();
                            Log.Error("Unable to cancel new award");
                            result.Errors.Add("Unable to cancel new award");
                            result.Warnings.Add(model.TransferData.TransactionId.ToString());
                            return result;
                        }
                        ActivatePendingGrant(model.Id, userId, companyId);
                        CreateTransferRelation(model.TransferData, companyId);
                    }

                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    Log.Error(ex, "Failed to save award: {@Award}", new { model.Id, model.AwardType, model.AwardNumber, EquityHolderId = model.EquityHolder.Id });
                    result.Errors.Add("Database error during save operation.");
#if DEBUG
                    result.Errors.Add(ex.Message);
#endif
                    result.Warnings.Add(model.TransferData?.TransactionId.ToString());
                    return result;
                }

            }

            return result;
        }

        [Trace]
        private void UpdateTerminationExerciseExpiration(BS__EMS_OPTION_GRANT entity, List<TerminationConfiguration> termConfigs)
        {
            foreach (var termConfig in termConfigs)
            {
                if (Enum.IsDefined(typeof(TerminationType), termConfig.TerminationTypeId))
                {
                    UpdateLegacyExerciseExpiration(entity, termConfig);
                }
                else
                {
                    UpdateExerciseExpiration(entity, termConfig);
                }
            }
        }

        [Trace]
        private void UpdateExerciseExpiration(BS__EMS_OPTION_GRANT entity, TerminationConfiguration termConfig)
        {
            var provisionEntity = entity.EMS_OPTION_TERM_PROVISION
                .FirstOrDefault(x => x.TERMINATIONTYPELOOKUPID == termConfig.TerminationTypeId);

            if (provisionEntity == null)
            {
                provisionEntity = new EMS_OPTION_TERM_PROVISION()
                {
                    GRANTID = entity.GRANTID,
                    TERMINATIONTYPELOOKUPID = termConfig.TerminationTypeId,
                };
                entity.EMS_OPTION_TERM_PROVISION.Add(provisionEntity);
            }

            provisionEntity.TERMEXPDAYS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Days ? termConfig.TerminationExercisePeriodUnits : 0;
            provisionEntity.TERMEXPMOS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Months ? termConfig.TerminationExercisePeriodUnits : 0;
        }

        [Trace]
        private void UpdateLegacyExerciseExpiration(BS__EMS_OPTION_GRANT entity, TerminationConfiguration termConfig)
        {
            switch (termConfig.TerminationTypeId)
            {
                case (int)TerminationType.ForCause:
                    entity.TERMCAUSEEXPDAYS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Days ? termConfig.TerminationExercisePeriodUnits : 0;
                    entity.TERMCAUSEEXPMOS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Months ? termConfig.TerminationExercisePeriodUnits : 0;
                    break;
                case (int)TerminationType.Voluntary:
                    entity.TERMVOLUNTARYEXPDAYS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Days ? termConfig.TerminationExercisePeriodUnits : 0;
                    entity.TERMVOLUNTARYEXPMOS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Months ? termConfig.TerminationExercisePeriodUnits : 0;
                    break;
                case (int)TerminationType.Involuntary:
                    entity.TERMINVOLUNTARYEXPDAYS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Days ? termConfig.TerminationExercisePeriodUnits : 0;
                    entity.TERMINVOLUNTARYEXPMOS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Months ? termConfig.TerminationExercisePeriodUnits : 0;
                    break;
                case (int)TerminationType.Death:
                    entity.TERMDEATHEXPDAYS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Days ? termConfig.TerminationExercisePeriodUnits : 0;
                    entity.TERMDEATHEXPMOS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Months ? termConfig.TerminationExercisePeriodUnits : 0;
                    break;
                case (int)TerminationType.Disability:
                    entity.TERMDISABILITYEXPDAYS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Days ? termConfig.TerminationExercisePeriodUnits : 0;
                    entity.TERMDISABILITYEXPMOS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Months ? termConfig.TerminationExercisePeriodUnits : 0;
                    break;
                case (int)TerminationType.Retirement:
                    entity.TERMRETIREMENTEXPDAYS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Days ? termConfig.TerminationExercisePeriodUnits : 0;
                    entity.TERMRETIREMENTEXPMOS = termConfig.TerminationExercisePeriod == TerminationExercisePeriod.Months ? termConfig.TerminationExercisePeriodUnits : 0;
                    break;
                default:
                    break;
            }
        }

        [Trace]
        private DateTime GetGrantExpirationDate(DateTime grantDate, AwardType awardType, int planId)
        {
            var baseDate = grantDate.Date;
            var awardTrans = new AwardEnumTranslator();
            var awardCode = awardTrans.TranslateAwardType(awardType, "BS__EMS_STK_OPT_PLAN_PROVISION");
            var provision =
                context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Where(
                    x => x.OPTIONTYPECODE == awardCode && x.STOCKOPTIONPLANID == planId).Select(x => new
                    {
                        Years = x.EXPIRATIONYEARS,
                        Months = x.EXPIRATIONMONTHS,
                        Days = x.EXPIRATIONDAYS
                    }).FirstOrDefault();
            if (provision == null) return baseDate;
            baseDate = baseDate.AddYears(provision.Years.ToInt());
            baseDate = baseDate.AddMonths(provision.Months.ToInt());
            baseDate = baseDate.AddDays(provision.Days.ToInt());
            return baseDate;
        }

        [Trace]
        private ISaveResult PersistRestrictedAward(IRestrictedAward model, int companyId, int userId, bool createNew)
        {
            var piuReq100PctVesting = "N";
            if (model.TransferData != null && createNew)
            {
                var grantAttributes = _grantAttributeMappingRepository.GetAllAwardGrantAttributeLabels(model.CompanyId.ToInt(), model.TransferData.ParentAwardId.ToInt());
                model.GrantAttributes = grantAttributes.Where(item => item.Value != null).ToList();
                var perfScheduleId = 0;

                List<AwardType> performanceAwardTypes = new List<AwardType> { AwardType.PIU, AwardType.PSUM, AwardType.PSUB, AwardType.CPSUM, AwardType.CPSUB, AwardType.PSSM, AwardType.PSSB };
                if (performanceAwardTypes.Contains(model.AwardType) && model is PerformanceRestrictedAward && ((PerformanceRestrictedAward)model).PerformanceScheduleId > 0)
                {
                    perfScheduleId = ((PerformanceRestrictedAward)model).PerformanceScheduleId;
                }

                var award = perfScheduleId > 0 ? GetPerformanceAward(companyId, model.TransferData.ParentAwardId.ToInt()) : GetRestrictedAward(companyId, model.TransferData.ParentAwardId.ToInt());

                if (model.AwardType == AwardType.PIU)
                    piuReq100PctVesting = model is PerformanceRestrictedAward ? ((PerformanceProfitInterest)award).PiuReq100PctVesting ? "Y" : "N" : ((ProfitInterest)award).PiuReq100PctVesting ? "Y" : "N";

                UpdateAwardOverrides(award, model);
            }
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                var awardTranslator = new AwardEnumTranslator();
                var planTranslator = new PlanEnumTranslator();
                var transTranslator = new TransactionEnumTranslator();
                var accountingTranslator = new AccountingEnumTranslator();

                var awardCode = awardTranslator.TranslateAwardType(model.AwardType, "EMS_RS_AWARD");

                var hasRulesMappedToSelectedPlan = true;
                EMS_RS_AWARD entity;
                if (createNew)
                {
                    var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_RS_AWARD.NEXTVAL FROM DUAL").First().ToInt();

                    // Query used to determine if the equity holder associated with this grant has mobility
                    // taxation enabled or not and what tax group they have set as their default (if any).
                    // Also used to combine other queries into a single query
                    var query = context.EMS_EQUITYHOLDERS
                        .AsNoTracking()
                        .Where(e => e.EQUITYHOLDERID == model.EquityHolder.Id)
                        .Select(e => new
                        {
                            EquityHolderMobilityTaxEnabled = e.EMS_EQUITYHOLDER_DATA
                                .Where(ed => ed.ASOFDATE <= DateTime.Now)
                                .OrderByDescending(ed => ed.ASOFDATE)
                                .Select(ed => ed.FLAGTAXMOBILITYGROUP)
                                .FirstOrDefault(),
                            EquityHolderTaxGroupLookupId = e.TAXGROUPLOOKUPID == 0 ? null : e.TAXGROUPLOOKUPID,
                            HasRulesMappedToSelectedPlan = context.BS__EMS_PLAN_COMPANY_RULE
                                .Any(a => a.STOCKOPTIONPLANID == model.PlanId),
                            PlanOverride = context.BS__EMS_STOCK_OPTION_PLANS
                                .FirstOrDefault(x => (int)x.STOCKOPTIONPLANID == model.PlanId)
                        })
                        .Single();

                    entity = new EMS_RS_AWARD();
                    entity.RSAWARDID = key;
                    entity.PERFTREATMENTTYPEID = 0;
                    entity.SYSENTRYDATE = DateTime.Now;
                    entity.PERFAWARDTYPEID = 0;
                    entity.ORIGINALMARKETPRICEATAWARD = model.MarketPriceAtAward;
                    entity.ORIGINALSHARESAWARDED = model.TransferData != null ? 0 : model.SharesGranted;
                    entity.ORIGINALRSTYPECODE = awardCode;
                    entity.CURRENTTAXELECTION = "C"; // default to cash. can be changed in participant portal.
                    entity.PAYTAXESWITHPROCEEDS = "N"; // default. updated elsewhere
                    entity.PARTICIPATEINEARNINGS = query.PlanOverride != null ? query.PlanOverride.PARTICIPATEINEARNINGS : "N";
                    entity.PIUVESTINGTYPE = "U"; //default in DB. updated elsewhere in the function
                    entity.PIUREQ100PCTVESTING = piuReq100PctVesting; //default in DB. updated elsewhere in the function

                    // Mobility settings defaulted to associated equityholder's settings
                    entity.MOBILITYENABLED = query.EquityHolderMobilityTaxEnabled;
                    entity.MOBILITYSETTING = 1;
                    entity.TAXGROUPLOOKUPID = query.EquityHolderTaxGroupLookupId;

                    context.EMS_RS_AWARDS.Add(entity);
                    hasRulesMappedToSelectedPlan = query.HasRulesMappedToSelectedPlan;
                }
                else
                {
                    bool isDuplicateAwardNumber = context.EMS_RS_AWARDS
                        .Include(company => company.BS__EMS_COMPANY.COMPLEVELGRANTNUMGENFLAG)
                        .Any(rsa => rsa.COMPANYID == companyId
                        && rsa.BS__EMS_COMPANY.COMPLEVELGRANTNUMGENFLAG == "Y"
                        && rsa.AWARDNUMBER == model.AwardNumber
                        && rsa.RSAWARDID != model.Id);

                    bool IsGrantExists = context.BS__EMS_OPTION_GRANTS
                        .Include(company => company.BS__EMS_COMPANY.COMPLEVELGRANTNUMGENFLAG)
                        .Any(grant => grant.COMPANYID == companyId
                        && grant.BS__EMS_COMPANY.COMPLEVELGRANTNUMGENFLAG == "Y"
                        && grant.GRANTNUMBER == model.AwardNumber);

                    entity = context.EMS_RS_AWARDS
                        .FirstOrDefault(x => x.RSAWARDID == model.Id && x.COMPANYID == companyId);

                    if (entity == null)
                    {
                        result.Errors.Add("Cannot locate award");
                        return result;
                    }
                    else if (isDuplicateAwardNumber || IsGrantExists)
                    {
                        result.Errors.Add("Award Number already exists.");
                        return result;
                    }
                    entity.PARTICIPATEINEARNINGS = model.PlanProvisionOverride.ParticipateInEarnings ? "Y" : "N";

                    // Mobility settings for existing entities
                    entity.MOBILITYENABLED = model.MobilityEnabled ? "Y" : "N";
                    entity.MOBILITYSETTING = model.MobilitySetting;
                    // Map TaxGroup to TAXGROUPLOOKUPID
                    entity.TAXGROUPLOOKUPID = context.BS__LOOKUP_VALUES
                        .AsNoTracking()
                        .Where(x => x.VALUE == model.TaxGroup && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.TaxGroup)
                        .Select(x => (int?)x.LOOKUPID)
                        .FirstOrDefault();
                    MapAndPersistMobilityTaxItems(entity, model.MobilityTaxItems);
                }

                var taxationRetirementEligibleChanged = entity.TAXATIONRETIREMENTELIGIBLE != (model.TaxationRetirementEligible ? "Y" : "N");
                var stockOptionPlanIdChanged = entity.STOCKOPTIONPLANID != model.PlanId;
                var awardDateChanged = entity.AWARDDATE != model.GrantDate.Date;

                if (model.VestingScheduleId > 0)
                {
                    entity.VESTINGSCHEDULEID = model.VestingScheduleId;
                }
                else
                {
                    entity.VESTINGSCHEDULEID = null;
                    // we null this first for creation because these get created via trigger
                }
                entity.ACCELERATEVESTADDITIONALYEARS = model.PlanProvisionOverride.AccelerateCalendarYears;
                entity.ACCELERATEVESTOVERRIDE = model.PlanProvisionOverride.AccelerateVesting ? "Y" : "N";
                entity.ACCOUNTINGMETHODCODE =
                    awardTranslator.TranslateAccountingMethodWhenEmployee(model.EmployeeAwardAccountingMethod);
                //entity.ACKNOWLEDGEMENTDATE = model; // not updated in vb code
                entity.AWARDCOMMENT = model.AwardComment;
                entity.AWARDDATE = model.GrantDate.Date;
                entity.AWARDNUMBER = model.AwardNumber;
                //entity.CANCELLATIONDATE = model; // not updated in vb code
                //entity.CANCELLEDAWARDFV = model;// not updated in vb code
                //entity.CANCELLEDAWARDID = model;// not updated in vb code
                //entity.CANCELLEDAWARDTYPE = model;// not updated in vb code
                //entity.CASHTOWARDSFORFEITURES = model; // not updated in vb code
                entity.COMPANYID = companyId;
                entity.CREATEDATE = model.AccountingCreateDate.Date;
                //entity.DELETEDATE = null; // not updated in vb code                
                entity.ELECTION83BFILINGDATE = model.FilingDate83b;
                entity.EQUITYHOLDERID = model.EquityHolder.Id;
                entity.EXPENSINGSTARTDATEFLAG = planTranslator.TranslateExpenseStartType(model.ExpenseStartType);
                //entity.FAIRVALUEATMOD = model; // not updated in vb code
                //entity.FORFEITURERATE = model; // always null
                entity.GRANTACTIONACCEPTBYDATE = model.GrantActionDate?.Date;
                entity.AWARDEXPIRATIONDATE = model.AwardExpirationDate?.Date;
                var grantActionStatusCode = awardTranslator.TranslateGrantActionStatus(model.GrantActionStatus);
                if (grantActionStatusCode != entity.GRANTACTIONSTATUSCODE)
                {
                    entity.GRANTACTIONSTATUSCODE = grantActionStatusCode;
                    if (!createNew)
                    {
                        entity.GRANTACTIONCHANGEUSERID = userId;
                        entity.GRANTACTIONCHANGEDATETIME = DateTime.Now;
                    }
                }
                entity.GRANTACTIONSETUPCODE = planTranslator.TranslateGrantActionSetup(model.GrantActionSetup);
                entity.GRANTACTIONSTATUSCODE = awardTranslator.TranslateGrantActionStatus(model.GrantActionStatus);
                //entity.GRANTLIFEMODEL = model; // not updated in vb code
                entity.GRANTPACKAGECODEID =
                    context.BS__LOOKUP_VALUES.Where(x => x.VALUE == model.GrantPackageCode && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode)
                        .Select(x => x.LOOKUPID)
                        .FirstOrDefault();
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.MARKETPRICEATAWARD = model.MarketPriceAtAward;
                //entity.MATERIALMODIFICATIONDATE = model; // not updated in vb code
                entity.PERCENTTODEFER = model.PercentToDefer;
                //entity.POSTADOPTEXPALLOC = model; // not updated in vb code
                entity.REGRANTAWARDID = model.LinkedReGrantId;
                //entity.REGRANTAWARDTYPE = model; // not modified in the create process
                entity.RELEASEATTERMINATIONFLAG = model.ReleaseAtTermination ? "Y" : "N";

                // see rs_award_detail.aspx.vb line 933 for this release date logic. it's weird.
                entity.RELEASEDATE = model.ReleaseDateAfterDeferral;

                entity.RESTRICTEDSTOCKTYPECODE = awardCode;

                entity.ROUNDINGRULETODEFER = planTranslator.TranslateRoundingRule(model.DeferralRoundingRule,
                    "EMS_RS_AWARD");
                entity.SELLSHARESUPONVESTING = "N"; // not updated in vb code. using default value.
                entity.SHARESORUNITSISSUED = model.SharesGranted;
                //entity.SHARESOUTSTANDINGATMOD = model; // not updated in vb code
                if (createNew) entity.SHOWPENDINGONPARTICIPANTPORTAL = "N";
                // not updated by RS stuff. this is OGC related. using default value.
                entity.SPECIALINSTRUCTIONSCODE = awardTranslator.TranslateSpecialInstructions(model.SpecialInstructions);

                // WI#27492 - Inactive is not a DB status.. only used from UI.  We don't want to persist it so leave the current status in-tact
                if (model.GrantStatus != GrantStatus.Inactive)
                {
                    entity.STATUS = awardTranslator.TranslateAwardStatus(model.GrantStatus);
                }

                entity.CUSTOMEXPENSINGDATEFLAG = model.UseCustomExpensingDate ? "Y" : "N";
                entity.DONOTEXPENSE = model.DoNotExpense ? "Y" : "N";
                entity.STOCKOPTIONPLANID = model.PlanId;
                //entity.STRAIGHTLINEMETHOD = null; // not set in VB code for award creation
                entity.SUSPENDEFFECTDATE = model.SuspenseEffectiveDate?.Date;
                entity.SUSPENDRELEASEDATE = model.SuspenseReleaseDate?.Date;
                entity.SUSPENDVESTPROCESS = awardTranslator.TranslateAwardSuspensionType(model.AwardSuspensionType);
                entity.TAKE83BELECTION = model.Opted83bElection ? "Y" : "N";
                entity.DONOTEXPENSE = model.DoNotExpense ? "Y" : "N";
                //entity.VARIABLEOPTIONSCHEDID = null; // not set in VB code for award creation
                entity.VESTINGSTARTDATE = model.VestingStartDate.Date;
                entity.VESTINGSTOPDATE = model.VestingStopDate?.Date;
                entity.VESTINGTEMPLATEID = model.VestingTemplateId;
                if (model.TransferData != null && createNew && entity.VESTINGTEMPLATEID == 0)
                {
                    var vestingTemplate = GetVestingTemplates(companyId).FirstOrDefault();
                    if (vestingTemplate != null)
                        entity.VESTINGTEMPLATEID = vestingTemplate.Id;
                }
                //entity.WITHHOLDSHARESFORTAXESFLAG = null; // not set in VB code for award creation
                entity.TAXATIONRETIREMENTELIGIBLE = model.TaxationRetirementEligible && hasRulesMappedToSelectedPlan ? "Y" : "N";
                entity.RETELIGIBILITYDATE = model.RetirementEligibilityDate?.Date;
                entity.RULEUID = model.RetirementEligibilityDate?.Date != null && model.RuleUid != 0 ? model.RuleUid : null;
                entity.TAXATIONREDATE = model.TaxationRetirementEligible ? model.TaxationREDate?.Date : null;
                entity.TAXATIONRULEUID = model.TaxationREDate?.Date != null && model.TaxationRuleUid != 0 ? model.TaxationRuleUid : null;

                entity.FORFEITUREMETHOD = accountingTranslator.TranslateForfeitureMethod(model.ForfeitureMethod) == "Y" ? "" : accountingTranslator.TranslateForfeitureMethod(model.ForfeitureMethod);
                entity.STRAIGHTLINEMETHOD = model.StraightLineExpensingMethod;
                entity.POSTADOPTEXPALLOC = model.ExpenseAllocation;
                entity.ISTRANSFEREDGRANT = model.TransferData != null ? "Y" : "N";

                // performance specific
                if (model is IPerformanceRestrictedAward performanceModel && model.AwardType.IsPerformance(true))
                {

                    if (createNew)
                    {
                        entity.MINIMUMPOSSIBLEMULTIPLIER = performanceModel.MinimumPerformanceFactor.GetValueOrDefault();
                        entity.MAXIMUMPOSSIBLEMULTIPLIER = performanceModel.MaximumPerformanceFactor.GetValueOrDefault();
                    }

                    entity.PERFAWARDTYPEID = 2; // for both banking and multiplier the award type is equal to 2
                    entity.PERFTREATMENTTYPEID =
                        awardTranslator.TranslatePerformanceTreatmentType(performanceModel.PerformanceTreatmentType);

                    entity.PERFSCHEDULEID = performanceModel.PerformanceScheduleId;
                    var perfScheduleEntity =
                        context.EMS_PERF_SCHEDULES.FirstOrDefault(x => x.PERFSCHEDULEID == entity.PERFSCHEDULEID);

                    if (performanceModel.AwardType.IsBankingModel(performanceModel.PerformanceAwardType))
                    {
                        entity.MINIMUMPOSSIBLEMULTIPLIER = 0;
                        entity.MAXIMUMPOSSIBLEMULTIPLIER = 100;

                        if (perfScheduleEntity != null) perfScheduleEntity.AUTOGENERATED = "N";
                    }
                    else
                    {
                        if (perfScheduleEntity != null) perfScheduleEntity.AUTOGENERATED = "Y";
                    }
                }

                // able to set a purchase price?
                var purchaseable = model as IPurchaseable;
                if (purchaseable != null)
                {
                    entity.PURCHASEPRICE = purchaseable.PurchasePrice;
                }

                // deu handling
                if (model.AwardType.SupportsDEU())
                {
                    if (createNew)
                    {
                        var divEquiv = context.EMS_PLAN_DIV_EQUIV
                            .Where(a => a.STOCKOPTIONPLANID == model.PlanId && a.RESTRICTEDSTOCKTYPECODE == awardCode)
                            .Select(a => a.DIVEQUIV).FirstOrDefault();

                        entity.DIVEQUIV = string.IsNullOrEmpty(divEquiv) ? "N" : divEquiv;
                    }
                    else
                    {
                        entity.DIVEQUIV =
                            awardTranslator.TranslateDividendEquivalentType(((ISupportsDEU)model).DividendEquivalentType);
                    }
                }
                else
                {
                    entity.DIVEQUIV = "N"; // default to N/A
                }

                // persist what we have so far to get an id
                result.RecordsChanged += context.SaveChanges();
                result.CreatedIds.Add(entity.RSAWARDID.ToInt());
                model.Id = result.CreatedIds.First();

                // update termination configs. 
                var termConfigs = FilterTerminationConfigs(companyId, model.PlanProvisionOverride.TerminationOverrides);
                UpdateTerminationActions(entity, termConfigs);
                if (model.TransferData != null)
                {
                    model.TransferData.AwardId = model.Id;
                }
                bool retirementEligibilityRuleEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnableRetirementEligibilityRule, companyId).Enabled;
                if (retirementEligibilityRuleEnabled)
                {
                    var recaldate = _companyPlanRuleRepository.GetCalculatedGrantREDate(model.PlanId, model.Id, true, false);
                    var taxrecaldate = _companyPlanRuleRepository.GetCalculatedGrantREDate(model.PlanId, model.Id, true, true);
                    bool isReblank = false;
                    bool isTaxReblank = false;

                    if ((stockOptionPlanIdChanged || awardDateChanged) && (model.RuleUid.HasValue || model.RetirementEligibilityDate == null)) //RE RE-Calculate if any of these is changed 
                    {
                        if (recaldate != null)
                        {
                            entity.RETELIGIBILITYDATE = recaldate.Item1;
                            entity.RULEUID = recaldate.Item2;
                            entity.RULEUIDLASTMODDATETIME = DateTime.Now;
                        }
                        else
                        {
                            entity.RETELIGIBILITYDATE = null;
                            entity.RULEUID = null;
                            isReblank = true;
                        }
                    }
                    if ((taxationRetirementEligibleChanged || stockOptionPlanIdChanged || awardDateChanged) && (model.TaxationRuleUid.HasValue || model.TaxationREDate == null) && model.TaxationRetirementEligible) //RE RE-Calculate if any of these is changed 
                    {
                        if (taxrecaldate != null)
                        {
                            entity.TAXATIONREDATE = taxrecaldate.Item1;
                            entity.TAXATIONRULEUID = taxrecaldate.Item2;
                            entity.TAXATIONRULEUIDLASTMODDATETIME = DateTime.Now;
                        }
                        else
                        {
                            entity.TAXATIONREDATE = null;
                            entity.TAXATIONRULEUID = null;
                            isTaxReblank = true;
                        }

                    }

                    //check if dates and rules are correct
                    if (entity.RETELIGIBILITYDATE != null && entity.RULEUID != null)
                    {
                        if (recaldate == null || (recaldate != null && entity.RETELIGIBILITYDATE.Value.Date != recaldate.Item1.Value.Date && entity.RULEUID != recaldate.Item2))
                        {
                            entity.RETELIGIBILITYDATE = null;
                            entity.RULEUID = null;
                            isReblank = true;
                        }

                    }

                    //check if dates and rules are correct
                    if (entity.TAXATIONREDATE != null && entity.TAXATIONRULEUID != null && model.TaxationRetirementEligible)
                    {
                        if (taxrecaldate == null || (taxrecaldate != null && entity.TAXATIONREDATE.Value.Date != taxrecaldate.Item1.Value.Date && entity.TAXATIONRULEUID != taxrecaldate.Item2))
                        {
                            entity.TAXATIONREDATE = null;
                            entity.TAXATIONRULEUID = null;
                            isTaxReblank = true;
                        }

                    }

                    if (isReblank && isTaxReblank)
                    {
                        result.Warnings.Add("Retirement Eligibility Date and Taxation Retirement Eligibility Date are blank.");

                    }
                    else if (isReblank)
                    {
                        result.Warnings.Add("Retirement Eligibility Date is blank.");
                    }
                    else if (isTaxReblank)
                    {
                        result.Warnings.Add("Taxation Retirement Eligibility Date is blank.");
                    }
                    entity.RULEUID = entity.RULEUID == 0 ? null : entity.RULEUID;
                    entity.TAXATIONRULEUID = entity.TAXATIONRULEUID == 0 ? null : entity.TAXATIONRULEUID;

                }

                //update performance True Up processed date in vesting schedule segment. This date will be set only for PIU Performance banking awards       
                if (model is IPerformanceProfitInterest piuPerformanceModel && piuPerformanceModel.PiuPerformanceTrueUpProcessedDate != null)
                {
                    var vestingScheduleSegment = (from award in context.EMS_RS_AWARDS
                                                  join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on award.VESTINGSCHEDULEID equals segment.VESTINGSCHEDULEID
                                                  where award.RSAWARDID == entity.RSAWARDID
                                                  && segment.VESTINGSCHEDULEID == entity.VESTINGSCHEDULEID
                                                  && segment.DATEPERFORMANCETRUEUPPROCESSED != null
                                                  select new { segment }).FirstOrDefault();

                    if (vestingScheduleSegment != null)
                    {
                        vestingScheduleSegment.segment.DATEPERFORMANCETRUEUPPROCESSED = piuPerformanceModel.PiuPerformanceTrueUpProcessedDate;
                    }
                }

                // save award labels
                var existingLabels =
                context.EMS_AWARD_LABELS.Where(x => x.GRANTORAWARDID == entity.RSAWARDID && x.AWARDTYPE == "R");
                context.EMS_AWARD_LABELS.RemoveRange(existingLabels);
                foreach (var label in model.AwardLabels)
                {
                    var newLabel = new EMS_AWARD_LABEL();
                    newLabel.AWARDTYPE = "R";
                    newLabel.GRANTORAWARDID = entity.RSAWARDID;
                    newLabel.LASTMODDATETIME = DateTime.Now;
                    newLabel.LASTMODUSERID = userId;
                    newLabel.LOOKUPID =
                        context.BS__LOOKUP_VALUES.Where(x => x.VALUE == label && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.AwardLabel)
                            .Select(x => x.LOOKUPID)
                            .FirstOrDefault();
                    context.EMS_AWARD_LABELS.Add(newLabel);
                }


                //clean up award processing defaults if the distribution method has changed
                if (model is IProfitInterest piuModelDistributionMethod)
                {

                    //piu distribution method will be saved later along with award processing defaults
                    entity.GRANTPRICE = piuModelDistributionMethod.GrantPrice;
                    entity.PIUVESTINGTYPE = planTranslator.TranslatePiuVestingType(piuModelDistributionMethod.PiuVestingType);
                    if (piuReq100PctVesting == "Y")
                    {
                        piuModelDistributionMethod.PiuReq100PctVesting = true;
                    }
                    entity.PIUREQ100PCTVESTING = piuModelDistributionMethod.PiuReq100PctVesting ? "Y" : "N";

                    var distributionMethod =
                        planTranslator.TranslatePiuDistributionMethod(piuModelDistributionMethod.PiuDistributionMethod);

                    if (!string.IsNullOrEmpty(entity.PIUDISTRIBUTIONMETHOD) &&
                        !entity.PIUDISTRIBUTIONMETHOD.Equals(distributionMethod))
                    {
                        var oldAwardProcessingDefaults =
                            context.EMS_RS_AWARD_TX_PMNT_METHODS.Where(
                                a => a.RSAWARDID == piuModelDistributionMethod.Id);

                        context.EMS_RS_AWARD_TX_PMNT_METHODS.RemoveRange(oldAwardProcessingDefaults);

                        var oldAwardProcessingDefaultsCount = model.AwardProcessingDefaults.Count;
                        model.AwardProcessingDefaults.RemoveRange(0, oldAwardProcessingDefaultsCount);

                        entity.PIUDISTRIBUTIONMETHOD = distributionMethod;
                    }

                    if (createNew)
                    {
                        entity.PIUDISTRIBUTIONMETHOD = distributionMethod;
                    }

                    entity.EXITVESTTRIGGERMULTIPLE = piuModelDistributionMethod.ExitVestTriggerMultiple;

                }

                // update vesting release, deferral, tax payment processing defaults
                foreach (var def in model.AwardProcessingDefaults)
                {
                    var tranTypeCode = transTranslator.TranslateTransactionType(def.TaxEvent, true, "");

                    var awardCodeSets = from rsAward in context.EMS_RS_AWARDS
                                        from typeCode in context.EMS_TRANSACTION_TYPES
                                        where rsAward.RSAWARDID == model.Id && typeCode.TRANSACTIONTYPECODE == tranTypeCode
                                        select new
                                        {
                                            rsAward.RSAWARDID,
                                            typeCode.TRANSACTIONTYPECODE
                                        };

                    var query =
                        (from awardCodeSet in awardCodeSets
                         join paymentMethod in context.EMS_RS_AWARD_TX_PMNT_METHODS on
                                                 new { awardCodeSet.RSAWARDID, awardCodeSet.TRANSACTIONTYPECODE } equals
                                                 new { paymentMethod.RSAWARDID, paymentMethod.TRANSACTIONTYPECODE } into awardMethodSets
                         from awardMethodSet in awardMethodSets.DefaultIfEmpty()
                         select new
                         {
                             awardMethodSet
                         }).FirstOrDefault();

                    var taxPaymentMethod = awardTranslator.TranslateAwardPaymentMethod(def.TaxPaymentMethod);
                    var manuallyOverridden = GetDateForManuallyOverridden(model.Id, tranTypeCode, taxPaymentMethod) ?? null;
                    var shareElection = awardTranslator.TranslateShareElectionMethod(def.ShareElection);

                    if (query.awardMethodSet == null)
                    {
                        var newDefEntity = new EMS_RS_AWARD_TX_PMNT_METHOD();
                        newDefEntity.RSAWARDID = model.Id;
                        newDefEntity.TRANSACTIONTYPECODE = tranTypeCode;
                        newDefEntity.SHAREELECTION = shareElection;
                        newDefEntity.TAXPAYMENTMETHOD = taxPaymentMethod;
                        newDefEntity.LASTMODUSERID = userId;
                        newDefEntity.LASTMODDATETIME = DateTime.Now;
                        newDefEntity.MANUALLYOVERRIDDEN = manuallyOverridden;
                        context.EMS_RS_AWARD_TX_PMNT_METHODS.Add(newDefEntity);
                    }
                    else
                    {
                        var defEntity =
                            context.EMS_RS_AWARD_TX_PMNT_METHODS.FirstOrDefault(
                                x =>
                                    x.RSAWARDID == query.awardMethodSet.RSAWARDID &&
                                    x.TRANSACTIONTYPECODE == query.awardMethodSet.TRANSACTIONTYPECODE);

                        if (defEntity != null)
                        {
                            defEntity.SHAREELECTION = shareElection;
                            defEntity.TAXPAYMENTMETHOD = taxPaymentMethod;
                            defEntity.LASTMODUSERID = userId;
                            defEntity.LASTMODDATETIME = DateTime.Now;
                            defEntity.MANUALLYOVERRIDDEN = manuallyOverridden;
                        }
                        else
                        {
                            var newDefEntity = new EMS_RS_AWARD_TX_PMNT_METHOD();
                            newDefEntity.RSAWARDID = model.Id;
                            newDefEntity.TRANSACTIONTYPECODE = tranTypeCode;
                            newDefEntity.SHAREELECTION = shareElection;
                            newDefEntity.TAXPAYMENTMETHOD = taxPaymentMethod;
                            newDefEntity.LASTMODUSERID = userId;
                            newDefEntity.LASTMODDATETIME = DateTime.Now;
                            newDefEntity.MANUALLYOVERRIDDEN = manuallyOverridden;
                            context.EMS_RS_AWARD_TX_PMNT_METHODS.Add(newDefEntity);
                        }
                    }
                }

                if (!createNew)
                {
                    result = (SaveResult)_grantAttributeMappingRepository.UpdateAwardAttributeMapping(model, userId, companyId);
                    if (result != null && !result.Successful)
                    {
                        trans.Rollback();
                        return result;
                    }
                }
                else if (createNew && model.TransferData != null)
                {
                    var inheritGrantAttrfromParentGrantResult = new SaveResult();
                    inheritGrantAttrfromParentGrantResult = (SaveResult)_grantAttributeMappingRepository.UpdateAwardAttributeMapping(model, userId, companyId);
                    if (inheritGrantAttrfromParentGrantResult != null && !inheritGrantAttrfromParentGrantResult.Successful)
                    {
                        trans.Rollback();
                        result.Warnings.Add(model.TransferData?.TransactionId.ToString());
                        return inheritGrantAttrfromParentGrantResult;
                    }
                }

                context.SaveChanges();

                if (createNew)
                {
                    var cmdParams = new[]
                    {
                    new OracleParameter("InRSAwardId", OracleDbType.Decimal).Value = entity.RSAWARDID.ToInt(),
                    new OracleParameter("InUserId", OracleDbType.Decimal).Value = userId
                };
                    context.Database.ExecuteSqlCommand("begin pkg_ems_rs_award.merge_rs_tax_payment_methods_from_plan(InRSAwardId => :InRSAwardId, InUserId => :InUserId); end;", cmdParams);
                }
                if (!createNew || (createNew && model.TransferData != null))
                {
                    // save overrides
                    try
                    {
                        #region fair value overrides
                        var fvoValidateResult = ValidateFairValueOverrides(companyId, model.FairValueOverrides);

                        if (fvoValidateResult.Any())
                        {
                            trans.Rollback();
                            Log.Error("Validation failed for Service Period Overrides.");
                            result.Errors.AddRange(fvoValidateResult);
                            return result;
                        }

                        //get fair value overrides for delete
                        var existingFairValueOverrideIds = GetRSFairValueOverrideIdsForDelete(model.Id,
                            model.FairValueOverrides.Where(a => a.Id > 0).Select(a => (decimal)a.Id).ToList());
                        //deleting - fair value overrides
                        foreach (var id in existingFairValueOverrideIds)
                        {
                            DeleteRSFairValueOverride(id, companyId);
                        }
                        //add - fair value overrides
                        foreach (var fvo in model.FairValueOverrides)
                        {
                            UpdateRSFairValueOverride(companyId, userId, model.Id, fvo);
                        }
                        #endregion fair value overrides

                        #region expense overrides
                        //delete - expense overrides
                        var existingExpenseOverrides = GetRSExpenseOverrides(model.Id);
                        foreach (var ovr in existingExpenseOverrides)
                        {
                            DeleteRSExpenseOverride(model.Id, ovr.AsOfDate?.Date, companyId);
                        }
                        //add - expense overrides
                        foreach (var eo in model.ExpenseOverrides)
                        {
                            UpdateRSExpenseOverride(companyId, userId, model.Id, eo);
                        }
                        #endregion expense overrides

                        #region forfeiture rate overrides
                        var FROValidateResult = ValidateForfeitureRateOverrides(companyId, model.ForfeitureRateOverrides);

                        if (FROValidateResult.Any())
                        {
                            trans.Rollback();
                            Log.Error("Validation failed for Forfeiture Rate Overrides");
                            result.Errors.AddRange(FROValidateResult);
                            return result;
                        }

                        //get forfeiture rate overrides for delete
                        var existingForfeitureOverrideIds = GetForfeitureOverrideIdsForDelete(companyId, model.Id,
                            model.ForfeitureRateOverrides.Where(a => a.Id > 0).Select(a => (decimal)a.Id).ToList());
                        //deleting - fair value overrides
                        foreach (var id in existingForfeitureOverrideIds)
                        {
                            DeleteRSForfeitureOverride(id, companyId);
                        }
                        //adding - forfeiture rate overrides 
                        foreach (var fro in model.ForfeitureRateOverrides)
                        {
                            UpdateRSForfeitureOverride(companyId, userId, model.Id, fro);
                        }
                        #endregion forfeiture rate overrides

                        #region service period override

                        var SPOValidateResult = ValidateServicePeriodOverrides(companyId, model.ServicePeriodOverrides);

                        if (SPOValidateResult.Any())
                        {
                            trans.Rollback();
                            Log.Error("Validation failed for Service Period Overrides.");
                            result.Errors.AddRange(SPOValidateResult);
                            return result;
                        }

                        //delete existing service override ids
                        var existingServicePeriodOverrideIds = GetRSServicePeriodOverrideIdsForDelete(model.Id,
                            model.ServicePeriodOverrides.Where(a => a.Id > 0).Select(a => (decimal)a.Id).ToList());

                        foreach (var id in existingServicePeriodOverrideIds)
                        {
                            DeleteRSServicePeriodOverride(id, companyId);
                        }

                        foreach (var spo in model.ServicePeriodOverrides)
                        {
                            UpdateRSServicePeriodOverride(companyId, userId, model.Id, spo, createNew && model.TransferData != null);
                        }
                        #endregion service period override

                        #region Ems Custom Expensing Dates
                        //get custom expensing dates for delete
                        var existingEmsCustomExpensingDatesIds = GetCustomExpensingDatesIdsForDeleteAward(model.Id,
                            model.CustomExpensingDates.Where(a => a.CedId > 0).Select(a => (decimal)a.CedId).ToList());
                        //deleting - custom expensing dates
                        foreach (var id in existingEmsCustomExpensingDatesIds)
                        {
                            DeleteCustomExpensingDates(id, companyId);
                        }
                        //add - custom expensing dates
                        foreach (var ced in model.CustomExpensingDates.Where(c => c.CedId == 0))
                        {
                            CreateCustomExpensingDatesAward(companyId, model.Id, ced);
                        }
                        #endregion Ems Custom Expensing Dates
                    }

                    catch (Exception ex)
                    {
                        trans.Rollback();
                        Log.Error(ex, "Unable to save new award");
                        result.Errors.Add("Error creating overrides");
                        result.Warnings.Add(model.TransferData?.TransactionId.ToString());
                        return result;
                    }
                    UpdateGrantCodes(model, userId, companyId);
                }

                // cancel/replace grant specific. Link the modified grant
                if (model.GrantIdModified > 0)
                {
                    LinkModifiedRestrictedAward(model.GrantIdModified, model.GrantTypeModified, model.Id, model.GrantDate);
                }

                //Update next grant number 
                decimal number;
                if (decimal.TryParse(model.AwardNumber, out number))
                {
                    var gnnEntity = context.BS__EMS_OPTION_GRANT_NEXT_NUMS.First(x => x.STOCKOPTIONPLANID == model.PlanId && x.OPTIONTYPECODE == "Plan");
                    if (gnnEntity != null && number >= gnnEntity.NEXTNUMBER)
                        gnnEntity.NEXTNUMBER = number + 1;
                }

                try
                {
                    if (createNew && model.TransferData != null)
                    {
                        decimal? cancelationTransactionId;
                        var validateCancelResult = model.TransferData.Cancellation.Validate();
                        if (validateCancelResult.IsValid)
                        {
                            var cancelRes = CancelAward(companyId, model.TransferData.ParentAwardId.ToInt(), userId, model.TransferData.RoleId, model.TransferData.Cancellation, out cancelationTransactionId);
                            model.TransferData.CancellationTranNumber = cancelationTransactionId;
                        }
                        else
                        {
                            trans.Rollback();
                            Log.Error("Unable to cancel new award");
                            result.Errors.Add("Unable to cancel new award");
                            result.Warnings.Add(model.TransferData.TransactionId.ToString());
                            return result;
                        }
                        ActivatePendingRS(model.Id, companyId, userId);
                        CreateTransferRelation(model.TransferData, companyId);
                    }
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    Log.Error(ex, "Failed to save award: {@Award}", new { model.Id, model.AwardType, model.AwardNumber, EquityHolderId = model.EquityHolder.Id });
                    result.Errors.Add("Database error during save operation.");
#if DEBUG
                    result.Errors.Add(ex.Message);
#endif
                    result.Warnings.Add(model.TransferData?.TransactionId.ToString());
                    return result;
                }

            }
            return result;
        }

        [Trace]
        private DateTime? GetDateForManuallyOverridden(decimal rsawardId, string transactionTypeCode, string newTaxPayment)
        {
            var p1 = new OracleParameter("InAwardID", rsawardId);
            var p2 = new OracleParameter("InTransactionType", transactionTypeCode);
            var parameters = new Object[] { p1, p2 };
            var paymentMethod = context.Database.SqlQuery<string>(
                            "select F_EMS_GET_RS_TX_PMNT_METHOD(:InAwardID, :InTransactionType) from dual", parameters)
                            .FirstOrDefault();
            if (paymentMethod != newTaxPayment)
            {
                return DateTime.Now;
            }

            var overriden = (context.EMS_RS_AWARD_TX_PMNT_METHODS.Where(
                method => method.RSAWARDID == rsawardId && method.TRANSACTIONTYPECODE == transactionTypeCode)
                .Select(method => new
                {
                    manuallyOverridden = method.MANUALLYOVERRIDDEN
                })).FirstOrDefault();

            return overriden.ToDateTime();
        }

        [Trace]
        private List<T> QueryStockOptions<T>(int companyId, int pageSize, int page,
            Expression<Func<BS__EMS_OPTION_GRANT, bool>> predicate, int? awardId = null, string sortColumn = "Id", bool sortDescending = false, bool loadAll = false, bool loadVestDateForPnq = false)
            where T : IStockOption
        {
            var grantPriceInputSelector = GrantDal.GrantPriceInputSelector();
            var grantPriceInputCurrencySelector = GrantDal.GrantPriceInputCurrencySelector();
            var asOfDate = DateTime.Now.Date;
            var badExerCodes = new[] { "M", "P", "C" };

            var isMulticurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
            var accountingTranslator = new AccountingEnumTranslator();

            Log.Debug("Building StockOptions query...");

            var entities = context.BS__EMS_OPTION_GRANTS
                .AsExpandable().Where(predicate)
                .Include(o => o.EMS_GRANT_MOBILITY_TAXATION.Select(t => t.TaxGroupLookup))
                .Include(o => o.EMS_OPT_TERM_RVS.Select(t => t.TERMINATION_TYPE))
                .Include(o => o.EMS_OPT_TERM_RVS.Select(t => t.FLIP_TERMINATION_TYPE))
                .Select(x => new
                {
                    Id = x.GRANTID,
                    AwardType = x.OPTIONTYPECODE,
                    CompanyId = x.COMPANYID,
                    PlanId = x.STOCKOPTIONPLANID,
                    PlanName = x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME,
                    CancellationExpenseTreatment = x.BS__EMS_STOCK_OPTION_PLAN.CANCELLATIONEXPENSETREATMENT,
                    GrantDate = x.GRANTDATE,
                    VestingScheduleId = x.VESTINGSCHEDULEID,
                    VestingStartDate = x.VESTINGSTARTDATE,
                    VestEndDate = x.VESTINGSTOPDATE,
                    VestingTemplateId = x.VESTINGTEMPLATEID,
                    SharesGranted = x.SHARESGRANTED,
                    ExpirationDate = x.EXPIRATIONDATE,
                    OptionStatus = x.STATUS,
                    ExerciseExpirationDate = x.SHARESEXPIREDDATE,
                    AllowEarlyExercise = x.ALLOWEARLYEXERCISE,
                    RequireExerApproval = x.REQUIREEXERCISEAPPROVAL,
                    AccountingMethodCode = x.ACCOUNTINGMETHODCODE,
                    EquityholderId = x.EQUITYHOLDERID,
                    AwardNumber = x.GRANTNUMBER,
                    PriceAtGrant = x.GRANTPRICE,
                    TaxGroup = x.TaxGroup,
                    StockExchangeCurrency = x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY,
                    GrantPriceInput = grantPriceInputSelector.Invoke(x),
                    GrantPriceInputCurrency = grantPriceInputCurrencySelector.Invoke(x),
                    ExchangeRate = x.EXCHANGERATE,
                    MarketPriceAtAward = x.MARKETPRICEATAWARD,
                    GrantSetupCode = x.GRANTACTIONSETUPCODE,
                    GrantActionStatusCode = x.GRANTACTIONSTATUSCODE,
                    TransferOut = context.EMS_GRANT_TRANSFERS
                       .Where(t => t.PARENTOPTIONID == x.GRANTID && t.TRANSFERDATE <= asOfDate)
                       .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0,

                    TransferIn = context.EMS_GRANT_TRANSFERS
                        .Where(t => t.OPTIONID == x.GRANTID)
                        .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0,
                    GrantActionStatusChangedByLoginId = context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID).Max(z => z.LOGINID),
                    GrantActionStatusChangedByFirst =
                context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID)
                    .Max(y => y.BS__EMS_CONTACT_INFO.FIRSTNAME),
                    GrantActionStatusChangedByLast = context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID)
                    .Max(y => y.BS__EMS_CONTACT_INFO.LASTNAME),
                    GrantActionStatusChangedByName = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID.Value, "A", null, null),
                    GrantActionStatusChangedByDate = x.GRANTACTIONCHANGEDATETIME,
                    SpecialInstructionsCode = x.SPECIALINSTRUCTIONSCODE,
                    SysEntryDate = x.SYSENTRYDATE,
                    GrantPackageCode =
                context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.GRANTPACKAGECODEID).Max(y => y.VALUE),
                    CreateDate = x.CREATEDATE,
                    Comment = x.GRANTCOMMENT,
                    RetireEligDate = x.RETELIGIBILITYDATE,
                    Ruleuid = x.RULEUID,
                    ReRuleName = x.BS__EMS_COMPANY_RULE != null ? x.BS__EMS_COMPANY_RULE.RULEID : null,
                    ExpenseStartDateFlag = x.EXPENSINGSTARTDATEFLAG,
                    MinPerfFactor =
                (decimal?)context.EMS_PERF_SEGMENT_METRICS.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID.Value)
                    .Max(y => y.MINPERFFACTOR),
                    MaxPerfFactor =
                (decimal?)context.EMS_PERF_SEGMENT_METRICS.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID.Value)
                    .Min(y => y.MAXPERFFACTOR),
                    GrantActionDate = x.GRANTACTIONACCEPTBYDATE,
                    AccelerateCalendarYears = x.ACCELERATEVESTADDITIONALYEARS,
                    AccelerateVesting = x.ACCELERATEVESTOVERRIDE,
                    ShareBalance = OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate),
                    CancelledShares = OracleFunctions.F_WRAP_OPTION_SHARES_CANCELLED(x.GRANTID, asOfDate, "ALL"),
                    LinkedCancelledGrantId = x.CANCELLEDAWARDID,
                    LinkedRegrantId = x.REGRANTAWARDID,
                    EquityHolder = new
                    {
                        x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                        x.EMS_EQUITYHOLDER.COMPANYID,
                        x.EMS_EQUITYHOLDER.USERID,
                        x.EMS_EQUITYHOLDER.FIRSTNAME,
                        x.EMS_EQUITYHOLDER.MIDDLENAME,
                        x.EMS_EQUITYHOLDER.LASTNAME,
                        x.EMS_EQUITYHOLDER.OWNERNAME,
                        x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                        x.EMS_EQUITYHOLDER.NICKNAME,
                        x.EMS_EQUITYHOLDER.EMAILADDRESS,
                        x.EMS_EQUITYHOLDER.REFERENCEFIELD,
                        x.EMS_EQUITYHOLDER.RETELIGIBILITYDATE,
                        x.EMS_EQUITYHOLDER.DATEOFBIRTH,
                        x.EMS_EQUITYHOLDER.TRANSFERAGENTACCOUNTNUMBER,
                        x.EMS_EQUITYHOLDER.PARTICIPANTCOMMENT,
                        HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(x.EMS_EQUITYHOLDER.EQUITYHOLDERID, "A", asOfDate),
                        StatusCode = OracleFunctions.F_EMS_EQH_LAST_VAL(x.EMS_EQUITYHOLDER.EQUITYHOLDERID, asOfDate, "STATUSCODE")
                    },
                    //ExercisableShares = OracleFunctions.F_EMS_GET_EXERCISABLE_SHARES(x.GRANTID, asOfDate),
                    ExercisableShares = OracleFunctions.F_EMS_GET_EXERCISABLE_SHARES(x.GRANTID, asOfDate, "Y"),
                    SharesPendingExercise = (decimal?)x.BS__EMS_STOCK_OPTION_EXERCISE.Where(
                    e => e.EXERCISEDATE > asOfDate
                         && context.EMS_ORDERS.Any(
                             o => o.EXERCISEID == e.EXERCISEID && o.STATUS != "C" && o.STATUS != "X"))
                    .Sum(e => e.SHARESEXERCISED),
                    ExercisedShares =
                (decimal?)
                x.BS__EMS_STOCK_OPTION_EXERCISE.Where(y => !badExerCodes.Contains(y.STATUS) && y.TRANSCODE == "EXER")
                    .Sum(y => y.SHARESEXERCISED),
                    //VestedShares = OracleFunctions.F_BS__EMS_GRANT_VESTED_BALANCE(x.GRANTID, asOfDate),
                    SharesVested = OracleFunctions.F_EMS_GET_SHARES_VESTED(x.GRANTID, "O", asOfDate, "Y", "N", "Y"),
                    TermDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID.Value, asOfDate),
                    //PerfAwardTypeCode = x., // PNQ is always banking
                    PerfSchedule =
                context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.SCHEDULENAME),
                    PerfScheduleId = x.PERFSCHEDULEID,
                    PerfTreatmentTypeCode = x.PERFTREATMENTTYPEID,
                    CancSharesPerf = OracleFunctions.F_WRAP_OPTION_SHARES_CANCELLED(x.GRANTID, asOfDate, "CANP"),
                    IncShares = OracleFunctions.F_EMS_PERF_INCREMENTAL_SHARES(companyId, x.GRANTID, "O", asOfDate),
                    MinSegmentPerfFactor =
                x.EMS_RS_AWARD_BANKING.Any() ? x.EMS_RS_AWARD_BANKING.Min(y => (decimal?)y.MINPERFFACTOR) : 0,
                    MaxSegmentPerfFactor =
                x.EMS_RS_AWARD_BANKING.Any() ? x.EMS_RS_AWARD_BANKING.Max(y => (decimal?)y.MAXPERFFACTOR) : 0,
                    TaxAsNQSO = x.ISOEXERCISETAXEDASNQSOFLAG,
                    UseCustomExpensingDate = x.CUSTOMEXPENSINGDATEFLAG == "Y",
                    DoNotExpense = x.DONOTEXPENSE == "Y",
                    x.SHOWPENDINGONPARTICIPANTPORTAL,
                    x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRPREFIXLOCATION,
                    x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRSUFFIXLOCATION,
                    x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRPREFIX,
                    x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRSUFFIX,
                    StockProvisionPrefix = context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Where(a => a.STOCKOPTIONPLANID == x.STOCKOPTIONPLANID && a.OPTIONTYPECODE == x.OPTIONTYPECODE).Max(a => a.GRANTNBRPREFIX),
                    StockProvisionSuffix = context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Where(a => a.STOCKOPTIONPLANID == x.STOCKOPTIONPLANID && a.OPTIONTYPECODE == x.OPTIONTYPECODE).Max(a => a.GRANTNBRSUFFIX),
                    ReturnExerciseToBroker = x.RETURNEXERCISESTOBROKERFLAG,
                    OriginalSharesGranted = x.ORIGINALSHARESGRANTED,
                    ForfeitureMethod = OracleFunctions.F_WRAP_GET_FORFEITUREMETHOD(
                    (long)x.COMPANYID,
                    x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOOKUP_CATEG
                        .Where(lc => lc.EQUITYHOLDERID == x.EMS_EQUITYHOLDER.EQUITYHOLDERID
                                     && lc.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup)
                        .OrderByDescending(lc => lc.ASOFDATE)
                        .Select(lc => (long?)lc.BS__LOOKUP_VALUE.LOOKUPID)
                        .FirstOrDefault() ?? 0,
                    x.BS__EMS_COMPANY.BS__EMS_VESTING_SCHEDULE
                        .Where(vs => vs.VESTINGSCHEDULEID == x.VESTINGSCHEDULEID)
                        .Select(vs => vs.VESTINGYEARS)
                        .FirstOrDefault() ?? 0,
                    x.OPTIONTYPECODE,
                    asOfDate,
                    (long)x.GRANTID,
                    AWARDTYPE_OPTION),
                    StraightLineExpensingMethod = x.STRAIGHTLINEMETHOD,
                    ExpenseAllocation = x.POSTADOPTEXPALLOC,
                    //this properties is only for pnq and is used only for pnq vesting tab under administration -> transaction -> pnq vesting events
                    VestDate = loadVestDateForPnq ? context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(a => a.VESTINGSCHEDULEID == x.VESTINGSCHEDULEID && a.DATEPERFORMANCEFACTORAPPLIED.HasValue && a.ASOFDATE == context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(b => b.VESTINGSCHEDULEID == a.VESTINGSCHEDULEID).Max(b => b.ASOFDATE)).Max(a => a.VESTDATE) : null,
                    MobilityEnabled = x.MOBILITYENABLED,
                    MobilitySetting = x.MOBILITYSETTING,
                    MobilityTaxItemEntities = x.EMS_GRANT_MOBILITY_TAXATION,
                    TerminationDetails = x.EMS_OPT_TERM_RVS.Select(term => new
                    {
                        TerminationDate = term.TERMINATIONDATE,
                        TerminationAction = term.TERMINATIONACTION,
                        TerminationReasonId = term.TERMINATIONTYPELOOKUPID,
                        TerminationReasonValue = term.TERMINATION_TYPE != null ? term.TERMINATION_TYPE.VALUE : null,
                        TerminationReasonDescription = term.TERMINATION_TYPE != null ? term.TERMINATION_TYPE.DESCRIPTION : null,
                        FlipTerminationTypeId = term.FLIPTERMTYPELOOKUPID,
                        FlipTerminationTypeValue = term.FLIP_TERMINATION_TYPE != null ? term.FLIP_TERMINATION_TYPE.VALUE : null,
                        FlipTerminationTypeDescription = term.FLIP_TERMINATION_TYPE != null ? term.FLIP_TERMINATION_TYPE.DESCRIPTION : null,
                        GracePeriod = term.GRACEPERIOD,
                        GracePeriodUnit = term.GRACEPERIODUNIT,
                        Expiration = term.EXPIRATION,
                        ExpirationUnit = term.EXPIRATIONUNIT
                    }).ToList()
                }).Sort(sortColumn, sortDescending);

            Log.Debug("Executing StockOptions query...");

            var materializedEntities = loadAll
                ? entities.ToList()
                : entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            Log.Debug("StockOptions query executed");

            var awards = new List<T>();
            var awardTranslator = new AwardEnumTranslator();
            var planTranslator = new PlanEnumTranslator();
            var optionFactory = new StockOptionFactory();
            var translator = new EquityHolderEnumTranslator();
            bool retirementEligibilityRuleEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnableRetirementEligibilityRule, companyId).Enabled;
            foreach (var entity in materializedEntities)
            {
                // get the specific award from the factory
                //var perfAwardType = awardTranslator.TranslatePerformanceAwardType(entity.PerfAwardTypeCode.ToInt());
                var awardType = awardTranslator.TranslateAwardType(entity.AwardType);
                var award = optionFactory.ConstructOption(awardType);

                award.Id = entity.Id.ToInt();
                award.CancellationExpenseTreatment = (CancellationExpenseTreatment?)entity.CancellationExpenseTreatment;
                award.ExpenseStartType = planTranslator.TranslateExpenseStartType(entity.ExpenseStartDateFlag);
                award.AwardComment = entity.Comment ?? "";
                award.AwardNumber = entity.AwardNumber;
                award.AwardSuspensionType = AwardSuspensionType.None;
                // system current does not support suspending grants
                award.EmployeeAwardAccountingMethod =
                    awardTranslator.TranslateAccountingMethodWhenEmployee(
                        string.IsNullOrEmpty(entity.AccountingMethodCode) ? "F" : entity.AccountingMethodCode);
                award.AccountingCreateDate = entity.CreateDate ?? entity.SysEntryDate.Value;
                award.GrantActionSetup = planTranslator.TranslateGrantActionSetup(entity.GrantSetupCode.ToInt());
                award.GrantActionStatus =
                    awardTranslator.TranslateGrantActionStatus(entity.GrantActionStatusCode.ToInt());
                if (entity.GrantActionStatusChangedByLoginId != null)
                {
                    var user = entity.GrantActionStatusChangedByLast + ", " + entity.GrantActionStatusChangedByFirst;
                    award.GrantActionStatusChangedByName = string.IsNullOrEmpty(user) ? entity.GrantActionStatusChangedByName : user;
                    award.GrantActionStatusChangedBy = entity.GrantActionStatusChangedByLoginId;
                    award.GrantActionStatusChangedByDate = entity.GrantActionStatusChangedByDate;
                }
                award.GrantDate = entity.GrantDate.Value.Date;
                award.GrantPackageCode = entity.GrantPackageCode ?? "";
                award.PlanId = entity.PlanId.ToInt();
                award.PlanName = entity.PlanName;
                award.SpecialInstructions =
                    awardTranslator.TranslateSpecialInstructions(entity.SpecialInstructionsCode.ToInt());
                award.SuspenseEffectiveDate = null; // system current does not support suspending grants
                award.SuspenseReleaseDate = null; // system current does not support suspending grants
                award.SystemEntryDate = entity.SysEntryDate.Value;
                award.VestingScheduleId = entity.VestingScheduleId.ToInt();
                award.VestingStartDate = entity.VestingStartDate.Value.Date;
                award.VestingStopDate = entity.VestEndDate?.Date;
                award.VestingTemplateId = entity.VestingTemplateId.ToInt();
                award.OptionExpirationDate = entity.ExpirationDate.Value;
                award.GrantPrice = entity.PriceAtGrant.Value;

                if (isMulticurrencyEnabled)
                {
                    award.StockExchangeCurrency = entity.StockExchangeCurrency;
                    if (entity.GrantPriceInput.HasValue)
                    {
                        award.GrantPriceInput = new CurrencyInput()
                        {
                            Currency = entity.GrantPriceInputCurrency,
                            Value = entity.GrantPriceInput.Value,
                            ExchangeRate = entity.ExchangeRate.ToDecimal()
                        };
                    }
                }
                if (awardId.HasValue)
                {
                    award.MarketPriceAtAward = GetMarketPrice((int)entity.PlanId, (DateTime)entity.GrantDate);
                }
                else
                {
                    award.MarketPriceAtAward = entity.MarketPriceAtAward;
                }
                award.ExpenseStartType = planTranslator.TranslateExpenseStartType(entity.ExpenseStartDateFlag);
                award.GrantActionDate = entity.GrantActionDate?.Date;
                award.CompanyId = entity.CompanyId.ToInt();
                award.ShareBalance = entity.ShareBalance - entity.TransferOut;
                award.GrantStatus = awardTranslator.TranslateGrantStatusWithShareBalance(entity.OptionStatus, award.ShareBalance);
                award.CancelledShares = entity.CancelledShares - entity.TransferOut;
                award.LinkedCancelledGrantId = entity.LinkedCancelledGrantId?.ToInt();
                award.LinkedReGrantId = entity.LinkedRegrantId?.ToInt();
                award.ExercisableShares = entity.ExercisableShares ?? 0;
                award.SharesPendingExercise = entity.SharesPendingExercise ?? 0;
                award.ExercisedShares = entity.ExercisedShares ?? 0;
                award.SharesVested = entity.SharesVested ?? 0;
                award.TransferIn = entity.TransferIn;
                award.TransferOut = entity.TransferOut;
                award.ExerciseExpirationDate = entity.ExerciseExpirationDate?.Date;
                award.VisibleToParticipant = entity.SHOWPENDINGONPARTICIPANTPORTAL == "Y";
                award.OriginalSharesGranted = entity.OriginalSharesGranted;

                award.EquityHolder.Id = entity.EquityHolder.EQUITYHOLDERID.ToInt();
                award.EquityHolder.FirstName = entity.EquityHolder.FIRSTNAME ?? "";
                award.EquityHolder.MiddleName = entity.EquityHolder.MIDDLENAME ?? "";
                award.EquityHolder.LastName = entity.EquityHolder.LASTNAME ?? "";
                award.EquityHolder.EquityHolderCode = entity.EquityHolder.EQUITYHOLDERCODE ?? "";
                award.EquityHolder.OwnerName = entity.EquityHolder.OWNERNAME ?? "";
                award.EquityHolder.NickName = entity.EquityHolder.NICKNAME ?? "";
                award.EquityHolder.EmailAddress = entity.EquityHolder.EMAILADDRESS ?? "";
                award.EquityHolder.ReferenceField = entity.EquityHolder.REFERENCEFIELD ?? "";
                award.EquityHolder.DateOfBirth = entity.EquityHolder.DATEOFBIRTH?.Date;
                award.EquityHolder.RetirementEligibilityDate = entity.EquityHolder.RETELIGIBILITYDATE?.Date;
                if (retirementEligibilityRuleEnabled)
                {
                    award.RetirementEligibilityDate = entity.RetireEligDate?.Date;
                }
                else
                {
                    award.RetirementEligibilityDate = entity.RetireEligDate != null ? entity.RetireEligDate?.Date : award.EquityHolder.RetirementEligibilityDate;

                }
                award.RuleUid = entity.Ruleuid;
                award.RetirementEligibilityRuleName = entity.ReRuleName;
                award.EquityHolder.TransferAgentAccountNumber = entity.EquityHolder.TRANSFERAGENTACCOUNTNUMBER ?? "";
                award.EquityHolder.Comments = entity.EquityHolder.PARTICIPANTCOMMENT ?? "";
                award.EquityHolder.UserId = entity.EquityHolder.USERID?.ToInt() ?? 0;
                award.EquityHolder.CompanyId = companyId;
                award.EquityHolder.AsOfDate = DateTime.Now.Date;
                award.EquityHolder.EquityHolderCompanyInfo.TerminationDate = entity.TermDate?.Date;
                award.EquityHolder.EquityHolderCompanyInfo.HireDate = entity.EquityHolder.HireDate?.Date;
                award.EquityHolder.EquityHolderCompanyInfo.Status = translator.TranslateEquityHolderStatus(entity.EquityHolder.StatusCode ?? "A");
                award.IsPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
                award.ForfeitureMethod = accountingTranslator.TranslateForfeitureMethodFromDescription(entity.ForfeitureMethod);
                award.UseCustomExpensingDate = entity.UseCustomExpensingDate;
                award.DoNotExpense = entity.DoNotExpense;

                award.StraightLineExpensingMethod = entity.StraightLineExpensingMethod ?? CheckStraightLineExpensingMethodPlanLevel(companyId, award.PlanId);
                award.ExpenseAllocation = entity.ExpenseAllocation ?? CheckPostAdoptionExpenseAllocationPlanLevel(companyId, award.PlanId, award.AwardType);

                // commenting out the Tax ID as this is not being used in the UI
                //string taxid = context.Database.SqlQuery<string>("SELECT DECRYPT(TAXID) FROM EMS_EQUITYHOLDER WHERE EQUITYHOLDERID = :EQUITYHOLDERID", award.EquityHolder.Id).FirstOrDefault();
                //award.EquityHolder.TaxID = taxid;

                //var stockProvision = entity.StockProvision.FirstOrDefault();
                //var prefix = stockProvision != null ? stockProvision.GRANTNBRPREFIX : string.Empty;
                //var suffix = stockProvision != null ? stockProvision.GRANTNBRSUFFIX : string.Empty;

                award.TaxGroup = entity.TaxGroup?.VALUE;

                award.Prefix = entity.GRANTNBRPREFIXLOCATION?.Equals("P") == true ? entity.GRANTNBRPREFIX ?? string.Empty : entity.StockProvisionPrefix ?? string.Empty;
                award.Suffix = entity.GRANTNBRSUFFIXLOCATION?.Equals("P") == true ? entity.GRANTNBRSUFFIX ?? string.Empty : entity.StockProvisionSuffix ?? string.Empty;

                // specific types
                if (award.AwardType == AwardType.ISO)
                {
                    ((ISO)award).TaxAsNQSO = entity.TaxAsNQSO == "Y";
                }

                // plan provision override lives in the main table
                award.PlanProvisionOverride.AccelerateCalendarYears = entity.AccelerateCalendarYears.ToInt();
                award.PlanProvisionOverride.AccelerateVesting = entity.AccelerateVesting == "Y";
                award.PlanProvisionOverride.AllowEarlyExercise = entity.AllowEarlyExercise == "Y";
                award.PlanProvisionOverride.RequireExerciseApproval = entity.RequireExerApproval == "Y";

                award.ReturnExerciseToBroker = entity.ReturnExerciseToBroker == "Y";
                award.SharesGranted = (entity.SharesGranted.Value == award.TransferIn) ? 0 : entity.SharesGranted.Value;

                // Mobility
                award.MobilityEnabled = entity.MobilityEnabled.Equals("Y", StringComparison.OrdinalIgnoreCase);
                award.MobilitySetting = entity.MobilitySetting;
                award.MobilityTaxItems = MapMobilityTaxItems(entity.MobilityTaxItemEntities);

                // Termination Details
                if (entity.TerminationDetails != null && entity.TerminationDetails.Any())
                {
                    award.TerminationDetails = entity.TerminationDetails.Select(td => new TerminationDetail
                    {
                        TerminationDate = td.TerminationDate,
                        TerminationAction = ComplexTerminationActionSelector(td.TerminationAction),
                        TerminationReason = new LookupValueDomain
                        {
                            Id = (int)td.TerminationReasonId,
                            Value = td.TerminationReasonValue,
                            Description = td.TerminationReasonDescription
                        },
                        FlipTerminationType = new LookupValueDomain
                        {
                            Id = (int)td.FlipTerminationTypeId,
                            Value = td.FlipTerminationTypeValue,
                            Description = td.FlipTerminationTypeDescription
                        },
                        GracePeriod = td.GracePeriod,
                        GracePeriodUnit = td.GracePeriodUnit,
                        Expiration = td.Expiration,
                        ExpirationUnit = td.ExpirationUnit
                    }).ToList();
                }

                // performance specific items
                var option = award as IPerformanceStockOption;
                if (option != null)
                {
                    option.MinimumPerformanceFactor = entity.MinPerfFactor ?? 0;
                    option.MaximumPerformanceFactor = entity.MaxPerfFactor ?? 0;
                    option.PerformanceAwardType = PerformanceAwardType.Banking; // PNQ is always banking
                    option.PerformanceTreatmentType =
                        awardTranslator.TranslatePerformanceTreatmentType(entity.PerfTreatmentTypeCode.ToInt());
                    option.PerformanceScheduleId = entity.PerfScheduleId.ToInt();
                    option.PerformanceSchedule = entity.PerfSchedule ?? "";
                    option.TargetSharesGranted = entity.SharesGranted ?? 0;
                    //option.SharesCancelledDueToPerformance = entity.CancSharesPerf;
                    //option.IncrementalShares = entity.IncShares;
                    option.SharesWithheldForTaxes = 0;
                    // doesn't appear to ever get updated in legacy system. see option_grant_detail.aspx.vb line 645.
                    option.ExercisableSharesVested = 0;
                    // doesn't appear to ever get updated in legacy system. see option_grant_detail.aspx.vb line 649.
                    if (option.AwardType.IsBankingModel(option.PerformanceAwardType))
                    {
                        option.MinimumPerformanceFactor = entity.MinSegmentPerfFactor ?? 0;
                        option.MaximumPerformanceFactor = entity.MaxSegmentPerfFactor ?? 0;
                    }

                    // this code segment is used only for pnq vesting tab under administration -> transaction
                    if (loadVestDateForPnq)
                    {
                        option.VestDate = entity.VestDate;
                        option.PerformanceCancelledShares = entity.CancSharesPerf;
                        option.PerformanceIncrementalShares = entity.IncShares;
                    }

                }

                if (awardId != null)
                {

                    //set the broker specific checkbox
                    award.ShowReturnExerciseToBroker = false;
                    var connectorId = context.Database.SqlQuery<int?>($"select pkg_ems_broker_interface.f_get_default_connector({companyId}) from dual").FirstOrDefault();
                    if (connectorId.HasValue && connectorId > 0)
                    {
                        var bamlBroker =
                            context.EMS_CONNECTORS.Where(a => a.CONNECTORID == connectorId && a.CONNECTORTYPEID == 1)
                                .Select(a => new { BrokerName = a.BS__EMS_COMPANY.COMPANYNAME })
                                .ToList()
                                .Any(a => a.BrokerName.Equals("BAML"));

                        if (bamlBroker)
                        {
                            award.ShowReturnExerciseToBroker = true;
                        }

                    }

                    //broker settings section
                    var brokerControls =
                            (from obj in
                                context.EMS_WEB_SITE_OBJECTS.Where(
                                    a =>
                                        a.COMPANYID == companyId && a.OBJECTTYPE.Equals("F") &&
                                        a.OBJECTGROUP.Equals("ems_option_grant_broker_codes"))
                             join control in context.EMS_WEB_SITE_OBJECT_CTLS on obj.OBJECTID equals control.OBJECTID
                             select new
                             {
                                 Id = obj.OBJECTID,
                                 ControlKey = obj.OBJECTKEY,
                                 LabelValue = obj.OBJECTVALUE,
                                 ControlType = control.CONTROLTYPE,
                                 IsRequired = control.ISREQUIRED,
                                 DefaultValue = control.DEFAULTVALUE,
                                 ControlValues = control.CONTROLVALUES,
                                 TextType = control.TEXTTYPE,
                                 IsChecked = control.ISCHECKED
                             }).OrderBy(a => a.Id).ToList();

                    //grant codes section 
                    var grantCodeControls =
                        (from obj in
                                context.EMS_WEB_SITE_OBJECTS.Where(
                                    a =>
                                        a.COMPANYID == companyId && a.OBJECTTYPE.Equals("F") &&
                                        a.OBJECTGROUP.Equals("ems_award_grant_codes"))
                         join control in context.EMS_WEB_SITE_OBJECT_CTLS on obj.OBJECTID equals control.OBJECTID
                         select new
                         {
                             Id = obj.OBJECTID,
                             ControlKey = obj.OBJECTKEY,
                             LabelValue = obj.OBJECTVALUE,
                             ControlType = control.CONTROLTYPE,
                             IsRequired = control.ISREQUIRED,
                             DefaultValue = control.DEFAULTVALUE,
                             ControlValues = control.CONTROLVALUES,
                             TextType = control.TEXTTYPE,
                             IsChecked = control.ISCHECKED
                         }).OrderBy(a => a.Id).ToList();

                    var brokerCodesEntity = context.EMS_OPTION_GRANT_BROKER_CODES.FirstOrDefault(a => a.GRANTID == awardId) ?? new EMS_OPTION_GRANT_BROKER_CODES();
                    var grantCodesEntity = context.EMS_AWARD_GRANT_CODES.FirstOrDefault(a => a.GRANTAWARDID == awardId && a.AWARDTYPE == "O" && a.COMPANYID == companyId) ?? new EMS_AWARD_GRANT_CODE();
                    var brokerCodes = new List<GeneralCodes>();
                    var grantCodes = new List<GeneralCodes>();

                    brokerControls.ForEach(control =>
                    {
                        foreach (var prop in brokerCodesEntity.GetType().GetProperties())
                        {
                            if (control.ControlKey == prop.Name)
                            {
                                var code = new GeneralCodes();
                                code.Id = control.Id.ToInt();
                                code.ObjectKey = control.ControlKey;
                                code.ObjectValue = control.LabelValue;
                                code.IsRequired = control.IsRequired.Equals("T");
                                SetControlTypeInfo(code, (string)prop.GetValue(brokerCodesEntity), control.ControlType, control.DefaultValue, control.TextType, control.IsChecked);
                                brokerCodes.Add(code);
                            }
                        }
                    });

                    grantCodeControls.ForEach(control =>
                    {
                        foreach (var prop in grantCodesEntity.GetType().GetProperties())
                        {
                            if (control.ControlKey == prop.Name)
                            {
                                var code = new GeneralCodes();
                                code.Id = control.Id.ToInt();
                                code.ObjectKey = control.ControlKey;
                                code.ObjectValue = control.LabelValue;
                                code.IsRequired = control.IsRequired.Equals("T");
                                SetControlTypeInfo(code, (string)prop.GetValue(grantCodesEntity), control.ControlType, control.DefaultValue, control.TextType, control.IsChecked);
                                grantCodes.Add(code);
                            }
                        }
                    });

                    // Default values will not have a web site object record but the grant code values still need to be displayed
                    if (grantCodesEntity.GRANTCODE1 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE1"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE1", ObjectValue = "GRANT FIELD 1", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE1 });
                    }
                    if (grantCodesEntity.GRANTCODE2 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE2"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE2", ObjectValue = "GRANT FIELD 2", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE2 });
                    }
                    if (grantCodesEntity.GRANTCODE3 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE3"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE3", ObjectValue = "GRANT FIELD 3", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE3 });
                    }
                    if (grantCodesEntity.GRANTCODE4 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE4"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE4", ObjectValue = "GRANT FIELD 4", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE4 });
                    }
                    if (grantCodesEntity.GRANTCODE5 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE5"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE5", ObjectValue = "GRANT FIELD 5", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE5 });
                    }
                    if (grantCodesEntity.GRANTCODE6 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE6"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE6", ObjectValue = "GRANT FIELD 6", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE6 });
                    }
                    if (grantCodesEntity.GRANTCODE7 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE7"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE7", ObjectValue = "GRANT FIELD 7", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE7 });
                    }
                    if (grantCodesEntity.GRANTCODE8 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE8"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE8", ObjectValue = "GRANT FIELD 8", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE8 });
                    }
                    if (grantCodesEntity.GRANTCODE9 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE9"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE9", ObjectValue = "GRANT FIELD 9", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE9 });
                    }
                    if (grantCodesEntity.GRANTCODE10 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE10"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE10", ObjectValue = "GRANT FIELD 10", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE10 });
                    }

                    award.BrokerData = new BrokerData { BrokerCodes = brokerCodes };
                    award.GrantCodes = grantCodes;

                    //connectorKeyValues Grant section 
                    var connectorKeyValues = new List<GeneralCodes>();
                    if (context.EMS_CONNECTOR_GRANT_PROPS.FirstOrDefault(a => a.GRANTID == awardId) != null)
                    {
                        var joinPropsKeyKeyName = (
                            from gp in context.EMS_CONNECTOR_GRANT_PROPS.Where(a => a.GRANTID == awardId)
                            join k in context.EMS_CONNECTOR_KEYS on gp.CONNECTORKEYID equals k.CONNECTORKEYID
                            join kn in context.EMS_CONNECTOR_KEYNAMES on k.CONNECTORKEYNAMEID equals kn.CONNECTORKEYNAMEID
                            where k.CONNECTORID == connectorId
                            select new
                            {
                                PropId = gp.CONNECTORGRANTPROPID,
                                KeyId = k.CONNECTORKEYID,
                                KeyName = kn.KEYNAME,
                                Value = gp.VALUE
                            }).OrderBy(a => a.KeyName).ToList();

                        foreach (var dat in joinPropsKeyKeyName)
                        {
                            var code = new GeneralCodes() { Id = dat.PropId.ToInt(), ObjectKey = dat.KeyName.ToUpper(), ObjectValue = dat.KeyName, ControlType = "text", IsRequired = false, ValueFromCode = dat.Value };
                            if (truths.IndexOf(dat.Value) == -1)
                            {
                                code.ControlType = "text";
                            }
                            else
                            {
                                code.ControlType = "checkbox";
                                code.CheckboxValueFromCode = code.IsChecked = (dat.Value == "Y" || dat.Value.ToLower() == "true") ? true : false;
                            }
                            connectorKeyValues.Add(code);
                        }
                        award.ConnectorKeyValues = connectorKeyValues;
                    }

                    if ((award.ConnectorKeyValues?.Any() != true ||
                        award.ConnectorKeyValues.Where(item => item.ObjectKey.Equals("JOURNAL ENTRY")).Any() != true) &&
                        award.ShowReturnExerciseToBroker)
                    {
                        var code = new GeneralCodes() { Id = 0, ObjectKey = "JOURNAL ENTRY", ObjectValue = "Journal Entry", ControlType = "checkbox", IsRequired = false, ValueFromCode = "N" };
                        connectorKeyValues.Add(code);
                        award.ConnectorKeyValues = connectorKeyValues;
                    }

                    // only load award labels for single awards as it is a very expensive operation
                    var modificationLinks = GetModificationLinks(awardId.ToInt(), "O");
                    award.LinkedCancelledGrant = modificationLinks["CancelledAwardNumber"];
                    award.LinkedRegrant = modificationLinks["RegrantAwardNumber"];
                    award.AwardLabels = GetAwardLabels(entity.Id.ToInt(), "O");

                    award.FairValueOverrides = GetOptionFairValueOverrides(awardId.Value);
                    award.ExpenseOverrides = GetOptionExpenseOverrides(awardId.Value);
                    award.ForfeitureRateOverrides = GetForfeitureOverrides(companyId, awardId.Value);
                    award.ServicePeriodOverrides = GetOptionServicePeriodOverrides(awardId.Value, award.IsPerformanceHybridEnabled);
                    award.Cancellations = GetStockOptionCancellationDetails(companyId, awardId.Value);
                    award.TerminationOverrides = GetTerminationOverridesForOptionGrant(companyId, awardId.Value);

                    award.PlanProvisionOverride.TerminationOverrides = GetStockOptionTermConfigs(awardId.Value, award.PlanId, companyId, entity.AwardType);

                    award.CustomExpensingDates = GetCustomExpensingDatesOption(companyId, awardId.ToInt());

                    var stockOption = award as IPerformanceStockOption;
                    if (stockOption != null)
                    {
                        stockOption.PerformanceCycleSegments = GetPerformanceCycleSegments(stockOption.Id, true,
                            stockOption.AwardType);

                        stockOption.VestingSchedules = GetVestingSchedule(stockOption.VestingScheduleId,
                            VestGrantType.PerformanceStockOptions, awardId.Value, stockOption.AwardType,
                            stockOption.PerformanceScheduleId, companyId);

                        var schedule = stockOption.VestingSchedules.FirstOrDefault(a => a.VestingStart == stockOption.VestingSchedules.Max(b => b.VestingStart));
                        if (schedule != null)
                        {
                            stockOption.PerformanceCycleSegments.ForEach(segment =>
                            {
                                segment.VestDate = schedule.VestingSegments.Max(a => a.VestDate);
                                segment.AccountingEffectiveDate = schedule.VestingSegments.Max(a => a.DatePerformanceFactorApplied?.Date);
                            });
                        }
                    }
                    else
                    {
                        award.VestingSchedules = GetVestingSchedule(award.VestingScheduleId, VestGrantType.StockOptions,
                            awardId.Value, award.AwardType, null, companyId);
                    }
                }

                awards.Add((T)award);
            }

            return awards;
        }

        [Trace]
        private void MapAndPersistMobilityTaxItems(BS__EMS_OPTION_GRANT option, IList<MobilityTaxItem> modelsToPersist)
        {
            // Update existing entities
            // 1. Update existing entities based on ID
            var matchedEntities = modelsToPersist.Where(m => m.Id.HasValue)
               .Join(option.EMS_GRANT_MOBILITY_TAXATION,
                     model => model.Id.Value,
                     entity => entity.ID,
                     (model, entity) => new { model, entity });

            foreach (var pair in matchedEntities)
            {
                MapMobilityTaxItemToEntity(pair.model, pair.entity);
            }

            // 2. Delete entities not present in modelsToPersist using composite key
            var entitiesToDelete = option.EMS_GRANT_MOBILITY_TAXATION
                .Where(entity => !modelsToPersist.Any(model =>
                    model.GrantId == entity.GRANTID &&
                    model.TaxGroupLookupId == entity.TAXGROUPLOOKUPID &&
                    model.FromDate.Date == entity.FROMDATE.Date &&
                    model.ToDate.Date == entity.TODATE.Date &&
                    model.SegmentNumber == entity.SEGMENTNUMBER)) // Include this if it's part of the key
                .ToList();

            foreach (var entity in entitiesToDelete)
            {
                context.EMS_GRANT_MOBILITY_TAXATION.Remove(entity);
            }


            // 3. Create new entities for models without IDs
            var newModels = modelsToPersist
                .Where(m => !m.Id.HasValue)
                .ToList();

            foreach (var model in newModels)
            {
                var newEntity = MapMobilityTaxItemToEntity(model);
                context.EMS_GRANT_MOBILITY_TAXATION.Add(newEntity);
            }


        }

        [Trace]
        private void MapAndPersistMobilityTaxItems(EMS_RS_AWARD award, IList<MobilityTaxItem> modelsToPersist)
        {
            // 1. Update existing records 

            var matchedEntities = modelsToPersist.Where(m => m.Id.HasValue)
                .Join(award.EMS_GRANT_MOBILITY_TAXATION,
                      model => model.Id.Value,
                      entity => entity.ID,
                      (model, entity) => new { model, entity });

            foreach (var pair in matchedEntities)
            {
                MapMobilityTaxItemToEntity(pair.model, pair.entity);
            }

            // 2. Delete entities missing in modelsToPersist (based on composite key)
            //var existingEntities = award.EMS_GRANT_MOBILITY_TAXATION.ToList();

            var entitiesToDelete = award.EMS_GRANT_MOBILITY_TAXATION
                .Where(entity => !modelsToPersist.Any(model =>
                    model.RsAwardId == entity.RSAWARDID &&
                    model.Id == entity.ID &&
                    model.SegmentNumber == entity.SEGMENTNUMBER))
                .ToList();

            foreach (var entity in entitiesToDelete)
            {
                context.EMS_GRANT_MOBILITY_TAXATION.Remove(entity);
            }

            // 3. Add new entities (no ID present)
            var newModels = modelsToPersist.Where(m => !m.Id.HasValue).ToList();

            foreach (var model in newModels)
            {
                var newEntity = MapMobilityTaxItemToEntity(model);
                context.EMS_GRANT_MOBILITY_TAXATION.Add(newEntity);
            }


        }

        [Trace]
        private IList<MobilityTaxItem> MapMobilityTaxItems(IEnumerable<EMS_GRANT_MOBILITY_TAXATION> entities)
        {
            return entities.Select(e => new MobilityTaxItem
            {
                CalculatedMobility = e.CALCULATEDMOBILITY,
                FromDate = e.FROMDATE,
                GrantId = e.GRANTID?.ToInt(),
                Id = e.ID,
                ManualMobility = e.MANUALMOBILITY,
                RsAwardId = e.RSAWARDID?.ToInt(),
                TaxGroupLookupId = e.TAXGROUPLOOKUPID.ToInt(),
                TaxGroupName = e.TaxGroupLookup.VALUE,
                ToDate = e.TODATE,
                SegmentNumber = e.SEGMENTNUMBER,
                VestDate = e.VESTDATES,
                Numerator = e.NUMERATOR,
                Denominator = e.DENOMINATOR,
                MobilitySettingType = e.MOBILITYSETTINGTYPE

            })
                .ToList();
        }

        [Trace]
        private EMS_GRANT_MOBILITY_TAXATION MapMobilityTaxItemToEntity(MobilityTaxItem item, EMS_GRANT_MOBILITY_TAXATION entity = null)
        {
            if (entity == null)
            {
                entity = new EMS_GRANT_MOBILITY_TAXATION();
            }

            if (item.Id.HasValue)
            {
                entity.ID = item.Id.Value;
            }

            entity.CALCULATEDMOBILITY = item.CalculatedMobility;
            entity.FROMDATE = item.FromDate;
            entity.GRANTID = item.GrantId;
            entity.MANUALMOBILITY = item.ManualMobility;
            entity.RSAWARDID = item.RsAwardId;
            entity.TAXGROUPLOOKUPID = item.TaxGroupLookupId;
            entity.TODATE = item.ToDate;
            entity.SEGMENTNUMBER = item.SegmentNumber;
            entity.VESTDATES = item.VestDate;
            entity.NUMERATOR = item.Numerator;
            entity.DENOMINATOR = item.Denominator;
            entity.MOBILITYSETTINGTYPE = item.MobilitySettingType;

            return entity;
        }

        [Trace]
        private GeneralCodes GetGrantControl(decimal controlId, string controlKey, string controlLabel, string controlIsRequired, string controlType, string controlDefault,
            string textType, string controlIsChecked, EMS_AWARD_GRANT_CODE grantCodesEntity)
        {
            var code = new GeneralCodes();
            code.Id = controlId.ToInt();
            code.ObjectKey = controlKey;
            code.ObjectValue = controlLabel;
            code.IsRequired = controlIsRequired.Equals("T");
            switch (controlKey)
            {
                case "GRANTCODE1":
                    SetControlTypeInfo(code, grantCodesEntity.GRANTCODE1, controlType, controlDefault, textType, controlIsChecked);
                    break;
                case "GRANTCODE2":
                    SetControlTypeInfo(code, grantCodesEntity.GRANTCODE2, controlType, controlDefault, textType, controlIsChecked);
                    break;
                case "GRANTCODE3":
                    SetControlTypeInfo(code, grantCodesEntity.GRANTCODE3, controlType, controlDefault, textType, controlIsChecked);
                    break;
                case "GRANTCODE4":
                    SetControlTypeInfo(code, grantCodesEntity.GRANTCODE4, controlType, controlDefault, textType, controlIsChecked);
                    break;
                case "GRANTCODE5":
                    SetControlTypeInfo(code, grantCodesEntity.GRANTCODE5, controlType, controlDefault, textType, controlIsChecked);
                    break;
                case "GRANTCODE6":
                    SetControlTypeInfo(code, grantCodesEntity.GRANTCODE6, controlType, controlDefault, textType, controlIsChecked);
                    break;
                case "GRANTCODE7":
                    SetControlTypeInfo(code, grantCodesEntity.GRANTCODE7, controlType, controlDefault, textType, controlIsChecked);
                    break;
                case "GRANTCODE8":
                    SetControlTypeInfo(code, grantCodesEntity.GRANTCODE8, controlType, controlDefault, textType, controlIsChecked);
                    break;
                case "GRANTCODE9":
                    SetControlTypeInfo(code, grantCodesEntity.GRANTCODE9, controlType, controlDefault, textType, controlIsChecked);
                    break;
                default:
                    SetControlTypeInfo(code, grantCodesEntity.GRANTCODE10, controlType, controlDefault, textType, controlIsChecked);
                    break;
            }

            return code;
        }

        [Trace]
        private void SetControlTypeInfo(GeneralCodes generalCode, string code, string controlType, string defaultValue, string textType, string isChecked)
        {
            //TODO: this only works for check box and text box. needs to be updated for all the option
            if (controlType.Equals("C"))
            {
                generalCode.ControlType = "checkbox";
                generalCode.CheckboxValueFromCode = code != null
                    ? code.Equals("T") || code.Equals("true")
                    : (isChecked?.Equals("T") ?? false);
            }

            if (controlType.Equals("T") || string.IsNullOrEmpty(generalCode.ControlType))
            {
                generalCode.ControlType = "text";
                generalCode.ValueFromCode = code ?? defaultValue;
            }
        }

        [Trace]
        private void UpdateGrantCodes(IStockOption entity, int userId, int companyId)
        {
            if (entity.BrokerData != null && entity.BrokerData.BrokerCodes.Any())
            {
                var code = context.EMS_OPTION_GRANT_BROKER_CODES.FirstOrDefault(a => a.GRANTID == entity.Id);
                if (code == null)
                {
                    code = new EMS_OPTION_GRANT_BROKER_CODES { GRANTID = entity.Id };
                    context.EMS_OPTION_GRANT_BROKER_CODES.Add(code);
                }

                if (entity.BrokerData.BrokerCodes[0].ObjectKey == "BROKERCODE1")
                {
                    code.BROKERCODE1 = UpdateBrokerSettingsWithBrokerCode(entity.BrokerData.BrokerCodes[0]);
                }

                /* Commented out in case they want to add usage of broker codes 2 - 10 in the future
                entity.BrokerData.BrokerCodes.ForEach(brokerCode =>
                {
                    switch (brokerCode.ObjectKey)
                    {
                        case "BROKERCODE1":
                            code.BROKERCODE1 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE2":
                            code.BROKERCODE2 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE3":
                            code.BROKERCODE3 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE4":
                            code.BROKERCODE4 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE5":
                            code.BROKERCODE5 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE6":
                            code.BROKERCODE6 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE7":
                            code.BROKERCODE7 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE8":
                            code.BROKERCODE8 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE9":
                            code.BROKERCODE9 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        default:
                            code.BROKERCODE10 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                    }
                }); */

                code.LASTMODDATETIME = DateTime.Now;
            }

            if (entity.GrantCodes != null && entity.GrantCodes.Any())
            {
                var codeAward = context.EMS_AWARD_GRANT_CODES.FirstOrDefault(a => a.COMPANYID == companyId && a.GRANTAWARDID == entity.Id && a.AWARDTYPE == "O");
                if (codeAward == null)
                {
                    codeAward = new EMS_AWARD_GRANT_CODE { COMPANYID = companyId, GRANTAWARDID = entity.Id, AWARDTYPE = "O" };
                    context.EMS_AWARD_GRANT_CODES.Add(codeAward);
                }

                entity.GrantCodes.ForEach(grantCode =>
                {
                    switch (grantCode.ObjectKey)
                    {
                        case "GRANTCODE1":
                            codeAward.GRANTCODE1 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE2":
                            codeAward.GRANTCODE2 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE3":
                            codeAward.GRANTCODE3 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE4":
                            codeAward.GRANTCODE4 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE5":
                            codeAward.GRANTCODE5 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE6":
                            codeAward.GRANTCODE6 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE7":
                            codeAward.GRANTCODE7 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE8":
                            codeAward.GRANTCODE8 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE9":
                            codeAward.GRANTCODE9 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        default:
                            codeAward.GRANTCODE10 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                    }
                });

                codeAward.LASTMODDATETIME = DateTime.Now;
            }

            // update connectorKeyValues 
            if (entity.ConnectorKeyValues != null && entity.ConnectorKeyValues.Any())
            {
                entity.ConnectorKeyValues.ForEach(connectorKeyValue =>
                {
                    if (connectorKeyValue.Id == 0 && connectorKeyValue.ObjectKey.Equals("JOURNAL ENTRY"))
                    {
                        var saveResult = new SaveResult();

                        var Id = context.Database.SqlQuery<long>("SELECT SEQ_EMS_CONNECTOR_GRANT_AWARD_PROP.nextval  FROM DUAL").FirstOrDefault();
                        var connectorId = context.Database.SqlQuery<int?>($"select pkg_ems_broker_interface.f_get_default_connector({companyId}) from dual").FirstOrDefault();
                        var connectorKeyNameId = context.Database.SqlQuery<int?>("select connectorkeynameid from ems_connector_keyname where upper(keyname) = 'JOURNAL ENTRY'").FirstOrDefault();
                        var connectorKeyId = context.Database.SqlQuery<int?>($"select connectorkeyid from ems_connector_key where connectorid = ({connectorId}) " +
                            $"and connectorkeynameid = ({connectorKeyNameId})").FirstOrDefault();
                        if (connectorKeyId == null)
                        {
                            connectorKeyId = context.Database.SqlQuery<int>("SELECT SEQ_EMS_CONNECTOR_KEY.nextval FROM DUAL").FirstOrDefault();
                            var connectorKeyProp = new EMS_CONNECTOR_KEY
                            {
                                CONNECTORKEYID = connectorKeyId.ToDecimal(),
                                CONNECTORID = connectorId.ToDecimal(),
                                CONNECTORKEYNAMEID = connectorKeyNameId.ToDecimal(),
                                LASTMODIFIEDDATE = DateTime.Now
                            };
                            context.EMS_CONNECTOR_KEYS.Add(connectorKeyProp);
                            context.SaveChanges();
                        }
                        var grantProp = new EMS_CONNECTOR_GRANT_PROP
                        {
                            CONNECTORGRANTPROPID = Id,
                            GRANTID = entity.Id,
                            CONNECTORKEYID = connectorKeyId.ToDecimal(),
                            VALUE = TranslateConnectorKeyValue(connectorKeyValue.CheckboxValueFromCode, connectorKeyValue.ValueFromCode),
                            LASTMODIFIEDDATE = DateTime.Now
                        };
                        context.EMS_CONNECTOR_GRANT_PROPS.Add(grantProp);
                        context.SaveChanges();
                    }
                    else
                    {
                        var prop = context.EMS_CONNECTOR_GRANT_PROPS.FirstOrDefault(gp => gp.CONNECTORGRANTPROPID == connectorKeyValue.Id && gp.GRANTID == entity.Id);
                        if (prop != null)
                        {
                            if (truths.IndexOf(connectorKeyValue.ValueFromCode) == -1)
                                prop.VALUE = connectorKeyValue.ValueFromCode;
                            else
                                prop.VALUE = TranslateConnectorKeyValue(connectorKeyValue.CheckboxValueFromCode, connectorKeyValue.ValueFromCode);
                            prop.LASTMODIFIEDDATE = DateTime.Now;
                        }
                    }
                });
            }
        }

        [Trace]
        private string TranslateConnectorKeyValue(bool isChecked, string oldValue)
        {
            if (oldValue.Length == 1)
            {
                return isChecked ? "Y" : "N";
            }
            else
            {
                return isChecked ? "true" : "false";
            }
        }

        [Trace]
        private void UpdateGrantCodes(IRestrictedAward entity, int userId, int companyId)
        {
            if (entity.BrokerData != null && entity.BrokerData.BrokerCodes.Any())
            {
                var code = context.EMS_RS_AWARD_BROKER_CODES.FirstOrDefault(a => a.AWARDID == entity.Id);
                if (code == null)
                {
                    code = new EMS_RS_AWARD_BROKER_CODES { AWARDID = entity.Id };
                    context.EMS_RS_AWARD_BROKER_CODES.Add(code);
                }

                if (entity.BrokerData.BrokerCodes[0].ObjectKey == "BROKERCODE1")
                {
                    code.BROKERCODE1 = UpdateBrokerSettingsWithBrokerCode(entity.BrokerData.BrokerCodes[0]);
                }

                /* Commented out in case they want to add usage of broker codes 2 - 10 in the future
                entity.BrokerData.BrokerCodes.ForEach(brokerCode =>
                {
                    switch (brokerCode.ObjectKey)
                    {
                        case "BROKERCODE1":
                            code.BROKERCODE1 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE2":
                            code.BROKERCODE2 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE3":
                            code.BROKERCODE3 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE4":
                            code.BROKERCODE4 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE5":
                            code.BROKERCODE5 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE6":
                            code.BROKERCODE6 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE7":
                            code.BROKERCODE7 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE8":
                            code.BROKERCODE8 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        case "BROKERCODE9":
                            code.BROKERCODE9 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                        default:
                            code.BROKERCODE10 = UpdateBrokerSettingsWithBrokerCode(brokerCode);
                            break;
                    }
                }); */

                code.LASTMODDATETIME = DateTime.Now;
            }

            if (entity.GrantCodes != null && entity.GrantCodes.Any())
            {
                var codeAward = context.EMS_AWARD_GRANT_CODES.FirstOrDefault(a => a.COMPANYID == companyId && a.GRANTAWARDID == entity.Id && a.AWARDTYPE == "R");
                if (codeAward == null)
                {
                    codeAward = new EMS_AWARD_GRANT_CODE { COMPANYID = companyId, GRANTAWARDID = entity.Id, AWARDTYPE = "R" };
                    context.EMS_AWARD_GRANT_CODES.Add(codeAward);
                }

                entity.GrantCodes.ForEach(grantCode =>
                {
                    switch (grantCode.ObjectKey)
                    {
                        case "GRANTCODE1":
                            codeAward.GRANTCODE1 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE2":
                            codeAward.GRANTCODE2 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE3":
                            codeAward.GRANTCODE3 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE4":
                            codeAward.GRANTCODE4 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE5":
                            codeAward.GRANTCODE5 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE6":
                            codeAward.GRANTCODE6 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE7":
                            codeAward.GRANTCODE7 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE8":
                            codeAward.GRANTCODE8 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        case "GRANTCODE9":
                            codeAward.GRANTCODE9 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                        default:
                            codeAward.GRANTCODE10 = UpdateBrokerSettingsWithBrokerCode(grantCode);
                            break;
                    }
                });

                codeAward.LASTMODDATETIME = DateTime.Now;
            }

            // update connectorKeyValues 
            if (entity.ConnectorKeyValues != null && entity.ConnectorKeyValues.Any())
            {
                entity.ConnectorKeyValues.ForEach(connectorKeyValue =>
                {
                    if (connectorKeyValue.Id == 0 && connectorKeyValue.ObjectKey.Equals("JOURNAL ENTRY"))
                    {
                        var saveResult = new SaveResult();

                        var Id = context.Database.SqlQuery<long>("SELECT SEQ_EMS_CONNECTOR_GRANT_AWARD_PROP.nextval FROM DUAL").FirstOrDefault();
                        var connectorId = context.Database.SqlQuery<int?>($"select pkg_ems_broker_interface.f_get_default_connector({companyId}) from dual").FirstOrDefault();
                        var connectorKeyNameId = context.Database.SqlQuery<int?>("select connectorkeynameid from ems_connector_keyname where upper(keyname) = 'JOURNAL ENTRY'").FirstOrDefault();
                        var connectorKeyId = context.Database.SqlQuery<int?>($"select connectorkeyid from ems_connector_key where connectorid = ({connectorId}) " +
                            $"and connectorkeynameid = ({connectorKeyNameId})").FirstOrDefault();
                        if (connectorKeyId == null)
                        {
                            connectorKeyId = context.Database.SqlQuery<int>("SELECT SEQ_EMS_CONNECTOR_KEY.nextval FROM DUAL").FirstOrDefault();
                            var connectorKeyProp = new EMS_CONNECTOR_KEY
                            {
                                CONNECTORKEYID = connectorKeyId.ToDecimal(),
                                CONNECTORID = connectorId.ToDecimal(),
                                CONNECTORKEYNAMEID = connectorKeyNameId.ToDecimal(),
                                LASTMODIFIEDDATE = DateTime.Now
                            };
                            context.EMS_CONNECTOR_KEYS.Add(connectorKeyProp);
                            context.SaveChanges();
                        }
                        var awardProp = new EMS_CONNECTOR_AWARD_PROP
                        {
                            CONNECTORAWARDPROPID = Id,
                            RSAWARDID = entity.Id,
                            CONNECTORKEYID = connectorKeyId.ToDecimal(),
                            VALUE = TranslateConnectorKeyValue(connectorKeyValue.CheckboxValueFromCode, connectorKeyValue.ValueFromCode),
                            LASTMODIFIEDDATE = DateTime.Now
                        };
                        context.EMS_CONNECTOR_AWARD_PROPS.Add(awardProp);
                        context.SaveChanges();
                    }
                    else
                    {
                        var prop = context.EMS_CONNECTOR_AWARD_PROPS.FirstOrDefault(gp => gp.CONNECTORAWARDPROPID == connectorKeyValue.Id && gp.RSAWARDID == entity.Id);
                        if (prop != null)
                        {
                            if (truths.IndexOf(connectorKeyValue.ValueFromCode) == -1)
                                prop.VALUE = connectorKeyValue.ValueFromCode;
                            else
                                prop.VALUE = TranslateConnectorKeyValue(connectorKeyValue.CheckboxValueFromCode, connectorKeyValue.ValueFromCode);
                            prop.LASTMODIFIEDDATE = DateTime.Now;
                        }
                    }
                });
            }
        }

        [Trace]
        private string UpdateBrokerSettingsWithBrokerCode(GeneralCodes userCode)
        {
            string result = null;
            switch (userCode.ControlType)
            {
                case "checkbox":
                    result = userCode.CheckboxValueFromCode.ToString().ToLower();
                    break;
                case "text":
                default:
                    result = userCode.ValueFromCode;
                    break;
            }
            return result;
        }

        [Trace]
        public decimal GetOptionsSharesOutstandingOnDate(int companyId, decimal awardId, DateTime asOfDate)
        {
            var filters = new Dictionary<string, List<string>>();
            filters.Add("id", new List<string>(new string[] { awardId.ToString() }));

            var awardAndOptions = new List<IAward>();

            var optionsPredicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            optionsPredicate = optionsPredicate.And(x => x.COMPANYID == companyId);

            var optionsFilterPredicate = BuildOptionFilterPredicate(filters, companyId);
            optionsPredicate = optionsPredicate.And(optionsFilterPredicate);

            var badExerCodes = new[] { "M", "P", "C" };
            var stockOptions =
                context.BS__EMS_OPTION_GRANTS.AsExpandable().Where(optionsPredicate).Select(x => new AwardAndOption()
                {
                    Id = (int)x.GRANTID,
                    ShareBalance = OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate),
                    CancelledShares = OracleFunctions.F_WRAP_OPTION_SHARES_CANCELLED(x.GRANTID, asOfDate, "ALL"),
                    SharesGranted = x.SHARESGRANTED.Value,
                    SharesVested = OracleFunctions.F_EMS_GET_SHARES_VESTED(x.GRANTID, "O", asOfDate, "Y", "N", "Y"),
                    ExercisedShares = (decimal?)
                        x.BS__EMS_STOCK_OPTION_EXERCISE.Where(y => !badExerCodes.Contains(y.STATUS) && y.TRANSCODE == "EXER" && y.EXERCISEDATE <= asOfDate).Sum(y => y.SHARESEXERCISED),
                });

            var optionEntities = new List<AwardAndOption>();
            optionEntities = stockOptions.ToList();

            var ShareBalanceResult = optionEntities.Select(x => new
            {
                ShareBalance = (x.SharesGranted - x.ExercisedShares.ToDecimal() - x.CancelledShares > 0) ? x.SharesGranted - x.ExercisedShares.ToDecimal() - x.CancelledShares : 0
            });
            return ShareBalanceResult.ToList().First().ShareBalance ?? 0;
        }

        [Trace]
        public decimal GetAwardSharesOutstandingOnDate(int companyId, decimal awardId, DateTime asOfDate)
        {
            var filters = new Dictionary<string, List<string>>();
            filters.Add("id", new List<string>(new string[] { awardId.ToString() }));

            var awardAndOptions = new List<IAward>();

            var awardsPredicate = PredicateBuilder.True<EMS_RS_AWARD>();
            var awardFilterPredicate = BuildAwardFilterPredicate(filters, companyId);

            awardsPredicate = awardsPredicate.And(x => x.COMPANYID == companyId);
            awardsPredicate = awardsPredicate.And(awardFilterPredicate);

            var awards = context.EMS_RS_AWARDS.AsExpandable().Where(awardsPredicate).Select(x => new AwardAndOption()
            {
                CancelledShares = OracleFunctions.F_EMS_RS_GET_SHARES_FORF(x.RSAWARDID, x.AWARDDATE.Value, asOfDate),
                SharesGranted = x.SHARESORUNITSISSUED ?? 0,
                SharesVested = (decimal?)OracleFunctions.F_EMS_GET_SHARES_VESTED(x.RSAWARDID, "R", asOfDate, "Y", "N", "Y") ?? 0
            });

            var awardEntities = new List<AwardAndOption>();
            awardEntities = awards.ToList();

            var ShareBalanceResult = awardEntities.Select(x => new
            {
                ShareBalance = (x.SharesGranted - x.SharesVested.ToDecimal() - x.CancelledShares > 0) ? x.SharesGranted - x.SharesVested.ToDecimal() - x.CancelledShares : 0
            });
            return ShareBalanceResult.Any() ? ShareBalanceResult.ToList().First().ShareBalance ?? 0 : 0;
        }

        [Trace]
        private List<T> QueryRestrictedAwards<T>(int companyId, int pageSize, int page,
                Expression<Func<EMS_RS_AWARD, bool>> predicate, int? awardId = null, string sortColumn = "Id", bool sortDescending = false, DateTime? cancellationDate = null) where T : IRestrictedAward
        {
            var asOfDate = DateTime.Now.Date;
            var isMulticurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);

            var entities = context.EMS_RS_AWARDS
                .AsExpandable().Where(predicate)
                .Include(o => o.EMS_GRANT_MOBILITY_TAXATION.Select(t => t.TaxGroupLookup))
                .Include(o => o.EMS_RS_TERM_RVS.Select(t => t.TERMINATION_TYPE))
                .Include(o => o.EMS_RS_TERM_RVS.Select(t => t.FLIP_TERMINATION_TYPE))
                .Select(x => new
                {
                    Id = x.RSAWARDID,
                    AwardType = x.RESTRICTEDSTOCKTYPECODE,
                    PerfAwardTypeCode = x.PERFAWARDTYPEID,
                    CompanyId = x.COMPANYID,
                    AwardDate = x.AWARDDATE,
                    SharesIssues = x.SHARESORUNITSISSUED ?? 0,
                    PurchasePrice = x.PURCHASEPRICE,
                    MarketPriceAtAward = x.MARKETPRICEATAWARD,
                    StockExchangeCurrency = x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY,
                    VestingTemplateId = x.VESTINGTEMPLATEID,
                    VestingScheduleId = x.VESTINGSCHEDULEID,
                    ReleaseDate = x.RELEASEDATE,
                    ReleaseAtTerm = x.RELEASEATTERMINATIONFLAG,
                    Take83bElection = x.TAKE83BELECTION,
                    FilingDate83b = x.ELECTION83BFILINGDATE,
                    AwardStatus = x.STATUS,
                    AwardNumber = x.AWARDNUMBER,
                    CreateDate = x.CREATEDATE,
                    PlanId = x.STOCKOPTIONPLANID,
                    PlanName = x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME,
                    CancellationExpenseTreatment = x.BS__EMS_STOCK_OPTION_PLAN.CANCELLATIONEXPENSETREATMENT,
                    VestingStartDate = x.VESTINGSTARTDATE,
                    VestingEndDate = x.VESTINGSTOPDATE,
                    GrantPackageCode =
                context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.GRANTPACKAGECODEID).Max(y => y.VALUE),
                    GrantSetupCode = x.GRANTACTIONSETUPCODE,
                    SpecialInstructionsCode = x.SPECIALINSTRUCTIONSCODE,
                    GrantActionStatusCode = x.GRANTACTIONSTATUSCODE,
                    TransferOut = context.EMS_GRANT_TRANSFERS
                       .Where(t => t.PARENTAWARDID == x.RSAWARDID && t.TRANSFERDATE <= asOfDate)
                       .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0,

                    TransferIn = context.EMS_GRANT_TRANSFERS
                        .Where(t => t.AWARDID == x.RSAWARDID)
                        .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0,
                    GrantActionStatusChangedByLoginId = context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID).Max(z => z.LOGINID),
                    GrantActionStatusChangedByFirst =
                context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID)
                    .Max(y => y.BS__EMS_CONTACT_INFO.FIRSTNAME),
                    GrantActionStatusChangedByLast =
                context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID)
                    .Max(y => y.BS__EMS_CONTACT_INFO.LASTNAME),
                    GrantActionStatusChangedByName = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID.Value, "A", null, null),
                    GrantActionStatusChangedByDate = x.GRANTACTIONCHANGEDATETIME,
                    DEUCode = x.DIVEQUIV,
                    SysEntryDate = x.SYSENTRYDATE,
                    EquityholderId = x.EQUITYHOLDERID,
                    ExpenseStartDateFlag = x.EXPENSINGSTARTDATEFLAG,
                    Comment = x.AWARDCOMMENT,
                    RetireEligDate = x.RETELIGIBILITYDATE,
                    Ruleuid = x.RULEUID,
                    ReRuleName = x.BS__EMS_COMPANY_RULE_RETIREMENTELIGIBILITY != null ? x.BS__EMS_COMPANY_RULE_RETIREMENTELIGIBILITY.RULEID : null,
                    TaxationREDate = x.TAXATIONREDATE,
                    TaxationRuleuid = x.TAXATIONRULEUID,
                    TaxReRuleName = x.BS__EMS_COMPANY_RULE_TAXATIONRETIREMENTELIGIBILITY != null ? x.BS__EMS_COMPANY_RULE_TAXATIONRETIREMENTELIGIBILITY.RULEID : null,
                    SuspensionTypeFlag = x.SUSPENDVESTPROCESS,
                    SuspendEffectiveDate = x.SUSPENDEFFECTDATE,
                    SuspendReleaseDate = x.SUSPENDRELEASEDATE,
                    AcctMethodCode = x.ACCOUNTINGMETHODCODE,
                    GrantActionDate = x.GRANTACTIONACCEPTBYDATE,
                    //ShareBalance = OracleFunctions.F_EMS_RS_SHARE_BALANCE(x.RSAWARDID, cancellationDate.HasValue ? cancellationDate.Value : asOfDate, "N", "Y"),
                    ShareBalance = OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.RSAWARDID, asOfDate),
                    CancelledShares = OracleFunctions.F_EMS_RS_GET_SHARES_FORF(x.RSAWARDID, x.AWARDDATE.Value, asOfDate),
                    LinkedCancelledGrantId = x.CANCELLEDAWARDID,
                    LinkedRegrantId = x.REGRANTAWARDID,
                    AccelFlag = x.ACCELERATEVESTOVERRIDE,
                    AccelYears = x.ACCELERATEVESTADDITIONALYEARS,
                    ParticipateInEarnings = x.PARTICIPATEINEARNINGS,
                    TaxationRetirementEligible = x.TAXATIONRETIREMENTELIGIBLE,
                    TaxGroup = x.TaxGroup,
                    UseCustomExpensingDate = x.CUSTOMEXPENSINGDATEFLAG == "Y",
                    DoNotExpense = x.DONOTEXPENSE == "Y",
                    DeferRounding = x.ROUNDINGRULETODEFER,
                    DeferPercent = x.PERCENTTODEFER,
                    OriginalSharesAwarded = x.ORIGINALSHARESAWARDED,
                    EquityHolder = new
                    {
                        x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                        x.EMS_EQUITYHOLDER.COMPANYID,
                        x.EMS_EQUITYHOLDER.USERID,
                        x.EMS_EQUITYHOLDER.FIRSTNAME,
                        x.EMS_EQUITYHOLDER.MIDDLENAME,
                        x.EMS_EQUITYHOLDER.LASTNAME,
                        x.EMS_EQUITYHOLDER.OWNERNAME,
                        x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                        x.EMS_EQUITYHOLDER.NICKNAME,
                        x.EMS_EQUITYHOLDER.EMAILADDRESS,
                        x.EMS_EQUITYHOLDER.REFERENCEFIELD,
                        x.EMS_EQUITYHOLDER.RETELIGIBILITYDATE,
                        x.EMS_EQUITYHOLDER.TAXATIONREDATE,
                        x.EMS_EQUITYHOLDER.DATEOFBIRTH,
                        x.EMS_EQUITYHOLDER.TRANSFERAGENTACCOUNTNUMBER,
                        x.EMS_EQUITYHOLDER.PARTICIPANTCOMMENT,
                        HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(x.EMS_EQUITYHOLDER.EQUITYHOLDERID, "A", asOfDate),
                        StatusCode = OracleFunctions.F_EMS_EQH_LAST_VAL(x.EMS_EQUITYHOLDER.EQUITYHOLDERID, asOfDate, "STATUSCODE")
                    },
                    SharesReleased = (decimal?)OracleFunctions.F_EMS_RS_DIV_EQ_TOTAL_VESTED(x.RSAWARDID, asOfDate),
                    //SharesVested = (decimal?)OracleFunctions.F_EMS_GET_SHARES_VESTED(x.RSAWARDID, "R", asOfDate, "Y", "N", "Y"),
                    SharesVested = (decimal?)OracleFunctions.F_EMS_RS_SHARES_VESTED(x.RSAWARDID, asOfDate),
                    DeferredShares = (decimal?)x.EMS_RSU_DEFERRAL.Sum(y => y.SHARESDEFERRED + y.DESHARESDEFERRED),
                    TermDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID.Value, asOfDate),
                    MinimumSegmentMetricId = x.EMS_RS_AWARD_BANKING.Any() ? x.EMS_RS_AWARD_BANKING.Min(y => y.SEGMENTMETRICID) : 0,
                    PerfSchedule =
                x.PERFSCHEDULEID.HasValue
                    ? context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID)
                        .Max(y => y.SCHEDULENAME)
                    : "",
                    PerfScheduleId = x.PERFSCHEDULEID,
                    PerfTreatmentTypeCode = (decimal?)x.PERFTREATMENTTYPEID,
                    CancSharesPerf =
                (decimal?)OracleFunctions.F_WRAP_RS_SHARES_CANCELLED(x.RSAWARDID, x.VESTINGSTOPDATE ?? asOfDate, "ALL"),
                    IncShares =
                (decimal?)OracleFunctions.F_EMS_PERF_INCREMENTAL_SHARES(companyId, x.RSAWARDID, "R", asOfDate),
                    SharesWithheldForTaxes =
                x.EMS_RS_TAXABLE_EVENT.Any() ? x.EMS_RS_TAXABLE_EVENT.Sum(y => (decimal?)y.SHARESWITHHELDFORTAXES) : 0,
                    MinPerfFactor = x.MINIMUMPOSSIBLEMULTIPLIER,
                    MaxPerfFactor = x.MAXIMUMPOSSIBLEMULTIPLIER,
                    MinSegmentPerfFactor =
                x.EMS_RS_AWARD_BANKING.Any() ? x.EMS_RS_AWARD_BANKING.Min(y => (decimal?)y.MINPERFFACTOR) : 0,
                    MaxSegmentPerfFactor =
                x.EMS_RS_AWARD_BANKING.Any() ? x.EMS_RS_AWARD_BANKING.Max(y => (decimal?)y.MAXPERFFACTOR) : 0,
                    DEUsGranted = (decimal?)OracleFunctions.F_WRAP_PKG_DEU_TOTAL_AWARDED(x.RSAWARDID, asOfDate),
                    DEUsIncremental = (decimal?)OracleFunctions.F_WRAP_PKG_DEU_INC_BANKED(x.RSAWARDID, asOfDate),
                    DEUsCancelled = (decimal?)x.EMS_RS_AWARD_BANKING.Sum(y => y.CANCELLEDDEUS + (y.TARGETDEUSFORMETRIC - (y.DATEPROCESSED == null ? y.TARGETDEUSFORMETRIC : y.EVENTDEUSHARES))),
                    DEUsSchedToVest = (decimal?)OracleFunctions.F_WRAP_PKG_DEU_SCHED_VEST(x.RSAWARDID),
                    UnprocessedTargetDEUs =
                (decimal?)
                x.EMS_RS_AWARD_BANKING.Where(y => y.DATEPROCESSED == null || y.DATEPROCESSED < asOfDate)
                    .Sum(y => y.TARGETDEUSFORMETRIC),
                    UnprocessedIncrementalDEUs =
                (decimal?)
                x.EMS_RS_AWARD_BANKING.Where(y => y.DATEPROCESSED == null || y.DATEPROCESSED < asOfDate)
                    .Sum(y => y.INCREMENTALDEUS),
                    UnprocessedCancelledDEUs =
                (decimal?)
                x.EMS_RS_AWARD_BANKING.Where(y => y.DATEPROCESSED == null || y.DATEPROCESSED < asOfDate)
                    .Sum(y => y.CANCELLEDDEUS),
                    AutoGenerated =
                context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.AUTOGENERATED),
                    IsHybridModel =
                context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL) == "Y",
                    x.SHOWPENDINGONPARTICIPANTPORTAL,
                    IsPerformanceBased = x.EMS_RS_AWARD_BANKING.Any(),
                    PiuVestingType = x.PIUVESTINGTYPE,
                    PiuDistributionMethod = x.PIUDISTRIBUTIONMETHOD,
                    PiuReq100PctVesting = x.PIUREQ100PCTVESTING,
                    GrantPrice = x.GRANTPRICE,
                    ExitVestTriggerMultiple = x.EXITVESTTRIGGERMULTIPLE,
                    PiuPerformanceTrueUpProcessedDate = context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(y => y.VESTINGSCHEDULEID == x.VESTINGSCHEDULEID).Max(y => y.DATEPERFORMANCETRUEUPPROCESSED),
                    x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRPREFIXLOCATION,
                    x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRSUFFIXLOCATION,
                    x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRPREFIX,
                    x.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRSUFFIX,
                    StockProvisionPrefix = context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Where(a => a.STOCKOPTIONPLANID == x.STOCKOPTIONPLANID && a.OPTIONTYPECODE == x.RESTRICTEDSTOCKTYPECODE).Max(a => a.GRANTNBRPREFIX),
                    StockProvisionSuffix = context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Where(a => a.STOCKOPTIONPLANID == x.STOCKOPTIONPLANID && a.OPTIONTYPECODE == x.RESTRICTEDSTOCKTYPECODE).Max(a => a.GRANTNBRSUFFIX),
                    AwardExpirationDate = x.AWARDEXPIRATIONDATE,
                    ForfeitureMethod = OracleFunctions.F_WRAP_GET_FORFEITUREMETHOD(
                    (long)x.COMPANYID,
                     x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOOKUP_CATEG
                        .Where(lc => lc.EQUITYHOLDERID == x.EMS_EQUITYHOLDER.EQUITYHOLDERID
                                     && lc.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup)
                        .OrderByDescending(lc => lc.ASOFDATE)
                        .Select(lc => (long?)lc.BS__LOOKUP_VALUE.LOOKUPID)
                        .FirstOrDefault() ?? 0,
                     x.BS__EMS_COMPANY.BS__EMS_VESTING_SCHEDULE
                        .Where(vs => vs.VESTINGSCHEDULEID == x.VESTINGSCHEDULEID)
                        .Select(vs => vs.VESTINGYEARS)
                        .FirstOrDefault() ?? 0,
                    x.RESTRICTEDSTOCKTYPECODE,
                    asOfDate,
                    (long)x.RSAWARDID,
                    AWARDTYPE_AWARD),
                    StraightLineExpensingMethod = x.STRAIGHTLINEMETHOD,
                    ExpenseAllocation = x.POSTADOPTEXPALLOC,
                    MobilityEnabled = x.MOBILITYENABLED,
                    MobilitySetting = x.MOBILITYSETTING,
                    MobilityTaxItems = x.EMS_GRANT_MOBILITY_TAXATION,
                    TerminationDetails = x.EMS_RS_TERM_RVS.Select(term => new
                    {
                        TerminationDate = term.TERMINATIONDATE,
                        TerminationAction = term.TERMINATIONACTION,
                        TerminationReasonId = term.TERMINATIONTYPELOOKUPID,
                        TerminationReasonValue = term.TERMINATION_TYPE != null ? term.TERMINATION_TYPE.VALUE : null,
                        TerminationReasonDescription = term.TERMINATION_TYPE != null ? term.TERMINATION_TYPE.DESCRIPTION : null,
                        FlipTerminationTypeId = term.FLIPTERMTYPELOOKUPID,
                        FlipTerminationTypeValue = term.FLIP_TERMINATION_TYPE != null ? term.FLIP_TERMINATION_TYPE.VALUE : null,
                        FlipTerminationTypeDescription = term.FLIP_TERMINATION_TYPE != null ? term.FLIP_TERMINATION_TYPE.DESCRIPTION : null,
                        GracePeriod = term.GRACEPERIOD,
                        GracePeriodUnit = term.GRACEPERIODUNIT,
                        Expiration = term.EXPIRATION,
                        ExpirationUnit = term.EXPIRATIONUNIT
                    }).ToList()
                }).Sort(sortColumn, sortDescending);

            var awards = new List<T>();
            var awardTranslator = new AwardEnumTranslator();
            var planTranslator = new PlanEnumTranslator();
            var awardFactory = new RestrictedAwardFactory();
            var eqhTranslator = new EquityHolderEnumTranslator();
            var translator = new EquityHolderEnumTranslator();
            var accountingTranslator = new AccountingEnumTranslator();
            var materializedEntities = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();
            bool retirementEligibilityRuleEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnableRetirementEligibilityRule, companyId).Enabled;
            foreach (var entity in materializedEntities)
            {
                // get the specific award from the factory
                var perfAwardType = awardTranslator.TranslatePerformanceAwardType(entity.PerfAwardTypeCode.ToInt());
                var awardType = awardTranslator.TranslateAwardType(entity.AwardType);
                var deu = awardTranslator.TranslateDividendEquivalentType(entity.DEUCode ?? "N");
                var award = awardType.IsPerformance(entity.IsPerformanceBased)
                    ? awardFactory.ConstructPerformanceAward(awardType, entity.AutoGenerated == "Y")
                    : awardFactory.ConstructAward(awardType, entity.PurchasePrice, deu);

                award.Id = entity.Id.ToInt();
                award.CancellationExpenseTreatment = (CancellationExpenseTreatment?)entity.CancellationExpenseTreatment;
                award.GrantStatus = awardTranslator.TranslateAwardStatusWithShareBalance(entity.AwardStatus, entity.ShareBalance);
                award.FilingDate83b = entity.FilingDate83b?.Date;
                award.MarketPriceAtAward = entity.MarketPriceAtAward ?? 0;
                award.StockExchangeCurrency = isMulticurrencyEnabled ? entity.StockExchangeCurrency : null;
                award.Opted83bElection = entity.Take83bElection == "Y";
                award.ReleaseAtTermination = entity.ReleaseAtTerm == "Y";
                award.ReleaseDateAfterDeferral = entity.ReleaseDate?.Date;
                award.ReleaseDate = entity.ReleaseDate?.Date;
                award.AwardExpirationDate = entity.AwardExpirationDate;
                award.ExpenseStartType = planTranslator.TranslateExpenseStartType(entity.ExpenseStartDateFlag);
                award.AwardComment = entity.Comment ?? "";
                award.AwardNumber = entity.AwardNumber;
                award.UseCustomExpensingDate = entity.UseCustomExpensingDate;
                award.DoNotExpense = entity.DoNotExpense;
                award.AwardSuspensionType =
                    awardTranslator.TranslateAwardSuspensionType(entity.SuspensionTypeFlag.ToInt());
                award.EmployeeAwardAccountingMethod =
                    awardTranslator.TranslateAccountingMethodWhenEmployee(string.IsNullOrEmpty(entity.AcctMethodCode)
                        ? "F"
                        : entity.AcctMethodCode);
                if (entity.CreateDate.HasValue)
                {
                    award.AccountingCreateDate = entity.CreateDate.Value.Date;

                }
                award.GrantActionSetup = planTranslator.TranslateGrantActionSetup(entity.GrantSetupCode.ToInt());
                award.GrantActionStatus =
                    awardTranslator.TranslateGrantActionStatus(entity.GrantActionStatusCode.ToInt());

                if (entity.GrantActionStatusChangedByLoginId != null)
                {
                    var user = entity.GrantActionStatusChangedByLast + ", " + entity.GrantActionStatusChangedByFirst;
                    award.GrantActionStatusChangedByName = string.IsNullOrEmpty(user) ? entity.GrantActionStatusChangedByName : user;
                    award.GrantActionStatusChangedBy = entity.GrantActionStatusChangedByLoginId;
                    award.GrantActionStatusChangedByDate = entity.GrantActionStatusChangedByDate;
                }

                award.GrantDate = entity.AwardDate.Value.Date;
                award.GrantPackageCode = entity.GrantPackageCode ?? "";
                award.PlanId = entity.PlanId.ToInt();
                award.PlanName = entity.PlanName;
                award.SpecialInstructions =
                    awardTranslator.TranslateSpecialInstructions(entity.SpecialInstructionsCode.ToInt());
                award.SuspenseEffectiveDate = entity.SuspendEffectiveDate?.Date;
                award.SuspenseReleaseDate = entity.SuspendReleaseDate?.Date;
                award.SystemEntryDate = entity.SysEntryDate.Value;
                award.VestingScheduleId = entity.VestingScheduleId.ToInt();
                award.VestingStartDate = entity.VestingStartDate.Value.Date;
                award.VestingStopDate = entity.VestingEndDate?.Date;
                award.VestingTemplateId = entity.VestingTemplateId.ToInt();
                award.ExpenseStartType = planTranslator.TranslateExpenseStartType(entity.ExpenseStartDateFlag);
                award.GrantActionDate = entity.GrantActionDate?.Date;
                award.CompanyId = entity.CompanyId.ToInt();
                award.ShareBalance = entity.ShareBalance;
                award.VestedUnreleased = entity.SharesVested - entity.SharesReleased;
                award.CancelledShares = entity.CancelledShares - entity.TransferOut;
                award.LinkedCancelledGrantId = entity.LinkedCancelledGrantId?.ToInt();
                award.LinkedReGrantId = entity.LinkedRegrantId?.ToInt();
                award.PlanProvisionOverride.AccelerateVesting = entity.AccelFlag == "Y";
                award.PlanProvisionOverride.ParticipateInEarnings = entity.ParticipateInEarnings == "Y";
                award.PlanProvisionOverride.AccelerateCalendarYears = entity.AccelYears.ToInt();
                award.DeferralRoundingRule = planTranslator.TranslateRoundingRule(entity.DeferRounding);
                award.PercentToDefer = entity.DeferPercent;
                award.SharesReleased = entity.SharesReleased ?? 0;
                award.SharesVested = entity.SharesVested ?? 0;
                award.TransferIn = entity.TransferIn;
                award.TransferOut = entity.TransferOut;
                award.DeferredShares = entity.DeferredShares ?? 0;
                award.VisibleToParticipant = entity.SHOWPENDINGONPARTICIPANTPORTAL == "Y";
                award.OriginalSharesAwarded = entity.OriginalSharesAwarded;
                award.EquityHolder.Id = entity.EquityHolder.EQUITYHOLDERID.ToInt();
                award.EquityHolder.FirstName = entity.EquityHolder.FIRSTNAME ?? "";
                award.EquityHolder.MiddleName = entity.EquityHolder.MIDDLENAME ?? "";
                award.EquityHolder.LastName = entity.EquityHolder.LASTNAME ?? "";
                award.EquityHolder.EquityHolderCode = entity.EquityHolder.EQUITYHOLDERCODE ?? "";
                award.EquityHolder.OwnerName = entity.EquityHolder.OWNERNAME ?? "";
                award.EquityHolder.NickName = entity.EquityHolder.NICKNAME ?? "";
                award.EquityHolder.EmailAddress = entity.EquityHolder.EMAILADDRESS ?? "";
                award.EquityHolder.ReferenceField = entity.EquityHolder.REFERENCEFIELD ?? "";
                award.EquityHolder.DateOfBirth = entity.EquityHolder.DATEOFBIRTH?.Date;
                award.TaxationRetirementEligible = entity.TaxationRetirementEligible == "Y";
                award.EquityHolder.RetirementEligibilityDate = entity.EquityHolder.RETELIGIBILITYDATE?.Date;
                award.EquityHolder.TaxationREDate = !award.TaxationRetirementEligible ? null : entity.EquityHolder.TAXATIONREDATE?.Date;
                award.SharesGranted = (entity.TransferIn == entity.SharesIssues) ? 0 : entity.SharesIssues;
                if (retirementEligibilityRuleEnabled)
                {
                    award.RetirementEligibilityDate = entity.RetireEligDate?.Date;

                }
                else
                {
                    award.RetirementEligibilityDate = entity.RetireEligDate != null ? entity.RetireEligDate.Value.Date : award.EquityHolder.RetirementEligibilityDate;

                }
                award.RuleUid = entity.Ruleuid;
                award.TaxationREDate = entity.TaxationREDate?.Date;
                award.TaxationRuleUid = entity.TaxationRuleuid;
                award.RetirementEligibilityRuleName = entity.ReRuleName;
                award.TaxationRetirementEligibilityRuleName = entity.TaxReRuleName;
                award.EquityHolder.TransferAgentAccountNumber = entity.EquityHolder.TRANSFERAGENTACCOUNTNUMBER ?? "";
                award.EquityHolder.Comments = entity.EquityHolder.PARTICIPANTCOMMENT ?? "";
                award.EquityHolder.UserId = entity.EquityHolder.USERID.HasValue
                    ? entity.EquityHolder.USERID.Value.ToInt()
                    : 0;
                award.EquityHolder.CompanyId = companyId;
                award.EquityHolder.AsOfDate = DateTime.Now.Date;
                award.EquityHolder.EquityHolderCompanyInfo.TerminationDate = entity.TermDate?.Date;
                award.EquityHolder.EquityHolderCompanyInfo.HireDate = entity.EquityHolder.HireDate?.Date;
                award.EquityHolder.EquityHolderCompanyInfo.Status = translator.TranslateEquityHolderStatus(entity.EquityHolder.StatusCode ?? "A");
                // commenting out as this is not being shown in the UI
                //string taxid = context.Database.SqlQuery<string>("SELECT DECRYPT(TAXID) FROM EMS_EQUITYHOLDER WHERE EQUITYHOLDERID = :EQUITYHOLDERID", award.EquityHolder.Id).FirstOrDefault();
                //award.EquityHolder.TaxID = taxid;

                award.Prefix = entity.GRANTNBRPREFIXLOCATION.Equals("P") ? entity.GRANTNBRPREFIX ?? string.Empty : entity.StockProvisionPrefix ?? string.Empty;
                award.Suffix = entity.GRANTNBRSUFFIXLOCATION.Equals("P") ? entity.GRANTNBRSUFFIX ?? string.Empty : entity.StockProvisionSuffix ?? string.Empty;

                award.Cancellations = GetRestrictedAwardCancellationDetails(companyId, entity.Id.ToInt());

                award.TaxGroup = entity.TaxGroup?.VALUE;
                award.IsPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
                award.ForfeitureMethod = accountingTranslator.TranslateForfeitureMethodFromDescription(entity.ForfeitureMethod);

                award.StraightLineExpensingMethod = entity.StraightLineExpensingMethod ?? CheckStraightLineExpensingMethodPlanLevel(companyId, award.PlanId);
                award.ExpenseAllocation = entity.ExpenseAllocation ?? CheckPostAdoptionExpenseAllocationPlanLevel(companyId, award.PlanId, award.AwardType);

                // Mobility
                award.MobilityEnabled = entity.MobilityEnabled.Equals("Y", StringComparison.OrdinalIgnoreCase);
                award.MobilitySetting = entity.MobilitySetting;
                award.MobilityTaxItems = MapMobilityTaxItems(entity.MobilityTaxItems);

                // Termination Details
                if (entity.TerminationDetails != null && entity.TerminationDetails.Any())
                {
                    award.TerminationDetails = entity.TerminationDetails.Select(td => new TerminationDetail
                    {
                        TerminationDate = td.TerminationDate,
                        TerminationAction = ComplexTerminationActionSelector(td.TerminationAction),
                        TerminationReason = new LookupValueDomain
                        {
                            Id = (int)td.TerminationReasonId,
                            Value = td.TerminationReasonValue,
                            Description = td.TerminationReasonDescription
                        },
                        FlipTerminationType = new LookupValueDomain
                        {
                            Id = (int)td.FlipTerminationTypeId,
                            Value = td.FlipTerminationTypeValue,
                            Description = td.FlipTerminationTypeDescription
                        },
                        GracePeriod = td.GracePeriod,
                        GracePeriodUnit = td.GracePeriodUnit,
                        Expiration = td.Expiration,
                        ExpirationUnit = td.ExpirationUnit
                    }).ToList();
                }

                if (award is ISupportsDEU)
                {
                    ((ISupportsDEU)award).DividendEquivalentType =
                        awardTranslator.TranslateDividendEquivalentType(entity.DEUCode ?? "N");
                }

                if (award is IProfitInterest)
                {
                    ((IProfitInterest)award).GrantPrice = entity.GrantPrice;
                    ((IProfitInterest)award).PiuDistributionMethod =
                        planTranslator.TranslatePiuDistributionMethod(entity.PiuDistributionMethod);
                    ((IProfitInterest)award).PiuReq100PctVesting = entity.PiuReq100PctVesting == "Y";
                    ((IProfitInterest)award).ExitVestTriggerMultiple = entity.ExitVestTriggerMultiple;
                }

                if (award is IPerformanceProfitInterest)
                {
                    ((IPerformanceProfitInterest)award).PiuPerformanceTrueUpProcessedDate = entity.PiuPerformanceTrueUpProcessedDate?.Date;
                }

                // performance specific items
                var perfAward = award as IPerformanceRestrictedAward;
                if (perfAward != null)
                {
                    // perfAward.Cancellations = GetRestrictedAwardCancellationDetails(companyId, awardId.Value);
                    perfAward.MinimumPerformanceFactorForCreationOfPerformanceSchedule = entity.MinPerfFactor;
                    perfAward.MaximumPerformanceFactorForCreationOfPerformanceSchedule = entity.MaxPerfFactor;
                    perfAward.IsHybridModel = entity.IsHybridModel;
                    if (new[] { AwardType.CPSUM, AwardType.PSSM, AwardType.PSUM }.Contains(award.AwardType))
                    {
                        perfAward.PerformanceAwardType = PerformanceAwardType.Multiplier;
                        if (string.IsNullOrEmpty(entity.PerfSchedule))
                        {
                            if (entity.MinimumSegmentMetricId == 0)
                            {
                                perfAward.PerformanceSchedule = entity.PerfSchedule ?? "";
                            }
                            else
                            {
                                var segmentMetric =
                                    context.EMS_PERF_SEGMENT_METRICS.FirstOrDefault(
                                        a => a.SEGMENTMETRICID == entity.MinimumSegmentMetricId);

                                perfAward.PerformanceSchedule = segmentMetric == null
                                    ? entity.PerfSchedule ?? ""
                                    : segmentMetric.METRICNAME ?? "";
                            }
                        }
                        else
                        {
                            perfAward.PerformanceSchedule = entity.PerfSchedule ?? "";
                        }
                    }
                    else
                    {
                        perfAward.PerformanceSchedule = entity.PerfSchedule ?? "";
                    }

                    perfAward.PerformanceScheduleId = entity.PerfScheduleId.ToInt();
                    perfAward.PerformanceTreatmentType =
                        awardTranslator.TranslatePerformanceTreatmentType(entity.PerfTreatmentTypeCode.ToInt());
                    perfAward.TargetSharesGranted = entity.SharesIssues;
                    //perfAward.SharesCancelledDueToPerformance = entity.CancSharesPerf ?? 0;
                    //perfAward.IncrementalShares = entity.IncShares ?? 0;
                    perfAward.SharesWithheldForTaxes = entity.SharesWithheldForTaxes ?? 0;
                    bool isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;


                    var supportsDeu = award as ISupportsDEU;
                    if (supportsDeu != null)
                    {
                        supportsDeu.DividendEquivalentType =
                            awardTranslator.TranslateDividendEquivalentType(entity.DEUCode ?? "N");
                        supportsDeu.TargetDEUSharesGranted = entity.DEUsGranted ?? 0;
                        supportsDeu.DEUSharesScheduledToVest = entity.DEUsSchedToVest ?? 0;
                        var manualDEUCancellations = perfAward.Cancellations.Where(x => x.Comment == "Manual Cancellation").Sum(canc => canc.DEUsCancelled);
                        supportsDeu.DEUSharesCancelledDueToPerformance = (award.AwardType == AwardType.PSUB || award.AwardType == AwardType.PSUH) ? (isPerformanceHybridEnabled ? (perfAward.Cancellations.Sum(canc => canc.DEUsCancelled)) : manualDEUCancellations) : (perfAward.Cancellations.Sum(canc => canc.DEUsCancelled));
                        supportsDeu.DEUIncrementalShares = entity.DEUsIncremental ?? 0;
                        //supportsDeu.ActualDEUSharesEarned = (entity.UnprocessedTargetDEUs ?? 0) + (entity.UnprocessedIncrementalDEUs ?? 0) - (entity.UnprocessedCancelledDEUs ?? 0);
                        var totalDeuShares = (entity.DEUsGranted ?? 0) + (entity.DEUsIncremental ?? 0) - supportsDeu.DEUSharesCancelledDueToPerformance;
                        supportsDeu.ActualDEUSharesEarned = (award.AwardType == AwardType.PSUB || award.AwardType == AwardType.PSUH) ? (isPerformanceHybridEnabled ? totalDeuShares : (entity.DEUsGranted ?? 0) - manualDEUCancellations) : totalDeuShares;
                    }
                }


                if (awardId != null)
                {
                    var isBamlBroker = false;
                    var connectorId = context.Database.SqlQuery<int?>($"select pkg_ems_broker_interface.f_get_default_connector({companyId}) from dual").FirstOrDefault();
                    if (connectorId.HasValue && connectorId > 0)
                    {
                        isBamlBroker =
                            context.EMS_CONNECTORS.Where(a => a.CONNECTORID == connectorId && a.CONNECTORTYPEID == 1)
                                .Select(a => new { BrokerName = a.BS__EMS_COMPANY.COMPANYNAME })
                                .ToList()
                                .Any(a => a.BrokerName.Equals("BAML"));
                    }

                    //broker settings section
                    var brokerControls =
                        (from obj in
                            context.EMS_WEB_SITE_OBJECTS.Where(
                                a =>
                                    a.COMPANYID == companyId && a.OBJECTTYPE.Equals("F") &&
                                    a.OBJECTGROUP.Equals("ems_rs_award_broker_codes"))
                         join control in context.EMS_WEB_SITE_OBJECT_CTLS on obj.OBJECTID equals control.OBJECTID
                         select new
                         {
                             Id = obj.OBJECTID,
                             ControlKey = obj.OBJECTKEY,
                             LabelValue = obj.OBJECTVALUE,
                             ControlType = control.CONTROLTYPE,
                             IsRequired = control.ISREQUIRED,
                             DefaultValue = control.DEFAULTVALUE,
                             ControlValues = control.CONTROLVALUES,
                             TextType = control.TEXTTYPE,
                             IsChecked = control.ISCHECKED
                         }).OrderBy(a => a.Id).ToList();

                    //grant codes section 
                    var grantCodeControls =
                        (from obj in
                                context.EMS_WEB_SITE_OBJECTS.Where(
                                    a =>
                                        a.COMPANYID == companyId && a.OBJECTTYPE.Equals("F") &&
                                        a.OBJECTGROUP.Equals("ems_award_grant_codes"))
                         join control in context.EMS_WEB_SITE_OBJECT_CTLS on obj.OBJECTID equals control.OBJECTID
                         select new
                         {
                             Id = obj.OBJECTID,
                             ControlKey = obj.OBJECTKEY,
                             LabelValue = obj.OBJECTVALUE,
                             ControlType = control.CONTROLTYPE,
                             IsRequired = control.ISREQUIRED,
                             DefaultValue = control.DEFAULTVALUE,
                             ControlValues = control.CONTROLVALUES,
                             TextType = control.TEXTTYPE,
                             IsChecked = control.ISCHECKED
                         }).OrderBy(a => a.Id).ToList();

                    var brokerCodesEntity = context.EMS_RS_AWARD_BROKER_CODES.FirstOrDefault(a => a.AWARDID == awardId) ?? new EMS_RS_AWARD_BROKER_CODES();
                    var grantCodesEntity = context.EMS_AWARD_GRANT_CODES.FirstOrDefault(a => a.GRANTAWARDID == awardId && a.AWARDTYPE == "R" && a.COMPANYID == companyId) ?? new EMS_AWARD_GRANT_CODE();
                    var brokerCodes = new List<GeneralCodes>();
                    var grantCodes = new List<GeneralCodes>();

                    brokerControls.ForEach(control =>
                    {
                        foreach (var prop in brokerCodesEntity.GetType().GetProperties())
                        {
                            if (control.ControlKey == prop.Name)
                            {
                                var code = new GeneralCodes();
                                code.Id = control.Id.ToInt();
                                code.ObjectKey = control.ControlKey;
                                code.ObjectValue = control.LabelValue;
                                code.IsRequired = control.IsRequired.Equals("T");
                                SetControlTypeInfo(code, (string)prop.GetValue(brokerCodesEntity), control.ControlType, control.DefaultValue, control.TextType, control.IsChecked);
                                brokerCodes.Add(code);
                            }
                        }
                    });

                    grantCodeControls.ForEach(control =>
                    {
                        foreach (var prop in grantCodesEntity.GetType().GetProperties())
                        {
                            if (control.ControlKey == prop.Name)
                            {
                                var code = new GeneralCodes();
                                code.Id = control.Id.ToInt();
                                code.ObjectKey = control.ControlKey;
                                code.ObjectValue = control.LabelValue;
                                code.IsRequired = control.IsRequired.Equals("T");
                                SetControlTypeInfo(code, (string)prop.GetValue(grantCodesEntity), control.ControlType, control.DefaultValue, control.TextType, control.IsChecked);
                                grantCodes.Add(code);
                            }
                        }
                    });

                    // Default values will not have a web site object record but the grant code values still need to be displayed
                    if (grantCodesEntity.GRANTCODE1 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE1"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE1", ObjectValue = "GRANT FIELD 1", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE1 });
                    }
                    if (grantCodesEntity.GRANTCODE2 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE2"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE2", ObjectValue = "GRANT FIELD 2", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE2 });
                    }
                    if (grantCodesEntity.GRANTCODE3 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE3"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE3", ObjectValue = "GRANT FIELD 3", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE3 });
                    }
                    if (grantCodesEntity.GRANTCODE4 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE4"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE4", ObjectValue = "GRANT FIELD 4", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE4 });
                    }
                    if (grantCodesEntity.GRANTCODE5 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE5"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE5", ObjectValue = "GRANT FIELD 5", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE5 });
                    }
                    if (grantCodesEntity.GRANTCODE6 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE6"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE6", ObjectValue = "GRANT FIELD 6", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE6 });
                    }
                    if (grantCodesEntity.GRANTCODE7 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE7"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE7", ObjectValue = "GRANT FIELD 7", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE7 });
                    }
                    if (grantCodesEntity.GRANTCODE8 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE8"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE8", ObjectValue = "GRANT FIELD 8", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE8 });
                    }
                    if (grantCodesEntity.GRANTCODE9 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE9"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE9", ObjectValue = "GRANT FIELD 9", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE9 });
                    }
                    if (grantCodesEntity.GRANTCODE10 != null && !grantCodes.Any(x => x.ObjectKey == "GRANTCODE10"))
                    {
                        grantCodes.Add(new GeneralCodes() { ObjectKey = "GRANTCODE10", ObjectValue = "GRANT FIELD 10", ControlType = "text", IsRequired = false, ValueFromCode = grantCodesEntity.GRANTCODE10 });
                    }

                    award.BrokerData = new BrokerData { BrokerCodes = brokerCodes };
                    award.GrantCodes = grantCodes;

                    //connectorKeyValues Award section 
                    var connectorKeyValues = new List<GeneralCodes>();
                    if (context.EMS_CONNECTOR_AWARD_PROPS.FirstOrDefault(a => a.RSAWARDID == awardId) != null)
                    {
                        var joinPropsKeyKeyName = (
                        from gp in context.EMS_CONNECTOR_AWARD_PROPS.Where(a => a.RSAWARDID == awardId)
                        join k in context.EMS_CONNECTOR_KEYS on gp.CONNECTORKEYID equals k.CONNECTORKEYID
                        join kn in context.EMS_CONNECTOR_KEYNAMES on k.CONNECTORKEYNAMEID equals kn.CONNECTORKEYNAMEID
                        where k.CONNECTORID == connectorId
                        select new
                        {
                            PropId = gp.CONNECTORAWARDPROPID,
                            KeyId = k.CONNECTORKEYID,
                            KeyName = kn.KEYNAME,
                            Value = gp.VALUE
                        }).OrderBy(a => a.KeyName).ToList();

                        foreach (var dat in joinPropsKeyKeyName)
                        {
                            var code = new GeneralCodes() { Id = dat.PropId.ToInt(), ObjectKey = dat.KeyName.ToUpper(), ObjectValue = dat.KeyName, ControlType = "text", IsRequired = false, ValueFromCode = dat.Value };
                            if (truths.IndexOf(dat.Value) == -1)
                            {
                                code.ControlType = "text";
                            }
                            else
                            {
                                code.ControlType = "checkbox";
                                code.CheckboxValueFromCode = code.IsChecked = (dat.Value == "Y" || dat.Value.ToLower() == "true") ? true : false;
                            }
                            connectorKeyValues.Add(code);
                        }
                        award.ConnectorKeyValues = connectorKeyValues;
                    }
                    if ((award.ConnectorKeyValues?.Any() != true ||
                        award.ConnectorKeyValues.Where(item => item.ObjectKey.Equals("JOURNAL ENTRY")).Any() != true) && isBamlBroker)
                    {
                        var code = new GeneralCodes() { Id = 0, ObjectKey = "JOURNAL ENTRY", ObjectValue = "Journal Entry", ControlType = "checkbox", IsRequired = false, ValueFromCode = "N" };
                        connectorKeyValues.Add(code);
                        award.ConnectorKeyValues = connectorKeyValues;
                    }

                    // only load award labels for single awards as it is a very expensive operation
                    var modificationLinks = GetModificationLinks(awardId.ToInt(), "R");
                    award.LinkedCancelledGrant = modificationLinks["CancelledAwardNumber"];
                    award.LinkedRegrant = modificationLinks["RegrantAwardNumber"];
                    award.AwardLabels = GetAwardLabels(entity.Id.ToInt(), "R");

                    award.FairValueOverrides = GetRSFairValueOverrides(awardId.ToInt(), award.IsPerformanceHybridEnabled, perfAward?.IsHybridModel ?? false);
                    award.ForfeitureRateOverrides = GetForfeitureOverrides(companyId, awardId.ToInt());
                    award.ExpenseOverrides = GetRSExpenseOverrides(awardId.ToInt());
                    award.ServicePeriodOverrides = GetRSServicePeriodOverrides(awardId.ToInt(), award.IsPerformanceHybridEnabled, perfAward?.IsHybridModel ?? false);
                    award.AwardProcessingDefaults = GetAwardProcessingDefaults(awardId.ToInt(), entity.PerfAwardTypeCode.ToInt(), retirementEligibilityRuleEnabled);
                    award.TerminationOverrides = GetTerminationOverridesForRsAward(companyId, awardId.Value);
                    award.PlanProvisionOverride.TerminationOverrides = GetAwardTerminationSettings(awardId.ToInt(), entity.PlanId.ToInt(), award.AwardType, companyId);
                    award.Cancellations = GetRestrictedAwardCancellationDetails(companyId, awardId.Value);
                    award.Repurchases = GetRestrictedAwardRepurchases(companyId, awardId.Value);
                    award.CustomExpensingDates = GetCustomExpensingDatesAward(companyId, awardId.ToInt());
                    //adding DEU cancelled to the total shares cancelled if the cancellation date <= asofdate.
                    for (int ii = 0; ii < award.Cancellations.Count; ii++)
                    {
                        if ((award.GrantDate <= award.Cancellations[ii].CancellationDate) && (award.Cancellations[ii].CancellationDate <= asOfDate))
                            award.CancelledShares += award.Cancellations[ii].DEUsCancelled;
                    }

                    var performanceRestrictedAward = award as IPerformanceRestrictedAward;
                    if (performanceRestrictedAward != null)
                    {
                        performanceRestrictedAward.PerformanceCycleSegments =
                            GetPerformanceCycleSegments(performanceRestrictedAward.Id, false,
                                performanceRestrictedAward.AwardType, perfAward.IsHybridModel);

                        performanceRestrictedAward.VestingSchedules =
                            GetVestingSchedule(performanceRestrictedAward.VestingScheduleId,
                                VestGrantType.PerformanceRestrictedAwards, awardId.Value,
                                performanceRestrictedAward.AwardType, null, companyId);

                        var schedule = performanceRestrictedAward.VestingSchedules.FirstOrDefault(a => a.VestingStart == performanceRestrictedAward.VestingSchedules.Max(b => b.VestingStart));
                        if (schedule != null)
                        {
                            performanceRestrictedAward.PerformanceCycleSegments.ForEach(segment =>
                            {
                                segment.VestDate = performanceRestrictedAward.PerformanceAwardType ==
                                                   PerformanceAwardType.Banking
                                    ? performanceRestrictedAward.IsHybridModel ? schedule.VestingSegments.FirstOrDefault(vs => vs.VestDate >= segment.CycleEndDate).VestDate
                                                    : schedule.VestingSegments.Max(a => a.VestDate)
                                    : schedule.VestingSegments.Where(a => a.VestDate == segment.CycleEndDate)
                                        .Select(a => a.VestDate)
                                        .FirstOrDefault();
                                segment.AccountingEffectiveDate = performanceRestrictedAward.PerformanceAwardType ==
                                                                       PerformanceAwardType.Banking
                                    ? performanceRestrictedAward.IsHybridModel ? schedule.VestingSegments.FirstOrDefault(vs => vs.VestDate >= segment.CycleEndDate).DatePerformanceFactorApplied?.Date
                                                    : schedule.VestingSegments.Max(a => a.DatePerformanceFactorApplied?.Date)
                                    : schedule.VestingSegments.Where(a => a.VestDate == segment.CycleEndDate)
                                        .Select(a => a.DatePerformanceFactorApplied?.Date)
                                        .FirstOrDefault();
                            });
                        }

                        //update banked cycle shares for performance award type multiplier
                        if (performanceRestrictedAward.PerformanceAwardType == PerformanceAwardType.Multiplier && performanceRestrictedAward.CombinedCancellations.Any())
                        {
                            var processedSegments = performanceRestrictedAward.PerformanceCycleSegments
                                .Where(a => a.PerformanceMetricSegments.Any(b => b.ProcessedDate.HasValue)).ToList();


                            if (processedSegments.Any())
                            {
                                processedSegments.ForEach(processedSegment =>
                                {
                                    var cancelled = performanceRestrictedAward.CombinedCancellations.FirstOrDefault(c => c.VestDate == processedSegment.CycleEndDate)?.CancelledShares ?? 0;
                                    processedSegment.BankedSharesForCycle = Math.Max(processedSegment.CycleTargetShares + processedSegment.CycleIncrementalShares - cancelled, 0);
                                    var deuCancelled = performanceRestrictedAward.CombinedCancellations.FirstOrDefault(c => c.VestDate == processedSegment.CycleEndDate)?.DeuCancelledShares ?? 0;
                                    processedSegment.DEUBankedSharesForCycle = Math.Max(processedSegment.DEUCycleTargetShares + processedSegment.DEUCycleIncrementalShares - deuCancelled, 0);
                                });
                            }

                        }
                    }
                    else
                    {
                        award.VestingSchedules = GetVestingSchedule(award.VestingScheduleId,
                            VestGrantType.RestrictedAwards, awardId.Value, award.AwardType, null, companyId);
                    }
                }

                awards.Add((T)award);
            }

            return awards;

        }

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
            var filterPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);

            switch (level)
            {
                case EquityHolderFilterLevel.OptionGrant:
                    var optionsGrantPredicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
                    optionsGrantPredicate = optionsGrantPredicate.And(x => x.GRANTID == id && x.COMPANYID == companyId);
                    optionsGrantPredicate = optionsGrantPredicate.And(x => x.EMS_EQUITYHOLDER != null
                    && filterPredicate.Invoke(x.EMS_EQUITYHOLDER));

                    return await context.BS__EMS_OPTION_GRANTS.AsExpandable().AnyAsync(optionsGrantPredicate);

                case EquityHolderFilterLevel.Default:
                    var optionsPredicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
                    optionsPredicate = optionsPredicate.And(x => x.GRANTID == id && x.COMPANYID == companyId);
                    optionsPredicate = optionsPredicate.And(x => x.EMS_EQUITYHOLDER != null
                    && filterPredicate.Invoke(x.EMS_EQUITYHOLDER));

                    var awardsPredicate = PredicateBuilder.True<EMS_RS_AWARD>();
                    awardsPredicate = awardsPredicate.And(x => x.RSAWARDID == id && x.COMPANYID == companyId);
                    awardsPredicate = awardsPredicate.And(x => x.EMS_EQUITYHOLDER != null
                    && filterPredicate.Invoke(x.EMS_EQUITYHOLDER));

                    var optionExists = context.BS__EMS_OPTION_GRANTS.AsExpandable().AnyAsync(optionsPredicate);
                    var awardExists = context.EMS_RS_AWARDS.AsExpandable().AnyAsync(awardsPredicate);

                    await Task.WhenAll(optionExists, awardExists);

                    return optionExists.Result || awardExists.Result;
            }
            return true;
        }


        #region query functions for list page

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


            //var sortExpression = GetSortExpression(sortColumn);
            //var ordered = sortDescending
            //    ? query.OrderByDescending(sortExpression)
            //    : query.OrderBy(sortExpression);

            //var combinedEntities = loadAll
            //    ? ordered.ToList()
            //    : ordered.Skip(grantsLoaded + awardsLoaded).Take(pageSize).ToList();

            var awardTranslator = new AwardEnumTranslator();
            var planTranslator = new PlanEnumTranslator();
            var awardOptionFactory = new AwardOptionFactory();
            var longSharesEnabled = IsLongSharesEnabled(companyId);
            var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);

            foreach (var entity in combinedEntities)
            {
                var perfAwardType = awardTranslator.TranslatePerformanceAwardType(entity.PerfAwardTypeCode.ToInt());
                var awardType = awardTranslator.TranslateAwardType(entity.AwardType);
                var award = awardOptionFactory.Construct(awardType, perfAwardType, entity.AutoGenerated);
                award.Id = entity.Id;
                award.GrantStatus = awardTranslator.TranslateGrantStatusWithShareBalance(entity.GrantStatus, entity.ShareBalance);
                award.AwardNumber = entity.AwardNumber;
                award.EquityHolder = entity.EquityHolder;
                award.EquityHolder.Id = entity.EquityHolder.EquityHolderId;
                award.CompanyId = entity.CompanyId.ToInt();
                award.PlanId = entity.PlanId.ToInt();
                award.PlanName = entity.PlanName;
                award.VestingScheduleId = entity.VestingScheduleId.ToInt();
                award.VestingTemplateId = entity.VestingTemplateId.ToInt();
                award.VestingTemplateName = entity.VestingTemplateName;
                award.AwardComment = entity.AwardComment;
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
                award.DoNotExpense = entity.DoNotExpense;
                award.VestedUnreleased = entity.VestedUnreleased;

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
                    stockOption.TransferIn = entity.TransferIn.ToDecimal() == 0 ? (decimal?)null : entity.TransferIn.ToDecimal();
                    stockOption.TransferOut = entity.TransferOut.ToDecimal() == 0 ? (decimal?)null : entity.TransferOut.ToDecimal();
                    stockOption.ExercisedShares = entity.ExercisedShares.ToDecimal();
                    stockOption.Prefix = entity.Prefix;
                    stockOption.Suffix = entity.Suffix;
                    stockOption.ShareBalance = stockOption.ShareBalance - stockOption.TransferOut.ToDecimal();
                    stockOption.GrantStatus = awardTranslator.TranslateGrantStatusWithShareBalance(entity.GrantStatus, stockOption.ShareBalance);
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
                    stockOption.CancelledShares = entity.CancelledShares - entity.TransferOut.ToDecimal();
                    stockOption.SharesGranted = (entity.TransferIn == entity.SharesGranted.ToDecimal()) ? 0 : entity.SharesGranted.ToDecimal();
                }
                if (restrictedAward != null)
                {
                    restrictedAward.MarketPriceAtAward = entity.MarketPriceAtAward.ToDecimal();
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
                    restrictedAward.CancelledShares = entity.CancelledShares - entity.SharesTransferOut.ToDecimal();
                    restrictedAward.SharesGranted = (entity.TransferIn == entity.SharesGranted.ToDecimal()) ? 0 : entity.SharesGranted.ToDecimal();
                    //restrictedAward.ShareBalance = Math.Max(0,
                    //    restrictedAward.SharesGranted - restrictedAward.SharesVested.ToDecimal() - restrictedAward.CancelledShares);
                }
                if (perfOption != null)
                {
                    perfOption.TargetSharesGranted = entity.TargetSharesGranted;
                    perfOption.PerformanceScheduleId = entity.PerfScheduleId.ToInt();
                    perfOption.MinimumPerformanceFactor = entity.MinimumPerformanceFactor.ToDecimal();
                    perfOption.MaximumPerformanceFactor = entity.MaximumPerformanceFactor.ToDecimal();
                    perfOption.SharesWithheldForTaxes = entity.SharesWithheldForTaxes.ToDecimal();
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
                    perfAward.IsHybridModel = entity.IsHybridModel;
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

        [Trace]
        public string DetermineBankingOrMultiplier(int perfAwardTypeId, string grantType, bool autoGenerated)
        {
            var awardTypeTranslator = new AwardEnumTranslator();
            var perfAwardType = awardTypeTranslator.TranslatePerformanceAwardType(perfAwardTypeId);
            if (perfAwardType == PerformanceAwardType.Banking && autoGenerated || perfAwardType == PerformanceAwardType.Multiplier)
            {
                return grantType + "M";
            }
            if (perfAwardType == PerformanceAwardType.Banking)
            {
                return grantType + "B";
            }
            return grantType;
        }

        [Trace]
        public List<VestingSchedule> GetVestingSchedulesById(int scheduleId)
        {
            var result = new List<VestingSchedule>();
            var awardEnumTranslator = new AwardEnumTranslator();

            var schedules =
                context.BS__EMS_VESTING_SCHEDULES.Where(a => a.VESTINGSCHEDULEID == scheduleId)
                    .OrderByDescending(a => a.ASOFDATE).AsExpandable()
                    .ToList();
            foreach (var s in schedules)
            {
                var schedule = new VestingSchedule();
                schedule.VestingStart = s.ASOFDATE;
                schedule.Id = scheduleId;
                s.BS__EMS_VESTING_SCHED_SEGMENT.OrderBy(a => a.SEGMENTID).ToList().ForEach(a =>
                {
                    var segment = new VestingScheduleSegment
                    {
                        SegmentNumber = (int)a.SEGMENTID,
                        Shares = a.SHARESVESTED ?? 0,
                        VestDate = a.VESTDATE ?? DateTime.Now,
                        VestFrequency = awardEnumTranslator.TranslateVestFrequency(a.FREQUENCY),
                        DatePerformanceFactorApplied = a.DATEPERFORMANCEFACTORAPPLIED,
                        IncrementalShares = a.INCREMENTALSHARES,
                        CancelledShares = a.SHARESCANCELLED,
                        RetirementEligibleShares = a.RETIREMENTELIGIBLESHARES,
                    };

                    schedule.VestingSegments.Add(segment);
                });
                result.Add(schedule);
            }
            return result;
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
                        EquityHolderId = (int)x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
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
                       .Where(t => t.PARENTOPTIONID == x.GRANTID && t.TRANSFERDATE <= asOfDate)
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
                    UseCustomExpensingDate = x.CUSTOMEXPENSINGDATEFLAG == "Y",
                    DoNotExpense = x.DONOTEXPENSE == "Y",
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
                    }).FirstOrDefault(),
                    VestedUnreleased = null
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
                    EquityHolderId = (int)x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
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
                IsHybridModel =
                    context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PERFSCHEDULEID)
                        .Max(y => y.HYBRIDMODEL) == "Y",
                GrantPrice = x.RESTRICTEDSTOCKTYPECODE == "PIU" ? x.GRANTPRICE : null,
                GrantPriceInput = default,
                GrantPriceInputCurrency = default,
                StockExchangeCurrency = x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY,
                SharesGranted = x.SHARESORUNITSISSUED,
                TransferOut = context.EMS_GRANT_TRANSFERS
                       .Where(t => t.PARENTAWARDID == x.RSAWARDID && t.TRANSFERDATE <= asOfDate)
                       .Sum(t => (decimal?)t.SHARESTRANSFERRED + (decimal?)t.DIVIDENDSTRANSFERRED) ?? 0,
                SharesTransferOut = x.EMS_GRANT_TRANSFERS.Where(t => t.TRANSFERDATE <= asOfDate).Sum(t => (decimal?)t.SHARESTRANSFERRED) ?? 0,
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
                UseCustomExpensingDate = x.CUSTOMEXPENSINGDATEFLAG == "Y",
                DoNotExpense = x.DONOTEXPENSE == "Y",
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
                }).FirstOrDefault(),
                VestedUnreleased = OracleFunctions.F_EMS_RS_SHARES_VESTED(x.RSAWARDID, asOfDate) -
                    OracleFunctions.F_EMS_RS_DIV_EQ_TOTAL_VESTED(x.RSAWARDID, asOfDate)
            });
            return entities;
        }

        #endregion


        [Trace]
        public List<PerformanceCycleSegment> GetPerformanceCycleSegments(int awardId, bool isOption,
            AwardType awardType, bool isHybridModel = false)
        {
            bool isPerformanceHybridEnabled = false;
            if (!isOption)
            {
                var companyid = context.EMS_RS_AWARDS.Where(x => x.RSAWARDID == awardId).Select(x => x.COMPANYID).FirstOrDefault();
                isPerformanceHybridEnabled = companyid != null ? _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, (decimal)companyid).Enabled : false;
            }
            //if (!awardType.IsBankingModel())
            //{
            //    var segId =
            //        context.EMS_RS_AWARDS.Where(x => x.RSAWARDID == awardId)
            //            .Select(x => x.PERFSCHEDULEID)
            //            .FirstOrDefault();
            //    var segments = GetPerformanceCycleSegmentsForCycles(segId.ToInt());
            //    return segments;
            //}

            var vestingScheduleId = (isOption) ?
                    context.BS__EMS_OPTION_GRANTS.Where(x => x.GRANTID == awardId)
                    .Select(x => x.VESTINGSCHEDULEID)
                    .FirstOrDefault()
                    : context.EMS_RS_AWARDS.Where(x => x.RSAWARDID == awardId)
                    .Select(x => x.VESTINGSCHEDULEID)
                    .FirstOrDefault();

            var VestDates = context.BS__EMS_VESTING_SCHED_SEGMENTS
                .Where(vss => vss.VESTINGSCHEDULEID == vestingScheduleId)
                .Select(vss => new
                {
                    vss.SHARESVESTED,
                    vss.VESTDATE,
                    vss.SEGMENTID
                }).ToList();

            var entities =
                context.EMS_RS_AWARD_BANKING.Where(x => isOption ? x.GRANTID == awardId : x.RSAWARDID == awardId)
                    .Select(x => new
                    {
                        Id = x.SEGMENTMETRICID,
                        CycleId = x.EMS_PERF_SEGMENT_METRIC.UNIQUECYCLEID,
                        MetricId = x.EMS_PERF_SEGMENT_METRIC.UNIQUEMETRICID,
                        x.CYCLEBEGINDATE,
                        x.CYCLEENDDATE,
                        ActualPerfFactor = x.ACTUALPERFFACTOR,
                        CancelledShares = x.CANCELLEDSHARES,
                        IncShares = x.INCREMENTALSHARES,
                        MinPerf = x.MINPERFFACTOR,
                        MaxPerf = x.MAXPERFFACTOR,
                        ProcessedDate = x.DATEPROCESSED,
                        TargetShares = x.TARGETSHARESFORMETRIC,
                        EventTargetShares = x.DATEPROCESSED == null ? x.TARGETSHARESFORMETRIC : x.EVENTTARGETSHARES,
                        EventDeuShares = x.DATEPROCESSED == null ? x.TARGETDEUSFORMETRIC : x.EVENTDEUSHARES,
                        PercentGranted = x.EMS_PERF_SEGMENT_METRIC.PERCENTOFSHARESGRANTED,
                        PercentCycle = x.EMS_PERF_SEGMENT_METRIC.PERCENTOFCYCLESHARES,
                        TimeUnit = x.EMS_PERF_SEGMENT_METRIC.TIMEUNIT,
                        TimeUnitCount = x.EMS_PERF_SEGMENT_METRIC.TIMEQUANTITY,
                        MetricName = x.EMS_PERF_SEGMENT_METRIC.METRICNAME,
                        DEUTargetShares = x.TARGETDEUSFORMETRIC,
                        DEUCancelled = (awardType == AwardType.PSUB || awardType == AwardType.PSUH) ? (isPerformanceHybridEnabled ? x.CANCELLEDDEUS : 0) : x.CANCELLEDDEUS,
                        DEUIncremental = (awardType == AwardType.PSUB || awardType == AwardType.PSUH) ? (isPerformanceHybridEnabled ? x.INCREMENTALDEUS : 0) : x.INCREMENTALDEUS,
                        PostPerfEventDeuShares = x.DATEPROCESSED == null ? x.POSTPERFTARGETDEUSFORMETRIC : x.POSTPERFEVENTDEUSHARES,
                        PostPerfDEUTargetShares = x.POSTPERFTARGETDEUSFORMETRIC,
                        PostPerfDEUCancelled = (awardType == AwardType.PSUB) ? (isPerformanceHybridEnabled ? x.POSTPERFCANCELLEDDEUS : 0) : x.POSTPERFCANCELLEDDEUS,
                        PostPerfDEUIncremental = (awardType == AwardType.PSUB) ? (isPerformanceHybridEnabled ? x.POSTPERFINCREMENTALDEUS : 0) : x.POSTPERFINCREMENTALDEUS,
                        VestDate = x.VESTDATE,
                        VestingScheduleId = (isOption ? x.BS__EMS_OPTION_GRANT.VESTINGSCHEDULEID : x.EMS_RS_AWARD.VESTINGSCHEDULEID),
                        PerformanceTreatmentType = context.EMS_PERF_SEGMENT_METRICS.Where(m => m.SEGMENTMETRICID == x.SEGMENTMETRICID).Select(met => met.PERFTREATMENTTYPEID).FirstOrDefault(),
                        PerformanceScheduleId = context.EMS_RS_PERFHYBRID_SCHEDULES.Where(ps => ps.CYCLENUMBER == x.EMS_PERF_SEGMENT_METRIC.UNIQUECYCLEID && ps.PERFSCHEDULEID == x.EMS_PERF_SEGMENT_METRIC.PERFSCHEDULEID).Select(ps => ps.PARENTPERFSCHEDULEID).FirstOrDefault(),
                    }).OrderBy(x => x.Id).ToList();
            var perfSegs = new List<PerformanceCycleSegment>();
            var cycleIds = entities.Select(x => x.CycleId).Distinct();

            var awardTranslator = new AwardEnumTranslator();

            foreach (var id in cycleIds)
            {
                // use any entry to get the common data for the cycle
                var sampleEntity = entities.First(x => x.CycleId == id);

                var sampleEntitySharesData =
                    entities.Where(a => a.CycleId == id).Select(a => new
                    {
                        a.ProcessedDate,
                        a.TargetShares,
                        a.CancelledShares,
                        ManualCancelledShares = a.TargetShares - a.EventTargetShares,
                        a.VestingScheduleId,
                        a.IncShares,
                        a.DEUTargetShares,
                        DEUManualCancelledShares = a.DEUTargetShares - a.EventDeuShares,
                        a.DEUCancelled,
                        a.DEUIncremental,
                        a.EventTargetShares,
                        a.EventDeuShares,
                        a.PostPerfDEUCancelled,
                        a.PostPerfDEUIncremental,
                        a.PostPerfDEUTargetShares,
                        a.PostPerfEventDeuShares
                    }).ToList();

                decimal manualCancelledShares = 0;
                decimal targetSharesRemaining = 0;
                decimal manualCancelledDEUs = 0;
                decimal targetDEUsRemaining = 0;
                /*
                 * the vest date is required for each bank record 
                 * this might require more backend changes.
                 * Adding the vestdate through the VestingScheduleSegment caused
                 * delays.  So doing a workaround for now
                 * lastCycle holds the last segment that has the same vest date
                 * as the cycleid 
                 */
                var vestDate = VestDates.Where(vss => vss.SEGMENTID <= sampleEntity.CycleId)
                    .Max(vss => vss.VESTDATE);
                var lastCycle = VestDates.Where(vss => (vss.VESTDATE == vestDate))
                   .Max(vss => vss.SEGMENTID);
                var countCycle = VestDates.Count();

                if (awardType == AwardType.PNQ)
                {
                    var sumCancelledShares = (from cancel in context.EMS_OPTION_CANCELLATIONS
                                              where cancel.GRANTID == awardId && cancel.CANCELLATIONCOMMENT == "Manual Cancellation"
                        && (cancel.SYSENTRYDATE <= sampleEntity.ProcessedDate || sampleEntity.ProcessedDate == null)
                        && (vestDate == null || (cancel.VESTDATE == vestDate))
                                              group cancel by cancel.GRANTID
                        into grp
                                              select new
                                              {
                                                  CancelledShares = grp.Sum(a => a.SHARESTRANSACTED ?? 0)
                                              }).FirstOrDefault();

                    manualCancelledShares = sumCancelledShares?.CancelledShares == null ? 0 : sumCancelledShares.CancelledShares;

                    var targetSharesRemainingSum = entities.Where(x => (x.CycleId > id)
                           && (x.CycleId <= lastCycle || countCycle <= 1)).Sum(x => x.TargetShares);

                    targetSharesRemaining = targetSharesRemainingSum;
                }
                else
                {
                    /*
                     * SumCancelledDEUs and sumCancelledShares gets the cancellations from the cancellation tables
                     * which are missing from the Banking table.  The Banking table only contain the cancellations
                     * that occurred during the performance event processing.
                     */

                    var sumCancelledDEUs = context.EMS_DEU_CANCELLATIONS.Join(context.EMS_RS_AWARD_CANCELLATIONS,
                            deu1 => deu1.RSCANCELLATIONID, rs => rs.RSCANCELLATIONID, (deu1, rs) => new { deu1, rs })
                        .Where(t => t.rs.RSAWARDID == awardId && t.rs.CANCELLATIONCOMMENT == "Manual Cancellation"
                                     && (t.rs.SYSENTRYDATE <= sampleEntity.ProcessedDate || sampleEntity.ProcessedDate == null)
                                     && (vestDate == null || t.deu1.VESTDATE == vestDate))
                                     .Select(t => (decimal?)t.deu1.SHARESCANCELLED).Sum();

                    manualCancelledDEUs = sumCancelledDEUs == null ? 0 : (decimal)sumCancelledDEUs;

                    var targetDEUsRemainingSum = entities.Where(x => (x.CycleId > id)
                                                                     && (x.CycleId <= lastCycle || countCycle <= 1)).Sum(x => x.DEUTargetShares);

                    targetDEUsRemaining = targetDEUsRemainingSum;

                    var sumCancelledShares = (from cancel in context.EMS_RS_AWARD_CANCELLATIONS
                                              where cancel.RSAWARDID == awardId && cancel.CANCELLATIONCOMMENT == "Manual Cancellation"
                                                                                && (cancel.SYSENTRYDATE <= sampleEntity.ProcessedDate ||
                                                                                    sampleEntity.ProcessedDate == null)
                                                                                && (vestDate == null || (cancel.VESTDATE == vestDate))
                                              group cancel by cancel.RSAWARDID
                            into grp
                                              select new
                                              {
                                                  CancelledShares = grp.Sum(a => a.SHARESCANCELLED ?? 0)
                                              }).FirstOrDefault();

                    manualCancelledShares = sumCancelledShares?.CancelledShares == null ? 0 : sumCancelledShares.CancelledShares;

                    var targetSharesRemainingSum = entities.Where(x => (x.CycleId > id)
                        && (x.CycleId <= lastCycle || countCycle <= 1))
                        .Sum(x => x.TargetShares);

                    targetSharesRemaining = targetSharesRemainingSum;
                }

                /*
                 * If processed then apply manual cancellation from Banking table, otherwise use cancellations from Cancellation table
                 */

                var targetSharesCycle = sampleEntitySharesData.Sum(a => a.TargetShares);
                var cycleManualCancelledSharesFinal = manualCancelledShares > targetSharesRemaining
                    ? ((targetSharesCycle < manualCancelledShares && targetSharesRemaining <= 0)
                        ? targetSharesCycle
                        : ((manualCancelledShares - targetSharesRemaining) > targetSharesCycle ? targetSharesCycle : manualCancelledShares - targetSharesRemaining))
                    : 0;

                var targetDEUsCycle = sampleEntitySharesData.Sum(a => a.DEUTargetShares);
                var manualCancelledDEUsCycle = manualCancelledDEUs > targetDEUsRemaining
                    ? ((targetDEUsCycle < manualCancelledDEUs && targetDEUsRemaining <= 0)
                        ? targetDEUsCycle
                        : ((manualCancelledDEUs - targetDEUsRemaining) > targetDEUsCycle ? targetDEUsCycle : manualCancelledDEUs - targetDEUsRemaining))
                    : 0;

                var perfSeg = new PerformanceCycleSegment();


                // now build out the child metrics
                var metricEntities = entities.Where(x => x.CycleId == id);

                foreach (var entity in metricEntities)
                {
                    var metricManualSharesCancelled = entity.TargetShares - entity.EventTargetShares;
                    var metricManualDEUsCancelled = entity.DEUTargetShares - entity.EventDeuShares;
                    decimal remaining = 0;

                    if (entity.ProcessedDate == null)
                    {
                        if (awardType == AwardType.PNQ)
                        {
                            var metricTargetSharesRemaining = entities.Where(x => (x.CycleId >= entity.CycleId)
                                && (x.CycleId < lastCycle || countCycle <= 1)
                                && (x.MetricId > entity.MetricId || x.CycleId > entity.CycleId)).Sum(x => x.TargetShares);

                            remaining = metricTargetSharesRemaining;
                        }
                        else
                        {
                            var metricTargetDEUsRemainingSum = (awardType == AwardType.PSUB && isHybridModel)
                                                                ? entities.Where(x => (x.CycleId == entity.CycleId)
                                                                    && (x.MetricId > entity.MetricId || x.CycleId > entity.CycleId)).Sum(x => x.DEUTargetShares)

                                                                : entities.Where(x => (x.CycleId >= entity.CycleId)
                                                                    && (x.CycleId < lastCycle || countCycle <= 1)
                                                                    && (x.MetricId > entity.MetricId || x.CycleId > entity.CycleId)).Sum(x => x.DEUTargetShares);

                            var deusRemaining = metricTargetDEUsRemainingSum;

                            metricManualDEUsCancelled = manualCancelledDEUs > deusRemaining
                                ? ((entity.DEUTargetShares < manualCancelledDEUs && deusRemaining <= 0)
                                    ? entity.DEUTargetShares
                                    : ((manualCancelledDEUs - deusRemaining > entity.DEUTargetShares) ? entity.DEUTargetShares : manualCancelledDEUs - deusRemaining))
                                : 0;

                            var metricTargetSharesRemaining = (awardType == AwardType.PSUB && isHybridModel)
                                                                ? entities.Where(x => (x.CycleId == entity.CycleId)
                                                                    && (x.MetricId > entity.MetricId || x.CycleId > entity.CycleId)).Sum(x => x.TargetShares)
                                                                : entities.Where(x => (x.CycleId >= entity.CycleId)
                                                                     && (x.CycleId < lastCycle || countCycle <= 1)
                                                                     && (x.MetricId > entity.MetricId || x.CycleId > entity.CycleId)).Sum(x => x.TargetShares);

                            remaining = metricTargetSharesRemaining;

                        }

                        metricManualSharesCancelled = manualCancelledShares > remaining
                                                        ? ((entity.TargetShares < manualCancelledShares && remaining <= 0)
                                                            ? entity.TargetShares
                                                            : ((manualCancelledShares - remaining > entity.TargetShares) ? entity.TargetShares : manualCancelledShares - remaining))
                                                        : 0;
                    }

                    var metricSeg = new PerformanceMetricSegment();
                    metricSeg.MetricNumber = entity.MetricId.ToInt();
                    metricSeg.MetricName = entity.MetricName;
                    metricSeg.PercentOfCycleSegmentShares = entity.PercentCycle;
                    metricSeg.MinimumPerformanceFactor = entity.MinPerf;
                    metricSeg.MaximumPerformanceFactor = entity.MaxPerf;
                    metricSeg.MetricTargetShares = entity.TargetShares;
                    metricSeg.MetricManualCancelledShares = metricManualSharesCancelled;
                    metricSeg.MetricAdjustedTargetShares = entity.TargetShares - metricManualSharesCancelled;
                    metricSeg.MetricCancelledShares = entity.CancelledShares;
                    metricSeg.MetricIncrementalShares = entity.IncShares;
                    metricSeg.DEUMetricTargetShares = entity.DEUTargetShares;
                    metricSeg.DEUMetricManualCancelledShares = metricManualDEUsCancelled;
                    metricSeg.DEUMetricAdjustedTargetShares = entity.DEUTargetShares - metricManualDEUsCancelled;
                    metricSeg.DEUMetricCancelledShares = entity.DEUCancelled;
                    metricSeg.DEUMetricIncrementalShares = entity.DEUIncremental;
                    metricSeg.ActualPerformanceFactor = entity.ActualPerfFactor;
                    metricSeg.ProcessedDate = entity.ProcessedDate;
                    metricSeg.PerformanceTreatmentType = awardTranslator.TranslatePerformanceTreatmentType(entity.PerformanceTreatmentType.ToInt());
                    if (awardType == AwardType.PSUB && !isHybridModel && isPerformanceHybridEnabled && entity.PostPerfDEUTargetShares > 0)
                    {
                        var PostPerfDeuManualCancelledShares = 0;
                        metricSeg.PostPerfDEUMetricTargetShares = entity.PostPerfDEUTargetShares;
                        metricSeg.PostPerfDEUMetricAdjustedTargetShares = metricSeg.PostPerfDEUMetricTargetShares - PostPerfDeuManualCancelledShares;
                        metricSeg.PostPerfDEUMetricSharesCancelled = entity.PostPerfDEUCancelled;
                        metricSeg.PostPerfDEUMetricIncrementalShares = entity.PostPerfDEUIncremental;
                    }
                    perfSeg.PerformanceMetricSegments.Add(metricSeg);
                }

                /*
                 * Roll up child metrics to the Performance Cycle Segments
                 */
                perfSeg.Id = sampleEntity.Id.ToInt();
                perfSeg.BankedSharesForCycle = sampleEntitySharesData.Where(a => a.ProcessedDate != null).Any()
                    ? sampleEntitySharesData.Sum(a => a.EventTargetShares)
                    - sampleEntitySharesData.Sum(a => a.CancelledShares) + sampleEntitySharesData.Sum(a => a.IncShares)
                    : 0;
                perfSeg.DEUBankedSharesForCycle = sampleEntitySharesData.Where(a => a.ProcessedDate != null).Any()
                    ? sampleEntitySharesData.Sum(a => a.DEUTargetShares) -
                      sampleEntitySharesData.Sum(a => a.DEUCancelled) +
                      sampleEntitySharesData.Sum(a => a.DEUIncremental)
                    : 0;
                perfSeg.CycleNumber = sampleEntity.CycleId.ToInt();
                perfSeg.CycleBeginDate = sampleEntity.CYCLEBEGINDATE;
                perfSeg.CycleEndDate = sampleEntity.CYCLEENDDATE;
                perfSeg.PercentSharesGranted = sampleEntity.PercentGranted;
                perfSeg.CycleTargetShares = perfSeg.PerformanceMetricSegments.Sum(x => x.MetricTargetShares);
                perfSeg.ManualCancelledShares = perfSeg.PerformanceMetricSegments.Sum(x => x.MetricManualCancelledShares);//cycleManualCancelledSharesFinal;
                perfSeg.AdjustedTargetShares = perfSeg.PerformanceMetricSegments.Sum(x => x.MetricAdjustedTargetShares);//cycleManualCancelledSharesFinal;                
                perfSeg.CycleSharesCancelled = sampleEntitySharesData.Sum(x => x.CancelledShares);
                perfSeg.CycleIncrementalShares = sampleEntitySharesData.Sum(x => x.IncShares);
                perfSeg.DEUCycleTargetShares = perfSeg.PerformanceMetricSegments.Sum(x => x.DEUMetricTargetShares);
                perfSeg.DEUManualCancelledShares = perfSeg.PerformanceMetricSegments.Sum(x => x.DEUMetricManualCancelledShares);
                perfSeg.DEUAdjustedTargetShares = perfSeg.PerformanceMetricSegments.Sum(x => x.DEUMetricAdjustedTargetShares);
                perfSeg.DEUCycleSharesCancelled = sampleEntitySharesData.Sum(x => x.DEUCancelled);
                perfSeg.DEUCycleIncrementalShares = sampleEntitySharesData.Sum(x => x.DEUIncremental);
                perfSeg.Time = sampleEntity.TimeUnitCount;
                perfSeg.Unit = sampleEntity.TimeUnit;
                perfSeg.VestDate = sampleEntity.VestDate;
                perfSeg.PerformanceScheduleId = sampleEntity.PerformanceScheduleId;
                if (awardType == AwardType.PSUB || awardType == AwardType.PSUH)
                {
                    perfSeg.DEUBankedSharesForCycle = sampleEntitySharesData.Where(a => a.ProcessedDate != null).Any() ? perfSeg.DEUBankedSharesForCycle - perfSeg.DEUManualCancelledShares : 0;
                }
                if (awardType == AwardType.PSUB && !isHybridModel && isPerformanceHybridEnabled && perfSeg.PerformanceMetricSegments.Sum(x => x.PostPerfDEUMetricTargetShares) > 0)
                {
                    perfSeg.PostPerfDEUCycleTargetShares = perfSeg.PerformanceMetricSegments.Sum(x => x.PostPerfDEUMetricTargetShares);
                    perfSeg.PostPerfDEUAdjustedTargetShares = perfSeg.PerformanceMetricSegments.Sum(x => x.PostPerfDEUMetricAdjustedTargetShares);
                    perfSeg.PostPerfDEUCycleSharesCancelled = perfSeg.PerformanceMetricSegments.Sum(x => x.PostPerfDEUMetricSharesCancelled);
                    perfSeg.PostPerfDEUCycleIncrementalShares = perfSeg.PerformanceMetricSegments.Sum(x => x.PostPerfDEUMetricIncrementalShares);
                    perfSeg.PostPerfDEUBankedSharesForCycle = sampleEntitySharesData.Where(a => a.ProcessedDate != null).Any()
                        ? perfSeg.PerformanceMetricSegments.Sum(x => x.PostPerfDEUMetricTargetShares)
                            + perfSeg.PerformanceMetricSegments.Sum(x => x.PostPerfDEUMetricIncrementalShares)
                            - perfSeg.PerformanceMetricSegments.Sum(x => x.PostPerfDEUMetricSharesCancelled)
                           : 0;

                    perfSeg.DEUCycleTargetShares = (decimal)(perfSeg.DEUCycleTargetShares - perfSeg.PostPerfDEUCycleTargetShares);
                    perfSeg.DEUAdjustedTargetShares = (decimal)(perfSeg.DEUAdjustedTargetShares - perfSeg.PostPerfDEUCycleTargetShares);
                    perfSeg.DEUCycleSharesCancelled = (decimal)(perfSeg.DEUCycleSharesCancelled - perfSeg.PostPerfDEUCycleSharesCancelled);
                    perfSeg.DEUCycleIncrementalShares = (decimal)(perfSeg.DEUCycleIncrementalShares - perfSeg.PostPerfDEUCycleIncrementalShares);
                    perfSeg.DEUBankedSharesForCycle = (decimal)(perfSeg.DEUBankedSharesForCycle - perfSeg.PostPerfDEUCycleTargetShares + perfSeg.PostPerfDEUCycleSharesCancelled - perfSeg.PostPerfDEUCycleIncrementalShares);
                }
                perfSegs.Add(perfSeg);
            }

            return perfSegs;
        }

        [Trace]
        public List<PerformanceMetricSegment> GetHybridMetrices(int companyId)
        {

            var metricSegments = new List<PerformanceMetricSegment>();

            var perfCycleIds = context.EMS_PERF_SCHEDULES
                .Where(p => p.HYBRIDMODEL == "N" && p.APPLYTOHYBRIDMODEL == "Y" && p.COMPANYID == companyId)
                .Select(p => p.PERFSCHEDULEID)
                .ToList();

            var metrices = context.EMS_PERF_SEGMENT_METRICS
                .Where(m => perfCycleIds.Contains(m.PERFSCHEDULEID))
                .Select(m => new PerformanceMetricSegment
                {
                    MetricNumber = (int)m.UNIQUEMETRICID,
                    MetricName = m.METRICNAME,
                    Id = (int)m.UNIQUEMETRICID,
                    PerformanceScheduleId = m.PERFSCHEDULEID
                })
                .ToList();

            metricSegments.AddRange(metrices);

            return metricSegments;

        }

        [Trace]
        private List<PerformanceCycleSegment> GetPerformanceCycleSegmentsForCycles(int performanceScheduleId)
        {
            var entities =
                context.EMS_PERF_SEGMENT_METRICS.Where(x => x.PERFSCHEDULEID == performanceScheduleId).Select(x => new
                {
                    CycleId = x.UNIQUECYCLEID,
                    PercentGranted = x.PERCENTOFSHARESGRANTED,
                    TimeUnit = x.TIMEUNIT,
                    TimeUnitCount = x.TIMEQUANTITY,
                    MetricNumber = x.UNIQUEMETRICID,
                    PercentOfCycleSegmentShares = x.PERCENTOFCYCLESHARES,
                    MinFactor = x.MINPERFFACTOR,
                    MaxFactor = x.MAXPERFFACTOR,
                    MetricName = x.METRICNAME,
                    MetricId = x.SEGMENTMETRICID,
                    PerformanceTreatmentType = x.PERFTREATMENTTYPEID
                }).OrderBy(x => x.CycleId).ToList();


            var grouped = entities.GroupBy(x => x.CycleId);
            var awardEnumTranslator = new AwardEnumTranslator();
            var perfSegs = new List<PerformanceCycleSegment>();
            var awardTranslator = new AwardEnumTranslator();

            foreach (var grp in grouped)
            {
                var seg = new PerformanceCycleSegment();
                seg.CycleNumber = grp.First().CycleId.ToInt();
                seg.PercentSharesGranted = grp.First().PercentGranted;
                seg.Unit = awardEnumTranslator.TranslateShortTimeUnit(grp.First().TimeUnit);
                seg.Time = grp.First().TimeUnitCount.ToInt();
                // create the performancecyclesegment
                foreach (var item in grp)
                {
                    //create MS list 
                    var ms = new PerformanceMetricSegment()
                    {
                        MetricNumber = item.MetricNumber.ToInt(),
                        MetricName = item.MetricName,
                        PercentOfCycleSegmentShares = item.PercentOfCycleSegmentShares,
                        MinimumPerformanceFactor = item.MinFactor,
                        MaximumPerformanceFactor = item.MaxFactor,
                        PerformanceTreatmentType = awardTranslator.TranslatePerformanceTreatmentType(item.PerformanceTreatmentType.ToInt()),
                        Id = item.MetricId.ToInt()
                    };
                    seg.PerformanceMetricSegments.Add(ms);
                }
                perfSegs.Add(seg);
            }

            return perfSegs;
        }

        [Trace]
        private List<string> GetAwardLabels(int awardId, string awardCode)
        {
            return context.BS__LOOKUP_VALUES.Where(z => z.LOOKUPCATEGORYID == (int)LookupCategory.AwardLabel &&
                context.EMS_AWARD_LABELS.Where(y => y.GRANTORAWARDID == awardId && y.AWARDTYPE == awardCode)
                    .Select(y => y.LOOKUPID)
                    .Contains(z.LOOKUPID)).Select(z => z.VALUE).ToList();
        }

        [Trace]
        private List<AwardProcessingDefault> GetAwardProcessingDefaults(int awardId, int perfAwardType, bool retirementEligibilityRuleEnabled = false)
        {

            var awardTranslator = new AwardEnumTranslator();
            var transTranslator = new TransactionEnumTranslator();

            var autogen = "N";
            var defaults = new List<AwardProcessingDefault>();

            var perfSchedule = (from schedule in context.EMS_PERF_SCHEDULES
                                join award in context.EMS_RS_AWARDS on schedule.PERFSCHEDULEID equals award.PERFSCHEDULEID
                                where award.RSAWARDID == awardId
                                select new
                                {
                                    autoGenerated = schedule.AUTOGENERATED ?? "N"
                                }).ToList();
            if (perfSchedule.Any())
            {
                autogen = perfSchedule[0].autoGenerated ?? "N";
            }

            var typeCodes = new[] { "83bElection", "RSTaxAtDeferral", "RSTaxAtRelease" };
            var retirementEligibilityRuleTypeCodes = new[] { "RSAREDate", "RSAREVestWRel", "RSAREVestWDef" };

            var selectDefaultTaxPayments = (from x in context.EMS_AWARDTYPE_TRNXTYPES
                                            join t in context.EMS_TRANSACTION_TYPES on x.TRANSACTIONTYPECODE equals t.TRANSACTIONTYPECODE
                                            join r in context.EMS_RS_AWARDS on x.AWARDTYPECODE equals r.RESTRICTEDSTOCKTYPECODE
                                            join p in context.EMS_RS_AWARD_TX_PMNT_METHODS on new { x.TRANSACTIONTYPECODE, r.RSAWARDID } equals new
                                            { p.TRANSACTIONTYPECODE, p.RSAWARDID } into payments
                                            from paymentMethod in payments.DefaultIfEmpty()
                                            where r.RSAWARDID == awardId &&
                                                  ((!r.RESTRICTEDSTOCKTYPECODE.Equals("PIU") &&
                                                    (perfAwardType != 2 || autogen != "N" || !typeCodes.Contains(x.TRANSACTIONTYPECODE))) ||
                                                   r.RESTRICTEDSTOCKTYPECODE.Equals("PIU") &&
                                                   (r.PIUDISTRIBUTIONMETHOD.Equals("S") && x.TRANSACTIONTYPECODE.Equals("FullRSTax") ||
                                                    (r.PIUDISTRIBUTIONMETHOD.Equals("C") &&
                                                     new[] { "CPSUPayout", "CRSUPayout" }.Contains(x.TRANSACTIONTYPECODE)) ||
                                                    x.TRANSACTIONTYPECODE.Equals("83bElection")))
                                            orderby
                                                t.TRANSACTIONTYPECODE.Equals("FullRSTax") ? 10
                                                : t.TRANSACTIONTYPECODE.Equals("RSTaxAtDeferral") ? 20
                                                : t.TRANSACTIONTYPECODE.Equals("RSTaxAtRelease") ? 30
                                                : t.TRANSACTIONTYPECODE.Equals("RSUREDate") ? 40
                                                : t.TRANSACTIONTYPECODE.Equals("RSUREVestWRel") ? 50
                                                : t.TRANSACTIONTYPECODE.Equals("RSUREVestWDef") ? 60
                                                : t.TRANSACTIONTYPECODE.Equals("RSAREDate") ? 80
                                                : t.TRANSACTIONTYPECODE.Equals("RSAREVestWRel") ? 90
                                                : t.TRANSACTIONTYPECODE.Equals("RSAREVestWDef") ? 100
                                                : 70
                                            select new
                                            {
                                                t.TRANSACTIONTYPECODE,
                                                t.DESCRIPTION,
                                                paymentMethod
                                            })
                                            .Where(x => !retirementEligibilityRuleTypeCodes.Contains(x.TRANSACTIONTYPECODE) || retirementEligibilityRuleEnabled).ToList();

            // get election selection
            var p1 = new OracleParameter("InAwardID", awardId);

            foreach (var defaultTaxPayment in selectDefaultTaxPayments)
            {
                var p2 = new OracleParameter("InTransactionType", defaultTaxPayment.TRANSACTIONTYPECODE);
                var parameters = new Object[] { p1, p2 };

                var electionList =
                    context.Database.SqlQuery<string>(
                        "select F_EMS_GET_RS_SHARE_ELECTION(:InAwardID, :InTransactionType) from dual", parameters)
                        .ToList();

                var election = electionList.Any() ? electionList[0] : "";
                var def = new AwardProcessingDefault();

                if (election == "SA" || election == "HA")
                {
                    def.ElectionMethod = awardTranslator.TranslateElectionMethod(election);
                }
                else
                {
                    electionList =
                        context.Database.SqlQuery<string>(
                            "select F_EMS_GET_RS_TX_PMNT_METHOD(:InAwardID, :InTransactionType) from dual", parameters)
                            .ToList();
                    election = electionList.Any() ? electionList[0] : "";
                    if (election == "WHTC" || election == "STC")
                    {
                        def.ElectionMethod = awardTranslator.TranslateElectionMethod(election);
                    }
                }
                def.TaxEvent = transTranslator.TranslateTransactionType(defaultTaxPayment.TRANSACTIONTYPECODE ?? "", true);
                var paymentMethod = defaultTaxPayment.paymentMethod;
                if (paymentMethod == null)
                {
                    def.TaxPaymentMethod = awardTranslator.TranslateAwardPaymentMethod("");
                    def.ShareElection = awardTranslator.TranslateShareElectionMethod("");
                }
                else
                {
                    def.TaxPaymentMethod = awardTranslator.TranslateAwardPaymentMethod(paymentMethod.TAXPAYMENTMETHOD ?? "");
                    def.ShareElection = awardTranslator.TranslateShareElectionMethod(paymentMethod.SHAREELECTION ?? "");
                }
                defaults.Add(def);
            }

            return defaults;
        }

        [Trace]
        private List<OptionFairValueOverride> GetOptionFairValueOverrides(int awardId)
        {
            var overrides = new List<OptionFairValueOverride>();
            var entities = context.EMS_OPTION_FAIR_VALUE_DETAILS.Where(x => x.GRANTID == awardId).OrderBy(x => x.ASOFDATE).ToList();
            foreach (var entity in entities)
            {
                var item = new OptionFairValueOverride();
                item.Id = entity.OPTFVID.ToInt();
                item.DividendRate = entity.DIVIDENDRATE;
                item.FairValue = entity.FAIRVALUE;
                item.MarketPriceAtGrant = entity.MARKETPRICEATGRANT;
                item.PricingTerm = entity.PRICINGTERM;
                item.RiskFreeInterestRate = entity.RISKFREEINTERESTRATE;
                item.VolatilityRate = entity.VOLATILITYRATE;
                item.TrancheEndDate = entity.TRANCHEENDDATE;
                if (entity.ASOFDATE != null) item.AsOfDate = entity.ASOFDATE.Value;
                item.AccountingStandard = entity.ACCOUNTINGSTANDARD;
                overrides.Add(item);
            }
            return overrides;
        }

        [Trace]
        private List<int> GetOptionFairValueOverrideIdsForDelete(int awardId, List<decimal> fairValueOverrideIds)
        {
            var overrideIdsForDelete = context.EMS_OPTION_FAIR_VALUE_DETAILS
                .Where(x => x.GRANTID == awardId && !fairValueOverrideIds.Contains(x.OPTFVID))
                .Select(x => (int)x.OPTFVID).ToList();
            return overrideIdsForDelete;
        }

        [Trace]
        private List<AwardFairValueOverride> GetRSFairValueOverrides(int awardId, bool isPerformanceHybridEnabled = false, bool isHybridAward = false)
        {
            var overrides = new List<AwardFairValueOverride>();
            var entities = context.EMS_RS_FAIR_VALUE_DETAILS.Where(x => x.AWARDID == awardId)
                                                            .OrderBy(x => x.ASOFDATE)
                                                            .ToList();
            foreach (var entity in entities)
            {
                var item = new AwardFairValueOverride();
                item.Id = entity.RSFVID.ToInt();
                item.FairMarketValue = entity.FAIRMARKETVALUE?.ToDecimal();
                item.FairValue = entity.FAIRVALUE?.ToDecimal();
                item.PurchasePrice = entity.PURCHASEPRICE?.ToDecimal();
                item.TrancheDate = entity.TRANCHEDATE;
                item.AsOfDate = entity.ASOFDATE;
                item.AccountingStandard = entity.ACCOUNTINGSTANDARD;
                if (isPerformanceHybridEnabled && entity.TRANCHEDATE != null) item.TrancheDate = entity.TRANCHEDATE.Value;
                if (isPerformanceHybridEnabled && isHybridAward)
                {
                    if (entity.EMS_PERF_SCHEDULE != null)
                    {
                        item.PerformanceCycle = new PerformanceCycle
                        {
                            Id = entity.EMS_PERF_SCHEDULE.PERFSCHEDULEID.ToInt(),
                            CycleScheduleName = entity.EMS_PERF_SCHEDULE.SCHEDULENAME
                        };
                    }
                    if (entity.EMS_PERF_SEGMENT_METRIC != null)
                    {
                        item.PerformanceMetric = new PerformanceMetric
                        {
                            Id = entity.EMS_PERF_SEGMENT_METRIC.SEGMENTMETRICID.ToInt(),
                            MetricNumber = entity.EMS_PERF_SEGMENT_METRIC.UNIQUEMETRICID.ToInt(),
                            MetricName = entity.EMS_PERF_SEGMENT_METRIC.METRICNAME,
                            PerformanceScheduleId = entity.EMS_PERF_SEGMENT_METRIC.PERFSCHEDULEID.ToInt()
                        };
                    }
                }
                overrides.Add(item);
            }
            return overrides;
        }

        [Trace]
        private List<int> GetRSFairValueOverrideIdsForDelete(int awardId, List<decimal> fairValueOverrideIds)
        {
            var overrideIdsForDelete = context.EMS_RS_FAIR_VALUE_DETAILS
                .Where(x => x.AWARDID == awardId && !fairValueOverrideIds.Contains(x.RSFVID)).Select(x => (int)x.RSFVID)
                .ToList();
            return overrideIdsForDelete;
        }

        [Trace]
        private List<ExpenseOverride> GetOptionExpenseOverrides(int awardId)
        {
            var overrides = new List<ExpenseOverride>();
            var entities = context.EMS_OPT_EXP_OVR.Where(x => x.GRANTID == awardId).OrderBy(x => x.ASOFDATE).ToList();
            foreach (var entity in entities)
            {
                var item = new ExpenseOverride();
                item.CommonEquivalentExpenseToDate = entity.CEEXPENSETODATE;
                item.ExpenseToDate = entity.EXPENSETODATE;
                item.VestedExpense = entity.VESTEDEXPENSE;
                item.AsOfDate = entity.ASOFDATE;
                overrides.Add(item);
            }
            return overrides;
        }

        [Trace]
        private List<ExpenseOverride> GetRSExpenseOverrides(int awardId)
        {
            var overrides = new List<ExpenseOverride>();
            var entities = context.EMS_RS_EXP_OVR.Where(x => x.RSAWARDID == awardId).OrderBy(x => x.ASOFDATE).ToList();
            foreach (var entity in entities)
            {
                var item = new ExpenseOverride();
                item.CommonEquivalentExpenseToDate = entity.CEEXPENSETODATE;
                item.ExpenseToDate = entity.EXPENSETODATE;
                item.VestedExpense = entity.VESTEDEXPENSE;
                item.AsOfDate = entity.ASOFDATE;
                overrides.Add(item);
            }
            return overrides;
        }

        [Trace]
        private List<ForfeitureRateOverride> GetForfeitureOverrides(int companyId, int awardId)
        {
            var overrides = new List<ForfeitureRateOverride>();
            var entities =
                context.EMS_FORFEITURE_EXP_PERCENTAGES.Where(x => x.COMPANYID == companyId && x.AWARDID == awardId).OrderBy(x => x.ASOFDATE)
                    .ToList();
            foreach (var entity in entities)
            {
                var item = new ForfeitureRateOverride();
                item.Id = entity.FORFEITUREEXPPCTID.ToInt();
                item.AllExperienceGroups = entity.ALLEXPERIENCEGROUPS == "Y";
                item.AllVestingYears = entity.ALLVESTINGYEARS == "Y";
                item.BeginDate = entity.BEGINDATE;
                item.ForfeiturePercentage = entity.FORFEITUREPCT;
                item.StatisticalForfeiturePercentage = entity.STATISTICALFORFEITUREPCT;
                item.VestingYears = entity.VESTINGYEARS?.ToInt();
                item.AsOfDate = entity.ASOFDATE;
                item.VestingDate = entity.VESTINGDATE;
                if (entity.EMS_PERF_SCHEDULE != null)
                {
                    item.PerformanceCycle = new PerformanceCycle
                    {
                        Id = entity.EMS_PERF_SCHEDULE.PERFSCHEDULEID.ToInt(),
                        CycleScheduleName = entity.EMS_PERF_SCHEDULE.SCHEDULENAME
                    };
                }
                if (entity.EMS_PERF_SEGMENT_METRIC != null)
                {
                    item.PerformanceMetric = new PerformanceMetric
                    {
                        Id = entity.EMS_PERF_SEGMENT_METRIC.SEGMENTMETRICID.ToInt(),
                        MetricNumber = entity.EMS_PERF_SEGMENT_METRIC.UNIQUEMETRICID.ToInt(),
                        MetricName = entity.EMS_PERF_SEGMENT_METRIC.METRICNAME,
                        PerformanceScheduleId = entity.EMS_PERF_SEGMENT_METRIC.PERFSCHEDULEID.ToInt()
                    };
                }

                if (entity.EXPERIENCEGROUPID.HasValue)
                {
                    int lookupCatId = (int)LookupCategory.ExperienceGroup;
                    item.ExperienceGroup = context.BS__LOOKUP_VALUES.Where(
                            x =>
                                x.COMPANYID == companyId && x.LOOKUPCATEGORYID == lookupCatId &&
                                x.LOOKUPID == entity.EXPERIENCEGROUPID)
                        .Select(x => x.DESCRIPTION).Single();
                }

                overrides.Add(item);
            }
            return overrides;
        }

        [Trace]
        private List<int> GetForfeitureOverrideIdsForDelete(int companyId, int awardId, List<decimal> forfeitureOverrides)
        {
            var overrideIdsForDelete = context.EMS_FORFEITURE_EXP_PERCENTAGES
                .Where(x => x.COMPANYID == companyId && x.AWARDID == awardId &&
                            !forfeitureOverrides.Contains(x.FORFEITUREEXPPCTID)).Select(x => (int)x.FORFEITUREEXPPCTID)
                .ToList();
            return overrideIdsForDelete;
        }

        [Trace]
        private List<TerminationConfiguration> GetStockOptionTermConfigs(int awardId, int planId, int companyId, string awardTypeCode)
        {
            // Get default term configs
            var defaultTermConfigs = context.BS__LOOKUP_VALUES
                .Where(lva => lva.LOOKUPCATEGORYID == (int)LookupCategory.TerminationReason)
                .Where(lva => lva.COMPANYID == null || lva.COMPANYID == companyId)
                .Select(lva => new TerminationConfiguration()
                {
                    IsCustomTermReason = lva.COMPANYID.HasValue,
                    TerminationTypeId = (int)lva.LOOKUPID,
                    TerminationDescription = lva.DESCRIPTION,
                    TerminationValue = lva.VALUE
                })
                .ToList();

            var translateTerminationAction = PlanEnumTranslator.TranslateTerminationAction();

            // Get plan term configs
            var planPeriodSelector = PlanDal.TerminationExercisePeriodSelector();
            var planUnitsSelector = PlanDal.TerminationExercisePeriodUnitsSelector();
            var planTermConfigs = context.EMS_PLAN_TERM_ACTIONS
                .AsExpandable()
                .Where(pta => pta.STOCKOPTIONPLANID == planId && pta.EMSAWARDTYPECODE == awardTypeCode && pta.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId)
                .Select(pta => new TerminationConfiguration()
                {
                    TerminationTypeId = (int)pta.TERMINATIONTYPELOOKUPID,
                    TerminationAction = translateTerminationAction.Invoke(pta.TERMINATIONACTION),
                    TerminationExercisePeriod = planPeriodSelector.Invoke(pta, awardTypeCode),
                    TerminationExercisePeriodUnits = planUnitsSelector.Invoke(pta, awardTypeCode)
                })
                .ToList();

            // Get StockOption's term config
            var grantPeriodSelector = GrantDal.TerminationExercisePeriodSelector();
            var grantUnitsSelector = GrantDal.TerminationExercisePeriodUnitsSelector();
            var awardTermConfigs = context.EMS_OPTION_TERM_ACTIONS
                .AsExpandable()
                .Where(ota => ota.GRANTID == awardId && ota.BS__EMS_OPTION_GRANT.COMPANYID == companyId)
                .Select(ota => new TerminationConfiguration()
                {
                    TerminationTypeId = (int)ota.TERMINATIONTYPELOOKUPID,
                    TerminationAction = translateTerminationAction.Invoke(ota.TERMINATIONACTION),
                    TerminationExercisePeriod = grantPeriodSelector.Invoke((int)ota.TERMINATIONTYPELOOKUPID, ota.BS__EMS_OPTION_GRANT),
                    TerminationExercisePeriodUnits = grantUnitsSelector.Invoke((int)ota.TERMINATIONTYPELOOKUPID, ota.BS__EMS_OPTION_GRANT)
                })
                .ToList();

            TerminationConfiguration resultSelector(TerminationConfiguration a, TerminationConfiguration b) =>
                b == default ? a : new TerminationConfiguration()
                {
                    TerminationAction = b.TerminationAction,
                    TerminationExercisePeriod = b.TerminationExercisePeriod,
                    TerminationExercisePeriodUnits = b.TerminationExercisePeriodUnits,
                    TerminationTypeId = a.TerminationTypeId,
                    IsCustomTermReason = a.IsCustomTermReason,
                    TerminationDescription = a.TerminationDescription,
                    TerminationValue = a.TerminationValue
                };

            // defaults <-- plan <-- award
            var termConfigs = defaultTermConfigs
                .SelectMany(o => planTermConfigs.Where(i => i.TerminationTypeId == o.TerminationTypeId).DefaultIfEmpty(), resultSelector)
                .SelectMany(o => awardTermConfigs.Where(i => i.TerminationTypeId == o.TerminationTypeId).DefaultIfEmpty(), resultSelector)
                .OrderBy(t => t.TerminationTypeId)
                .ToList();

            return termConfigs;
        }

        [Trace]
        private List<ServicePeriodOverride> GetOptionServicePeriodOverrides(int awardId, bool isPerformanceHybridEnabled = false)
        {
            var overrides = new List<ServicePeriodOverride>();
            var entities =
                context.EMS_SERVICE_PERIOD_OVERRIDES.Where(x => x.AWARDID == awardId && x.AWARDTYPE == "O").OrderBy(x => x.ASOFDATE).ToList();
            foreach (var entity in entities)
            {
                var item = new ServicePeriodOverride();
                item.Id = entity.SERVICEPERIODOVERRIDEID.ToInt();
                item.RecognizeUnamortizedExpenseStraightline = entity.RECOGNIZEUNAMTEXP == "Y";
                if (entity.SERVICEPERIODBEGINDATE != null)
                    item.ServicePeriodBeginDate = entity.SERVICEPERIODBEGINDATE.Value;
                if (entity.SERVICEPERIODENDDATE != null) item.ServicePeriodEndDate = entity.SERVICEPERIODENDDATE.Value;
                if (isPerformanceHybridEnabled && entity.VestingDate != null) item.VestingDate = entity.VestingDate.Value;
                item.AsOfDate = entity.ASOFDATE;
                overrides.Add(item);
            }
            return overrides;
        }

        [Trace]
        private List<int> GetOptionServicePeriodOverrideIdsForDelete(int awardId, List<decimal> servicePeriodOverrideIds)
        {
            var overrideIdsForDelete = context.EMS_SERVICE_PERIOD_OVERRIDES
                .Where(x => x.AWARDID == awardId && x.AWARDTYPE == "O" &&
                            !servicePeriodOverrideIds.Contains(x.SERVICEPERIODOVERRIDEID))
                .Select(x => (int)x.SERVICEPERIODOVERRIDEID).ToList();
            return overrideIdsForDelete;
        }

        [Trace]
        private List<ServicePeriodOverride> GetRSServicePeriodOverrides(int awardId, bool isPerformanceHybridEnabled = false, bool isHybridAward = false)
        {
            var overrides = new List<ServicePeriodOverride>();
            var entities =
                context.EMS_SERVICE_PERIOD_OVERRIDES
                .Where(x => x.AWARDID == awardId && x.AWARDTYPE == "R")
                .OrderBy(x => x.ASOFDATE)
                .ToList();
            foreach (var entity in entities)
            {
                var item = new ServicePeriodOverride();
                item.Id = entity.SERVICEPERIODOVERRIDEID.ToInt();
                item.RecognizeUnamortizedExpenseStraightline = entity.RECOGNIZEUNAMTEXP == "Y";
                if (entity.SERVICEPERIODBEGINDATE != null)
                    item.ServicePeriodBeginDate = entity.SERVICEPERIODBEGINDATE.Value;
                if (entity.SERVICEPERIODENDDATE != null) item.ServicePeriodEndDate = entity.SERVICEPERIODENDDATE.Value;
                if (isPerformanceHybridEnabled && entity.VestingDate != null) item.VestingDate = entity.VestingDate.Value;
                if (isPerformanceHybridEnabled && isHybridAward)
                {
                    if (entity.PerfScheduleId != null && entity.EMS_PERF_SCHEDULE != null)
                    {
                        item.PerformanceCycle = new PerformanceCycle
                        {
                            Id = entity.EMS_PERF_SCHEDULE.PERFSCHEDULEID.ToInt(),
                            CycleScheduleName = entity.EMS_PERF_SCHEDULE.SCHEDULENAME
                        };
                    }
                    if (entity.SegmentMetricId != null && entity.EMS_PERF_SEGMENT_METRIC != null)
                    {
                        item.PerformanceMetric = new PerformanceMetric
                        {
                            Id = entity.EMS_PERF_SEGMENT_METRIC.SEGMENTMETRICID.ToInt(),
                            MetricNumber = entity.EMS_PERF_SEGMENT_METRIC.UNIQUEMETRICID.ToInt(),
                            MetricName = entity.EMS_PERF_SEGMENT_METRIC.METRICNAME,
                            PerformanceScheduleId = entity.EMS_PERF_SEGMENT_METRIC.PERFSCHEDULEID.ToInt()
                        };
                    }
                }
                item.AsOfDate = entity.ASOFDATE;
                overrides.Add(item);
            }
            return overrides;
        }

        [Trace]
        private List<int> GetRSServicePeriodOverrideIdsForDelete(int awardId, List<decimal> servicePeriodOverrideIds)
        {
            var overrideIdsForDelete = context.EMS_SERVICE_PERIOD_OVERRIDES
                .Where(x => x.AWARDID == awardId && x.AWARDTYPE == "R" &&
                            !servicePeriodOverrideIds.Contains(x.SERVICEPERIODOVERRIDEID))
                .Select(x => (int)x.SERVICEPERIODOVERRIDEID).ToList();
            return overrideIdsForDelete;
        }

        [Trace]
        private List<TerminationOverride> GetTerminationOverridesForOptionGrant(int companyId, int grantId)
        {
            var translateTerminationAction = PlanEnumTranslator.TranslateTerminationAction();

            var query = context.EMS_OPT_TERM_OVR.AsExpandable()
                .Where(x => x.GRANTID == grantId && x.BS__EMS_OPTION_GRANT.COMPANYID == companyId)
                .Select(x => new TerminationOverride()
                {
                    AsOfDate = x.ASOFDATE,
                    SharesToCancel = x.SHARESCANCELLED,
                    TerminationAction = x.TERMINATIONACTION == null ? (TerminationAction?)null : translateTerminationAction.Invoke(x.TERMINATIONACTION),
                    OptionExpirationDate = x.EXPIRATIONDATE,
                }).OrderBy(x => x.AsOfDate);

            var result = query.ToList();
            return result;
        }

        [Trace]
        private List<TerminationOverride> GetTerminationOverridesForRsAward(int companyId, int awardId)
        {
            var translateTerminationAction = PlanEnumTranslator.TranslateTerminationAction();

            var query = context.EMS_RS_TERM_OVR.AsExpandable()
                .Where(x => x.RSAWARDID == awardId && x.EMS_RS_AWARD.COMPANYID == companyId)
                .Select(x => new TerminationOverride()
                {
                    AsOfDate = x.ASOFDATE,
                    SharesToCancel = x.SHARESCANCELLED,
                    TerminationAction = x.TERMINATIONACTION == null ? (TerminationAction?)null : translateTerminationAction.Invoke(x.TERMINATIONACTION),
                }).OrderBy(x => x.AsOfDate);

            var result = query.ToList();
            return result;
        }

        [Trace]
        private List<TerminationConfiguration> GetAwardTerminationSettings(int awardId, int planId, AwardType awardType, int companyId)
        {
            var awardTypeCode = new AwardEnumTranslator().TranslateAwardType(awardType, "EMS_PLAN_TERM_ACTION");
            var TranslateTerminationAction = PlanEnumTranslator.TranslateTerminationAction();

            // fall back to plan level settings, or to defaults
            // Same logic is in the F_EMS_GET_TERMINATION_ACTION function in the Database
            var query = context.BS__LOOKUP_VALUES.AsExpandable()
                .Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.TerminationReason && (x.COMPANYID == null || x.COMPANYID == companyId))
                .SelectMany(
                    o => context.EMS_PLAN_TERM_ACTIONS.Where(x => x.STOCKOPTIONPLANID == planId && x.EMSAWARDTYPECODE == awardTypeCode && x.TERMINATIONTYPELOOKUPID == o.LOOKUPID).DefaultIfEmpty(),
                    (a, b) => new TerminationConfiguration()
                    {
                        IsCustomTermReason = a.COMPANYID.HasValue,
                        TerminationTypeId = (int)a.LOOKUPID,
                        TerminationAction = TranslateTerminationAction.Invoke(b.TERMINATIONACTION),
                        TerminationDescription = a.DESCRIPTION,
                        TerminationValue = a.VALUE
                    })
                .SelectMany(
                    o => context.EMS_RS_AWARD_TERM_ACTIONS.Where(x => x.RSAWARDID == awardId && x.TERMINATIONTYPELOOKUPID == o.TerminationTypeId).DefaultIfEmpty(),
                    (a, b) => b == default ? a : new TerminationConfiguration()
                    {
                        IsCustomTermReason = a.IsCustomTermReason,
                        TerminationTypeId = a.TerminationTypeId,
                        TerminationAction = TranslateTerminationAction.Invoke(b.TERMINATIONACTION),
                        TerminationDescription = a.TerminationDescription,
                        TerminationValue = a.TerminationValue
                    })
                .OrderBy(t => t.TerminationTypeId);

            var result = query.ToList();
            return result;
        }

        [Trace]
        private void UpdateTerminationActions(EMS_RS_AWARD entity, List<TerminationConfiguration> termConfigs)
        {
            var ids = termConfigs.Select(x => (decimal)x.TerminationTypeId).ToList();

            // Refresh term actions from the Database. This is needed because there is T_AI_EMS_RS_AWARD trigger
            // in EMS_RS_AWARD table that inserts records into EMS_RS_AWARD_TERM_ACTION table.
            var termActionEntities = context.EMS_RS_AWARD_TERM_ACTIONS
                .Where(x => x.RSAWARDID == entity.RSAWARDID && ids.Contains(x.TERMINATIONTYPELOOKUPID))
                .ToList();

            var planTranslator = new PlanEnumTranslator();

            foreach (var termConfig in termConfigs)
            {
                var termActionEntity = termActionEntities
                    .FirstOrDefault(x => x.TERMINATIONTYPELOOKUPID == termConfig.TerminationTypeId);

                if (termActionEntity == null)
                {
                    termActionEntity = new EMS_RS_AWARD_TERM_ACTION
                    {
                        RSAWARDID = entity.RSAWARDID,
                        TERMINATIONTYPELOOKUPID = termConfig.TerminationTypeId,
                    };
                    context.EMS_RS_AWARD_TERM_ACTIONS.Add(termActionEntity);
                }

                termActionEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(termConfig.TerminationAction);
            }
        }

        [Trace]
        private void UpdateTerminationActions(BS__EMS_OPTION_GRANT entity, List<TerminationConfiguration> termConfigs)
        {
            var ids = termConfigs.Select(x => (decimal)x.TerminationTypeId).ToList();

            // Refresh term actions from the Database. This is needed because there is T_AI_EMS_OPTION_GRANT trigger
            // in BS__EMS_OPTION_GRANT table that inserts records into EMS_OPTION_TERM_ACTION table.
            var termActionEntities = context.EMS_OPTION_TERM_ACTIONS
                .Where(x => x.GRANTID == entity.GRANTID && ids.Contains(x.TERMINATIONTYPELOOKUPID))
                .ToList();

            var planTranslator = new PlanEnumTranslator();

            foreach (var termConfig in termConfigs)
            {
                var termActionEntity = termActionEntities
                    .FirstOrDefault(x => x.TERMINATIONTYPELOOKUPID == termConfig.TerminationTypeId);

                if (termActionEntity == null)
                {
                    termActionEntity = new EMS_OPTION_TERM_ACTION
                    {
                        GRANTID = entity.GRANTID,
                        TERMINATIONTYPELOOKUPID = termConfig.TerminationTypeId,
                    };
                    context.EMS_OPTION_TERM_ACTIONS.Add(termActionEntity);
                }

                termActionEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(termConfig.TerminationAction);
            }
        }

        [Trace]
        private List<TerminationConfiguration> FilterTerminationConfigs(int companyId, List<TerminationConfiguration> termConfigs)
        {
            var validTermTypeIds = context.BS__LOOKUP_VALUES
                .Where(x => (x.COMPANYID == null || x.COMPANYID == companyId) && x.LOOKUPCATEGORYID == (int)LookupCategory.TerminationReason)
                .Select(x => x.LOOKUPID)
                .ToList();

            return termConfigs.Where(x => validTermTypeIds.Contains(x.TerminationTypeId)).ToList();
        }

        [Trace]
        private void DeleteRSCancellation(decimal awardId, decimal cancellationid, decimal userId)
        {
            var userParams = new[]
            {
                new OracleParameter("InRSAwardID", OracleDbType.Decimal).Value = awardId,
                new OracleParameter("InRSCancellationID", OracleDbType.Date).Value = cancellationid,
                new OracleParameter("InUserID", OracleDbType.Decimal).Value = userId,
            };
            context.Database.ExecuteSqlCommand(
                "BEGIN SP_EMS_RS_AWARD_UNCANCEL(InRSAwardID => :InRSAwardID,InRSCancellationID => :InRSCancellationID,InUserID => :InUserID); END;",
                userParams);

        }

        #region vesting schedules

        /// <summary>
        /// Get Vesting Schedule for Vesting Schedule Id
        /// </summary>
        /// <param name="vestingScheduleId"></param>
        /// <param name="vestGrantType"></param>
        /// <param name="awardId"></param>
        /// <param name="awardType"></param>
        /// <param name="performanceScheduleId"></param>
        /// <returns></returns>
        [Trace]
        private List<VestingSchedule> GetVestingSchedule(int vestingScheduleId, VestGrantType vestGrantType, int awardId,
            AwardType awardType, int? performanceScheduleId, int companyId)
        {

            var vestingSchedules = new List<VestingSchedule>();

            var schedules =
                context.BS__EMS_VESTING_SCHEDULES.Where(a => a.VESTINGSCHEDULEID == vestingScheduleId)
                    .OrderBy(a => a.ASOFDATE)
                    .ToList();

            if (!schedules.Any()) return vestingSchedules;


            var isoNonCompliance = false;
            var isEnhancedIsoAdjustmentEnabled = false;
            if (vestGrantType == VestGrantType.StockOptions)
            {
                var grants =
                    context.BS__EMS_OPTION_GRANTS.Where(
                        a =>
                            a.GRANTID == awardId && a.OPTIONTYPECODE != null &&
                            (a.OPTIONTYPECODE.Equals("N") || a.OPTIONTYPECODE.Equals("I")) && a.ISO422ID != null &&
                            a.ISO422ID > 0);
                isoNonCompliance = grants.Any();
            }

            if (isoNonCompliance)
            {
                isEnhancedIsoAdjustmentEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnhancedIsoAdjustment, companyId).Enabled;
            }


            var isAwardLocked = false;
            if (vestGrantType == VestGrantType.RestrictedAwards ||
                vestGrantType == VestGrantType.PerformanceRestrictedAwards)
            {
                switch (awardType)
                {
                    case AwardType.PSU:
                    case AwardType.PSUB:
                    case AwardType.PSS:
                    case AwardType.PSSB:
                    case AwardType.CPSU:
                    case AwardType.CPSUB:
                    case AwardType.RSA:
                    case AwardType.RSP:
                    case AwardType.RSU:
                    case AwardType.CRSU:
                        isAwardLocked = GetPerformaceTextForVestingSchedule(awardId);
                        break;
                }
            }

            var isPerformanceStockOptionsLocked = false;
            if (vestGrantType == VestGrantType.PerformanceStockOptions)
            {
                if (performanceScheduleId != null)
                {
                    var grant =
                        context.EMS_PERF_SCHEDULES.FirstOrDefault(a => a.PERFSCHEDULEID == performanceScheduleId);

                    if (grant?.AUTOGENERATED != null) isPerformanceStockOptionsLocked = grant.AUTOGENERATED == "Y";
                }
            }

            var awardEnumTranslator = new AwardEnumTranslator();

            var minAsOfdate = schedules.Min(a => a.ASOFDATE);
            schedules.ForEach(scheduleItem =>
            {
                var list = new List<VestingScheduleSegment>();

                if (vestGrantType == VestGrantType.RestrictedAwards)
                    foreach (
                        var t in
                        scheduleItem.BS__EMS_VESTING_SCHED_SEGMENT.GroupJoin(
                            context.EMS_RS_TAXABLE_EVENTS.Where(a => a.RSAWARDID == awardId)
                                .GroupBy(rsevent => new { rsevent.EVENTSCHEDULEDDATE })
                                .Select(grp => new { EVENTDATE = grp.Key.EVENTSCHEDULEDDATE }),
                            segment => segment.VESTDATE, taxableEvent => taxableEvent.EVENTDATE,
                            (segment, taxes) => new { segment, taxes }))
                        list.AddRange(t.taxes.DefaultIfEmpty().Select(tax => new VestingScheduleSegment
                        {
                            SegmentNumber = (int)t.segment.SEGMENTID,
                            Shares = t.segment.SHARESVESTED ?? 0,
                            VestDate = t.segment.VESTDATE ?? DateTime.Now,
                            VestFrequency = awardEnumTranslator.TranslateVestFrequency(t.segment.FREQUENCY),
                            DatePerformanceFactorApplied = t.segment.DATEPERFORMANCEFACTORAPPLIED,
                            Processed = tax != null,
                            IncrementalShares = t.segment.INCREMENTALSHARES,
                            CancelledShares = t.segment.SHARESCANCELLED,
                            RetirementEligibleShares = t.segment.RETIREMENTELIGIBLESHARES,
                        }));

                var schedule = new VestingSchedule
                {
                    Id = (int)scheduleItem.VESTINGSCHEDULEID,
                    AwardId = awardId,
                    VestingStart = scheduleItem.ASOFDATE,
                    IsOriginal = scheduleItem.ASOFDATE == minAsOfdate,
                    IsGAAPModified = scheduleItem.ASOFDATE != minAsOfdate && scheduleItem.STATUS.Equals("A"),
                    IsISONonComplicance = isoNonCompliance,
                    IsEnhancedIsoAdjustmentEnabled = isEnhancedIsoAdjustmentEnabled,
                    IsAwardLocked = isAwardLocked,
                    IsPerformanceStockOptionsLocked = isPerformanceStockOptionsLocked,
                    GrantType = vestGrantType,
                    VestingSegments = new List<VestingScheduleSegment>()
                };

                if (vestGrantType == VestGrantType.RestrictedAwards)
                {
                    schedule.VestingSegments = list.OrderBy(a => a.SegmentNumber).ToList();
                }
                else
                {
                    if (scheduleItem.BS__EMS_VESTING_SCHED_SEGMENT != null &&
                        scheduleItem.BS__EMS_VESTING_SCHED_SEGMENT.Any())
                    {
                        scheduleItem.BS__EMS_VESTING_SCHED_SEGMENT.OrderBy(a => a.SEGMENTID).ToList().ForEach(a =>
                        {
                            var segment = new VestingScheduleSegment
                            {
                                SegmentNumber = (int)a.SEGMENTID,
                                Shares = a.SHARESVESTED ?? 0,
                                VestDate = a.VESTDATE ?? DateTime.Now,
                                VestFrequency = awardEnumTranslator.TranslateVestFrequency(a.FREQUENCY),
                                DatePerformanceFactorApplied = a.DATEPERFORMANCEFACTORAPPLIED,
                                Processed = (vestGrantType == VestGrantType.PerformanceRestrictedAwards ||
                                             vestGrantType == VestGrantType.PerformanceStockOptions) &&
                                            a.DATEPERFORMANCEFACTORAPPLIED != null,
                                IncrementalShares = a.INCREMENTALSHARES,
                                CancelledShares = a.SHARESCANCELLED,
                                RetirementEligibleShares = a.RETIREMENTELIGIBLESHARES,
                            };
                            if (awardType == AwardType.PIU)
                            {
                                segment.Processed = (segment.VestDate < scheduleItem.ASOFDATE);
                            }
                            schedule.VestingSegments.Add(segment);
                        });
                    }
                }

                vestingSchedules.Add(schedule);
            });
            if (awardType == AwardType.PIU)
            {
                foreach (var vestSchedule in vestingSchedules)
                {
                    foreach (var vestSegement in vestSchedule.VestingSegments)
                    {
                        if (vestSegement.VestDate < vestSchedule.VestingStart)
                        {
                            vestSegement.Processed = true;
                        }
                    }
                }
            }
            return vestingSchedules;
        }

        /// <summary>
        /// Modify Existing Vesting Schedule
        /// </summary>
        /// <param name="vestingSchedule"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult ModifyVestingSchedule(VestingSchedule vestingSchedule, int companyId, int userId)
        {
            var result = new SaveResult();
            var awardEnumTranslator = new AwardEnumTranslator();
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var perfomanceFactorStore = new Dictionary<decimal, decimal>();

                    var segments =
                        context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(
                            a => a.ASOFDATE == vestingSchedule.VestingStart && a.VESTINGSCHEDULEID == vestingSchedule.Id);

                    var isPerfomanceFactorType = vestingSchedule.GrantType == VestGrantType.PerformanceStockOptions
                                              || vestingSchedule.GrantType == VestGrantType.PerformanceRestrictedAwards;

                    if (segments.Any())
                    {
                        foreach (var segment in segments)
                        {
                            var perfomanceFactor = 0m;

                            if (isPerfomanceFactorType)
                            {
                                perfomanceFactor = segment.DATEPERFORMANCEFACTORAPPLIED.HasValue
                                                            ? segment.PERFORMANCEFACTOR
                                                            : 100;
                            }
                            else
                            {
                                perfomanceFactor = 100;
                            }

                            perfomanceFactorStore.Add(segment.SEGMENTID, perfomanceFactor);
                        }

                        context.BS__EMS_VESTING_SCHED_SEGMENTS.RemoveRange(segments);
                    }

                    vestingSchedule.VestingSegments.ForEach(segment =>
                    {
                        var entity = new BS__EMS_VESTING_SCHED_SEGMENT
                        {
                            SEGMENTID = segment.SegmentNumber,
                            VESTINGSCHEDULEID = vestingSchedule.Id,
                            PERCENTVESTED = (double)Math.Round(segment.Shares / vestingSchedule.Shares * 100, 15),
                            FREQUENCY = awardEnumTranslator.TranslateVestFrequency(segment.VestFrequency),
                            VESTDATE = segment.VestDate.Date,
                            NBRUNITS = 1,
                            ASOFDATE = vestingSchedule.VestingStart.Date,
                            SHARESVESTED = segment.Shares,
                            DATEPERFORMANCEFACTORAPPLIED = segment.DatePerformanceFactorApplied,
                            LASTMODUSERID = userId,
                            LASTMODDATETIME = DateTime.Now,
                            PERFORMANCEFACTOR = perfomanceFactorStore.TryGetValue(segment.SegmentNumber, out decimal value) ? value : 100,
                            SHARESCANCELLED = (decimal)segment.CancelledShares,
                        };
                        context.BS__EMS_VESTING_SCHED_SEGMENTS.Add(entity);
                    });

                    DateTime? vestingStopDate = null;
                    if (vestingSchedule.VestingSegments.Any())
                        vestingStopDate = vestingSchedule.VestingSegments.Max(a => a.VestDate.Date);

                    switch (vestingSchedule.GrantType)
                    {
                        case VestGrantType.StockOptions:
                        case VestGrantType.PerformanceStockOptions:
                            var option =
                                context.BS__EMS_OPTION_GRANTS.FirstOrDefault(a => a.GRANTID == vestingSchedule.AwardId);
                            if (option != null)
                            {
                                option.VESTINGSTOPDATE = vestingStopDate;
                                option.VESTINGTEMPLATEID = 0;
                                option.LASTMODUSERID = userId;
                                option.LASTMODDATETIME = DateTime.Now;

                                var cancellation =
                                    context.EMS_OPTION_CANCELLATIONS.FirstOrDefault(
                                        a => a.GRANTID == vestingSchedule.AwardId && a.TRANSACTIONCODE.Equals("CANP"));

                                if (cancellation != null)
                                {
                                    var segment = vestingSchedule.VestingSegments.First();
                                    cancellation.VESTASOFDATE = vestingSchedule.VestingStart.Date;
                                    cancellation.VESTDATE = segment.VestDate.Date;
                                }

                            }
                            break;
                        case VestGrantType.PerformanceRestrictedAwards:
                        case VestGrantType.RestrictedAwards:
                            var award = context.EMS_RS_AWARDS.FirstOrDefault(a => a.RSAWARDID == vestingSchedule.AwardId);
                            if (award != null)
                            {
                                award.VESTINGSTOPDATE = vestingStopDate;
                                award.VESTINGTEMPLATEID = 0;
                                award.LASTMODUSERID = userId;
                                award.LASTMODDATETIME = DateTime.Now;
                            }
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }

                    var diffInYears = vestingStopDate?.GetYearDiff(vestingSchedule.VestingStart) ?? 0;
                    var schedule =
                        context.BS__EMS_VESTING_SCHEDULES.FirstOrDefault(
                            a => a.VESTINGSCHEDULEID == vestingSchedule.Id && a.ASOFDATE == vestingSchedule.VestingStart);

                    if (schedule != null)
                    {
                        schedule.VESTINGYEARS = diffInYears;
                        schedule.STATUS = vestingSchedule.IsGAAPModified ? "A" : "N";
                        schedule.LASTMODUSERID = userId;
                        schedule.LASTMODDATETIME = DateTime.Now;
                    }

                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error modifying Vesting Schedule.");
                    result.Errors.Add("Error modifying Vesting Schedule.");
                    trans.Rollback();
                }

                try
                {
                    var deus = context.EMS_DIV_EQUIVALENTS.Where(a => a.RSAWARDID == vestingSchedule.AwardId && a.ISINPREVIEW == "N");
                    if (deus.Any())
                    {
                        MakeDEUScheduleChanges(vestingSchedule.AwardId, vestingSchedule.VestingStart.Date, userId, "U");
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Grant Vesting schedule modified successfully. Error modifying DEU Vesting schedule");
                    result.Errors.Add("Grant Vesting schedule modified successfully. Error modifying DEU Vesting schedule");
                }

                try
                {
                    if (vestingSchedule.GrantType == VestGrantType.PerformanceRestrictedAwards)
                    {
                        ModifyBankingCycles(vestingSchedule.AwardId, userId);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Grant and Deu Vesting schedule modified successfully. Error modifying the banking cycles");
                    result.Errors.Add("Grant and Deu Vesting schedule modified successfully. Error modifying the banking cycles");
                }
            }
            return result;
        }

        /// <summary>
        /// Create new vesting schedule for asof date
        /// </summary>
        /// <param name="vestingSchedule"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult CreateNewVestingSchedules(VestingSchedule vestingSchedule, int companyId, int userId,
            int roleId)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {

                    var doesCancellationExists =
                        vestingSchedule.GrantType == VestGrantType.PerformanceStockOptions ||
                        vestingSchedule.GrantType == VestGrantType.StockOptions
                            ? context.EMS_OPTION_CANCELLATIONS.Any(a => a.GRANTID == vestingSchedule.AwardId)
                            : context.EMS_RS_AWARD_CANCELLATIONS.Any(a => a.RSAWARDID == vestingSchedule.AwardId);

                    if (doesCancellationExists)
                    {
                        var cancellationDate =
                            vestingSchedule.GrantType == VestGrantType.PerformanceStockOptions ||
                            vestingSchedule.GrantType == VestGrantType.StockOptions
                                ? context.EMS_OPTION_CANCELLATIONS.Where(a => a.GRANTID == vestingSchedule.AwardId)
                                    .Max(a => a.TRANSACTIONDATE)
                                : context.EMS_RS_AWARD_CANCELLATIONS.Where(a => a.RSAWARDID == vestingSchedule.AwardId)
                                    .Max(a => a.CANCELLATIONDATE);

                        if (vestingSchedule.VestingStart <= cancellationDate)
                        {
                            result.AddError($"The as of date is prior to or equal to latest cancellation date - {cancellationDate.ToShortDateString()}. A different as of date is required to proceed.");
                            return result;
                        }
                    }

                    var vestingStopDate = vestingSchedule.VestingSegments.Max(a => a.VestDate);
                    var diffInYears = vestingStopDate.GetYearDiff(vestingSchedule.VestingStart);

                    var maxAsOf =
                        context.BS__EMS_VESTING_SCHEDULES.Where(a => a.VESTINGSCHEDULEID == vestingSchedule.Id)
                            .Max(a => a.ASOFDATE);

                    var schedule =
                        context.BS__EMS_VESTING_SCHEDULES.FirstOrDefault(
                            a => a.VESTINGSCHEDULEID == vestingSchedule.Id && a.ASOFDATE == maxAsOf);


                    if (schedule != null)
                    {

                        var newSchedule = new BS__EMS_VESTING_SCHEDULE
                        {
                            VESTINGSCHEDULEID = schedule.VESTINGSCHEDULEID,
                            ASOFDATE = vestingSchedule.VestingStart.Date,
                            COMPANYID = companyId,
                            VESTINGYEARS = diffInYears,
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODCOMPANYFIRMID = schedule.LASTMODCOMPANYFIRMID,
                            LASTMODEMPSALESREPID = schedule.LASTMODEMPSALESREPID,
                            STATUS = schedule.STATUS,
                            LASTMODUSERID = userId,
                            LASTMODROLEID = roleId
                        };

                        context.BS__EMS_VESTING_SCHEDULES.Add(newSchedule);

                        if (schedule.BS__EMS_VESTING_SCHED_SEGMENT.Any())
                        {
                            schedule.BS__EMS_VESTING_SCHED_SEGMENT.OrderBy(a => a.SEGMENTID).ToList().ForEach(segment =>
                            {
                                var newSegment = new BS__EMS_VESTING_SCHED_SEGMENT
                                {
                                    VESTINGSCHEDULEID = schedule.VESTINGSCHEDULEID,
                                    SEGMENTID = segment.SEGMENTID,
                                    PERCENTVESTED = segment.PERCENTVESTED,
                                    SHARESVESTED = segment.SHARESVESTED,
                                    FREQUENCY = segment.FREQUENCY,
                                    VESTDATE = segment.VESTDATE,
                                    NBRUNITS = segment.NBRUNITS,
                                    FAIRVALUE = segment.FAIRVALUE,
                                    ASOFDATE = vestingSchedule.VestingStart.Date,
                                    TRANCHECANCDATE = segment.TRANCHECANCDATE,
                                    LASTMODDATETIME = DateTime.Now,
                                    LASTMODUSERID = userId,
                                    DATEPERFORMANCEFACTORAPPLIED = segment.DATEPERFORMANCEFACTORAPPLIED,
                                    INCREMENTALSHARES = segment.INCREMENTALSHARES,
                                    PERFORMANCEFACTOR = segment.PERFORMANCEFACTOR,
                                    SHARESCANCELLED = (decimal)segment.SHARESCANCELLED
                                };

                                context.BS__EMS_VESTING_SCHED_SEGMENTS.Add(newSegment);
                            });
                        }

                        switch (vestingSchedule.GrantType)
                        {
                            case VestGrantType.StockOptions:
                            case VestGrantType.PerformanceStockOptions:
                                var option =
                                    context.BS__EMS_OPTION_GRANTS.FirstOrDefault(
                                        a => a.GRANTID == vestingSchedule.AwardId);
                                if (option != null)
                                {
                                    option.VESTINGSTOPDATE = vestingStopDate;
                                    option.VESTINGTEMPLATEID = 0;
                                    option.LASTMODUSERID = userId;
                                    option.LASTMODDATETIME = DateTime.Now;

                                    var cancellation =
                                    context.EMS_OPTION_CANCELLATIONS.FirstOrDefault(
                                        a => a.GRANTID == vestingSchedule.AwardId && a.TRANSACTIONCODE.Equals("CANP"));

                                    if (cancellation != null)
                                    {
                                        var segment = vestingSchedule.VestingSegments.First();
                                        cancellation.VESTASOFDATE = vestingSchedule.VestingStart.Date;
                                    }
                                }
                                break;
                            case VestGrantType.PerformanceRestrictedAwards:
                            case VestGrantType.RestrictedAwards:
                                var award =
                                    context.EMS_RS_AWARDS.FirstOrDefault(a => a.RSAWARDID == vestingSchedule.AwardId);
                                if (award != null)
                                {
                                    award.VESTINGSTOPDATE = vestingStopDate;
                                    award.VESTINGTEMPLATEID = 0;
                                    award.LASTMODUSERID = userId;
                                    award.LASTMODDATETIME = DateTime.Now;
                                }
                                break;
                            default:
                                throw new ArgumentOutOfRangeException();
                        }

                    }

                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error creating new Vesting Schedule.");
                    result.Errors.Add("Error creating new Vesting Schedule.");
                    trans.Rollback();
                }
            }

            if (!result.Errors.Any())
            {
                try
                {
                    if (vestingSchedule.GrantType == VestGrantType.RestrictedAwards ||
                        vestingSchedule.GrantType == VestGrantType.PerformanceRestrictedAwards)
                    {
                        MakeDEUScheduleChanges(vestingSchedule.AwardId, vestingSchedule.VestingStart, userId, "I");
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Vesting Schedule is created but changes to DEU's not saved.");
                    result.Errors.Add("Vesting Schedule is created but changes to DEU's not saved.");
                }
            }

            return result;
        }

        /// <summary>
        /// deleting vesting schdedule
        /// </summary>
        /// <param name="vestingScheduleId"></param>
        /// <param name="asOf"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult DeleteVestingSchedule(int vestingScheduleId, DateTime asOf, int userId)
        {

            var result = new SaveResult();


            var schedule =
                context.BS__EMS_VESTING_SCHEDULES.FirstOrDefault(
                    a => a.VESTINGSCHEDULEID == vestingScheduleId && a.ASOFDATE == asOf);

            var award = context.EMS_RS_AWARDS.FirstOrDefault(a => a.VESTINGSCHEDULEID == vestingScheduleId);

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    if (schedule != null)
                    {
                        var segments = schedule.BS__EMS_VESTING_SCHED_SEGMENT.ToList();
                        context.BS__EMS_VESTING_SCHED_SEGMENTS.RemoveRange(segments);
                        context.BS__EMS_VESTING_SCHEDULES.Remove(schedule);
                    }

                    var vestingStopDate = context.BS__EMS_VESTING_SCHEDULES.Where(a => a.VESTINGSCHEDULEID == vestingScheduleId
                        && a.ASOFDATE == (context.BS__EMS_VESTING_SCHEDULES.Where(v => v.VESTINGSCHEDULEID == vestingScheduleId && v.ASOFDATE != asOf)
                        .Max(x => x.ASOFDATE)))
                        .SelectMany(x => x.BS__EMS_VESTING_SCHED_SEGMENT).Max(x => x.VESTDATE);
                    if (award != null)
                    {
                        award.VESTINGSTOPDATE = vestingStopDate;
                        award.LASTMODUSERID = userId;
                        award.LASTMODDATETIME = DateTime.Now;

                        RsAwardUnwindVestingSchedule((int)award.RSAWARDID, asOf, userId);
                        DeleteSchedulesForDEU((int)award.RSAWARDID, asOf);
                    }
                    else
                    {
                        var option = context.BS__EMS_OPTION_GRANTS.FirstOrDefault(a => a.VESTINGSCHEDULEID == vestingScheduleId);
                        if (option != null)
                        {
                            option.VESTINGSTOPDATE = vestingStopDate;
                            option.LASTMODUSERID = userId;
                            option.LASTMODDATETIME = DateTime.Now;
                        }
                    }


                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error deleting Vesting Schedule.");
                    result.Errors.Add("Error deleting Vesting Schedule.");
                    trans.Rollback();
                }
            }

            return result;
        }

        #endregion vesting schedules

        /// <summary>
        /// get the performance text for filter based on vesting schedules
        /// </summary>
        /// <param name="awardId"></param>
        /// <returns></returns>
        [Trace]
        private bool GetPerformaceTextForVestingSchedule(int awardId)
        {
            var param = new OracleParameter("InRSAwardID", OracleDbType.Decimal).Value = awardId;
            var resultList =
                context.Database.SqlQuery<string>(
                    "select nvl(pkg_ems_rs_award.GetMorBExtention(:InRSAwardID),'RS') from dual", param).ToList();
            return resultList.Any() && resultList.First() == "-B";
        }

        /// <summary>
        /// Add or Update DEU Schedules
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="asOfDate"></param>
        /// <param name="userId"></param>
        /// <param name="inputType"></param>
        [Trace]
        private void MakeDEUScheduleChanges(int awardId, DateTime asOfDate, int userId, string inputType)
        {
            var p1 = new OracleParameter("inrsawardid", awardId);
            var p2 = new OracleParameter("inasofdate", asOfDate);
            var p3 = new OracleParameter("inuserid", userId);
            var p4 = new OracleParameter("inputType", inputType);
            var parameters = new object[] { p1, p2, p3, p4 };

            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_DEU.SP_NEW_UPDATE_DEU_VST_SCHD_ALL(inrsawardid => :inrsawardid, inasofdate => :inasofdate, inuserid => :inuserid, ininputtype => :ininputtype); END;",
                parameters);
        }

        /// <summary>
        /// unwind vest and tax processing for RS
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="asOfDate"></param>
        /// <param name="userId"></param>
        [Trace]
        private void RsAwardUnwindVestingSchedule(int awardId, DateTime asOfDate, int userId)
        {
            var p1 = new OracleParameter("p_rsawardid", awardId);
            var p2 = new OracleParameter("p_asofdate", asOfDate);
            var p3 = new OracleParameter("p_inUserID", userId);
            var parameters = new object[] { p1, p2, p3 };

            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_RS_CANCELLATION.SP_UNWIND_PRC_VST_SCHED_DELETE(p_rsawardid => :p_rsawardid, p_asofdate => :p_asofdate, p_inUserID => :p_inUserID); END;",
                parameters);
        }

        /// <summary>
        /// delete schedules for deu
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="asOfDate"></param>
        [Trace]
        private void DeleteSchedulesForDEU(int awardId, DateTime asOfDate)
        {
            var p1 = new OracleParameter("InRSAwardID", awardId);
            var p2 = new OracleParameter("InTermDate", asOfDate);
            var parameters = new object[] { p1, p2 };

            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_DEU.SP_EMS_DEL_DEU_ACCEL_SCHEDULE(InRSAwardID => :InRSAwardID, InTermDate => :InTermDate); END;",
                parameters);
        }

        /// <summary>
        /// Modify Banking Cycles
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="userId"></param>
        [Trace]
        private void ModifyBankingCycles(int awardId, int userId)
        {
            var p1 = new OracleParameter("p_rsawardid", awardId);
            var p2 = new OracleParameter("p_inuserid", userId);
            var parameters = new object[] { p1, p2 };

            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_RS_CANCELLATION.SP_MODIFY_BANKING_CYCLES_NEW(p_rsawardid => :p_rsawardid, p_inuserid => :p_inuserid); END;",
                parameters);
        }

        #region vesting templates

        /// <summary>
        /// Get vesting templates
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public List<VestingTemplate> GetVestingTemplates(int companyId)
        {
            var entities =
                context.BS__EMS_VESTING_TEMPLATES.Where(x => x.COMPANYID == companyId)
                    .OrderBy(a => a.VESTINGTEMPLATENAME.ToLower())
                    .Select(x => new
                    {
                        Id = x.VESTINGTEMPLATEID,
                        Name = x.VESTINGTEMPLATENAME,
                        UseDefault = x.USEASDEFAULT,
                        UseAward = context.EMS_RS_AWARDS.Any(a => a.VESTINGTEMPLATEID == x.VESTINGTEMPLATEID) ||
                            context.BS__EMS_OPTION_GRANTS.Any(a => a.VESTINGTEMPLATEID == x.VESTINGTEMPLATEID),
                        Desc = x.VESTINGTEMPLATEDESC,
                        Segments = x.BS__EMS_VESTING_TMPLT_SEGMENT.OrderBy(a => a.SEGMENTID)
                    });
            var templates = new List<VestingTemplate>();
            var awardTranslator = new AwardEnumTranslator();
            var commonTranslator = new CommonEnumTranslator();
            foreach (var entity in entities.ToList())
            {
                var template = new VestingTemplate
                {
                    Description = entity.Desc ?? "",
                    IsDefault = entity.UseDefault == "Y",
                    IsAwardDepend = entity.UseAward,
                    ScheduleName = entity.Name,
                    Id = entity.Id.ToInt()
                };
                var segmentEntities = entity.Segments.ToList();
                foreach (var segmentEntity in segmentEntities)
                {
                    var segment = new VestingTemplateSegment
                    {
                        PeriodicUnitType = commonTranslator.TranslateCommonDateType(segmentEntity.UNITTYPE),
                        PeriodicUnits = segmentEntity.NBRUNITS.ToInt(),
                        SegmentNumber = segmentEntity.SEGMENTID.ToInt(),
                        VestFrequency = awardTranslator.TranslateVestFrequency(segmentEntity.FREQUENCY),
                        VestingPercent = segmentEntity.PERCENTVESTED ?? 0
                    };

                    template.VestingTemplateSegments.Add(segment);
                }

                templates.Add(template);
            }

            //templates = templates.OrderBy(a => a.ScheduleName).ToList();
            return templates;

        }

        /// <summary>
        /// Delete Vesting Template
        /// </summary>
        /// <param name="vestingTemplateId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult DeleteVestingTemplate(int vestingTemplateId, int companyId)
        {
            var result = new SaveResult();

            try
            {
                var template =
                    context.BS__EMS_VESTING_TEMPLATES.FirstOrDefault(
                        a => a.VESTINGTEMPLATEID == vestingTemplateId && a.COMPANYID == companyId);

                if (template != null)
                {
                    if (context.EMS_PROPOSED_PLANS.Any(x => x.ASSUMEDVESTINGTEMPLATEID == vestingTemplateId))
                    {
                        result.Errors.Add("This vesting template cannot be deleted because it is attached to a proposed plan.");
                        return result;
                    }

                    var schedules = context.EMS_PERF_SCHEDULES.Where(x => x.VESTINGTEMPLATEID == template.VESTINGTEMPLATEID).ToList();
                    foreach (var sched in schedules)
                    {
                        sched.VESTINGTEMPLATEID = null;
                    }
                    context.BS__EMS_VESTING_TEMPLATES.Remove(template);
                    result.RecordsChanged += context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting Vesting Template.");
                result.Errors.Add("Error deleting Vesting Template.");
            }

            return result;
        }

        /// <summary>
        /// Get Vesting Template Option
        /// </summary>
        /// <returns></returns>
        public VestingTemplateOption GetVestingTemplateOptions()
        {
            var vestingTemplateOption = new VestingTemplateOption
            {
                Units = GetVestingTemplateUnitOption(),
                Frequencies = GetVestingTemplateFrequencyOption(),
            };

            return vestingTemplateOption;
        }


        /// <summary>
        /// Save vesting template changes
        /// </summary>
        /// <param name="vestingTemplate"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="recalculate"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult SaveVestingTemplate(VestingTemplate vestingTemplate, int companyId, int userId, int roleId, bool recalculate)
        {
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {

                if (vestingTemplate.IsDefault)
                {
                    var templates = context.BS__EMS_VESTING_TEMPLATES.Where(a => a.COMPANYID == companyId).ToList();
                    templates.ForEach(template =>
                    {
                        template.USEASDEFAULT = "N";
                        template.LASTMODDATETIME = DateTime.Now;
                        template.LASTMODUSERID = userId;
                    });
                }

                var vestingYears = GetVestingYears(vestingTemplate.VestingTemplateSegments);

                long key = 0;

                if (vestingTemplate.Id == 0)
                {
                    key =
                        context.Database.SqlQuery<long>("SELECT SEQ_BS__EMS_VESTING_template.NextVal AS NEWID FROM DUAL")
                            .FirstOrDefault();

                    var template = new BS__EMS_VESTING_TEMPLATE
                    {
                        VESTINGTEMPLATEID = key,
                        COMPANYID = companyId,
                        VESTINGTEMPLATENAME = vestingTemplate.ScheduleName,
                        IMMEDIATEFLAG = "N",
                        USEASDEFAULT = vestingTemplate.IsDefault ? "Y" : "N",
                        VESTINGYEARS = (decimal?)vestingYears,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODROLEID = roleId,
                        LASTMODCOMPANYFIRMID = 0,
                        LASTMODEMPSALESREPID = userId,
                        LASTMODUSERID = userId,
                        VESTINGTEMPLATEDESC = vestingTemplate.Description
                    };

                    context.BS__EMS_VESTING_TEMPLATES.Add(template);
                    result.CreatedIds.Add(key.ToInt());
                    result.RecordsChanged += context.SaveChanges();
                }
                else
                {
                    var template =
                        context.BS__EMS_VESTING_TEMPLATES.FirstOrDefault(
                            a => a.COMPANYID == companyId && a.VESTINGTEMPLATEID == vestingTemplate.Id);

                    if (template != null)
                    {
                        template.VESTINGTEMPLATENAME = vestingTemplate.ScheduleName;
                        template.USEASDEFAULT = vestingTemplate.IsDefault ? "Y" : "N";
                        template.VESTINGYEARS = (decimal?)vestingYears;
                        template.LASTMODROLEID = roleId;
                        template.LASTMODCOMPANYFIRMID = 0;
                        template.LASTMODEMPSALESREPID = userId;
                        template.LASTMODUSERID = userId;
                        template.VESTINGTEMPLATEDESC = vestingTemplate.Description;
                    }

                    var segments =
                        context.BS__EMS_VESTING_TMPLT_SEGMENTS.Where(a => a.VESTINGTEMPLATEID == vestingTemplate.Id);

                    if (segments.Any()) context.BS__EMS_VESTING_TMPLT_SEGMENTS.RemoveRange(segments);
                }


                var commonTranslator = new CommonEnumTranslator();
                var awardTranslator = new AwardEnumTranslator();

                //save segments
                vestingTemplate.VestingTemplateSegments.ForEach(s =>
                {
                    var segment = new BS__EMS_VESTING_TMPLT_SEGMENT
                    {
                        VESTINGTEMPLATEID = vestingTemplate.Id == 0 ? key : vestingTemplate.Id,
                        SEGMENTID = s.SegmentNumber,
                        NBRUNITS = s.VestFrequency == VestFrequency.OnceAtEnd &&
                                   s.PeriodicUnitType == CommonDateType.Months ? s.PeriodicUnits : (int)s.PeriodicUnits,
                        UNITTYPE = commonTranslator.TranslateCommonDateType(s.PeriodicUnitType),
                        FREQUENCY = awardTranslator.TranslateVestFrequency(s.VestFrequency),
                        PERCENTVESTED = s.VestingPercent,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId
                    };

                    context.BS__EMS_VESTING_TMPLT_SEGMENTS.Add(segment);
                });

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();

                    if (recalculate)
                        RecalculateAndProcessVestingTemplateChanges(companyId, userId, vestingTemplate.Id == 0 ? (int)key : vestingTemplate.Id);

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Database error during save operation. Failed to save vesting template changes.");
                    result.Errors.Add("Database error during save operation. Failed to save vesting template changes.");
                    trans.Rollback();
                }
            }

            return result;
        }

        [Trace]
        public VestingTemplate GetVestingTemplateDetail(int companyId, int vestingTemplateId)
        {
            var entity =
                context.BS__EMS_VESTING_TEMPLATES.Where(x => x.COMPANYID == companyId && x.VESTINGTEMPLATEID == vestingTemplateId)
                    .Select(x => new
                    {
                        Id = x.VESTINGTEMPLATEID,
                        Name = x.VESTINGTEMPLATENAME,
                        UseDefault = x.USEASDEFAULT,
                        Desc = x.VESTINGTEMPLATEDESC,
                        Segments = x.BS__EMS_VESTING_TMPLT_SEGMENT.OrderBy(a => a.SEGMENTID)
                    }).FirstOrDefault();


            var awardTranslator = new AwardEnumTranslator();
            var commonTranslator = new CommonEnumTranslator();

            var template = entity == null
                ? new VestingTemplate()
                : new VestingTemplate
                {
                    Description = entity.Desc ?? "",
                    IsDefault = entity.UseDefault == "Y",
                    ScheduleName = entity.Name,
                    Id = entity.Id.ToInt(),
                    VestingTemplateSegments =
                        !entity.Segments.ToList().Any()
                            ? new List<VestingTemplateSegment>()
                            : entity.Segments.ToList().Select(segmentEntity => new VestingTemplateSegment
                            {
                                PeriodicUnitType = commonTranslator.TranslateCommonDateType(segmentEntity.UNITTYPE),
                                PeriodicUnits = segmentEntity.NBRUNITS.ToDecimal(),
                                SegmentNumber = segmentEntity.SEGMENTID.ToInt(),
                                VestFrequency = awardTranslator.TranslateVestFrequency(segmentEntity.FREQUENCY),
                                VestingPercent = segmentEntity.PERCENTVESTED ?? 0
                            }).ToList()
                };

            return template;

        }

        /// <summary>
        /// get dictionary object for vesting template units
        /// </summary>
        /// <returns></returns>
        private Dictionary<string, string> GetVestingTemplateUnitOption()
        {
            var data = Enum.GetValues(typeof(CommonDateType)).Cast<CommonDateType>().ToDictionary(k => k.GetDescription(), v => v.GetDescription());
            return data;
        }

        /// <summary>
        /// get dictionary object for vesting template frequencies
        /// </summary>
        /// <returns></returns>
        [Trace]
        private Dictionary<string, string> GetVestingTemplateFrequencyOption()
        {
            var data = Enum.GetValues(typeof(VestFrequency)).Cast<VestFrequency>().OrderBy(a => a.GetDescription()).ToDictionary(k => k.GetDescription(), v => v.GetDescription());
            return data;
        }

        /// <summary>
        /// get vesting years
        /// </summary>
        /// <param name="segments"></param>
        /// <returns></returns>
        [Trace]
        private double GetVestingYears(List<VestingTemplateSegment> segments)
        {
            var date = DateTime.Today;

            segments.ForEach(segment =>
            {
                switch (segment.PeriodicUnitType)
                {
                    case CommonDateType.Days:
                        date = date.AddDays((int)segment.PeriodicUnits);
                        break;
                    case CommonDateType.Months:
                        date = date.AddMonths((int)segment.PeriodicUnits);
                        if (segment.VestFrequency == VestFrequency.OnceAtEnd)
                        {
                            var decimalPortion = segment.PeriodicUnits - Math.Truncate(segment.PeriodicUnits);
                            var daysAdded = DateTime.DaysInMonth(date.Year, date.Month) * decimalPortion;
                            date = date.AddDays((int)daysAdded);
                        }
                        break;
                    case CommonDateType.Quarters:
                        date = date.AddMonths((int)segment.PeriodicUnits * 3);
                        break;
                    case CommonDateType.Years:
                        date = date.AddMonths((int)segment.PeriodicUnits * 12);
                        break;
                }
            });


            var totalYears = Math.Round((date - DateTime.Today).TotalDays / 365, 2);

            return totalYears;
        }

        /// <summary>
        /// Recalculate Option selected for vesting template changes. Process the vesting template changes by recalucing
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="vestingTemplateId"></param>
        [Trace]
        private void RecalculateAndProcessVestingTemplateChanges(int companyId, int userId, int vestingTemplateId)
        {
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("investingtemplateid", vestingTemplateId);
            var p3 = new OracleParameter("inuserid", userId);


            var parameters = new object[] { p1, p2, p3 };

            var sql = @"BEGIN
                            SP_EMS_PROCESS_VST_TMPLT_CHG(incompanyid => :incompanyid,
                                   investingtemplateid => :investingtemplateid,
                                   inuserid => :inuserid);
                        END;";

            context.Database.ExecuteSqlCommand(sql, parameters);
        }

        #endregion vesting templates

        #region reset banking event for performance banking records

        /// <summary>
        /// Get processed banking cycles records
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public List<ProcessedBankingEvent> GetProcessedBankingCycles(int companyId)
        {
            var awardPredicate = PredicateBuilder.True<EMS_RS_AWARD>();
            var optionPredicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();

            if (restrictionPredicate != null)
            {
                awardPredicate = awardPredicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
                optionPredicate = optionPredicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            var maxBankingEventForAwards = from banking in context.EMS_RS_AWARD_BANKING
                                           join award in context.EMS_RS_AWARDS.AsExpandable().Where(awardPredicate) on banking.RSAWARDID equals award.RSAWARDID
                                           where award.COMPANYID == companyId && banking.DATEPROCESSED != null
                                           group banking by banking.RSAWARDID
                into grp
                                           select new
                                           {
                                               RSAWARDID = grp.Key,
                                               CYCLEENDDATE = grp.Max(a => a.CYCLEENDDATE)
                                           };

            var bankingCycleForAwards = from award in context.EMS_RS_AWARDS.AsExpandable().Where(awardPredicate)
                                        join schedule in context.EMS_PERF_SCHEDULES on award.PERFSCHEDULEID equals schedule.PERFSCHEDULEID
                                        join banking in context.EMS_RS_AWARD_BANKING on award.RSAWARDID equals banking.RSAWARDID
                                        join equityholder in context.EMS_EQUITYHOLDERS on award.EQUITYHOLDERID equals
                                            equityholder.EQUITYHOLDERID
                                        join maxBankingEvent in maxBankingEventForAwards on banking.RSAWARDID equals maxBankingEvent.RSAWARDID
                                        join segments in context.BS__EMS_VESTING_SCHED_SEGMENTS on award.VESTINGSCHEDULEID equals segments
                                            .VESTINGSCHEDULEID
                                        where award.COMPANYID == companyId
                                              && banking.DATEPROCESSED != null
                                              && (new[] { "PSS", "PSU", "CPSU" }.Contains(award.RESTRICTEDSTOCKTYPECODE) || award.RESTRICTEDSTOCKTYPECODE.Equals("PIU") && award.PIUVESTINGTYPE.Equals("P"))
                                              && schedule.AUTOGENERATED == "N"
                                              && (schedule.HYBRIDMODEL == "Y" ? segments.VESTDATE == banking.VESTDATE : true)
                                        select new
                                        {
                                            Id = (int)banking.SEGMENTMETRICID,
                                            AwardId = (int)award.RSAWARDID,
                                            EquityholderId = (int)award.EQUITYHOLDERID,
                                            EquityholderCode = equityholder.EQUITYHOLDERCODE,
                                            Name =
                                            award.EQUITYHOLDERID.HasValue
                                                ? OracleFunctions.F_EMS_EQUITYHOLDER_NAME((int)award.EQUITYHOLDERID, "H", award.COMPANYID,
                                                    null)
                                                : null,
                                            AwardDate = award.AWARDDATE,
                                            AwardNumber = award.AWARDNUMBER,
                                            AwardType = award.RESTRICTEDSTOCKTYPECODE,
                                            BeginDate = (DateTime?)banking.CYCLEBEGINDATE,
                                            EndDate = (DateTime?)banking.CYCLEENDDATE,
                                            MetricName = banking.EMS_PERF_SEGMENT_METRIC.METRICNAME,
                                            TargetSharesForMetric = (int)banking.TARGETSHARESFORMETRIC, // - (c != null ? (int)c.CancelledShares : 0) + (int)banking.CANCELLEDSHARES,
                                            EventTargetShares = banking.EVENTTARGETSHARES,
                                            EventDeuShares = banking.EVENTDEUSHARES,
                                            FinalPerformanceFactor = (int)banking.ACTUALPERFFACTOR,
                                            CancelledShares = (int)banking.CANCELLEDSHARES,
                                            IncrementalShares = (int)banking.INCREMENTALSHARES,
                                            DatePerfTrueUpProcessing = segments.DATEPERFORMANCETRUEUPPROCESSED,
                                            DeleteFlag = banking.CYCLEENDDATE == maxBankingEvent.CYCLEENDDATE &&
                                                         segments.DATEPERFORMANCEFACTORAPPLIED == null,
                                            GrantNumberWithPrefixAndSuffix = OracleFunctions.F_BS__EMS_FMT_AWARD_NUMBER(award.RSAWARDID),
                                            IsHybridModel = schedule.HYBRIDMODEL == "Y"
                                            ,
                                            //ManualCancels = context.EMS_RS_AWARD_CANCELLATIONS.Where(a =>
                                            //    a.RSAWARDID == award.RSAWARDID
                                            //    && a.VESTDATE == segments.VESTDATE
                                            //    && (a.SYSENTRYDATE <= banking.DATEPROCESSED  || banking.DATEPROCESSED == null)
                                            //    && a.CANCELLATIONCOMMENT == "Manual Cancellation").Sum(a => a.SHARESCANCELLED),
                                            //TargetSharesRemaining = context.EMS_RS_AWARD_BANKING.Where(a =>
                                            //    a.RSAWARDID == award.RSAWARDID
                                            //    && a.SEGMENTMETRICID > banking.SEGMENTMETRICID).Sum(c => (decimal?)c.TARGETSHARESFORMETRIC)
                                        };

            var bankingEvents = new List<ProcessedBankingEvent>();

            var entities = bankingCycleForAwards.Distinct().ToList();
            var awardTranslator = new AwardEnumTranslator();
            entities.ForEach(entity =>
            {

                var awardType = awardTranslator.TranslateAwardType(entity.AwardType);

                if (awardType == AwardType.PSS) awardType = entity.IsHybridModel ? AwardType.PSSH : AwardType.PSSB;
                if (awardType == AwardType.PSU) awardType = entity.IsHybridModel ? AwardType.PSUH : AwardType.PSUB;
                if (awardType == AwardType.CPSU) awardType = entity.IsHybridModel ? AwardType.CPSUH : AwardType.CPSUB;


                //var ManualCancels = entity.ManualCancels == null ? 0 : (int) entity.ManualCancels;
                //var TargetSharesRemaining = entity.TargetSharesRemaining == null ? 0 : (int) entity.TargetSharesRemaining;
                //var ModifiedEventShares = 0;

                //if (ManualCancels > TargetSharesRemaining)
                //{
                //    if (entity.EventTargetShares <= (ManualCancels - TargetSharesRemaining))
                //    {
                //        ModifiedEventShares = entity.EventTargetShares;
                //    }
                //    else
                //    {
                //        ModifiedEventShares = ManualCancels - TargetSharesRemaining;
                //    }
                //}

                var bankingEvent = new ProcessedBankingEvent
                {
                    Id = entity.Id,
                    AwardId = entity.AwardId,
                    EquityholderId = entity.EquityholderId,
                    EquityholderCode = entity.EquityholderCode,
                    Name = entity.Name,
                    AwardDate = entity.AwardDate,
                    AwardNumber = entity.AwardNumber,
                    AwardType = awardType,
                    BeginDate = entity.BeginDate,
                    EndDate = entity.EndDate,
                    MetricName = entity.MetricName,
                    EventTargetShares = (int)entity.EventTargetShares, //entity.EventTargetShares - ModifiedEventShares,
                    EventDeuShares = (int)entity.EventDeuShares,
                    FinalPerformanceFactor = entity.FinalPerformanceFactor,
                    CancelledShares = entity.CancelledShares,
                    IncrementalShares = entity.IncrementalShares,
                    DeleteFlag = entity.DeleteFlag,
                    GrantNumberWithPrefixAndSuffix = entity.GrantNumberWithPrefixAndSuffix
                };
                if (awardType == AwardType.PIU && entity.DeleteFlag == true)
                {
                    if (entity.DatePerfTrueUpProcessing == null)
                    {
                        bankingEvent.DeleteFlag = true;
                    }
                    else
                    {
                        bankingEvent.DeleteFlag = false;
                    }

                }

                bankingEvents.Add(bankingEvent);
            });

            var maxBankingEventForOptions = from banking in context.EMS_RS_AWARD_BANKING
                                            join grant in context.BS__EMS_OPTION_GRANTS.AsExpandable().Where(optionPredicate) on banking.GRANTID equals grant.GRANTID
                                            where grant.COMPANYID == companyId && banking.DATEPROCESSED != null
                                            group banking by banking.GRANTID
                                            into grp
                                            select new { GRANTID = grp.Key, CYCLEENDDATE = grp.Max(a => a.CYCLEENDDATE) };

            var vestingSchedSegments = from vss in context.BS__EMS_VESTING_SCHED_SEGMENTS
                                       group vss by new { vss.VESTINGSCHEDULEID }
                                            into grp
                                       select new
                                       {
                                           grp.Key.VESTINGSCHEDULEID,
                                           ASOFDATE = grp.Max(a => a.ASOFDATE)
                                       };

            var bankingCycleForOptions = from grant in context.BS__EMS_OPTION_GRANTS.AsExpandable().Where(optionPredicate)
                                         join banking in context.EMS_RS_AWARD_BANKING on grant.GRANTID equals banking.GRANTID
                                         join equityholder in context.EMS_EQUITYHOLDERS on grant.EQUITYHOLDERID equals
                                             equityholder.EQUITYHOLDERID
                                         join maxBankingEvent in maxBankingEventForOptions on banking.GRANTID equals maxBankingEvent.GRANTID
                                         join segments in context.BS__EMS_VESTING_SCHED_SEGMENTS on grant.VESTINGSCHEDULEID equals segments.VESTINGSCHEDULEID
                                         join vss in vestingSchedSegments on new { segments.VESTINGSCHEDULEID, segments.ASOFDATE } equals new { vss.VESTINGSCHEDULEID, vss.ASOFDATE }
                                         where grant.COMPANYID == companyId
                                               && banking.DATEPROCESSED != null
                                               && grant.OPTIONTYPECODE.Equals("PNQ")
                                         select new
                                         {
                                             Id = (int)banking.SEGMENTMETRICID,
                                             AwardId = (int)grant.GRANTID,
                                             EquityholderId = (int)grant.EQUITYHOLDERID,
                                             EquityholderCode = equityholder.EQUITYHOLDERCODE,
                                             Name =
                                             grant.EQUITYHOLDERID.HasValue
                                                 ? OracleFunctions.F_EMS_EQUITYHOLDER_NAME((int)grant.EQUITYHOLDERID, "H", grant.COMPANYID,
                                                     null)
                                                 : null,
                                             AwardDate = grant.GRANTDATE,
                                             AwardNumber = grant.GRANTNUMBER,
                                             AwardType = grant.OPTIONTYPECODE,
                                             BeginDate = banking.CYCLEBEGINDATE,
                                             EndDate = banking.CYCLEENDDATE,
                                             MetricName = banking.EMS_PERF_SEGMENT_METRIC.METRICNAME,
                                             TargetSharesForMetric = (int)banking.TARGETSHARESFORMETRIC,
                                             EventTargetShares = (int)banking.EVENTTARGETSHARES,
                                             EventDeuShares = (int)banking.EVENTDEUSHARES,
                                             FinalPerformanceFactor = (int)banking.ACTUALPERFFACTOR,
                                             CancelledShares = (int)banking.CANCELLEDSHARES,
                                             IncrementalShares = (int)banking.INCREMENTALSHARES,
                                             DeleteFlag = banking.CYCLEENDDATE == maxBankingEvent.CYCLEENDDATE &&
                                                          segments.DATEPERFORMANCEFACTORAPPLIED == null,
                                             GrantNumberWithPrefixAndSuffix = OracleFunctions.F_BS__EMS_FMT_GRANT_NUMBER(grant.GRANTID)
                                             //,ManualCancels = context.EMS_OPTION_CANCELLATIONS.Where(a =>
                                             //    a.GRANTID == grant.GRANTID
                                             //    && a.VESTDATE == segments.VESTDATE
                                             //    && (a.SYSENTRYDATE <= banking.DATEPROCESSED || banking.DATEPROCESSED == null)
                                             //    && a.CANCELLATIONCOMMENT == "Manual Cancellation").Sum(a => a.SHARESTRANSACTED),
                                             //TargetSharesRemaining = context.EMS_RS_AWARD_BANKING.Where(a =>
                                             //    a.GRANTID == grant.GRANTID
                                             //    && a.SEGMENTMETRICID > banking.SEGMENTMETRICID).Sum(c => (decimal?)c.TARGETSHARESFORMETRIC)
                                         };

            var bankingEntitiesForOption = bankingCycleForOptions.Distinct().ToList();
            bankingEntitiesForOption.ForEach(entity =>
            {
                var awardType = awardTranslator.TranslateAwardType(entity.AwardType);

                //var ManualCancels = entity.ManualCancels == null ? 0 : (int)entity.ManualCancels;
                //var TargetSharesRemaining = entity.TargetSharesRemaining == null ? 0 : (int)entity.TargetSharesRemaining;
                //var ModifiedEventShares = 0;

                //if (ManualCancels > TargetSharesRemaining)
                //{
                //    if (entity.EventTargetShares <= (ManualCancels - TargetSharesRemaining))
                //    {
                //        ModifiedEventShares = entity.EventTargetShares;
                //    }
                //    else
                //    {
                //        ModifiedEventShares = ManualCancels - TargetSharesRemaining;
                //    }
                //}

                var bankingEvent = new ProcessedBankingEvent
                {
                    Id = entity.Id,
                    AwardId = entity.AwardId,
                    EquityholderId = entity.EquityholderId,
                    EquityholderCode = entity.EquityholderCode,
                    Name = entity.Name,
                    AwardDate = entity.AwardDate,
                    AwardNumber = entity.AwardNumber,
                    AwardType = awardType,
                    BeginDate = entity.BeginDate,
                    EndDate = entity.EndDate,
                    MetricName = entity.MetricName,
                    EventTargetShares = entity.EventTargetShares,
                    FinalPerformanceFactor = entity.FinalPerformanceFactor,
                    CancelledShares = entity.CancelledShares,
                    IncrementalShares = entity.IncrementalShares,
                    DeleteFlag = entity.DeleteFlag,
                    GrantNumberWithPrefixAndSuffix = entity.GrantNumberWithPrefixAndSuffix
                };

                bankingEvents.Add(bankingEvent);
            });

            bankingEvents =
                bankingEvents.OrderBy(a => a.AwardDate).ThenBy(a => a.AwardNumber).ThenBy(a => a.Id).ToList();

            return bankingEvents;

        }

        /// <summary>
        /// reset banking event for a performance award or an option
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="processedBankingEvents"></param>
        /// <returns></returns>
        [Trace]
        public ISaveBankingResetResult ResetPerformanceBankingEvent(int companyId, int userId, List<ProcessedBankingEvent> processedBankingEvents)
        {
            var result = new SaveBankingResetResult();

            processedBankingEvents.OrderBy(a => a.AwardDate).OrderBy(a => a.AwardId).OrderBy(a => a.AwardNumber).OrderByDescending(a => a.Id).ToList().ForEach(processedEvent =>
            {
                KeyValuePair<string, List<string>> saveResult;
                switch (processedEvent.AwardType)
                {
                    case AwardType.PNQ:
                        var grant = context.BS__EMS_OPTION_GRANTS.FirstOrDefault(a => a.GRANTID == processedEvent.AwardId && a.COMPANYID == companyId);
                        if (grant != null)
                        {
                            saveResult = RestPerformanceOptionBankingEvent(companyId, userId, grant, processedEvent.Id);
                            if (saveResult.Value.Any())
                            {
                                if (!result.ProcessingOptionsErrors.ContainsKey(grant.GRANTNUMBER))
                                {
                                    result.ProcessingOptionsErrors.Add(saveResult.Key, saveResult.Value);
                                }
                                else
                                {
                                    result.ProcessingOptionsErrors[grant.GRANTNUMBER].AddRange(saveResult.Value);
                                }
                            }
                            else
                            {
                                result.AwardNumberProcessed.Add(grant.GRANTNUMBER);
                            }
                        }
                        break;
                    case AwardType.CPSUB:
                    case AwardType.PSSB:
                    case AwardType.PSUB:
                    case AwardType.CPSUH:
                    case AwardType.PSSH:
                    case AwardType.PSUH:
                    case AwardType.PIU:
                        var award = context.EMS_RS_AWARDS.FirstOrDefault(a => a.RSAWARDID == processedEvent.AwardId && a.COMPANYID == companyId);
                        if (award != null)
                        {
                            saveResult = RestPerformanceRestrictedAwardBankingEvent(companyId, userId, award, processedEvent.Id, processedEvent.AwardType);
                            if (saveResult.Value.Any())
                            {
                                if (!result.ProcessingRestrictedAwardErrors.ContainsKey(award.AWARDNUMBER))
                                {
                                    result.ProcessingRestrictedAwardErrors.Add(saveResult.Key, saveResult.Value);
                                }
                                else
                                {
                                    result.ProcessingRestrictedAwardErrors[award.AWARDNUMBER].AddRange(saveResult.Value);
                                }

                            }
                            else
                            {
                                result.AwardNumberProcessed.Add(award.AWARDNUMBER);
                            }
                        }
                        break;
                    default:
                        result.Errors.Add("The selected award or grant is not a peformance banking record.");
                        break;
                }
            });

            return result;
        }

        /// <summary>
        /// reset the banking event for performance restricted award
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="award"></param>
        /// <param name="segmentMetricId"></param>
        /// <returns></returns>
        [Trace]
        private KeyValuePair<string, List<string>> RestPerformanceRestrictedAwardBankingEvent(int companyId, int userId, EMS_RS_AWARD award, int segmentMetricId, AwardType awardType)
        {
            var result = new KeyValuePair<string, List<string>>(award.AWARDNUMBER, new List<string>());

            bool isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;

            var banking =
                context.EMS_RS_AWARD_BANKING.FirstOrDefault(
                    a => a.RSAWARDID == award.RSAWARDID && a.SEGMENTMETRICID == segmentMetricId);

            if (banking == null) return result;

            var vestDate = banking.VESTDATE;

            var invalidBankingCycles =
                context.EMS_RS_AWARD_BANKING.Where(
                    a => a.RSAWARDID == award.RSAWARDID && a.CYCLEENDDATE > banking.CYCLEENDDATE && a.DATEPROCESSED != null);

            if (invalidBankingCycles.Any())
            {
                result.Value.Add($"Newer banking cycle{(invalidBankingCycles.Count() > 1 ? "s" : "")} with cycle end date {banking.CYCLEENDDATE} greater than current banking cycle {(invalidBankingCycles.Count() > 1 ? "are" : "is")} already processed. Cannot reset/delete the banking cycle in this case");
            }


            var asOfdate =
                context.BS__EMS_VESTING_SCHEDULES.Where(
                        a => a.COMPANYID == companyId && a.VESTINGSCHEDULEID == award.VESTINGSCHEDULEID)
                    .Max(a => a.ASOFDATE);

            var segment =
                context.BS__EMS_VESTING_SCHED_SEGMENTS.FirstOrDefault(
                    a =>
                        a.VESTINGSCHEDULEID == award.VESTINGSCHEDULEID && a.ASOFDATE == asOfdate &&
                        a.VESTDATE >= banking.CYCLEENDDATE && a.DATEPERFORMANCEFACTORAPPLIED != null);

            if (segment != null)
            {
                result.Value.Add($"Vesting event for the banking cycle with cycle end date {banking.CYCLEENDDATE} is already processed. Cannot reset/delete the banking cycle in this case");
            }

            if (result.Value.Any()) return result;

            var p1 = new OracleParameter("in_companyid", companyId);
            var p2 = new OracleParameter("in_awardid", award.RSAWARDID);
            var p3 = new OracleParameter("in_segmentmetricid", segmentMetricId);
            var p4 = new OracleParameter("in_userid", userId);

            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                            -- Call the procedure
                            pkg_ems_rs_taxable_event.reset_perf_banking_event(in_companyid => :in_companyid,
                                                                        in_awardid => :in_awardid,
                                                                        in_segmentmetricid => :in_segmentmetricid,
                                                                        in_userid => :in_userid);
                        end;";

            context.Database.ExecuteSqlCommand(sql, parameters);

            if (awardType == AwardType.PSUH && isPerformanceHybridEnabled)
            {
                var metric = context.EMS_PERF_SEGMENT_METRICS.Where(x => x.SEGMENTMETRICID == segmentMetricId).FirstOrDefault();
                var perfCycleShares = metric?.PERCENTOFCYCLESHARES;
                var totalPerformanceFactor = (decimal)0;
                try
                {
                    if (metric != null)
                    {
                        metric.PERFFACTORCASHACCRUED = (decimal)perfCycleShares;
                        context.SaveChanges();

                        var uniqueCycleId = metric.UNIQUECYCLEID;

                        var metricDetails = (from rs in context.EMS_RS_AWARDS
                                             join ps in context.EMS_PERF_SEGMENT_METRICS
                                             on rs.PERFSCHEDULEID equals ps.PERFSCHEDULEID
                                             where rs.RSAWARDID == award.RSAWARDID && ps.UNIQUECYCLEID == uniqueCycleId
                                             select ps).ToList();

                        foreach (var metricData in metricDetails)
                        {
                            if (metricData.PERFFACTORCASHACCRUED == null)
                            {
                                metricData.PERFFACTORCASHACCRUED = (decimal)metricData.PERCENTOFCYCLESHARES;
                            }
                            totalPerformanceFactor += (decimal)(metricData.PERFFACTORCASHACCRUED);
                        }
                    }
                    else
                        totalPerformanceFactor = 100;

                    var vestingScheduleIds = (from de in context.EMS_DIV_EQUIVALENTS
                                              join dp in context.EMS_DIV_EQUIV_PAYMENTS
                                              on de.DIVEQUIVPAYMENTID equals dp.DIVEQUIVPAYMENTID
                                              join rs in context.EMS_RS_AWARDS on de.RSAWARDID equals rs.RSAWARDID
                                              join seg in context.BS__EMS_VESTING_SCHED_SEGMENTS on de.VESTINGSCHEDULEID equals seg.VESTINGSCHEDULEID
                                              where de.ISINPREVIEW == "N" && de.RSAWARDID == award.RSAWARDID && dp.DIVEQUIV == "A"
                                              select seg.VESTINGSCHEDULEID).Distinct();

                    foreach (var id in vestingScheduleIds)
                    {
                        var bankingSegment = context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(x =>
                           x.BS__EMS_VESTING_SCHEDULE.VESTINGSCHEDULEID == id
                           && x.VESTDATE == vestDate).FirstOrDefault();

                        if (bankingSegment != null)
                        {
                            bankingSegment.PERFORMANCEFACTOR = totalPerformanceFactor;
                            bankingSegment.LASTMODDATETIME = DateTime.Now;
                            bankingSegment.LASTMODUSERID = userId;
                            context.SaveChanges();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error while saving data to BS__EMS_VESTING_SCHED_SEGMENTS table.");
                }
            }

            return result;
        }

        /// <summary>
        /// reset the banking event for performance option
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="grant"></param>
        /// <param name="segmentMetricId"></param>
        /// <returns></returns>
        [Trace]
        private KeyValuePair<string, List<string>> RestPerformanceOptionBankingEvent(int companyId, int userId, BS__EMS_OPTION_GRANT grant, int segmentMetricId)
        {
            var result = new KeyValuePair<string, List<string>>(grant.GRANTNUMBER, new List<string>());

            var banking =
                context.EMS_RS_AWARD_BANKING.FirstOrDefault(
                    a => a.GRANTID == grant.GRANTID && a.SEGMENTMETRICID == segmentMetricId);

            if (banking == null) return result;

            var invalidBankingCycles =
                context.EMS_RS_AWARD_BANKING.Where(
                    a => a.GRANTID == grant.GRANTID && a.CYCLEENDDATE > banking.CYCLEENDDATE && a.DATEPROCESSED != null);

            if (invalidBankingCycles.Any())
            {
                result.Value.Add(
                    $"Newer banking cycle{(invalidBankingCycles.Count() > 1 ? "s" : "")} with cycle end date {banking.CYCLEENDDATE} greater than current banking cycle {(invalidBankingCycles.Count() > 1 ? "are" : "is")} already processed. Cannot reset/delete the banking cycle in this case");
            }



            var asOfdate =
                context.BS__EMS_VESTING_SCHEDULES.Where(
                        a => a.COMPANYID == companyId && a.VESTINGSCHEDULEID == grant.VESTINGSCHEDULEID)
                    .Max(a => a.ASOFDATE);

            var segment =
                context.BS__EMS_VESTING_SCHED_SEGMENTS.FirstOrDefault(
                    a =>
                        a.VESTINGSCHEDULEID == grant.VESTINGSCHEDULEID && a.ASOFDATE == asOfdate &&
                        a.VESTDATE >= banking.CYCLEENDDATE && a.DATEPERFORMANCEFACTORAPPLIED != null);

            if (segment != null)
            {
                result.Value.Add("Vesting event for this banking cycle is already processed. Cannot reset/delete the banking cycle in this case");
            }

            if (result.Value.Any()) return result;

            var p1 = new OracleParameter("in_companyid", companyId);
            var p2 = new OracleParameter("in_awardid", grant.GRANTID);
            var p3 = new OracleParameter("in_segmentmetricid", segmentMetricId);
            var p4 = new OracleParameter("in_userid", userId);

            var parameters = new object[] { p1, p2, p3, p4 };

            var sql = @"begin
                            -- Call the procedure
                            pkg_ems_perf_options.reset_perf_banking_event(in_companyid => :in_companyid,
                                                                        in_awardid => :in_awardid,
                                                                        in_segmentmetricid => :in_segmentmetricid,
                                                                        in_userid => :in_userid);
                        end;";

            context.Database.ExecuteSqlCommand(sql, parameters);
            return result;
        }

        [Trace]
        public decimal GetAvailableSharesToCancelForAwards(int awardId, DateTime cancellationDate)
        {
            var entity = context.EMS_RS_AWARDS.Where(x => x.RSAWARDID == awardId)
                .Select(x => OracleFunctions.F_EMS_RS_SHARE_BALANCE(awardId, cancellationDate, "N", "N"))
                .FirstOrDefault();
            return entity;
        }

        #endregion reset banking event for performance banking records

        #region reset banking true up event for performance banking records

        [Trace]
        public List<ProcessedPerformanceTrueUpEvent> GetProcessedTrueUpEvents(int companyId)
        {
            var predicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();
            if (restrictionPredicate != null)
            {
                predicate = predicate.And(restrictionPredicate);
            }

            var bankingTrueUpEvents = from award in context.EMS_RS_AWARDS
                                      join schedule in context.EMS_PERF_SCHEDULES on award.PERFSCHEDULEID equals schedule.PERFSCHEDULEID
                                      join equityholder in context.EMS_EQUITYHOLDERS.AsExpandable().Where(predicate) on award.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                      join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on award.VESTINGSCHEDULEID equals segment.VESTINGSCHEDULEID
                                      join repurchase in context.EMS_STOCK_REPURCHASES on new { A = award.RSAWARDID, B = segment.VESTDATE } equals new { A = repurchase.RSAWARDID, B = repurchase.VESTDATE } into repurchaseJoin
                                      from r in repurchaseJoin.DefaultIfEmpty()
                                      where award.COMPANYID == companyId
                                          && schedule.AUTOGENERATED == "N"
                                          && segment.DATEPERFORMANCETRUEUPPROCESSED != null
                                          && (award.RESTRICTEDSTOCKTYPECODE.Equals("PIU") && award.PIUVESTINGTYPE.Equals("P"))
                                      select new
                                      {
                                          Id = (int)segment.VESTINGSCHEDULEID,
                                          AwardId = (int)award.RSAWARDID,
                                          EquityHolderId = (int)award.EQUITYHOLDERID,
                                          EquityHolderCode = equityholder.EQUITYHOLDERCODE,
                                          Name = award.EQUITYHOLDERID.HasValue ? OracleFunctions.F_EMS_EQUITYHOLDER_NAME((int)award.EQUITYHOLDERID, "H", award.COMPANYID, null) : null,
                                          AwardDate = award.AWARDDATE,
                                          AwardNumber = award.AWARDNUMBER,
                                          VestDate = segment.VESTDATE,
                                          AwardType = award.RESTRICTEDSTOCKTYPECODE,
                                          EventTargetShares = (int)segment.SHARESVESTED,
                                          FinalPerformanceFactor = (int)segment.PERFORMANCEFACTOR,
                                          IncrementalShares = (int)segment.INCREMENTALSHARES,
                                          CancelledShares = (int)segment.SHARESCANCELLED,
                                          DeletedFlag = segment.DATEPERFORMANCETRUEUPPROCESSED != null && segment.DATEPERFORMANCEFACTORAPPLIED == null && r == null,
                                          TrueUpProcessedDate = segment.DATEPERFORMANCETRUEUPPROCESSED
                                      };

            var trueUpEvents = new List<ProcessedPerformanceTrueUpEvent>();

            var entities = bankingTrueUpEvents.ToList();
            var awardTranslator = new AwardEnumTranslator();
            entities.ForEach(entity =>
            {
                var awardType = awardTranslator.TranslateAwardType(entity.AwardType);
                var trueUpEvent = new ProcessedPerformanceTrueUpEvent
                {
                    Id = entity.Id,
                    AwardId = entity.AwardId,
                    EquityholderId = entity.EquityHolderId,
                    EquityholderCode = entity.EquityHolderCode,
                    Name = entity.Name,
                    AwardDate = entity.AwardDate,
                    AwardNumber = entity.AwardNumber,
                    AwardType = awardType,
                    VestDate = entity.VestDate,
                    EventTargetShares = entity.EventTargetShares,
                    FinalPerformanceFactor = entity.FinalPerformanceFactor,
                    CancelledShares = entity.CancelledShares,
                    IncrementalShares = entity.IncrementalShares,
                    DeleteFlag = entity.DeletedFlag,
                    TrueUpProcessedDate = entity.TrueUpProcessedDate.ToDateTime().Date
                };

                trueUpEvents.Add(trueUpEvent);
            });

            trueUpEvents = trueUpEvents.OrderBy(a => a.AwardDate).ThenBy(a => a.AwardNumber).ThenBy(a => a.VestDate).ToList();
            return trueUpEvents;
        }

        [Trace]
        public ISaveResult ResetTrueUpEvent(int companyId, int userId, List<int> vestingScheduleIds)
        {
            var result = new SaveResult();
            vestingScheduleIds.ForEach(id =>
            {
                var trueUpObject = (from award in context.EMS_RS_AWARDS
                                    join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on award.VESTINGSCHEDULEID equals segment.VESTINGSCHEDULEID
                                    where award.COMPANYID == companyId
                                        && segment.VESTINGSCHEDULEID == id
                                        && segment.DATEPERFORMANCETRUEUPPROCESSED != null
                                        && segment.DATEPERFORMANCEFACTORAPPLIED == null
                                    select new { segment }).FirstOrDefault();
                if (trueUpObject != null)
                {
                    trueUpObject.segment.INCREMENTALSHARES = 0;
                    trueUpObject.segment.SHARESCANCELLED = 0;
                    trueUpObject.segment.DATEPERFORMANCETRUEUPPROCESSED = null;
                    trueUpObject.segment.PERFORMANCEFACTOR = 100;
                    trueUpObject.segment.LASTMODDATETIME = DateTime.Now;
                    trueUpObject.segment.LASTMODUSERID = userId;
                }
            });

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while deleting Performance True Up event.");
                result.Errors.Add("Error while deleting Performance True Up event.");
            }

            return result;
        }
        #endregion reset banking true up event for performance banking records


        #region verify and update vesting schedule if it is missing for options
        [Trace]
        public bool VerifyAndUpdateVestingSchedule(int grantId, int userId, VestGrantType vestGrantType)
        {
            var result = false;
            var grant = context.BS__EMS_OPTION_GRANTS.FirstOrDefault(a => a.GRANTID == grantId);
            if (grant != null)
            {
                if (!grant.VESTINGSCHEDULEID.HasValue && grant.VESTINGTEMPLATEID.HasValue &&
                    grant.VESTINGTEMPLATEID != 0)
                {
                    CreateVestingSchedules(grantId, userId, "GRT");
                    return true;
                }

                if (grant.VESTINGSCHEDULEID.HasValue)
                {
                    var segments =
                        context.BS__EMS_VESTING_SCHED_SEGMENTS.Count(
                            a => a.VESTINGSCHEDULEID == grant.VESTINGSCHEDULEID);

                    if (segments > 0) return false;

                    if (segments == 0 && grant.VESTINGTEMPLATEID.HasValue && grant.VESTINGTEMPLATEID != 0)
                    {
                        CreateVestingSchedules(grantId, userId, "GRT");
                        return true;
                    }

                    //if (vestGrantType != VestGrantType.StockOptions) return false;
                    if (vestGrantType != VestGrantType.StockOptions)
                    {
                        grant.VESTINGSTOPDATE = grant.VESTINGSTARTDATE;
                        context.SaveChanges();
                        return true;
                    }

                    var defaultTemplate =
                    context.BS__EMS_VESTING_TEMPLATES.FirstOrDefault(a =>
                        a.COMPANYID == grant.COMPANYID && a.USEASDEFAULT == "Y");

                    if (defaultTemplate != null)
                    {
                        grant.VESTINGTEMPLATEID = defaultTemplate.VESTINGTEMPLATEID;
                        context.SaveChanges();
                        CreateVestingSchedules(grantId, userId, "GRT");
                        result = true;
                    }
                }
            }
            return result;
        }
        #endregion verify and update vesting schedule if it is missing for options

        #region reset pnq vesting events

        /// <summary>
        /// reset the pnq vesting event. this is equivalent to deleting a pnq vesting event
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="pnqIds"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult ResetPnqVestedEvents(int companyId, int userId, List<int> pnqIds)
        {
            var result = new SaveResult();

            pnqIds.ForEach(id =>
            {
                var pnqObject = (from grant in context.BS__EMS_OPTION_GRANTS
                                 join segment in context.BS__EMS_VESTING_SCHED_SEGMENTS on grant.VESTINGSCHEDULEID equals segment
                                     .VESTINGSCHEDULEID
                                 where grant.COMPANYID == companyId &&
                                       grant.GRANTID == id &&
                                       segment.DATEPERFORMANCEFACTORAPPLIED.HasValue &&
                                       segment.ASOFDATE == context.BS__EMS_VESTING_SCHED_SEGMENTS
                                           .Where(a => a.VESTINGSCHEDULEID == segment.VESTINGSCHEDULEID).Max(a => a.ASOFDATE)
                                 select new { grant, segment }).FirstOrDefault();

                if (pnqObject != null)
                {
                    pnqObject.segment.INCREMENTALSHARES = 0;
                    pnqObject.segment.SHARESCANCELLED = 0;
                    pnqObject.segment.LASTMODDATETIME = DateTime.Now;
                    pnqObject.segment.LASTMODUSERID = userId;
                    pnqObject.segment.DATEPERFORMANCEFACTORAPPLIED = null;
                    pnqObject.segment.PERFORMANCEFACTOR = 100;

                    pnqObject.grant.DATEPERFORMANCEFACTORAPPLIED = null;
                    pnqObject.grant.LASTMODUSERID = userId;
                    pnqObject.grant.LASTMODDATETIME = DateTime.Now;
                }
            });

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while deleting PNQ vesting event.");
                result.Errors.Add("Error while deleting PNQ vesting event.");
            }

            return result;
        }
        #endregion reset pnq vesting events

        #region get equityholder options, grants 
        [Trace]
        public List<EquityHolderOption> GetEquityHolderOptions(int equityHolderId)
        {
            var badExerCodes = new[] { "M", "P", "C" };
            var activeStatus = _awardEnumTranslator.TranslateGrantStatus(GrantStatus.Active).ToUpper();

            var asOfDate = DateTime.Now;
            var entities = context.BS__EMS_OPTION_GRANTS
                .Where(g => g.EQUITYHOLDERID == equityHolderId && g.STATUS != null && g.STATUS.Trim().ToUpper() == activeStatus)
                .Select(x => new EquityHolderOption()
                {
                    GrantNumber = x.GRANTNUMBER,
                    GrantDate = x.GRANTDATE,
                    Type = x.OPTIONTYPECODE,
                    GrantDateFMV = x.MARKETPRICEATAWARD,
                    Price = x.GRANTPRICE,
                    SharesGranted = x.SHARESGRANTED,
                    SharesVested = OracleFunctions.F_EMS_GET_SHARES_VESTED(x.GRANTID, "O", asOfDate, "Y", "N", "Y"),
                    SharesUnvested = (x.SHARESGRANTED - OracleFunctions.F_EMS_GET_SHARES_VESTED(x.GRANTID, "O", asOfDate, "Y", "N", "Y")),
                    SharesExercised =
                            x.BS__EMS_STOCK_OPTION_EXERCISE.Where(y => !badExerCodes.Contains(y.STATUS) && y.TRANSCODE == "EXER" && y.EXERCISEDATE <= asOfDate).Sum(y => y.SHARESEXERCISED),
                    SharesExercisable = OracleFunctions.F_WRAP_MAX_SHARES_FOR_EXERCISE(x.GRANTID, asOfDate),
                    SharesCancelled = OracleFunctions.F_WRAP_OPTION_SHARES_CANCELLED(x.GRANTID, asOfDate, "ALL"),
                    SharesOutStanding = OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.GRANTID, asOfDate)
                });

            return entities.ToList();
        }

        [Trace]
        public List<EquityHolderRSGrant> GetEquityHolderRSGrants(int equityHolderId)
        {
            var badExerCodes = new[] { "M", "P", "C" };
            var asOfDate = DateTime.Now;
            var activeStatus = _awardEnumTranslator.TranslateAwardStatus(GrantStatus.Active).ToUpper();

            var entities = context.EMS_RS_AWARDS
                .Where(g => g.EQUITYHOLDERID == equityHolderId && g.STATUS != null && g.STATUS.Trim().ToUpper() == activeStatus)
                .Select(x => new EquityHolderRSGrant()
                {
                    AwardNumber = x.AWARDNUMBER,
                    AwardDate = x.AWARDDATE,
                    Type = x.RESTRICTEDSTOCKTYPECODE,
                    AwardDateFMV = x.MARKETPRICEATAWARD,
                    SharesAwarded = x.SHARESORUNITSISSUED,
                    SharesVested = OracleFunctions.F_EMS_RS_SHARES_VESTED(x.RSAWARDID, asOfDate),
                    SharesCancelled = (decimal?)OracleFunctions.F_WRAP_RS_SHARES_CANCELLED(x.RSAWARDID, x.VESTINGSTOPDATE ?? asOfDate, "ALL"),
                    SharesUnvested = x.SHARESORUNITSISSUED - (OracleFunctions.F_EMS_RS_SHARES_VESTED(x.RSAWARDID, asOfDate)) - (decimal?)OracleFunctions.F_WRAP_RS_SHARES_CANCELLED(x.RSAWARDID, x.VESTINGSTOPDATE ?? asOfDate, "ALL"),
                });

            return entities.ToList();
        }


        /// <summary>
        /// delete restricted award and performance award cancellation based on id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult DeleteAwardCancellation(int id, int cancellationId, int userId)
        {
            var result = new SaveResult();

            try
            {
                var cancellation = context.EMS_RS_AWARD_CANCELLATIONS.FirstOrDefault(a =>
                    a.RSAWARDID == id && a.RSCANCELLATIONID == cancellationId);

                if (cancellation != null)
                {
                    DeleteRSCancellation(cancellation.RSAWARDID, cancellation.RSCANCELLATIONID, userId);
                }
                else
                {
                    Log.Warning("Did not find the cancellation record to delete with award id - {AwardId} and cancellationd id - {CancellationId}", id, cancellationId);
                    result.Warnings.Add("Did not find the cancellation record to delete. Please refresh the page and try again.");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting award cancellation for awardid - {AwardId} and rscancellation id - {CancellationId}.", id, cancellationId);
                result.Errors.Add("Error deleting award cancellation.");
            }

            return result;
        }


        /// <summary>
        /// delete option and performance option cancellation based on id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult DeleteOptionCancellation(int id, int cancellationId)
        {
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {

                try
                {
                    var cancellation = context.EMS_OPTION_CANCELLATIONS.FirstOrDefault(a =>
                        a.GRANTID == id && a.TRANSACTIONID == cancellationId);

                    if (cancellation != null)
                    {
                        context.EMS_OPTION_CANCELLATIONS.Remove(cancellation);
                        result.RecordsChanged += context.SaveChanges();
                        trans.Commit();
                    }
                    else
                    {
                        Log.Warning("Did not find the cancellation record to delete with grant id - {GrantId} and cancellationd id - {CancellationId}", id, cancellationId);
                        result.Warnings.Add("Did not find the cancellation record to delete. Please refresh the page and try again.");
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error deleting option cancellation for grant id - {GrantId} and transaction id - {CancellationId}.", id, cancellationId);
                    result.Errors.Add("Error deleting option cancellation.");
                    trans.Rollback();
                }
            }
            return result;
        }

        #endregion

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
        public void CreateTransferRelation(TransferData transferData, int companyId)
        {
            var result = new SaveResult();
            var entity = new EMS_GRANT_TRANSFER();
            entity.OPTIONID = transferData.OptionId;
            entity.PARENTOPTIONID = transferData.ParentOptionId;
            entity.AWARDID = transferData.AwardId;
            entity.PARENTAWARDID = transferData.ParentAwardId;
            entity.TRANSFERDATE = transferData.TransferDate;
            entity.TRANSFERREASON = transferData.TransferReason;
            entity.SHARESTRANSFERRED = transferData.SharesTransferred;
            entity.TOTALSHARESTRANSFERRED = transferData.TotalSharesTransferred;
            entity.TOTALDIVIDENDSTRANSFERRED = transferData.TotalDividendsTransferred;
            entity.DIVIDENDSTRANSFERRED = transferData.DividendsTransferred;
            entity.TRANSACTIONID = transferData.TransactionId;
            entity.COMPANYID = companyId;
            entity.CANCELLATIONTRANNUMBER = transferData.CancellationTranNumber;
            entity.TRANSFERTYPE = transferData.TransferType ? "Full" : "Partial";
            entity.TRANREFID = transferData.referenceId;
            entity.PARENTID = transferData.ParentId;
            entity.CHILDID = transferData.ChildId;
            context.EMS_GRANT_TRANSFERS.Add(entity);

            try
            {
                result.RecordsChanged += context.SaveChanges();
                result.CreatedIds.Add(entity.TRANSFERID.ToInt());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save transfer relation");
                result.Errors.Add("Database error during save operation");
                return; // might need to return result
            }

            int transferId = entity.TRANSFERID.ToInt();
            var vestingSegmentList = new List<EMS_TRANSFER_VESTING_SEGMENTS>();
            foreach (var vestingSegment in transferData.Cancellation.VestingSegments)
            {
                var vestingSegmentEntity = new EMS_TRANSFER_VESTING_SEGMENTS();
                vestingSegmentEntity.TRANSFERID = transferId;
                vestingSegmentEntity.SHARESTRANSFERRED = vestingSegment.CancelShares;
                vestingSegmentEntity.VESTINGSEGMENTID = vestingSegment.SegmentNumber;
                vestingSegmentEntity.VESTINGDATE = vestingSegment.VestDate;
                vestingSegmentEntity.DIVIDENDSSHARES = transferData.DeuCancellationSegments.FirstOrDefault(s => s.SegmentNumber == vestingSegment.SegmentNumber)?.CancelShares;

                var awardTranslator = new AwardEnumTranslator();
                var frequency = awardTranslator.TranslateVestFrequency(transferData.VestingSchedules[0].VestingSegments.Find(v => v.SegmentNumber == vestingSegment.SegmentNumber).VestFrequency);
                vestingSegmentEntity.FREQUENCY = frequency;
                vestingSegmentList.Add(vestingSegmentEntity);
            }

            try
            {
                context.EMS_TRANSFER_VESTING_SEGMENTS.AddRange(vestingSegmentList);
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save transfer relation");
                result.Errors.Add("Database error during save operation");
            }
        }

        [Trace]
        private static void UpdateOptionOverrides(IStockOption model, IStockOption childModel)
        {
            childModel.PlanProvisionOverride = model.PlanProvisionOverride;
            childModel.FairValueOverrides = model.FairValueOverrides;
            childModel.ExpenseOverrides = model.ExpenseOverrides;
            childModel.ServicePeriodOverrides = model.ServicePeriodOverrides;
            childModel.ForfeitureRateOverrides = model.ForfeitureRateOverrides;
            childModel.GrantCodes = model.GrantCodes;
            childModel.AwardLabels = model.AwardLabels;
            childModel.GrantPriceInput = model.GrantPriceInput;
            childModel.FairValueOverrides.ForEach(o => o.Id = 0);
            childModel.ServicePeriodOverrides.ForEach(o => o.Id = 0);
            childModel.ForfeitureRateOverrides.ForEach(o => o.Id = 0);
        }

        public List<ChildGrantResponseDTO> GetCreatedChildGrantNumbers(ChildGrantNumberDTO data)
        {
            var createdChildOptions = context.BS__EMS_OPTION_GRANTS
                .Where(record => data.OptionIds.Contains(record.GRANTID))
                .Join(context.EMS_GRANT_TRANSFERS,
                    op => op.GRANTID,
                    tr => tr.OPTIONID,
                    (op, tr) => new
                    {
                        TransactionId = tr.TRANSACTIONID,
                        Grantnumber = op.GRANTNUMBER,
                        TransferId = tr.TRANSFERID
                    })
                .GroupBy(grp => grp.TransactionId)
                .AsEnumerable()
                .Select(each => new ChildGrantResponseDTO
                {
                    TransactionId = each.Key,
                    Grantnumber = each
                    .Select(grant => $"{grant.Grantnumber}({grant.TransferId})") // Concatenate GrantNumber and TransferId
                    .OrderBy(combined => combined)
                    .ToList()
                }).ToList();
            var createdChildAwards = context.EMS_RS_AWARDS
                .Where(record => data.AwardIds.Contains(record.RSAWARDID))
                .Join(context.EMS_GRANT_TRANSFERS,
                    rs => rs.RSAWARDID,
                    tr => tr.AWARDID,
                    (rs, tr) => new
                    {
                        TransactionId = tr.TRANSACTIONID,
                        Grantnumber = rs.AWARDNUMBER,
                        TransferId = tr.TRANSFERID
                    })
                .GroupBy(grp => grp.TransactionId)
                .AsEnumerable()
                .Select(each => new ChildGrantResponseDTO
                {
                    TransactionId = each.Key,
                    Grantnumber = each
                    .Select(grant => $"{grant.Grantnumber}({grant.TransferId})") // Concatenate GrantNumber and TransferId
                    .OrderBy(combined => combined)
                    .ToList()
                }).ToList();

            var resultData = new List<ChildGrantResponseDTO>();
            resultData.AddRange(createdChildAwards);
            resultData.AddRange(createdChildOptions);
            return resultData;
        }

        [Trace]
        public IRestrictedAward GetPerformanceAward(int companyId, int awardId)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.PERFAWARDTYPEID != 0); // non-perf only
            predicate = predicate.And(x => x.RSAWARDID == awardId);

            var awards = QueryRestrictedAwards<IRestrictedAward>(companyId, 1, 1, predicate, awardId);
            return awards.FirstOrDefault();
        }

        [Trace]
        private static void UpdateAwardOverrides(IRestrictedAward model, IRestrictedAward childModel)
        {
            childModel.AwardProcessingDefaults = model.AwardProcessingDefaults;
            childModel.FilingDate83b = model.FilingDate83b;
            childModel.Opted83bElection = model.Opted83bElection;
            childModel.ReleaseAtTermination = model.ReleaseAtTermination;
            childModel.SuspenseEffectiveDate = model.SuspenseEffectiveDate;
            childModel.SuspenseReleaseDate = model.SuspenseReleaseDate;
            childModel.AwardSuspensionType = model.AwardSuspensionType;
            childModel.PlanProvisionOverride = model.PlanProvisionOverride;
            childModel.FairValueOverrides = model.FairValueOverrides;
            childModel.ExpenseOverrides = model.ExpenseOverrides;
            childModel.ServicePeriodOverrides = model.ServicePeriodOverrides;
            childModel.ForfeitureRateOverrides = model.ForfeitureRateOverrides;
            childModel.GrantCodes = model.GrantCodes;
            childModel.AwardLabels = model.AwardLabels;
            childModel.FairValueOverrides.ForEach(o => o.Id = 0);
            childModel.ServicePeriodOverrides.ForEach(o => o.Id = 0);
            childModel.ForfeitureRateOverrides.ForEach(o => o.Id = 0);
        }

        /// <summary>
        /// delete restricted award and performance award cancellation based on id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult DeleteAwardCancellationByTranId(int id, decimal CancTranNumber, int userId)
        {
            var result = new SaveResult();

            try
            {
                var cancellations = context.EMS_RS_AWARD_CANCELLATIONS.Where(a =>
                    a.RSAWARDID == id && a.CANCTRANSACTIONNUMBER == CancTranNumber)
                    .ToList();

                if (cancellations.Any())
                {
                    foreach (var cancellation in cancellations)
                    {
                        DeleteRSCancellation(cancellation.RSAWARDID, cancellation.RSCANCELLATIONID, userId);
                    }
                }
                else
                {
                    Log.Warning("Did not find the cancellation record to delete with award id - {AwardId} and cancellationd id - {CancellationId}", id, CancTranNumber);
                    result.Warnings.Add("Did not find the cancellation record to delete. Please refresh the page and try again.");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting award cancellation for awardid - {AwardId} and rscancellation id - {CancellationId}.", id, CancTranNumber);
                result.Errors.Add("Error deleting award cancellation.");
            }

            return result;
        }

        [Trace]
        public ISaveResult DeleteOptionCancellationByTranId(int id, decimal CancTranNumber, int userId)
        {
            var result = new SaveResult();

            try
            {
                var cancellations = context.EMS_OPTION_CANCELLATIONS.Where(a =>
                    a.GRANTID == id && a.CANCTRANSACTIONNUMBER == CancTranNumber)
                    .ToList();

                if (cancellations.Any())
                {
                    context.EMS_OPTION_CANCELLATIONS.RemoveRange(cancellations);
                    result.RecordsChanged += context.SaveChanges();
                }
                else
                {
                    Log.Warning("Did not find the cancellation record to delete with grant id - {GrantId} and cancellationd id - {CancellationId}", id, CancTranNumber);
                    result.Warnings.Add("Did not find the cancellation record to delete. Please refresh the page and try again.");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting option cancellation for grant id - {GrantId} and transaction id - {CancellationId}.", id, CancTranNumber);
                result.Errors.Add("Error deleting option cancellation.");
            }

            return result;
        }

        public ISaveResult DeleteVestSegmentAtTrancheLevel(decimal transferId)
        {
            var result = new SaveResult();
            try
            {
                var deleteTrancheLevel = context.EMS_TRANSFER_VESTING_SEGMENTS.FirstOrDefault(a =>
                  a.TRANSFERID == transferId);
                if (deleteTrancheLevel != null)
                {
                    context.EMS_TRANSFER_VESTING_SEGMENTS.Remove(deleteTrancheLevel);
                    result.RecordsChanged += context.SaveChanges();
                }
                else
                {
                    Log.Warning("Not bale to delete grant at EMS_TRANSFER_VESTING_SEGEMENTS for Transfer id - {TransferId}", transferId);
                    result.Warnings.Add("Not bale to delete grant at EMS_TRANSFER_VESTING_SEGEMENTS");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Not bale to delete grant at EMS_TRANSFER_VESTING_SEGEMENTS for Transfer id - {TransferId}", transferId);
                result.Errors.Add("Delete transfer at tranche levele");
            }
            return result;
        }

        public decimal GetTransactionIdFromGrantId(decimal grantId, int companyId)
        {
            var transactionId = context.EMS_GRANT_TRANSFERS.Where(x => (x.OPTIONID == grantId || x.AWARDID == grantId) && x.COMPANYID == companyId).Select(x => x.TRANSACTIONID).FirstOrDefault();
            return transactionId;
        }

        public List<IAward> GetAwardListFromTransactionId(decimal transactionId, int companyId, decimal grantId = 0)
        {
            List<EMS_GRANT_TRANSFER> lstTransfers;
            if (grantId != 0 && transactionId == 0)
                lstTransfers = context.EMS_GRANT_TRANSFERS.Where(x => (x.PARENTOPTIONID == grantId || x.PARENTAWARDID == grantId) && x.COMPANYID == companyId).ToList();
            else
                lstTransfers = context.EMS_GRANT_TRANSFERS.Where(x => x.TRANSACTIONID == transactionId && x.COMPANYID == companyId).ToList();
            var awardAndOptions = new List<IAward>();
            if (lstTransfers.Count > 0)
            {
                foreach (var child in lstTransfers)
                {
                    awardAndOptions.AddRange(GetAwardListFromTransactionId(0, companyId, child.OPTIONID == null ? (decimal)child.AWARDID : (decimal)child.OPTIONID));
                }

                var awardIds = lstTransfers.Select(x => x.AWARDID).ToList();
                var optionIds = lstTransfers.Select(x => x.OPTIONID).ToList();
                if (awardIds.Count > 0 || optionIds.Count > 0)
                {
                    var awardPredicate = PredicateBuilder.True<EMS_RS_AWARD>();
                    awardPredicate = awardPredicate.And(x => awardIds.Contains(x.RSAWARDID));
                    awardPredicate = awardPredicate.And(x => x.COMPANYID == companyId);
                    var awards = context.EMS_RS_AWARDS.AsExpandable().Where(awardPredicate).ToList();
                    var AwardEntities = GetRestrictedAwardEntities(awardPredicate, DateTime.UtcNow);
                    var optionPredicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
                    optionPredicate = optionPredicate.And(x => x.COMPANYID == companyId);
                    optionPredicate = optionPredicate.And(x => optionIds.Contains(x.GRANTID));
                    var stockOptions = GetStockOptionEntities(optionPredicate, DateTime.UtcNow);
                    var combinedEntities = new List<AwardAndOption>();
                    combinedEntities.AddRange(AwardEntities);
                    combinedEntities.AddRange(stockOptions);
                    var awardTranslator = new AwardEnumTranslator();
                    var planTranslator = new PlanEnumTranslator();
                    var awardOptionFactory = new AwardOptionFactory();
                    var longSharesEnabled = IsLongSharesEnabled(companyId);
                    var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
                    foreach (var entity in combinedEntities)
                    {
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
                        award.TransferData = entity.TransferData;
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
                            restrictedAward.SharesReleased = entity.SharesReleased.ToDecimal();
                            restrictedAward.ReleaseDateAfterDeferral = entity.ReleaseDateAfterDeferral;
                            restrictedAward.ReleaseAtTermination = entity.ReleaseAtTermination;
                            restrictedAward.Opted83bElection = entity.Opted83bElection;
                            restrictedAward.FilingDate83b = entity.FillingDate83b;
                            if (entity.GrantPrice != null)
                            {
                                restrictedAward.GrantPrice = entity.GrantPrice.ToDecimal();
                            }
                            //restrictedAward.ShareBalance = Math.Max(0,
                            //    restrictedAward.SharesGranted - restrictedAward.SharesVested.ToDecimal() - restrictedAward.CancelledShares);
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
                }
            }
            return awardAndOptions;
        }

        [Trace]
        public bool IsChildGrant(int awardId, decimal companyId)
        {
            return context.EMS_GRANT_TRANSFERS.Any(t => t.COMPANYID == companyId && (t.OPTIONID == (decimal)awardId || t.AWARDID == (decimal)awardId));
        }

        [Trace]
        public TransferData GetTransferDataOfChild(int awardId, decimal companyId)
        {
            var transferRecord = context.EMS_GRANT_TRANSFERS
                 .Where(t => t.COMPANYID == companyId && (t.OPTIONID == (decimal)awardId || t.AWARDID == (decimal)awardId))
                 .FirstOrDefault();

            if (transferRecord == null)
                return null;

            var transferData = new TransferData
            {
                TransferId = transferRecord.TRANSFERID,
                ParentAwardId = transferRecord.PARENTAWARDID,
                OptionId = transferRecord.OPTIONID,
                AwardId = transferRecord.AWARDID,
                CompanyId = transferRecord.COMPANYID,
                SharesTransferred = transferRecord.SHARESTRANSFERRED,
                DividendsTransferred = transferRecord.DIVIDENDSTRANSFERRED,
                TransferDate = transferRecord.TRANSFERDATE
            };

            return transferData;
        }

        [Trace]
        private List<CustomExpensingDates> GetCustomExpensingDatesAward(int companyId, int awardId)
        {
            var customExpensingDates = new List<CustomExpensingDates>();
            var entities = context.EMS_CUSTOM_EXPENSING_DATES.Where(x => x.AWARDID == awardId && x.COMPANYID == companyId)
                                                             .OrderBy(x => x.AMORTIZATIONSTARTDATE)
                                                             .ToList();
            foreach (var entity in entities)
            {
                var item = new CustomExpensingDates();
                item.CedId = entity.CEDID.ToInt();
                item.AwardId = entity.AWARDID.ToInt();
                item.CompanyId = entity.COMPANYID.ToInt();
                item.AmortizationStartDate = entity.AMORTIZATIONSTARTDATE;
                item.AmortizationEndDate = entity.AMORTIZATIONENDDATE;
                item.FairValuePerShare = entity.FAIRVALUEPERSHARE;
                item.SharesToExpense = entity.SHARESTOEXPENSE;
                item.Evf = entity.EVF;
                item.EstForfeitureRate = entity.ESTFORFEITURERATE;

                customExpensingDates.Add(item);
            }
            return customExpensingDates;
        }

        [Trace]
        private List<CustomExpensingDates> GetCustomExpensingDatesOption(int companyId, int grantId)
        {
            var customExpensingDates = new List<CustomExpensingDates>();
            var entities = context.EMS_CUSTOM_EXPENSING_DATES.Where(x => x.GRANTID == grantId && x.COMPANYID == companyId)
                                                             .OrderBy(x => x.AMORTIZATIONSTARTDATE)
                                                             .ToList();
            foreach (var entity in entities)
            {
                var item = new CustomExpensingDates();
                item.CedId = entity.CEDID.ToInt();
                item.GrantId = entity.GRANTID.ToInt();
                item.CompanyId = entity.COMPANYID.ToInt();
                item.AmortizationStartDate = entity.AMORTIZATIONSTARTDATE;
                item.AmortizationEndDate = entity.AMORTIZATIONENDDATE;
                item.FairValuePerShare = entity.FAIRVALUEPERSHARE;
                item.SharesToExpense = entity.SHARESTOEXPENSE;
                item.Evf = entity.EVF;
                item.EstForfeitureRate = entity.ESTFORFEITURERATE;

                customExpensingDates.Add(item);
            }
            return customExpensingDates;
        }

        [Trace]
        private List<int> GetCustomExpensingDatesIdsForDeleteAward(int awardId, List<decimal> customExpensingDatesIds)
        {
            var customExpensingDatesIdsForDelete = context.EMS_CUSTOM_EXPENSING_DATES
                .Where(x => x.AWARDID == awardId && !customExpensingDatesIds.Contains(x.CEDID)).Select(x => (int)x.CEDID)
                .ToList();
            return customExpensingDatesIdsForDelete;
        }

        [Trace]
        private List<int> GetCustomExpensingDatesIdsForDeleteOption(int grantId, List<decimal> customExpensingDatesIds)
        {
            var customExpensingDatesIdsForDelete = context.EMS_CUSTOM_EXPENSING_DATES
                .Where(x => x.GRANTID == grantId && !customExpensingDatesIds.Contains(x.CEDID)).Select(x => (int)x.CEDID)
                .ToList();
            return customExpensingDatesIdsForDelete;
        }

        [Trace]
        private void DeleteCustomExpensingDates(int overrideId, int companyId)
        {
            var entity =
                context.EMS_CUSTOM_EXPENSING_DATES.FirstOrDefault(
                    x => x.CEDID == overrideId && x.COMPANYID == companyId);
            context.EMS_CUSTOM_EXPENSING_DATES.Remove(entity);
            context.SaveChanges();
        }

        [Trace]
        private void CreateCustomExpensingDatesAward(int companyId, int awardId, CustomExpensingDates customExpensingDates)
        {
            var entity = new EMS_CUSTOM_EXPENSING_DATES();

            entity.AWARDID = awardId;
            entity.COMPANYID = companyId;
            entity.AMORTIZATIONSTARTDATE = customExpensingDates.AmortizationStartDate;
            entity.AMORTIZATIONENDDATE = customExpensingDates.AmortizationEndDate;
            entity.FAIRVALUEPERSHARE = customExpensingDates.FairValuePerShare;
            entity.SHARESTOEXPENSE = customExpensingDates.SharesToExpense;
            entity.EVF = customExpensingDates.Evf;
            entity.ESTFORFEITURERATE = customExpensingDates.EstForfeitureRate;

            context.EMS_CUSTOM_EXPENSING_DATES.Add(entity);
            context.SaveChanges();
        }

        [Trace]
        private void CreateCustomExpensingDatesOption(int companyId, int grantId, CustomExpensingDates customExpensingDates)
        {
            var entity = new EMS_CUSTOM_EXPENSING_DATES();

            entity.GRANTID = grantId;
            entity.COMPANYID = companyId;
            entity.AMORTIZATIONSTARTDATE = customExpensingDates.AmortizationStartDate;
            entity.AMORTIZATIONENDDATE = customExpensingDates.AmortizationEndDate;
            entity.FAIRVALUEPERSHARE = customExpensingDates.FairValuePerShare;
            entity.SHARESTOEXPENSE = customExpensingDates.SharesToExpense;
            entity.EVF = customExpensingDates.Evf;
            entity.ESTFORFEITURERATE = customExpensingDates.EstForfeitureRate;

            context.EMS_CUSTOM_EXPENSING_DATES.Add(entity);
            context.SaveChanges();
        }

        [Trace]
        private string CheckPostAdoptionExpenseAllocationPlanLevel(int companyId, int planId, AwardType awardType)
        {
            var awardTrans = new AwardEnumTranslator();
            var predicate = PredicateBuilder.True<BS__EMS_STOCK_OPTION_PLAN>();
            predicate = predicate.And(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
            predicate = predicate.And(x => x.STOCKOPTIONPLANID == planId);

            var proposedPlan = context.BS__EMS_STOCK_OPTION_PLANS.AsExpandable().Where(predicate).Select(x => new
            {
                PostAdoptionExpenseAllocationNonPerfAwards = x.EXPENSEALLOCATIONMETHOD ?? "S",
                PostAdoptionExpenseAllocationPerfAwards = x.EXPENSEALLOCATIONMETHOD4PERF ?? "G",
            }).ToList();

            var code = awardTrans.TranslateAwardType(awardType, "");
            if (code.Contains("PSS") || code.Contains("PSU") || code.Contains("CPSU"))
            {
                return proposedPlan?.FirstOrDefault()?.PostAdoptionExpenseAllocationPerfAwards;
            }
            else
            {
                return proposedPlan?.FirstOrDefault()?.PostAdoptionExpenseAllocationNonPerfAwards;
            }
        }

        [Trace]
        private string CheckStraightLineExpensingMethodPlanLevel(int companyId, int planId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_STOCK_OPTION_PLAN>();
            predicate = predicate.And(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
            predicate = predicate.And(x => x.STOCKOPTIONPLANID == planId);

            var proposedPlan = context.BS__EMS_STOCK_OPTION_PLANS.AsExpandable().Where(predicate).Select(x => new
            {
                StraightLineExpensingMethod = x.STRAIGHTLINEMETHOD ?? "GREATER",
            }).ToList();

            return proposedPlan?.FirstOrDefault()?.StraightLineExpensingMethod;
        }

        public static readonly Expression<Func<BS__LOOKUP_VALUE, LookupValueDomain>> LookupValueSelector =
            lookup => new LookupValueDomain
            {
                Id = (int)lookup.LOOKUPID,
                Value = lookup.VALUE,
                Description = lookup.DESCRIPTION,
                ParentLookupValue = lookup.BS__LOOKUP_VALUE2 != null
                    ? new LookupValueDomain
                    {
                        Id = (int)lookup.BS__LOOKUP_VALUE2.LOOKUPID,
                        Value = lookup.BS__LOOKUP_VALUE2.VALUE,
                        Description = lookup.BS__LOOKUP_VALUE2.DESCRIPTION
                    }
                    : null
            };

        public static readonly Func<string, ComplexTerminationAction> ComplexTerminationActionSelector =
            str => str.GetValueFromDescription<ComplexTerminationAction>();

        public static Expression<Func<EMS_RS_AWARD, List<TerminationDetail>>> GetRsAwardTerminationDetailQuery()
        {
            return award => award.EMS_RS_TERM_RVS
                .AsQueryable()
                .AsExpandable()
                .Select(term => new TerminationDetail
                {
                    TerminationDate = term.TERMINATIONDATE,
                    TerminationAction = ComplexTerminationActionSelector.Invoke(term.TERMINATIONACTION),
                    TerminationReason = LookupValueSelector.Invoke(term.TERMINATION_TYPE),
                    FlipTerminationType = LookupValueSelector.Invoke(term.FLIP_TERMINATION_TYPE),
                    GracePeriod = term.GRACEPERIOD,
                    GracePeriodUnit = term.GRACEPERIODUNIT,
                    Expiration = term.EXPIRATION,
                    ExpirationUnit = term.EXPIRATIONUNIT
                })
                .ToList();
        }

        public static Expression<Func<BS__EMS_OPTION_GRANT, List<TerminationDetail>>> GetOptionGrantTerminationDetailQuery()
        {
            return grant => grant.EMS_OPT_TERM_RVS
                .AsQueryable()
                .AsExpandable()
                .Select(term => new TerminationDetail
                {
                    TerminationDate = term.TERMINATIONDATE,
                    TerminationAction = ComplexTerminationActionSelector.Invoke(term.TERMINATIONACTION),
                    TerminationReason = LookupValueSelector.Invoke(term.TERMINATION_TYPE),
                    FlipTerminationType = LookupValueSelector.Invoke(term.FLIP_TERMINATION_TYPE),
                    GracePeriod = term.GRACEPERIOD,
                    GracePeriodUnit = term.GRACEPERIODUNIT,
                    Expiration = term.EXPIRATION,
                    ExpirationUnit = term.EXPIRATIONUNIT
                })
                .ToList();
        }
    }
}