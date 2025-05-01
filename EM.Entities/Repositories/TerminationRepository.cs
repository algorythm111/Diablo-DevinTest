using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Termination;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Enums;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Entities.Termination;
using LinqKit;
using Serilog;

namespace EM.Entities.Repositories
{
    public class TerminationRepository : BaseRepository, ITerminationRepository
    {
        private readonly ILookupDal _lookupDal;
        private readonly AwardEnumTranslator _awardEnumTranslator = new AwardEnumTranslator();

        public TerminationRepository(IOracleContext dbContext, ILookupDal lookupDal) : base(dbContext)
        {
            _lookupDal = lookupDal;
        }

        [Trace]
        public async Task<TerminationRuleOptions> GetTerminationRuleOptionsAsync(int companyId, CancellationToken ct = default)
        {
            // Define all queries without executing them
            var plansQuery = context.BS__EMS_STOCK_OPTION_PLANS
                .Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId)
                .OrderBy(x => x.SEQUENCENUM)
                .Select(x => new LookupValueDomain()
                {
                    Id = (int)x.STOCKOPTIONPLANID,
                    Value = x.STOCKOPTIONPLANNAME,
                });

            var lookupValSelector = _lookupDal.GetLookupValueSelector();
            var termReasonsQuery = context.BS__LOOKUP_VALUES.AsExpandable()
                .Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.TerminationReason)
                .OrderBy(x => x.VALUE.ToUpper())
                .Select(x => lookupValSelector.Invoke(x));

            var userCodesQuery = GetParticipantsAttributeQuery(companyId); // returns IQueryable
            var grantCodesQuery = GetGrantAttributeQuery(companyId);       // returns IQueryable

            var countriesQuery = context.BS__LOOKUP_VALUES.AsExpandable()
                .Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.Country)
                .OrderBy(x => x.VALUE.ToUpper())
                .Select(x => lookupValSelector.Invoke(x));

            // Execute all queries in parallel to minimize time
            var plansTask = plansQuery.ToListAsync(ct);
            var termReasonsTask = termReasonsQuery.ToListAsync(ct);
            var userCodesTask = userCodesQuery.ToListAsync(ct);
            var grantCodesTask = grantCodesQuery.ToListAsync(ct);
            var countriesTask = countriesQuery.ToListAsync(ct);

            await Task.WhenAll(plansTask, termReasonsTask, userCodesTask, grantCodesTask, countriesTask);

            return new TerminationRuleOptions()
            {
                Plans = plansTask.Result,
                TerminationReasons = termReasonsTask.Result,
                UserCodes = userCodesTask.Result,
                GrantCodes = grantCodesTask.Result,
                Countries = countriesTask.Result,
            };
        }

        [Trace]
        public async Task<List<TerminationRule>> GetTerminationRulesListAsync(int companyId, CancellationToken ct = default)
        {
            return await QueryTerminationRules(companyId).ToListAsync(ct);
        }

        [Trace]
        public async Task<TerminationRule> GetTerminationRuleAsync(int companyId, int terminationRuleId, CancellationToken ct = default)
        {
            var rule = await QueryTerminationRules(companyId, terminationRuleId).FirstOrDefaultAsync(ct);

            if (rule != null)
            {
                rule.Action.ProrationSettings = await GetProrationSettingsAsync(companyId, terminationRuleId, ct);

                // Load proration settings for qualifications
                var qualificationProrations = await context.EMS_TERM_RULE_PRORATION
                    .AsNoTracking()
                    .Include(x => x.EMS_TERM_RULE_PRORATION_LINEAR)
                    .Where(x => x.QUALIFICATIONID != null)
                    .ToListAsync(ct);

                var prorationMap = qualificationProrations.ToDictionary(x => x.QUALIFICATIONID.Value);

                foreach (var q in rule.Qualifications)
                {
                    if (prorationMap.TryGetValue(q.Id, out var prorationEntity))
                    {
                        q.Action.ProrationSettings = MapProrationSettingsFromEntity(prorationEntity);
                    }
                }
            }

            return rule;
        }

        [Trace]
        public async Task<ISaveResult> HandleQualificationDeletionAsync(int terminationRuleId, int qualificationId, int companyId, CancellationToken ct = default)
        {
            // Delete qualification and check if rule was deleted
            var (recordsChanged, isRuleDeleted) = await DeleteQualificationAsync(
                terminationRuleId, companyId, qualificationId, ct
            );

            // Only reorder if the termination rule still exists
            if (!isRuleDeleted)
            {
                await ReorderQualificationsAsync(terminationRuleId, companyId, ct);
            }
            return new SaveResult(recordsChanged);

        }


        [Trace]
        public async Task<ISaveResult> DeleteTerminationRuleAsync(int terminationRuleId, int companyId, CancellationToken ct = default)
        {
            var query = context.EMS_TERM_RULE.Where(x => x.TERMRULEID == terminationRuleId && x.COMPANYID == companyId);
            var recordsChanged = await query.DeleteFromQueryAsync(ct);

            return new SaveResult(recordsChanged);
        }

        [Trace]
        public async Task<ISaveResult> SaveTerminationRuleAsync(TerminationRule model, int companyId, int userId, CancellationToken ct = default)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            using (var tr = context.BeginTransaction())
            {
                var dupeQuery = context.EMS_TERM_RULE.Where(x => x.COMPANYID == companyId && x.TERMRULEID != model.Id);

                // Validate duplicate award types, plans, and termination reason.
                var awardTypeCodes = model.AwardTypes.Select(x => _awardEnumTranslator.TranslateAwardType(x)).ToList();
                var planIds = model.Plans.Select(x => Convert.ToDecimal(x.Id)).ToList();
                var termReasonId = model.TerminationReason.Id;
                if (await dupeQuery.AnyAsync(
                    x => x.AwardTypes.Any(y => awardTypeCodes.Contains(y.AWARDTYPECODE))
                      && x.Plans.Any(y => planIds.Contains(y.STOCKOPTIONPLANID))
                      && x.TERMREASONLOOKUPID == termReasonId, ct))
                {
                    return ResultErrorFactory.GetErrorResult("Termination rule with the same award type, plan, and termination reason already exists.");
                }

                if (!await context.BS__LOOKUP_VALUES.AnyAsync(
                        x => x.COMPANYID == companyId
                          && x.LOOKUPID == termReasonId
                          && x.LOOKUPCATEGORYID == (int)LookupCategory.TerminationReason, ct))
                {
                    return ResultErrorFactory.GetErrorResult("The termination reason you selected is invalid.");
                }

                EMS_TERM_RULE entity;
                if (model.Id > 0)
                {
                    entity = await context.EMS_TERM_RULE.FirstOrDefaultAsync(
                        x => x.TERMRULEID == model.Id && x.COMPANYID == companyId, ct);

                    if (entity == null)
                    {
                        return ResultErrorFactory.GetErrorResult("Unable to find an entity to update.");
                    }
                }
                else
                {
                    entity = new EMS_TERM_RULE()
                    {
                        COMPANYID = companyId,
                        EMS_TERM_RULE_ACTION = new EMS_TERM_RULE_ACTION(),
                    };
                    context.EMS_TERM_RULE.Add(entity);
                }

                entity.TERMREASONLOOKUPID = termReasonId;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.EMS_TERM_RULE_ACTION.TERMINATIONACTION = model.Action.TerminationAction;
                entity.EMS_TERM_RULE_ACTION.GRACEPERIOD = model.Action.GracePeriod;
                entity.EMS_TERM_RULE_ACTION.GRACEPERIODUNIT = CommonEnumTranslator.MapCommonDateType(model.Action.GracePeriodUnit);
                entity.EMS_TERM_RULE_ACTION.OPTIONEXPIRATION = model.Action.OptionExpiration;
                entity.EMS_TERM_RULE_ACTION.OPTIONEXPIRATIONUNIT = CommonEnumTranslator.MapCommonDateType(model.Action.OptionExpirationUnit);

                // Update many-to-many relationships
                UpdateQualifications(entity, model);

                UpdateAwardTypes(entity, model);
                if (entity.AwardTypes.Count == 0)
                {
                    return ResultErrorFactory.GetErrorResult("Termination rule must be associated with an award type.");
                }

                await UpdatePlans(entity, model, ct);
                if (entity.Plans.Count == 0)
                {
                    return ResultErrorFactory.GetErrorResult("Termination rule must be associated with a plan.");
                }

                var recordsChanged = await context.SaveChangesAsync(ct);

                try
                {
                    await UpdateQualificationProrationSettingsAsync(entity, model, userId, ct);

                    if (model.Action.ProrationSettings != null)
                    {
                        await UpdateProrationSettingsAsync(model.Action.ProrationSettings, entity.TERMRULEID, userId, ct);
                    }

                    recordsChanged += await context.SaveChangesAsync(ct);
                    tr.Commit();

                    return new SaveResult(recordsChanged, (int)entity.TERMRULEID);
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    Log.Error(ex, "Failed to save proration settings: {ExceptionMessage}", ex.Message);
                    return ResultErrorFactory.GetErrorResult("Database error while saving proration settings.");
                }
            }
        }

        [Trace]
        private void UpdateQualifications(EMS_TERM_RULE entity, TerminationRule model)
        {
            var existing = entity.Qualifications.ToList();

            // Delete the ones not present
            foreach (var q in existing)
            {
                if (!model.Qualifications.Any(mq => mq.Id == q.QUALIFICATIONID))
                {
                    context.Entry(q).State = EntityState.Deleted;
                }
            }

            // Update existing or add new ones
            for (int i = 0; i < model.Qualifications.Count; i++)
            {
                var mq = model.Qualifications[i];
                var existingQ = existing.FirstOrDefault(eq => eq.QUALIFICATIONID == mq.Id);

                if (existingQ != null)
                {
                    existingQ.SORTORDER = i;
                    existingQ.EXPRESSION = mq.Expression;
                    existingQ.EMS_TERM_RULE_ACTION.TERMINATIONACTION = mq.Action.TerminationAction?.Substring(0, 1).ToUpper();
                    existingQ.EMS_TERM_RULE_ACTION.GRACEPERIOD = mq.Action.GracePeriod;
                    existingQ.EMS_TERM_RULE_ACTION.GRACEPERIODUNIT = CommonEnumTranslator.MapCommonDateType(mq.Action.GracePeriodUnit);
                    existingQ.EMS_TERM_RULE_ACTION.OPTIONEXPIRATION = mq.Action.OptionExpiration;
                    existingQ.EMS_TERM_RULE_ACTION.OPTIONEXPIRATIONUNIT = CommonEnumTranslator.MapCommonDateType(mq.Action.OptionExpirationUnit);
                }
                else
                {
                    var newQ = new EMS_TERM_RULE_QLF
                    {
                        EMS_TERM_RULE = entity,
                        SORTORDER = i,
                        EXPRESSION = mq.Expression,
                        EMS_TERM_RULE_ACTION = new EMS_TERM_RULE_ACTION()
                        {
                            TERMINATIONACTION = mq.Action.TerminationAction?.Substring(0, 1).ToUpper(),
                            GRACEPERIOD = mq.Action.GracePeriod,
                            GRACEPERIODUNIT = CommonEnumTranslator.MapCommonDateType(mq.Action.GracePeriodUnit),
                            OPTIONEXPIRATION = mq.Action.OptionExpiration,
                            OPTIONEXPIRATIONUNIT = CommonEnumTranslator.MapCommonDateType(mq.Action.OptionExpirationUnit),
                        }
                    };
                    entity.Qualifications.Add(newQ);
                }
            }
        }

        private async Task UpdateQualificationProrationSettingsAsync(
            EMS_TERM_RULE entity,
            TerminationRule model,
            int userId,
            CancellationToken ct)
        {
            var qualificationMap = entity.Qualifications
                .OrderBy(q => q.SORTORDER)
                .ToList();

            for (int i = 0; i < qualificationMap.Count; i++)
            {
                var qModel = model.Qualifications[i];
                var qEntity = qualificationMap[i];

                if (qModel.Action.ProrationSettings != null)
                {
                    qModel.Action.ProrationSettings.QualificationId = qEntity.QUALIFICATIONID;

                    await UpdateProrationSettingsAsync(qModel.Action.ProrationSettings, entity.TERMRULEID, userId, ct);
                }
            }
        }

        [Trace]
        private void UpdateAwardTypes(EMS_TERM_RULE entity, TerminationRule model)
        {
            var awardTypeCodes = model.AwardTypes.Select(x => _awardEnumTranslator.TranslateAwardType(x)).ToList();

            // delete removed award types
            foreach (var awardType in entity.AwardTypes.ToList())
            {
                if (!awardTypeCodes.Contains(awardType.AWARDTYPECODE))
                {
                    context.Entry(awardType).State = EntityState.Deleted;
                }
            }

            // add new award types
            foreach (string code in awardTypeCodes)
            {
                if (!entity.AwardTypes.Any(x => x.AWARDTYPECODE == code))
                {
                    entity.AwardTypes.Add(new EMS_TERM_RULE_AWARDTYPE()
                    {
                        EMS_TERM_RULE = entity,
                        AWARDTYPECODE = code,
                    });
                }
            }
        }

        [Trace]
        private async Task UpdatePlans(EMS_TERM_RULE entity, TerminationRule model, CancellationToken ct)
        {
            // Filter out invalid ids coming from the user (e.g. from other company)
            List<decimal> ids = model.Plans.Select(x => Convert.ToDecimal(x.Id)).ToList();
            List<decimal> validIds = await context.BS__EMS_STOCK_OPTION_PLANS
                .Where(x => x.BS__EMS_SECURITIES.COMPANYID == entity.COMPANYID)
                .Select(x => x.STOCKOPTIONPLANID)
                .Where(x => ids.Contains(x))
                .ToListAsync(ct);

            // delete removed plans
            foreach (var plan in entity.Plans.ToList())
            {
                if (!validIds.Contains(plan.STOCKOPTIONPLANID))
                {
                    context.Entry(plan).State = EntityState.Deleted;
                }
            }

            // add new plans
            foreach (decimal id in validIds)
            {
                if (!entity.Plans.Any(x => x.STOCKOPTIONPLANID == id))
                {
                    entity.Plans.Add(new EMS_TERM_RULE_PLAN()
                    {
                        EMS_TERM_RULE = entity,
                        STOCKOPTIONPLANID = id,
                    });
                }
            }
        }

        [Trace]
        private IQueryable<TerminationRule> QueryTerminationRules(int companyId, long? terminationRuleId = null)
        {
            var awardTypeSelector = AwardEnumTranslator.GetAwardTypeTranslator();
            var predicate = PredicateBuilder.True<EMS_TERM_RULE>().And(x => x.COMPANYID == companyId);
            var translateCommonDateExpression = CommonEnumTranslator.GetCommonDateTranslatorForTermRule();

            if (terminationRuleId.HasValue)
            {
                predicate = predicate.And(x => x.TERMRULEID == terminationRuleId);
            }

            var query = context.EMS_TERM_RULE.AsExpandable().Where(predicate)
                .Select(x => new TerminationRule()
                {
                    Id = (int)x.TERMRULEID,
                    AwardTypes = x.AwardTypes.Select(y => awardTypeSelector.Invoke(y.AWARDTYPECODE).Value).ToList(),
                    Action = new TerminationRuleAction()
                    {
                        TerminationAction = x.EMS_TERM_RULE_ACTION.TERMINATIONACTION,
                        GracePeriod = x.EMS_TERM_RULE_ACTION.GRACEPERIOD,
                        GracePeriodUnit = translateCommonDateExpression.Invoke(x.EMS_TERM_RULE_ACTION.GRACEPERIODUNIT),
                        OptionExpiration = x.EMS_TERM_RULE_ACTION.OPTIONEXPIRATION,
                        OptionExpirationUnit = translateCommonDateExpression.Invoke(x.EMS_TERM_RULE_ACTION.OPTIONEXPIRATIONUNIT),
                    },
                    Plans = x.Plans.OrderBy(y => y.BS__EMS_STOCK_OPTION_PLAN.SEQUENCENUM).Select(y => new LookupValueDomain()
                    {
                        Id = (int)y.STOCKOPTIONPLANID,
                        Value = y.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME,
                        Description = null,
                    }).ToList(),
                    TerminationReason = new LookupValueDomain
                    {
                        Id = (int)x.TERMREASONLOOKUPID,
                        Value = x.BS__LOOKUP_VALUE.VALUE,
                        Description = x.BS__LOOKUP_VALUE.DESCRIPTION
                    },
                    Qualifications = x.Qualifications.OrderBy(y => y.SORTORDER).Select(y => new Qualification()
                    {
                        Id = (int)y.QUALIFICATIONID,
                        Expression = y.EXPRESSION,
                        SortOrder = y.SORTORDER,
                        Action = new TerminationRuleAction()
                        {
                            TerminationAction = y.EMS_TERM_RULE_ACTION.TERMINATIONACTION,
                            GracePeriod = y.EMS_TERM_RULE_ACTION.GRACEPERIOD,
                            GracePeriodUnit = translateCommonDateExpression.Invoke(y.EMS_TERM_RULE_ACTION.GRACEPERIODUNIT),
                            OptionExpiration = y.EMS_TERM_RULE_ACTION.OPTIONEXPIRATION,
                            OptionExpirationUnit = translateCommonDateExpression.Invoke(y.EMS_TERM_RULE_ACTION.OPTIONEXPIRATIONUNIT),
                        }
                    }).ToList(),
                }).OrderBy(x => x.Id);

            return query;
        }

        [Trace]
        private async Task UpdateProrationSettingsAsync(ProrationSettings model, long termRuleId, int userId, CancellationToken ct)
        {
            if (model == null)
                return;

            EMS_TERM_RULE_PRORATION entity;

            if (model.QualificationId > 0)
            {
                entity = await context.EMS_TERM_RULE_PRORATION
                    .Include(x => x.EMS_TERM_RULE_PRORATION_LINEAR)
                    .FirstOrDefaultAsync(x => x.QUALIFICATIONID == model.QualificationId, ct);
            }
            else
            {
                entity = await context.EMS_TERM_RULE_PRORATION
                    .Include(x => x.EMS_TERM_RULE_PRORATION_LINEAR)
                    .FirstOrDefaultAsync(x => x.TERMRULEID == termRuleId, ct);
            }

            if (entity == null)
            {
                entity = new EMS_TERM_RULE_PRORATION
                {
                    TERMRULEID = model.QualificationId > 0 ? (long?)null : termRuleId,
                    QUALIFICATIONID = model.QualificationId > 0 ? model.QualificationId : (int?)null,
                    SYSENTRYDATE = DateTime.UtcNow
                };

                context.EMS_TERM_RULE_PRORATION.Add(entity);
            }

            // Clean up previous state if switching types
            if (model.Ratio == "Linear")
            {
                entity.CONSTANTRATIOOF = null;
            }
            else if (model.Ratio == "Constant" && entity.EMS_TERM_RULE_PRORATION_LINEAR != null)
            {
                context.EMS_TERM_RULE_PRORATION_LINEAR.Remove(entity.EMS_TERM_RULE_PRORATION_LINEAR);
                entity.EMS_TERM_RULE_PRORATION_LINEAR = null;
            }

            // Update main fields
            entity.CONSTANTRATIOOF = model.ConstantProrationOf;
            entity.USEPERFORMANCEPERIODFLAG = model.UsePerformancePeriodFlag ? "Y" : "N";
            entity.INCLUDEENDDATEINPRORATION = model.IncludeEndDateInProrationPeriod ? "Y" : "N";
            entity.TRANCHESPRORATE = model.TranchesToProrate;
            entity.CREDITFORPARTIALMONTHS = model.CreditForPartialMonths ? "Y" : "N";
            entity.CREDITFORMONTHOFSERVICEDAY = model.CreditForMonthOfServiceDay;
            entity.HISTORICALPERIODS = model.UseHistoricalPeriods ? "Y" : "N";
            entity.USEMINIMUMREQUIREDSERVICEPERIOD = model.UseMinimumRequiredServicePeriod ? "Y" : "N";
            entity.MINIMUMACTIVEPERIOD = model.MinimumRequiredServicePeriod;
            entity.MINIMUMACTIVETIMEUNIT = model.MinimumRequiredServicePeriodType;
            entity.VESTINGONPRORATEDSHARES = model.VestingOnProratedShares;
            entity.TERMINATIONDATEPLUSMONTHS = model.TerminationDatePlusMonths;
            entity.USEESTIMATEDPERFORMANCERULEQUANTITYFACTOR = model.UseEstimatedPerformanceRule ? "Y" : "N";
            entity.LASTMODDATETIME = DateTime.UtcNow;
            entity.LASTMODUSERID = userId;

            await context.SaveChangesAsync(ct); // Needed to generate PRORATIONID

            // Handle linear fields
            if (model.Ratio == "Linear")
            {
                var linear = entity.EMS_TERM_RULE_PRORATION_LINEAR;

                if (linear == null)
                {
                    linear = new EMS_TERM_RULE_PRORATION_LINEAR
                    {
                        PRORATIONID = entity.PRORATIONID
                    };
                    context.EMS_TERM_RULE_PRORATION_LINEAR.Add(linear);
                }

                linear.NUMERATORROUNDING = model.NumeratorRounding;
                linear.NUMERATORSTARTDATE = model.NumeratorStartDate;
                linear.NUMERATORSTARTDATETYPE = model.NumeratorStartDateType;
                linear.NUMERATORENDDATE = model.NumeratorEndDateType;

                linear.DENOMINATORROUNDING = model.DenominatorRounding;
                linear.DENOMINATORSTARTDATE = model.DenominatorStartDate;
                linear.DENOMINATORSTARTDATETYPE = model.DenominatorStartDateType;
                linear.DENOMINATORENDDATE = model.DenominatorEndDate;
                linear.DENOMINATORENDDATETYPE = model.DenominatorEndDateType;
                linear.MONTHSCONSTANT = model.MonthsConstant;

                await context.SaveChangesAsync(ct);
            }
        }

        [Trace]
        private ProrationSettings MapProrationSettingsFromEntity(EMS_TERM_RULE_PRORATION entity)
        {
            if (entity == null)
                return null;

            bool isLinear = entity.CONSTANTRATIOOF == null;

            var result = new ProrationSettings
            {
                Id = (int)entity.PRORATIONID,
                TermRuleId = entity.TERMRULEID,
                QualificationId = entity.QUALIFICATIONID,
                ConstantProrationOf = entity.CONSTANTRATIOOF,
                UsePerformancePeriodFlag = entity.USEPERFORMANCEPERIODFLAG == "Y",
                IncludeEndDateInProrationPeriod = entity.INCLUDEENDDATEINPRORATION == "Y",
                UseMinimumRequiredServicePeriod = entity.USEMINIMUMREQUIREDSERVICEPERIOD == "Y",
                MinimumRequiredServicePeriod = entity.MINIMUMACTIVEPERIOD,
                MinimumRequiredServicePeriodType = entity.MINIMUMACTIVETIMEUNIT,
                VestingOnProratedShares = entity.VESTINGONPRORATEDSHARES,
                TerminationDatePlusMonths = entity.TERMINATIONDATEPLUSMONTHS,
                UseEstimatedPerformanceRule = entity.USEESTIMATEDPERFORMANCERULEQUANTITYFACTOR == "Y",
                TranchesToProrate = entity.TRANCHESPRORATE,
                CreditForPartialMonths = entity.CREDITFORPARTIALMONTHS == "Y",
                CreditForMonthOfServiceDay = entity.CREDITFORMONTHOFSERVICEDAY,
                UseHistoricalPeriods = entity.HISTORICALPERIODS == "Y",
                Ratio = "Constant",
            };

            if (isLinear && entity.EMS_TERM_RULE_PRORATION_LINEAR != null)
            {
                var linear = entity.EMS_TERM_RULE_PRORATION_LINEAR;
                result.Ratio = "Linear";
                result.NumeratorRounding = linear.NUMERATORROUNDING;
                result.NumeratorStartDate = linear.NUMERATORSTARTDATE;
                result.NumeratorStartDateType = linear.NUMERATORSTARTDATETYPE;
                result.NumeratorEndDateType = linear.NUMERATORENDDATE;

                result.DenominatorRounding = linear.DENOMINATORROUNDING;
                result.DenominatorStartDate = linear.DENOMINATORSTARTDATE;
                result.DenominatorStartDateType = linear.DENOMINATORSTARTDATETYPE;
                result.DenominatorEndDate = linear.DENOMINATORENDDATE;
                result.DenominatorEndDateType = linear.DENOMINATORENDDATETYPE;
                result.MonthsConstant = linear.MONTHSCONSTANT;
            }

            return result;
        }

        [Trace]
        private async Task<(int RecordsChanged, bool IsTerminationRuleDeleted)> DeleteQualificationAsync(int terminationRuleId, int companyId, int qualificationId, CancellationToken ct)
        {
            var qualifications = context.EMS_TERM_RULE
                .Where(x => x.TERMRULEID == terminationRuleId && x.COMPANYID == companyId)
                .SelectMany(x => x.Qualifications);

            // Check if pre-deletion count < 2 (original logic)
            if (await qualifications.CountAsync(ct) < 2)
            {
                // Delete the entire termination rule
                await DeleteTerminationRuleAsync(terminationRuleId, companyId, ct);
                return (0, true); // Rule deleted; no qualifications remain
            }

            // Delete the specific qualification
            var deletedCount = await qualifications
                .Where(x => x.QUALIFICATIONID == qualificationId)
                .DeleteFromQueryAsync(ct);

            return (deletedCount, false); // Rule still exists
        }

        [Trace]
        private async Task ReorderQualificationsAsync(int terminationRuleId, int companyId, CancellationToken ct)
        {
            var qualifications = await context.EMS_TERM_RULE
                .Where(x => x.TERMRULEID == terminationRuleId && x.COMPANYID == companyId)
                .SelectMany(x => x.Qualifications)
                .OrderBy(q => q.SORTORDER)
                .ToListAsync(ct);

            // Reassign sort orders (0, 1, 2...)
            for (int i = 0; i < qualifications.Count; i++)
            {
                qualifications[i].SORTORDER = i;
            }

            await context.SaveChangesAsync(ct);
        }

        [Trace]
        private async Task<ProrationSettings> GetProrationSettingsAsync(int companyId, int termRuleId, CancellationToken ct = default)
        {
            var entity = await context.EMS_TERM_RULE_PRORATION
                .AsNoTracking()
                .Include(x => x.EMS_TERM_RULE_PRORATION_LINEAR)
                .FirstOrDefaultAsync(x =>
                    x.TERMRULEID == termRuleId,
                    ct);

            return MapProrationSettingsFromEntity(entity);
        }

        [Trace]
        private IQueryable<LookupValueDomain> GetParticipantsAttributeQuery(int companyId)
        {
            return context.EMS_EQUITYHOLDER_ATTRIBUTE
                .Where(a => a.COMPANYID == companyId)
                .OrderBy(a => a.ID)
                .Select(a => new LookupValueDomain
                {
                    Value = a.ID.ToString(),
                    Description = a.ATTRIBUTENAME,
                });
        }

        [Trace]
        private IQueryable<LookupValueDomain> GetGrantAttributeQuery(int companyId)
        {
            return context.EMS_GRANT_ATTRIBUTE
                .Where(a => a.CompanyId == companyId)
                .OrderBy(a => a.Id)
                .Select(a => new LookupValueDomain
                {
                    Value = a.Id.ToString(),
                    Description = a.AttributeName,
                });
        }

    }
}
