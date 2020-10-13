using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Analytics;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class AnalyticsRepository : SessionInfoRepository, IAnalyticsRepository
    {
        private readonly ReverseLookup _reverseLookup;
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IUserRepository _userRepository;

        public AnalyticsRepository(
            IOracleContext databaseContext,
            IUserRepository userRepository
         )
            : base(databaseContext)
        {
            _reverseLookup = new ReverseLookup(databaseContext);
            _userRepository = userRepository;
        }

        #region Outcome Scenario
        public IList<OutcomeScenario> GetOutcomeScenarioList(int companyId)
        {
            var query = context.EMS_OUTCOME_SCENARIOS.AsNoTracking()
                .Include(x => x.CREATEDBYUSER)
                .Include(x => x.LASTMODUSER)
                .Where(x => x.COMPANYID == companyId)
                .Select(x => new OutcomeScenario()
                {
                    CompanyId = x.COMPANYID,
                    CreateDate = x.CREATEDATETIME,
                    CreateUser = x.CREATEDBYUSER == null ? x.CREATEDBYUSER.LOGINID : null,
                    CreateUserId = x.CREATEDBYUSERID,
                    EnterpriseValue = x.ENTERPRISEVALUE,
                    ExitDate = x.EXITDATE,
                    ModifyDate = x.LASTMODDATETIME,
                    ModifyUser = x.LASTMODUSER == null ? x.LASTMODUSER.LOGINID : null,
                    ModifyUserId = x.LASTMODUSERID,
                    Name = x.SCENARIONAME,
                    ScenarioId = x.SCENARIOID
                });
            var result = query.ToList();
            return result;
        }

        public OutcomeScenario GetOutcomeScenario(decimal scenarioId, int companyId)
        {
            OutcomeScenario scenario = null;
            var entity = context.EMS_OUTCOME_SCENARIOS.AsNoTracking()
                .Include(x => x.SCENARIO_ADJUSTMENTS)
                .FirstOrDefault(x => x.SCENARIOID == scenarioId && x.COMPANYID == companyId);

            scenario = new OutcomeScenario()
            {
                CompanyId = entity.COMPANYID,
                CreateDate = entity.CREATEDATETIME,
                CreateUser = entity.CREATEDBYUSER?.LOGINID,
                CreateUserId = entity.CREATEDBYUSERID,
                EnterpriseValue = entity.ENTERPRISEVALUE,
                ExitDate = entity.EXITDATE,
                ModifyDate = entity.LASTMODDATETIME,
                ModifyUser = entity.LASTMODUSER?.LOGINID,
                ModifyUserId = entity.LASTMODUSERID,
                Name = entity.SCENARIONAME,
                ScenarioId = entity.SCENARIOID,
                ScenarioAdjustmentList = entity.SCENARIO_ADJUSTMENTS?.Select(a => new ScenarioAdjustment()
                {
                    AdjustmentId = a.ADJUSTMENTID,
                    AdjustmentAmount = a.ADJUSTMENTAMOUNT,
                    AdjustmentName = a.ADJUSTMENTNAME
                })
            };
            return scenario;
        }

        public ISaveResult CreateOutcomeScenario(OutcomeScenario scenario, int companyId, int userId)
        {
            var scenarioId = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_OUTCOME_SCENARIO.NEXTVAL FROM DUAL").FirstOrDefault();
            var entity = new EMS_OUTCOME_SCENARIO();

            

            entity.SCENARIOID = scenarioId;
            entity.COMPANYID = companyId;
            entity.CREATEDATETIME = DateTime.Now.Date;
            entity.LASTMODDATETIME = DateTime.Now.Date;
            entity.CREATEDBYUSERID = userId;
            entity.LASTMODUSERID = userId;
            entity.SCENARIONAME = scenario.Name;
            entity.SCENARIODESCRIPTION = scenario.Name;
            entity.EXITDATE = scenario.ExitDate;
            entity.ENTERPRISEVALUE = scenario.EnterpriseValue;

            context.EMS_OUTCOME_SCENARIOS.Add(entity);

            CreateScenarioAdjustments(scenario.ScenarioAdjustmentList, scenarioId);

            context.SaveChanges();

            return new SaveResult() { CreatedIds = new List<int>() { (int)scenarioId } };
        }

        public ISaveResult UpdateOutcomeScenario(decimal scenarioId, OutcomeScenario newScenario, int companyId, int userId)
        {
            var saveResult = new SaveResult();
            var scenario = context.EMS_OUTCOME_SCENARIOS.AsNoTracking()
                .Include(x => x.SCENARIO_ADJUSTMENTS)
                .FirstOrDefault(x => x.SCENARIOID == scenarioId && x.COMPANYID == companyId);

            if (scenario == null)
            {
                saveResult.Errors = new List<string>() { $"Outcome Scenario with ID {scenarioId} and Company ID {companyId} not found" };
                return saveResult;
            }

            if (newScenario.ScenarioAdjustmentList == null)
            {
                newScenario.ScenarioAdjustmentList = new List<ScenarioAdjustment>();
            }

            scenario.SCENARIONAME = newScenario.Name;
            scenario.EXITDATE = newScenario.ExitDate;
            scenario.ENTERPRISEVALUE = newScenario.EnterpriseValue;
            scenario.LASTMODUSERID = userId;
            scenario.LASTMODDATETIME = DateTime.Now.Date;

            context.Entry(scenario).State = EntityState.Modified;

            MergeScenarioAdjustments(newScenario.ScenarioAdjustmentList, scenario);

            saveResult.RecordsChanged = context.SaveChanges();
            return saveResult;
        }

        public ISaveResult DeleteOutcomeScenarios(decimal[] scenarioIds, int companyId)
        {
            var result = new SaveResult();
            for (int i = 0; i < scenarioIds.Length; i++)
            {
                var scenarioId = scenarioIds[i];
                var scenario = context.EMS_OUTCOME_SCENARIOS.FirstOrDefault(x => x.SCENARIOID == scenarioId && x.COMPANYID == companyId);

                if (scenario == null)
                {
                    result.Errors = new List<string>() { $"Outcome Scenario with ID {scenarioId} and Company ID {companyId} not found" };
                    return result;
                }

                context.Entry(scenario).State = EntityState.Deleted;
                context.EMS_OUTCOME_SCENARIOS.Remove(scenario);
            }

            result.RecordsChanged = context.SaveChanges();

            return result;
        }
        #endregion

        #region Management Carve-Out
        public List<ManagementCarveOut> GetManagementCarveOutList(int companyId)
        {
            return new List<ManagementCarveOut>() { 
                new ManagementCarveOut() {
                    Id = 0,
                    CarveOutName = "Carve-Out Variable #1",
                    CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.VariableAmount,
                    TotalAllocated = 68.58m,
                    CreatedBy = "ADMIN123",
                    CreateDate = new DateTime(2019, 4, 1)
                },
                new ManagementCarveOut() {
                    Id = 1,
                    CarveOutName = "Carve-Out Fix #1",
                    CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.FixedAmount,
                    TotalAllocated = 29.65m,
                    CreatedBy = "ADMIN9876",
                    CreateDate = new DateTime(2019, 9, 30)
                },
                new ManagementCarveOut() {
                    Id = 2,
                    CarveOutName = "Carve-Out Fix #2",
                    CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.FixedRate,
                    TotalAllocated = 72.36m,
                    CreatedBy = "CEO9998",
                    CreateDate = new DateTime(2019, 3, 31)
                },
                new ManagementCarveOut() {
                    Id = 3,
                    CarveOutName = "Carve-Out Fix #3",
                    CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.FixedAmount,
                    TotalAllocated = 0m,
                    CreatedBy = "ADMIN9876",
                    CreateDate = new DateTime(2019, 9, 30)
                },
                new ManagementCarveOut() {
                    Id = 4,
                    CarveOutName = "Carve-Out Fix #4",
                    CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.FixedRate,
                    TotalAllocated = 0m,
                    CreatedBy = "CEO9998",
                    CreateDate = new DateTime(2019, 3, 31)
                },
            };
        }

        public ManagementCarveOutSecurity GetManagementCarveOut(int managementCarveOutId)
        {
            return new ManagementCarveOutSecurity()
            {
                Id = managementCarveOutId,
                CarveOutName = "Carve-Out Fix #2",
                CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.FixedRate,
                CreatedBy = "CEO9998",
                CreateDate = new DateTime(2019, 31, 3),
                Amount = 100,
                IssueDate = new DateTime(2019, 31, 3),
                PayoutBasis = BusinessLogic.Analytics.Enums.PayoutBasis.DistributableEquity
            };
        }

        public ISaveResult DeleteManagementCarveOut(int managementCarveOutId, int companyId)
        {
            var saveResult = new SaveResult();
            return saveResult;
        }
        #endregion

        #region Cerve-Outs Allocation
        public bool HasCarveOutManagement(int companyId, int userId)
        {
            return true;
        }

        public IList<CarveOutAllocation> GetCarveOutAllocationList(int companyId, int userId)
        {
            System.Threading.Thread.Sleep(800);
            return new List<CarveOutAllocation>()
            {
                new CarveOutAllocation()
                {
                    Allocation = 20,
                    AllocationDate = new DateTime(2021,5,12),
                    AllocationId = 1,
                    AllocationName = "Test Allocation Name",
                    CarveOutName = "CarveOutName",
                    CarveOutId = 1,
                    Comment = "Comment",
                    CompanyId = 1,
                    CreateDateTime = DateTime.Now,
                    CreatedByUser = "CreatedByUser",
                    CreatedByUserId = 1,
                    LastModDateTime = DateTime.Now,
                    LastModUser = "LastModUser",
                    LastModUserId = 2,
                    EquityHolderId = "EquityHolderId",
                    RelationShip = "Non-Employee",
                    PercentAllocated = 50.5m
                }
            };
        }
        #endregion

        #region Methods: Private
        private void CreateScenarioAdjustments(IEnumerable<ScenarioAdjustment> scenarioAdjustmentList, decimal scenarioId)
        {
            if (scenarioAdjustmentList == null || scenarioId < 0)
            {
                return;
            }
            var adjustments = new HashSet<EMS_SCENARIO_ADJUSTMENT>();
            foreach (var i in scenarioAdjustmentList)
            {
                var adjustmentId = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_SCENARIO_ADJUSTMENT.NEXTVAL FROM DUAL").FirstOrDefault();
                adjustments.Add(new EMS_SCENARIO_ADJUSTMENT()
                {
                    SCENARIOID = scenarioId,
                    ADJUSTMENTID = adjustmentId,
                    ADJUSTMENTAMOUNT = i.AdjustmentAmount,
                    ADJUSTMENTNAME = i.AdjustmentName
                });
            }

            context.EMS_SCENARIO_ADJUSTMENTS.AddRange(adjustments);
        }

        private void RemoveScenarioAdjustments(IEnumerable<decimal> idsToRemove, EMS_OUTCOME_SCENARIO scenario)
        {
            var ids = idsToRemove.ToArray();
            for(int i = 0; i < ids.Length; i++ )
            {
                var id = ids[i];
                var itemToRemove = scenario.SCENARIO_ADJUSTMENTS.First(x => x.ADJUSTMENTID == id);
                context.Entry(itemToRemove).State = EntityState.Deleted;
                context.EMS_SCENARIO_ADJUSTMENTS.Remove(itemToRemove);
            }
        }

        private void UpdateScenarioAdjustments(IEnumerable<decimal> existingIds, IEnumerable<ScenarioAdjustment> scenarioAdjustmentList, EMS_OUTCOME_SCENARIO scenario)
        {
            foreach (var id in existingIds)
            {
                var newAdjustment = scenarioAdjustmentList.First(x => x.AdjustmentId == id);
                var adjustment = scenario.SCENARIO_ADJUSTMENTS.First(x => x.ADJUSTMENTID == id);

                adjustment.ADJUSTMENTAMOUNT = newAdjustment.AdjustmentAmount;
                adjustment.ADJUSTMENTNAME = newAdjustment.AdjustmentName;

                context.Entry(adjustment).State = EntityState.Modified;
            }
        }

        private void MergeScenarioAdjustments(IEnumerable<ScenarioAdjustment> scenarioAdjustmentList, EMS_OUTCOME_SCENARIO scenario)
        {
 
            var idsToRemove = scenario.SCENARIO_ADJUSTMENTS
                .Where(i => !scenarioAdjustmentList.Any(x => x.AdjustmentId == i.ADJUSTMENTID))
                .Select(x => x.ADJUSTMENTID);
            RemoveScenarioAdjustments(idsToRemove, scenario);

            var existingIds = scenario.SCENARIO_ADJUSTMENTS
                .Where(i => scenarioAdjustmentList.Any(x => x.AdjustmentId == i.ADJUSTMENTID))
                .Select(x => x.ADJUSTMENTID);
            UpdateScenarioAdjustments(existingIds, scenarioAdjustmentList, scenario);

            var newItems = scenarioAdjustmentList.Where(i => !scenario.SCENARIO_ADJUSTMENTS.Any(x => x.ADJUSTMENTID == i.AdjustmentId));
            CreateScenarioAdjustments(newItems, scenario.SCENARIOID);
        }
        #endregion
    }
}