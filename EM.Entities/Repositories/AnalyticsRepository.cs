using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using EM.BusinessLogic.Analytics.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.CapControls;
using EM.Entities.Analytics;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using EM.BusinessLogic.CapControls.ClientData;

namespace EM.Entities.Repositories
{
    public class AnalyticsRepository : SessionInfoRepository, IAnalyticsRepository
    {
        private readonly ReverseLookup _reverseLookup;
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<AnalyticsRepository>();
        private static readonly decimal MaxAllowedCarvOutAllocations = 100m;

        private readonly OutcomeScenarioValidator _outcomeScenarioValidator;
        private readonly CarveOutAllocationsValidator _carveOutAllocationsValidator;
        private readonly AnalyticsEnumTranslator _analyticsEnumTranslator;
        private readonly IEquityHolderEnumTranslator _equityHolderEnumTranslator;

        public AnalyticsRepository(
            IOracleContext databaseContext,
            OutcomeScenarioValidator outcomeScenarioValidator,
            CarveOutAllocationsValidator carveOutAllocationsValidator,
            AnalyticsEnumTranslator analyticsEnumTranslator,
            IEquityHolderEnumTranslator equityHolderEnumTranslator
         )
            : base(databaseContext)
        {
            _reverseLookup = new ReverseLookup(databaseContext);
            _outcomeScenarioValidator = outcomeScenarioValidator;
            _carveOutAllocationsValidator = carveOutAllocationsValidator;
            _analyticsEnumTranslator = analyticsEnumTranslator;
            _equityHolderEnumTranslator = equityHolderEnumTranslator;
        }

        #region Outcome Scenario
        [Transaction]
        public IList<OutcomeScenario> GetOutcomeScenarioList(int companyId)
        {
            var query = context.EMS_OUTCOME_SCENARIOS.AsNoTracking()
                .Include(x => x.CREATEDBYUSER)
                .Include(x => x.LASTMODUSER)
                .Where(x => x.COMPANYID == companyId);

            var result = query.ToList().Select(x =>
            {
                var scenarioType = _analyticsEnumTranslator.TranslateOutcomeScenarioType(x.SCENARIOTYPE);
                return new OutcomeScenario()
                {
                    CompanyId = x.COMPANYID,
                    CreateDate = x.CREATEDATETIME,
                    CreateUser = x.CREATEDBYUSER != null ? x.CREATEDBYUSER.LOGINID : null,
                    CreateUserId = x.CREATEDBYUSERID,
                    EnterpriseValue = x.ENTERPRISEVALUE,
                    ExitDate = x.EXITDATE,
                    InvestorBuyInValue = x.INVESTORBUYINVALUE,
                    ModifyDate = x.LASTMODDATETIME,
                    ModifyUser = x.LASTMODUSER != null ? x.LASTMODUSER.LOGINID : null,
                    ModifyUserId = x.LASTMODUSERID,
                    Name = x.SCENARIONAME,
                    ScenarioId = x.SCENARIOID,
                    ScenarioType = scenarioType,
                    ScenarioTypeName = scenarioType.GetDescription()
                };
            }).ToList();

            return result;
        }

        [Transaction]
        public OutcomeScenario GetOutcomeScenario(decimal scenarioId, int companyId)
        {
            OutcomeScenario scenario = null;
            var entity = context.EMS_OUTCOME_SCENARIOS.AsNoTracking()
                .Include(x => x.SCENARIO_ADJUSTMENTS)
                .Include(x => x.EMS_OUTCOME_SCENARIO_LINKS)
                .FirstOrDefault(x => x.SCENARIOID == scenarioId && x.COMPANYID == companyId);

            scenario = new OutcomeScenario()
            {
                CompanyId = entity.COMPANYID,
                CreateDate = entity.CREATEDATETIME,
                CreateUser = entity.CREATEDBYUSER?.LOGINID,
                CreateUserId = entity.CREATEDBYUSERID,
                EnterpriseValue = entity.ENTERPRISEVALUE,
                InvestorBuyInValue = entity.INVESTORBUYINVALUE,
                ExitDate = entity.EXITDATE,
                ModifyDate = entity.LASTMODDATETIME,
                ModifyUser = entity.LASTMODUSER?.LOGINID,
                ModifyUserId = entity.LASTMODUSERID,
                Name = entity.SCENARIONAME,
                ScenarioId = entity.SCENARIOID,
                ScenarioType = _analyticsEnumTranslator.TranslateOutcomeScenarioType(entity.SCENARIOTYPE),
                ScenarioAdjustmentList = entity.SCENARIO_ADJUSTMENTS?.Select(a => new ScenarioAdjustment()
                {
                    AdjustmentId = a.ADJUSTMENTID,
                    AdjustmentAmount = a.ADJUSTMENTAMOUNT,
                    AdjustmentName = a.ADJUSTMENTNAME
                }),

                Links = entity.EMS_OUTCOME_SCENARIO_LINKS.Select(x =>
                {
                    decimal? Id = null;
                    string Name = null;
                    decimal? OriginalId = null;
                    ProposedSeriesType seriesType = default;

                    if (x.PROPOSEDSECURITYID != null)
                    {
                        Id = 20 + (int)x.PROPOSEDSECURITYID;
                        Name = x.EMS_PROPOSED_SECURITIES.SECURITYNAME;
                        OriginalId = x.PROPOSEDSECURITYID;
                        seriesType = ProposedSeriesType.Security;
                    }
                    else if (x.EMS_PROPOSED_SEEDCAPITAL != null)
                    {
                        Id = 30 + (int)x.PROPOSEDSEEDCAPITALID;
                        Name = x.EMS_PROPOSED_SEEDCAPITAL.SECURITYNAME;
                        OriginalId = x.PROPOSEDSEEDCAPITALID;
                        seriesType = ProposedSeriesType.SeedCapital;
                    }
                    else if (x.PROPOSEDPLANID != null)
                    {
                        Id = 10 + (int)x.PROPOSEDPLANID;
                        Name = x.EMS_PROPOSED_PLAN.PROPOSEDPLANNAME;
                        OriginalId = x.PROPOSEDPLANID;
                        seriesType = ProposedSeriesType.Plan;
                    }

                    return new ProposedSeries()
                    {
                        Id = Id.ToInt(),
                        Name = Name,
                        OriginalId = OriginalId.ToInt(),
                        ProposedSeriesType = seriesType,
                    };
                }).ToList(),
            };

            return scenario;
        }

        [Transaction]
        public ISaveResult CreateOutcomeScenario(OutcomeScenario scenario, int companyId, int userId)
        {
            CheckCaptableAnalyticsEnabled(userId);
            var validateResult = _outcomeScenarioValidator.Validate(scenario);
            if (!validateResult.IsValid)
            {
                return new SaveResult() { Errors = validateResult.Errors.Select(x => x.ErrorMessage).ToList() };
            }

            var scenarioId = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_OUTCOME_SCENARIO.NEXTVAL FROM DUAL").FirstOrDefault();
            var entity = new EMS_OUTCOME_SCENARIO()
            {
                SCENARIOID = scenarioId,
                SCENARIOTYPE = _analyticsEnumTranslator.TranslateOutcomeScenarioType(scenario.ScenarioType),
                COMPANYID = companyId,
                CREATEDATETIME = DateTime.Now.Date,
                LASTMODDATETIME = DateTime.Now.Date,
                CREATEDBYUSERID = userId,
                LASTMODUSERID = userId,
                SCENARIONAME = scenario.Name,
                SCENARIODESCRIPTION = scenario.Name,
                EXITDATE = scenario.ExitDate,
                ENTERPRISEVALUE = scenario.EnterpriseValue,
                INVESTORBUYINVALUE = scenario.InvestorBuyInValue
            };

            context.EMS_OUTCOME_SCENARIOS.Add(entity);

            CreateScenarioAdjustments(scenario.ScenarioAdjustmentList, scenarioId);
            UpdateScenarioLinks(scenario.Links, entity);

            context.SaveChanges();

            return new SaveResult() { CreatedIds = new List<int>() { (int)scenarioId } };
        }

        [Transaction]
        public ISaveResult UpdateOutcomeScenario(decimal scenarioId, OutcomeScenario newScenario, int companyId, int userId)
        {
            CheckCaptableAnalyticsEnabled(userId);
            var saveResult = new SaveResult();
            var scenario = context.EMS_OUTCOME_SCENARIOS
                .Include(x => x.SCENARIO_ADJUSTMENTS)
                .Include(x => x.EMS_OUTCOME_SCENARIO_LINKS)
                .FirstOrDefault(x => x.SCENARIOID == scenarioId && x.COMPANYID == companyId);

            var validateResult = _outcomeScenarioValidator.Validate(newScenario);
            if (!validateResult.IsValid)
            {
                return new SaveResult() { Errors = validateResult.Errors.Select(x => x.ErrorMessage).ToList() };
            }

            if (scenario == null)
            {
                saveResult.Errors = new List<string>() { $"Outcome Scenario with ID {scenarioId} and Company ID {companyId} not found" };
                return saveResult;
            }

            scenario.SCENARIONAME = newScenario.Name;
            scenario.EXITDATE = newScenario.ExitDate;
            scenario.ENTERPRISEVALUE = newScenario.EnterpriseValue;
            scenario.INVESTORBUYINVALUE = newScenario.InvestorBuyInValue;
            scenario.LASTMODUSERID = userId;
            scenario.LASTMODDATETIME = DateTime.Now.Date;

            MergeScenarioAdjustments(newScenario.ScenarioAdjustmentList, scenario);
            UpdateScenarioLinks(newScenario.Links, scenario);

            saveResult.RecordsChanged = context.SaveChanges();
            return saveResult;
        }

        [Transaction]
        public ISaveResult DeleteOutcomeScenarios(decimal[] scenarioIds, int companyId, int userId)
        {
            CheckCaptableAnalyticsEnabled(userId);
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

                context.EMS_OUTCOME_SCENARIOS.Remove(scenario);
            }

            result.RecordsChanged = context.SaveChanges();

            return result;
        }

        [Transaction]
        public OutcomeScenarioOptions GetOutcomeScenarioOptions(int companyId)
        {
            var plans = context.EMS_PROPOSED_PLANS
                    .Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId)
                    .Select(x => new ProposedSeries()
                    {
                        Id = 10 + (int)x.PROPOSEDPLANID,
                        Name = x.PROPOSEDPLANNAME,
                        OriginalId = (int)x.PROPOSEDPLANID,
                        ProposedSeriesType = ProposedSeriesType.Plan,
                    });

            var securities = context.EMS_PROPOSED_SECURITIES
                    .Where(x => x.COMPANYID == companyId)
                    .Select(x => new ProposedSeries()
                    {
                        Id = 20  +(int)x.SECURITYID,
                        Name = x.SECURITYNAME ?? x.TICKERSYMBOL,
                        OriginalId = (int)x.SECURITYID,
                        ProposedSeriesType = ProposedSeriesType.Security,
                    });

            var seedCapitals = context.EMS_PROPOSED_SEEDCAPITALS
                    .Where(x => x.COMPANYID == companyId)
                    .Select(x => new ProposedSeries()
                    {
                        Id = 30 + (int)x.ID,
                        Name = x.SECURITYNAME,
                        OriginalId = (int)x.ID,
                        ProposedSeriesType = ProposedSeriesType.SeedCapital,
                    });

            var series = plans.Concat(securities).Concat(seedCapitals).ToList();

            return new OutcomeScenarioOptions()
            {
                ProposedSeries = series
            };
        }

        #endregion

        #region Management Carve-Out

        [Transaction]
        public List<ManagementCarveOut> GetManagementCarveOutList(int companyId)
        {
            var entities = context.EMS_CARVE_OUTS
                .Include(x => x.BS__EMS_USER)
                .Include(x => x.EMS_CARVE_OUT_ALLOCATIONS)
                .Where(x => x.COMPANYID == companyId)
                .ToList();

            var models = entities.Select(x => new ManagementCarveOut()
            {
                CarveOutBasis = _analyticsEnumTranslator.TranslateCarveOutBasis(x.CARVEOUTBASIS),
                CarveOutName = x.CARVEOUTNAME,
                CreateDate = x.CREATEDATETIME,
                CreatedBy = x.BS__EMS_USER?.LOGINID,
                Id = x.CARVEOUTID.ToInt(),
                TotalAllocated = x.EMS_CARVE_OUT_ALLOCATIONS.Sum(a => a.PERCENTALLOCATED)
            }).ToList();

            return models;
        }

        [Transaction]
        public ManagementCarveOut GetManagementCarveOut(int managementCarveOutId)
        {
            ManagementCarveOut result = null;
            var entity = context.EMS_CARVE_OUTS
                .Include(x => x.BS__EMS_USER)
                .Include(x => x.EMS_CARVE_OUT_VALUE_DETAIL)
                .FirstOrDefault(x => x.CARVEOUTID == managementCarveOutId);

            if (entity != null)
            {
                result = new ManagementCarveOut()
                {
                    PayoutBasis = _analyticsEnumTranslator.TranslatePayoutBasis(entity.PAYOUTBASIS),
                    CarveOutBasis = _analyticsEnumTranslator.TranslateCarveOutBasis(entity.CARVEOUTBASIS),
                    CarveOutName = entity.CARVEOUTNAME,
                    CreateDate = entity.CREATEDATETIME,
                    CreatedBy = entity.BS__EMS_USER?.LOGINID,
                    Id = entity.CARVEOUTID.ToInt(),
                    RateOrAmount = entity.RATEORAMOUNT,
                    IssueDate = entity.ISSUEDATE,
                    Details = entity.EMS_CARVE_OUT_VALUE_DETAIL.Select(x => new ManagementCarveOutDetail
                    {
                        Id = x.CARVEOUTVALUEDETAILID.ToInt(),
                        EndValue = x.ENDVALUE,
                        StartValue = x.STARTVALUE,
                        Range = x.WITHINVALUERANGE,
                    }).OrderBy(x => x.StartValue).ToList()
                };
            }

            return result;
        }

        [Transaction]
        public ISaveResult CreateManagementCarveOut(ManagementCarveOut model, int companyId, int userId)
        {
            var saveResult = new SaveResult();
            var entity = new EMS_CARVE_OUT();
            var carveOutId = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_CARVE_OUT.NEXTVAL FROM DUAL").FirstOrDefault();

            entity.CARVEOUTID = carveOutId;
            entity.COMPANYID = companyId;
            entity.CARVEOUTNAME = model.CarveOutName;
            entity.CARVEOUTBASIS = _analyticsEnumTranslator.TranslateCarveOutBasis(model.CarveOutBasis);
            entity.PAYOUTBASIS = _analyticsEnumTranslator.TranslatePayoutBasis(model.PayoutBasis);
            entity.CREATEDATETIME = DateTime.Now;
            entity.CREATEDBYUSERID = userId;
            entity.ISSUEDATE = model.IssueDate;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.RATEORAMOUNT = model.RateOrAmount;
            entity.LASTMODUSERID = userId;

            var details = model.Details.Select(x => new EMS_CARVE_OUT_VALUE_DETAIL()
            {
                CARVEOUTVALUEDETAILID = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_CARVE_OUT_VALUE_DETAIL.NEXTVAL FROM DUAL").FirstOrDefault(),
                CARVEOUTID = entity.CARVEOUTID,
                COMPANYID = companyId,
                ENDVALUE = x.EndValue,
                STARTVALUE = x.StartValue,
                WITHINVALUERANGE = x.Range,
            });

            entity.EMS_CARVE_OUT_VALUE_DETAIL.AddRange(details);
            context.EMS_CARVE_OUTS.Add(entity);

            try
            {
                saveResult.RecordsChanged += context.SaveChanges();
                saveResult.CreatedIds.Add(carveOutId.ToInt());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Falied to save Management Carve-Out");
                saveResult.Errors.Add("Error during save operations");
            }

            return saveResult;
        }

        [Transaction]
        public ISaveResult UpdateManagementCarveOut(ManagementCarveOut model, decimal carveOutId, int companyId, int userId)
        {
            var saveResult = new SaveResult();
            var entity = context.EMS_CARVE_OUTS
                .FirstOrDefault(x => x.CARVEOUTID == carveOutId && x.COMPANYID == x.COMPANYID);

            if (entity == null)
            {
                saveResult.AddError($"Cannot find Carve-Out with ID {carveOutId}");
                return saveResult;
            }

            entity.CARVEOUTNAME = model.CarveOutName;
            entity.CARVEOUTBASIS = _analyticsEnumTranslator.TranslateCarveOutBasis(model.CarveOutBasis);
            entity.PAYOUTBASIS = _analyticsEnumTranslator.TranslatePayoutBasis(model.PayoutBasis);
            entity.ISSUEDATE = model.IssueDate;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.RATEORAMOUNT = model.RateOrAmount;
            entity.LASTMODUSERID = userId;

            MergeCarveOutDetails(model.Details, entity);

            context.Entry(entity).State = EntityState.Modified;

            try
            {
                saveResult.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Falied to save Management Carve-Out");
                saveResult.Errors.Add("Error during save operations");
            }

            return saveResult;

        }

        [Transaction]
        public ISaveResult DeleteManagementCarveOut(int managementCarveOutId, int companyId)
        {
            var result = new SaveResult();

            var entity = context.EMS_CARVE_OUTS
                .FirstOrDefault(x => x.CARVEOUTID == managementCarveOutId && x.COMPANYID == companyId);

            if (entity == null)
            {
                result.Errors.Add($"Management Carve-Out not found");
                return result;
            }

            context.EMS_CARVE_OUTS.Remove(entity);
            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Management Carve-Out delete failed");
                result.Errors.Add("Database error during Management Carve-Out delete.");
            }

            return result;
        }
        #endregion

        #region Cerve-Outs Allocation
        [Transaction]
        public bool HasCarveOutManagement(int companyId)
        {
            var hasCarveOut = context.EMS_CARVE_OUTS.Any(x => x.COMPANYID == companyId);
            return hasCarveOut;
        }

        [Transaction]
        public IList<CarveOutAllocation> GetCarveOutAllocationList(int companyId)
        {
            var query = context.EMS_CARVE_OUT_ALLOCATIONS
                .Include(x => x.CARVEOUT)
                .Include(x => x.EQUITYHOLDER)
                .Include(x => x.EQUITYHOLDER.EMS_EQUITYHOLDER_DATA)
                .Include(x => x.CREATEDBYUSER)
                .Where(x => x.COMPANYID == companyId)
                .Select(x => new CarveOutAllocation()
                {
                    Allocation = x.ALLOCATION,
                    AllocationDate = x.ALLOCATIONDATE,
                    AllocationId = x.ALLOCATIONID,
                    AllocationName = x.ALLOCATIONNAME,
                    CarveOutName = x.CARVEOUT != null ? x.CARVEOUT.CARVEOUTNAME : null,
                    CarveOutId = x.CARVEOUTID,
                    Comment = x.COMMENTDESCR,
                    CompanyId = x.COMPANYID,
                    CreateDateTime = x.CREATEDATETIME,
                    CreatedByUser = x.CREATEDBYUSER != null ? x.CREATEDBYUSER.LOGINID : null,
                    CreatedByUserId = x.CREATEDBYUSERID,
                    LastModDateTime = x.LASTMODDATETIME,
                    LastModUser = x.LASTMODUSER != null ? x.LASTMODUSER.LOGINID : null,
                    LastModUserId = x.LASTMODUSERID,
                    EquityHolderName = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID, "H", null, null),
                    EquityHolderId = x.EQUITYHOLDERID,
                    EquityHolderCode = x.EQUITYHOLDER != null ? x.EQUITYHOLDER.EQUITYHOLDERCODE : null,
                    RelationShip = x.EQUITYHOLDER != null
                        ? x.EQUITYHOLDER.EMS_EQUITYHOLDER_DATA
                            .Where(d => d.STATUSCODE == "A")
                            .OrderByDescending(d => d.ASOFDATE)
                            .FirstOrDefault()
                            .RELATIONSHIPTOCOMPANYCODE
                        : null,
                    PercentAllocated = x.PERCENTALLOCATED
                })
                .OrderBy(x => x.CarveOutId)
                .ThenBy(x => x.EquityHolderId);
            var entities = query.ToList();
            entities.ForEach(e =>
            {
                e.RelationShip = _equityHolderEnumTranslator.TranslateEquityHolderRelationship(e.RelationShip).ToString();
            });
            return entities;
        }

        [Transaction]
        public CarveOutAllocation GetCarveOutAllocationById(decimal allocationId, int companyId)
        {
            var entity = context.EMS_CARVE_OUT_ALLOCATIONS
                .Include(x => x.CARVEOUT)
                .Include(x => x.EQUITYHOLDER)
                .Where(x => x.COMPANYID == companyId && x.ALLOCATIONID == allocationId)
                .Select(x => new CarveOutAllocation()
                {
                    Allocation = x.ALLOCATION,
                    AllocationDate = x.ALLOCATIONDATE,
                    AllocationId = x.ALLOCATIONID,
                    AllocationName = x.ALLOCATIONNAME,
                    CarveOutName = x.CARVEOUT != null ? x.CARVEOUT.CARVEOUTNAME : null,
                    CarveOutId = x.CARVEOUTID,
                    Comment = x.COMMENTDESCR,
                    CompanyId = x.COMPANYID,
                    CreateDateTime = x.CREATEDATETIME,
                    CreatedByUser = x.CREATEDBYUSER != null ? x.CREATEDBYUSER.LOGINID : null,
                    CreatedByUserId = x.CREATEDBYUSERID,
                    LastModDateTime = x.LASTMODDATETIME,
                    LastModUser = x.LASTMODUSER != null ? x.LASTMODUSER.LOGINID : null,
                    LastModUserId = x.LASTMODUSERID,
                    EquityHolderName = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID, "H", null, null),
                    EquityHolderId = x.EQUITYHOLDERID,
                    EquityHolderCode = x.EQUITYHOLDER != null ? x.EQUITYHOLDER.EQUITYHOLDERCODE : null,
                    PercentAllocated = x.PERCENTALLOCATED
                })
                .FirstOrDefault();
            return entity;
        }

        [Transaction]
        public IList<ManagementCarveOut> GetCarveOutsForAllocationList(int companyId)
        {
            var models = context.EMS_CARVE_OUTS
                .Where(x => x.COMPANYID == companyId)
                .Select(x => new ManagementCarveOut()
                {
                    CarveOutName = x.CARVEOUTNAME,
                    Id = (int)x.CARVEOUTID
                })
                .ToList();

            return models;
        }

        [Transaction]
        public ISaveResult CreateCarveOutAllocations(IList<CarveOutAllocation> allocations, int companyId, int userId)
        {
            CheckCaptableAnalyticsEnabled(userId);
            var validateResult = ValidateCarveOutAllocations(allocations, companyId);
            if (!validateResult.IsValid)
            {
                return new SaveResult() { Errors = validateResult.Errors.Select(x => x.ErrorMessage).ToList() };
            }

            var carveOutId = allocations.FirstOrDefault().CarveOutId;
            var carveOut = context.EMS_CARVE_OUTS.FirstOrDefault(x => x.CARVEOUTID == carveOutId && x.COMPANYID == companyId);
            if (carveOut == null)
            {
                return new SaveResult() { Errors = new string[] { "Cannot find some Carve-Out for this Allocations" } };
            }

            var entities = new List<EMS_CARVE_OUT_ALLOCATION>(allocations.Count);

            foreach (var allocation in allocations)
            {
                var allocationId = context.Database.SqlQuery<int>("SELECT SEQ_EMS_CARVE_OUT_ALLOCATION.NEXTVAL FROM DUAL").FirstOrDefault();
                var entity = new EMS_CARVE_OUT_ALLOCATION()
                {
                    COMPANYID = companyId,
                    ALLOCATIONID = allocationId,
                    ALLOCATION = 0,
                    ALLOCATIONNAME = $"{carveOut.CARVEOUTNAME} Allocation",
                    ALLOCATIONDATE = allocation.AllocationDate,
                    CARVEOUTID = allocation.CarveOutId,
                    COMMENTDESCR = allocation.Comment,
                    CREATEDATETIME = DateTime.Now,
                    CREATEDBYUSERID = userId,
                    EQUITYHOLDERID = allocation.EquityHolderId,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = userId,
                    PERCENTALLOCATED = allocation.PercentAllocated
                };
                entities.Add(entity);
            }

            context.EMS_CARVE_OUT_ALLOCATIONS.AddRange(entities);

            context.SaveChanges();

            return new SaveResult() { CreatedIds = entities.Select(x => (int)x.ALLOCATIONID).ToList() };
        }

        [Transaction]
        public ISaveResult UpdateCarveOutAllocation(CarveOutAllocation allocation, int companyId, int userId)
        {
            CheckCaptableAnalyticsEnabled(userId);
            var validateResult = ValidateCarveOutAllocation(allocation, companyId);
            if (!validateResult.IsValid)
            {
                return new SaveResult() { Errors = validateResult.Errors.Select(x => x.ErrorMessage).ToList() };
            }

            var carveOutId = allocation.CarveOutId;
            var carveOut = context.EMS_CARVE_OUTS.FirstOrDefault(x => x.CARVEOUTID == carveOutId && x.COMPANYID == companyId);
            if (carveOut == null)
            {
                return new SaveResult() { Errors = new string[] { "Cannot find Carve-Out for this Allocation" } };
            }

            var entity = context.EMS_CARVE_OUT_ALLOCATIONS.FirstOrDefault(x => x.ALLOCATIONID == allocation.AllocationId);

            if (entity == null)
            {
                return new SaveResult() { Errors = new string[] { $"Cannot find Carve-Out Allocation with ID {allocation.AllocationId}" } };
            }
            entity.COMPANYID = companyId;
            entity.ALLOCATION = 0;
            entity.ALLOCATIONNAME = $"{carveOut.CARVEOUTNAME} Allocation";
            entity.ALLOCATIONDATE = allocation.AllocationDate;
            entity.CARVEOUTID = allocation.CarveOutId;
            entity.COMMENTDESCR = allocation.Comment;
            entity.EQUITYHOLDERID = allocation.EquityHolderId;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;
            entity.PERCENTALLOCATED = allocation.PercentAllocated;

            context.Entry(entity).State = EntityState.Modified;

            var recordsChanged = context.SaveChanges();

            return new SaveResult() { RecordsChanged = recordsChanged };
        }

        [Transaction]
        public ValidationResult ValidateCarveOutAllocations(IList<CarveOutAllocation> allocations, int companyId)
        {
            var validateResult = _carveOutAllocationsValidator.Validate(allocations);
            decimal maxPercentAllocated;
            var totalAllocationValid = ValidateCarveOutTotalAllocated(allocations, companyId, out maxPercentAllocated);
            if (!totalAllocationValid)
            {
                validateResult.Errors.Add(new ValidationFailure("TotalAllocated", "Total Allocated cannot be greater then 100%"));
                validateResult.Errors.Add(new ValidationFailure("PercentAllocated", $"Maximum allocations avilable {maxPercentAllocated}%"));
            }
            return validateResult;
        }

        [Transaction]
        public ISaveResult DeleteCarveOutAllocations(decimal[] ids, int companyId, int userId)
        {
            CheckCaptableAnalyticsEnabled(userId);
            var result = new SaveResult();
            for (int i = 0; i < ids.Length; i++)
            {
                var id = ids[i];
                var entity = context.EMS_CARVE_OUT_ALLOCATIONS.FirstOrDefault(x => x.ALLOCATIONID == id && x.COMPANYID == companyId);

                if (entity == null)
                {
                    result.Errors = new List<string>() { $"Carve-Out Allocation with ID {id} and Company ID {companyId} not found" };
                    return result;
                }

                context.Entry(entity).State = EntityState.Deleted;
                context.EMS_CARVE_OUT_ALLOCATIONS.Remove(entity);
            }

            result.RecordsChanged = context.SaveChanges();

            return result;
        }
        #endregion

        #region Waterfall Analysis
        [Transaction]
        public WaterfallAnalysisOptions GetWaterfallAnalysisOptions(int companyId)
        {
            var waterfallAnalysisOptions = new WaterfallAnalysisOptions();
            var securities = new List<KeyValuePair<string, string>>();

            var securityEntities = context.Database.SqlQuery<SecuritySeriesTable>($"select * from v_cc_securityseries where clientid = :companyId", companyId).Select(x => new
            {
                securityID = x.SecuritySeriesID,
                name = x.Name
            });
            foreach (var security in securityEntities)
            {
                securities.Add(new KeyValuePair<string, string>(security.securityID, security.name));
            }
            waterfallAnalysisOptions.Securities = securities;

            var participants = new List<KeyValuePair<int, string>>();
            var participantEntities = context.EMS_EQUITYHOLDERS.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                participantID = x.EQUITYHOLDERID,
                lastname = x.LASTNAME,
                firstname = x.FIRSTNAME
            });
            foreach (var participant in participantEntities)
            {
                participants.Add(new KeyValuePair<int, string>(participant.participantID.ToInt(), participant.lastname + ", " + participant.firstname));
            }
            waterfallAnalysisOptions.Participants = participants;

            var outcomeScenarios = new List<KeyValuePair<int, string>>();
            var outcomeScenarioEntities = context.EMS_OUTCOME_SCENARIOS.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                scenarioId = x.SCENARIOID,
                scenarioDescription = x.SCENARIODESCRIPTION
            });
            foreach (var outcomeScenario in outcomeScenarioEntities)
            {
                outcomeScenarios.Add(new KeyValuePair<int, string>(outcomeScenario.scenarioId.ToInt(), outcomeScenario.scenarioDescription));
            }
            waterfallAnalysisOptions.OutcomeScenarios = outcomeScenarios;
            return waterfallAnalysisOptions;
        }
        #endregion

        #region Methods: Private
        #region outcome scenario
        [Trace]
        private void CheckCaptableAnalyticsEnabled(int userId)
        {
            var user = context.BS__EMS_USERS.FirstOrDefault(x => x.USERID == userId);
            var enabled = user != null && user.ENABLECAPTABLEANALYTICS.ToBoolean();

            if (!enabled)
            {
                throw new Exception("Cap Table Analytics not enabled for this User");
            }
        }
        [Trace]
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

        [Trace]
        private void UpdateScenarioLinks(IEnumerable<ProposedSeries> outcomeScenarioLinks, EMS_OUTCOME_SCENARIO scenario)
        {
            var links = outcomeScenarioLinks.Select(x => new EMS_OUTCOME_SCENARIO_LINK()
            {
                SCENARIOID = scenario.SCENARIOID,
                PROPOSEDPLANID = x.ProposedSeriesType == ProposedSeriesType.Plan ? x.OriginalId : (decimal?)null,
                PROPOSEDSECURITYID = x.ProposedSeriesType == ProposedSeriesType.Security ? x.OriginalId : (decimal?)null,
                PROPOSEDSEEDCAPITALID = x.ProposedSeriesType == ProposedSeriesType.SeedCapital ? x.OriginalId : (decimal?)null,
            });

            var existingLinks = context.EMS_OUTCOME_SCENARIO_LINKS.Where(x => x.SCENARIOID == scenario.SCENARIOID);

            context.EMS_OUTCOME_SCENARIO_LINKS.RemoveRange(existingLinks);
            context.EMS_OUTCOME_SCENARIO_LINKS.AddRange(links);
        }

        [Trace]
        private void RemoveScenarioAdjustments(IEnumerable<decimal> idsToRemove, EMS_OUTCOME_SCENARIO scenario)
        {
            var ids = idsToRemove.ToArray();
            for (int i = 0; i < ids.Length; i++)
            {
                var id = ids[i];
                var itemToRemove = scenario.SCENARIO_ADJUSTMENTS.First(x => x.ADJUSTMENTID == id);
                context.EMS_SCENARIO_ADJUSTMENTS.Remove(itemToRemove);
            }
        }
        [Trace]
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
        [Trace]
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

        #region carve-outs allocation
        [Trace]
        private bool ValidateCarveOutTotalAllocated(IList<CarveOutAllocation> allocationList, int companyId, out decimal maxPercentAllocated)
        {
            var carveOutAllocation = allocationList.FirstOrDefault();
            var carveOutId = carveOutAllocation?.CarveOutId;
            var allocationIds = allocationList.Select(x => x.AllocationId);

            var allocatedQry = context.EMS_CARVE_OUT_ALLOCATIONS
                .Where(x => x.CARVEOUTID == carveOutId && x.COMPANYID == companyId && !allocationIds.Contains(x.ALLOCATIONID))
                .Select(x => x.PERCENTALLOCATED);
            var allocated = allocatedQry.ToList();
            var totalAllocated = allocated.Sum();
            var totalAllocating = allocationList.Sum(x => x.PercentAllocated);
            var total = totalAllocated + totalAllocating;
            var alocationAvailable = MaxAllowedCarvOutAllocations - totalAllocated;

            maxPercentAllocated = alocationAvailable > 0 ? alocationAvailable : 0;

            return total <= MaxAllowedCarvOutAllocations;
        }
        [Trace]
        private ValidationResult ValidateCarveOutAllocation(CarveOutAllocation allocation, int companyId)
        {
            var allocations = new CarveOutAllocation[] { allocation };
            var validateResult = _carveOutAllocationsValidator.Validate(allocations);
            decimal maxPercentAllocated;
            var totalAllocationValid = ValidateCarveOutTotalAllocated(allocations, companyId, out maxPercentAllocated);
            if (!totalAllocationValid)
            {
                validateResult.Errors.Add(new ValidationFailure("TotalAllocated", "Total Allocated cannot be greater then 100%"));
                validateResult.Errors.Add(new ValidationFailure("PercentAllocated", $"Maximum allocations avilable {maxPercentAllocated}%"));
            }
            return validateResult;
        }
        #endregion

        #region carve-outs
        [Trace]
        private void MergeCarveOutDetails(IEnumerable<ManagementCarveOutDetail> details, EMS_CARVE_OUT carveOut)
        {
            var idsToRemove = carveOut.EMS_CARVE_OUT_VALUE_DETAIL
                .Where(i => !details.Any(x => x.Id == i.CARVEOUTVALUEDETAILID))
                .Select(x => x.CARVEOUTVALUEDETAILID);
            RemoveManagementCarveOutDetails(idsToRemove, carveOut);

            var existingIds = carveOut.EMS_CARVE_OUT_VALUE_DETAIL
                .Where(i => details.Any(x => x.Id == i.CARVEOUTVALUEDETAILID))
                .Select(x => x.CARVEOUTVALUEDETAILID);
            UpdateManagementCarveOutDetails(existingIds, details, carveOut);

            var newItems = details.Where(i => !carveOut.EMS_CARVE_OUT_VALUE_DETAIL.Any(x => x.CARVEOUTVALUEDETAILID == i.Id));
            CreateManagementCarveOutDetails(newItems, carveOut);
        }
        [Trace]
        private void CreateManagementCarveOutDetails(IEnumerable<ManagementCarveOutDetail> details, EMS_CARVE_OUT carveOut)
        {
            var entities = details.Select(x => new EMS_CARVE_OUT_VALUE_DETAIL()
            {
                CARVEOUTVALUEDETAILID = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_CARVE_OUT_VALUE_DETAIL.NEXTVAL FROM DUAL").FirstOrDefault(),
                CARVEOUTID = carveOut.CARVEOUTID,
                COMPANYID = carveOut.COMPANYID,
                ENDVALUE = x.EndValue,
                STARTVALUE = x.StartValue,
                WITHINVALUERANGE = x.Range,
            });

            context.EMS_CARVE_OUT_VALUE_DETAILS.AddRange(entities);
        }
        [Trace]
        private void RemoveManagementCarveOutDetails(IEnumerable<decimal> idsToRemove, EMS_CARVE_OUT carveOut)
        {
            var ids = idsToRemove.ToArray();
            for (int i = 0; i < ids.Length; i++)
            {
                var id = ids[i];
                var itemToRemove = carveOut.EMS_CARVE_OUT_VALUE_DETAIL.First(x => x.CARVEOUTVALUEDETAILID == id);
                context.Entry(itemToRemove).State = EntityState.Deleted;
                context.EMS_CARVE_OUT_VALUE_DETAILS.Remove(itemToRemove);
            }
        }
        [Trace]
        private void UpdateManagementCarveOutDetails(IEnumerable<decimal> existingIds, IEnumerable<ManagementCarveOutDetail> details, EMS_CARVE_OUT carveOut)
        {
            foreach (var id in existingIds)
            {
                var newDetail = details.First(x => x.Id == id);
                var detail = carveOut.EMS_CARVE_OUT_VALUE_DETAIL.First(x => x.CARVEOUTVALUEDETAILID == id);

                detail.ENDVALUE = newDetail.EndValue;
                detail.STARTVALUE = newDetail.StartValue;
                detail.WITHINVALUERANGE = newDetail.Range;

                context.Entry(detail).State = EntityState.Modified;
            }
        }
        #endregion
        #endregion
    }
}
