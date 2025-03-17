using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;
using Oracle.ManagedDataAccess.Client;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;

namespace EM.Entities.Repositories.Validation
{
    public class AwardValidationRepository : BaseRepository, IAwardValidationRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<AwardValidationRepository>();
        private readonly ISecuritiesRepository _securitiesRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IEquityHolderRepository _equityHolderRepository;
        private readonly IAwardRepository _awardRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IFeatureRepository _featureRepository;

        private EquityHolder _equityHolder;
        private List<PerformanceCycleSegment> _performanceCycleSegment;

        public AwardValidationRepository(IOracleContext dbContext, ISecuritiesRepository securitiesRepository, ICompanyRepository companyRepository, IEquityHolderRepository equityHolderRepository, IAwardRepository awardRepository, IPlanRepository planRepository, IFeatureRepository featureRepository) : base(dbContext)
        {
            _securitiesRepository = securitiesRepository;
            _companyRepository = companyRepository;
            _equityHolderRepository = equityHolderRepository;
            _awardRepository = awardRepository;
            _planRepository = planRepository;
            _featureRepository = featureRepository;
        }

        [Trace]
        public decimal GetReserveShares(int planId, DateTime grantDate)
        {
            var reserveShares = context.Database.SqlQuery<decimal>("SELECT F_BS__EMS_GET_RESERVE_SHARES(:planId,:grantDate) RESSHR FROM DUAL", planId, grantDate).FirstOrDefault();
            return reserveShares;
        }

        [Trace]
        public bool IsDuplicateScheduleName(string name, int companyId)
        {
            return context.EMS_PERF_SCHEDULES.FirstOrDefault(x => x.COMPANYID == companyId && x.SCHEDULENAME == name.Trim()) == null;
        }

        [Trace]
        public bool HasMarketPrice(int planId, DateTime marketDate)
        {
            var price = _securitiesRepository.GetMarketPrice(marketDate, planId, "OGRANTPRICE");
            return price > 0;
        }

        [Trace]
        public bool IsPublicCompany(int companyId)
        {
            return _companyRepository.IsPublicCompany(companyId);
        }

        [Trace]
        public int VerifyScheduleEndDates(AwardType awardType, PerformanceAwardType performanceAwardType, int performanceScheduleId, int vestingTemplateId)
        {
            var parameters = new[]
            {
                new OracleParameter("InPerfscheduleid", OracleDbType.Int32).Value = performanceScheduleId,
                new OracleParameter("InVestingtemplateid", OracleDbType.Int32).Value = vestingTemplateId,
            };

            if (awardType.IsMultiplierModel(performanceAwardType))
            {
                return 1;
            }

            var verificationCode = context.Database.SqlQuery<decimal>("select PKG_EMS_RS_AWARD.VerifyScheduleEndDates(:InPerfscheduleid, :InVestingtemplateid) from dual ", parameters).FirstOrDefault();
            // 0 = The length of the performance schedule exceeds the length of the vesting schedule.
            // 1 = everything is great
            // 2 = Performance Schedule segments are not found in the system. Please choose a different Performance Schedule.
            // 3 = Vest Schedule segments are not found in the system. Please choose a different Vest Schedule.
            return verificationCode.ToInt();
        }

        /// <summary>
        /// Multiple validations use the same equityholder. Instead of loading from the DB each time, we can load once and persist in memory for the object validation.
        /// This behavior is unique to this validation repository.
        /// </summary>
        [Trace]
        public void LoadEquityHolder(int equityHolderId, int companyId, DateTime grantDate)
        {
            if (_equityHolder == null)
            {
                _equityHolder = _equityHolderRepository.FindById(equityHolderId, companyId, grantDate);
            }
            else if (_equityHolder.Id != equityHolderId)
            {
                _equityHolder = _equityHolderRepository.FindById(equityHolderId, companyId, grantDate);
            }
        }

        [Trace]
        public bool IsEmployee()
        {
            if (_equityHolder == null) throw new InvalidOperationException("Must load equityholder first");
            return _equityHolder.EquityHolderCompanyInfo.Relationship == EquityHolderRelationship.Employee;
        }

        [Trace]
        public bool ValidateHireDate(DateTime grantDate)
        {
            if (_equityHolder == null) throw new InvalidOperationException("Must load equityholder first");
            if (grantDate < _equityHolder.EquityHolderCompanyInfo.HireDate || _equityHolder.EquityHolderCompanyInfo.HireDate == null) return false;
            return true;
        }

        [Trace]
        public bool ValidateTermDate(DateTime grantDate)
        {
            if (_equityHolder == null) throw new InvalidOperationException("Must load equityholder first");
            if (grantDate > _equityHolder.EquityHolderCompanyInfo.TerminationDate) return false;
            return true;
        }

        [Trace]
        public ISaveResult Validate422ISOForNewISO(int companyId, int userId, IStockOption model)
        {
            var saveResult = new SaveResult();
            // making sure these 3 are valid before doing the validation
            var equityHolder = _equityHolderRepository.FindById(model.EquityHolder.Id, companyId, model.GrantDate);
            if (equityHolder.EquityHolderCompanyInfo.Relationship == EquityHolderRelationship.NonEmployee)
            {
                saveResult.Errors.Add("ISO cannot be granted to a non-employee");
                saveResult.CreatedIds.Add(model.EquityHolder.Id);
                return saveResult;
            }
            if (model.GrantDate < equityHolder.EquityHolderCompanyInfo.HireDate)
            {
                saveResult.Errors.Add("Grant date cannot be before hire date");
                saveResult.CreatedIds.Add(model.EquityHolder.Id);
                return saveResult;
            }
            if (model.GrantDate > equityHolder.EquityHolderCompanyInfo.TerminationDate)
            {
                saveResult.Errors.Add("Grant date cannot be after termination date");
                saveResult.CreatedIds.Add(model.EquityHolder.Id);
                return saveResult;
            }

            // get the next grant number
            model.AwardNumber = _awardRepository.GetNextGrantNumber(model.PlanId, model.AwardType, userId, companyId);

            // load the default termination overrides from the plan for a new grant
            var terms = _planRepository.GetPlanTerminationConfigurations(model.PlanId, companyId);
            model.PlanProvisionOverride.TerminationOverrides =
                terms.Where(x => x.AwardType == model.AwardType)
                    .Select(x => x.TerminationConfigurations)
                    .FirstOrDefault() ?? new List<TerminationConfiguration>();

            // load the default early exercise and exercise approval from the plan
            var provs = _planRepository.GetPlanProvisions(model.PlanId, companyId);
            var prov = provs.FirstOrDefault(x => x.AwardType == model.AwardType);
            if (prov != null)
            {
                model.PlanProvisionOverride.AllowEarlyExercise = prov.AllowEarlyExercise;
                model.PlanProvisionOverride.RequireExerciseApproval = prov.RequireExerciseApproval;
            }

            // create temp grant
            var result = _awardRepository.CreateStockOption(companyId, userId, model);
            if (result.Successful)
            {
                using (var trans = context.Database.BeginTransaction())
                {

                    var newGrantId = result.CreatedIds.First();

                    // create vesting scheudles
                    _awardRepository.CreateVestingSchedules(newGrantId, userId, "GRT");

                    var invalid422dISO = Validate422dISO(newGrantId);
                    var invalid422bISO = model.GrantPrice < model.MarketPriceAtAward;
                    if (invalid422dISO && invalid422bISO)
                    {
                        saveResult.Errors.Add("Some or all shares must be converted to NQSOs per IRS rule 422(d).  " +
                                              "Grant price cannot be less than Fair Market Value per IRS rule 422(b).");
                    }
                    else if (invalid422dISO)
                    {
                        saveResult.Errors.Add("Some or all shares must be converted to NQSOs per IRS rule 422(d).");
                        saveResult.CreatedIds.Add(model.EquityHolder.Id);
                    }
                    // 422b ISO validation
                    else if (invalid422bISO)
                    {
                        saveResult.Errors.Add("Grant price cannot be less than Fair Market Value per IRS rule 422(b).");
                    }

                    // get the new grant plan id and option type code
                    var entities = (from p in context.BS__EMS_STOCK_OPTION_PLANS
                                    from g in context.BS__EMS_OPTION_GRANTS
                                    where
                                        g.GRANTID == newGrantId && g.COMPANYID == companyId &&
                                        g.STOCKOPTIONPLANID == p.STOCKOPTIONPLANID
                                    select new
                                    {
                                        StockOptionPlanId = p.STOCKOPTIONPLANID,
                                        OptionTypeCode = p.NEXTGRANTNBRLOCATION == "P" ? "Plan" : g.OPTIONTYPECODE,
                                        VestingScheduleId = g.VESTINGSCHEDULEID,
                                        VestingStartDate = g.VESTINGSTARTDATE

                                    }).ToList();
                    //Deduct one from grantnumber automatically incremented by create temp grant
                    foreach (var entity in entities)
                    {
                        var nextGrantNumEntity =
                            context.BS__EMS_OPTION_GRANT_NEXT_NUMS.FirstOrDefault(
                                x =>
                                    x.OPTIONTYPECODE.Trim() == entity.OptionTypeCode &&
                                    x.STOCKOPTIONPLANID == entity.StockOptionPlanId);
                        // must reload context since SP updates the nextnum context is no longer valid after the initial load from db
                        context.Entry(nextGrantNumEntity).Reload();
                        if (nextGrantNumEntity != null)
                        {
                            nextGrantNumEntity.LASTMODDATETIME = DateTime.Now;
                            nextGrantNumEntity.LASTMODUSERID = userId;
                            var nextNum = nextGrantNumEntity.NEXTNUMBER - 1;
                            nextGrantNumEntity.NEXTNUMBER = Math.Max(1, nextNum);
                        }

                        //delete vesting schedule
                        var schedule =
                            context.BS__EMS_VESTING_SCHEDULES.FirstOrDefault(
                                a => a.VESTINGSCHEDULEID == entity.VestingScheduleId && a.ASOFDATE == entity.VestingStartDate && a.COMPANYID == companyId);

                        if (schedule != null)
                        {
                            var segments = schedule.BS__EMS_VESTING_SCHED_SEGMENT.ToList();
                            context.BS__EMS_VESTING_SCHED_SEGMENTS.RemoveRange(segments);
                            context.BS__EMS_VESTING_SCHEDULES.Remove(schedule);
                        }
                    }

                    // delete temp grant
                    var existingEntity =
                    context.BS__EMS_OPTION_GRANTS.FirstOrDefault(
                        x => x.GRANTID == newGrantId && x.COMPANYID == companyId);
                    if (existingEntity != null) context.BS__EMS_OPTION_GRANTS.Remove(existingEntity);


                    try
                    {
                        context.SaveChanges();
                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Error creating ISO");
                        trans.Rollback();
                        saveResult.Errors.Add("Error creating ISO");
                    }

                    return saveResult;
                }

            }
            return saveResult;
        }

        [Trace]
        public bool Validate422dISO(int grantId)
        {

            var adjShares = context.Database.SqlQuery<decimal?>("select F_BS__EMS_422_SHARE_ADJUSTMENT(:grantid) as shareadjustment from dual", grantId).FirstOrDefault();
            return adjShares > 0;
        }

        [Trace]
        public int ValidateNewVestingSchedule(int awardId, DateTime asOf)
        {
            var p1 = new OracleParameter("RSAWARDID", awardId);
            var p2 = new OracleParameter("ASOFDATE", asOf);
            var parameters = new object[] { p1, p2 };

            var errorCode =
                context.Database.SqlQuery<int?>(
                        "select pkg_ems_rs_award.AllowRSModifyVestSchedule(:RSAWARDID, :ASOFDATE) from dual", parameters)
                    .FirstOrDefault();

            return errorCode ?? 0;
        }

        /// <summary>
        /// check to see if the vesting schedule name is duplicate or not
        /// </summary>
        /// <param name="id"></param>
        /// <param name="scheduleName"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public bool IsDuplicateVestingTemplateName(int id, string scheduleName, int companyId)
        {
            var entity =
                context.BS__EMS_VESTING_TEMPLATES.FirstOrDefault(
                    x =>
                        x.COMPANYID == companyId && x.VESTINGTEMPLATENAME.Equals(scheduleName.Trim()) &&
                        ((id > 0 && x.VESTINGTEMPLATEID != id) || id == 0));

            return entity == null;
        }

        [Trace]
        public bool IsDuplicateGrantNumber(BaseAward baseAward)
        {

            if (string.IsNullOrEmpty(baseAward.AwardNumber)) return false;
            return context.EMS_RS_AWARDS.Where(x => x.STOCKOPTIONPLANID == baseAward.PlanId && x.RSAWARDID != baseAward.Id).Select(x => x.AWARDNUMBER)
                                       .Union(context.BS__EMS_OPTION_GRANTS.Where(x => x.STOCKOPTIONPLANID == baseAward.PlanId && x.GRANTID != baseAward.Id).Select(x => x.GRANTNUMBER))
                                       .Any(x => x == baseAward.AwardNumber);
        }

        [Trace]
        public bool ValidateIfOriginalGrantCancelled(int awardId, string awardType)
        {
            var modificationLinks = _awardRepository.GetModificationLinks(awardId, awardType);
            var regrantValue = modificationLinks["RegrantAwardNumber"];

            //if p4 has something (or not null), this grant has been cancelled.
            return regrantValue != "null";
        }

        [Trace]
        public bool ValidateNewOptionExpirationDate(DateTime newExpirationDate, DateTime grantDate)
        {
            return newExpirationDate > grantDate;
        }

        [Trace]
        public bool ValidateEnablePiu(int planId)
        {
            return context.BS__EMS_STOCK_OPTION_PLANS.Any(x => x.STOCKOPTIONPLANID == planId && x.ENABLEPIU.Equals("Y"));
        }

        [Trace]
        public bool IsCompanyCurrency(int companyId, string isoCurrencySymbol)
        {
            return _companyRepository.IsCompanyCurrency(companyId, isoCurrencySymbol);
        }

        [Trace]
        public bool IsMulticurrencyEnabled(int companyId)
        {
            return _companyRepository.IsMulticurrencyEnabled(companyId);
        }

        [Trace]
        public bool HasSecurityCurrency(int companyId, int planId)
        {
            return context.BS__EMS_STOCK_OPTION_PLANS
                .Where(x => x.STOCKOPTIONPLANID == planId && x.BS__EMS_SECURITIES.COMPANYID == companyId)
                .Any(x => x.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY != null);
        }


        [Trace]
        public List<PerformanceCycleSegment> GetOriginalPerformanceCycles(int awardId, AwardType awardType)
        {
            if (_performanceCycleSegment == null)
            {
                _performanceCycleSegment = _awardRepository.GetPerformanceCycleSegments(awardId, false, awardType);
            }
            return _performanceCycleSegment;
        }

        [Trace]
        public IsFeatureEnabledResult IsFeatureEnabled(FeatureCode featureCode, decimal companyId)
        {
            return _featureRepository.IsFeatureEnabled(featureCode, companyId);
        }

        [Trace]
        public bool IsChildGrant(int awardId, decimal companyId)
        {
            return _awardRepository.IsChildGrant(awardId, companyId);
        }

        public TransferData GetTransferDataOfChild(int awardId, decimal companyId)
        {
            return _awardRepository.GetTransferDataOfChild(awardId, companyId);
        }
    }
}

