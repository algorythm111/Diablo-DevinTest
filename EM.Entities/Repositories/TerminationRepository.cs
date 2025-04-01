using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Diagnostics;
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
using EM.Utilities.Extensions;
using LinqKit;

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
            var plans = await context.BS__EMS_STOCK_OPTION_PLANS
                .Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId)
                .OrderBy(x => x.SEQUENCENUM)
                .Select(x => new LookupValueDomain()
                {
                    Id = (int)x.STOCKOPTIONPLANID,
                    Value = x.STOCKOPTIONPLANNAME,
                })
                .ToListAsync(ct);

            var lookupValSelector = _lookupDal.GetLookupValueSelector();
            var termReasons = await context.BS__LOOKUP_VALUES.AsExpandable()
                .Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.TerminationReason)
                .OrderBy(x => x.VALUE.ToUpper())
                .Select(x => lookupValSelector.Invoke(x))
                .ToListAsync(ct);

            var userCodes = await GetWebsiteObjectCodesAsync(companyId, "ems_optionee_user_codes", 12, "USER", ct);
            var grantCodes = await GetWebsiteObjectCodesAsync(companyId, "ems_award_grant_codes", 10, "GRANT", ct);

            var countries = await context.BS__LOOKUP_VALUES.AsExpandable()
                .Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.Country)
                .OrderBy(x => x.VALUE.ToUpper())
                .Select(x => lookupValSelector.Invoke(x))
                .ToListAsync(ct);

            var options = new TerminationRuleOptions()
            {
                Plans = plans,
                TerminationReasons = termReasons,
                UserCodes = userCodes,
                GrantCodes = grantCodes,
                Countries = countries,
            };

            return options;
        }

        [Trace]
        public async Task<List<TerminationRule>> GetTerminationRulesListAsync(int companyId, CancellationToken ct = default)
        {
            return await QueryTerminationRules(companyId).ToListAsync(ct);
        }

        [Trace]
        public async Task<TerminationRule> GetTerminationRuleAsync(int companyId, int terminationRuleId, CancellationToken ct = default)
        {
            return await QueryTerminationRules(companyId, terminationRuleId).FirstOrDefaultAsync(ct);
        }

        [Trace]
        public async Task<ISaveResult> DeleteQualificationAsync(int terminationRuleId, int qualificationId, int companyId, CancellationToken ct = default)
        {
            var query = context.EMS_TERM_RULE
                .Where(x => x.TERMRULEID == terminationRuleId && x.COMPANYID == companyId)
                .SelectMany(x => x.Qualifications);

            if (query.Count() < 2)
            {
                return await DeleteTerminationRuleAsync(terminationRuleId, companyId, ct);
            }

            var queryOne = query.Where(x => x.QUALIFICATIONID == qualificationId);
            var recordsChanged = await queryOne.DeleteFromQueryAsync(ct);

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

                if (!await context.BS__LOOKUP_VALUES.AnyAsync(x => x.COMPANYID == companyId && x.LOOKUPID == termReasonId && x.LOOKUPCATEGORYID == (int)LookupCategory.TerminationReason))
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
                        COMPANYID = companyId
                    };
                    context.EMS_TERM_RULE.Add(entity);
                }

                entity.TERMREASONLOOKUPID = termReasonId;
                entity.TERMINATIONACTION = model.TerminationAction;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;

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
                tr.Commit();

                return new SaveResult(recordsChanged, (int)entity.TERMRULEID);
            }
        }

        [Trace]
        private void UpdateQualifications(EMS_TERM_RULE entity, TerminationRule model)
        {
            var entitiesToAdd = model.Qualifications.Select((x, i) => new EMS_TERM_RULE_QLF()
            {
                EMS_TERM_RULE = entity,
                SORTORDER = i,
                EXPRESSION = x.Expression,
                TERMINATIONACTION = x.TerminationAction?.Substring(0, 1).ToUpper(),
            });

            // delete all qualifications
            foreach (var q in entity.Qualifications.ToList())
            {
                context.Entry(q).State = EntityState.Deleted;
            }

            entity.Qualifications.AddRange(entitiesToAdd);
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

            if (terminationRuleId.HasValue)
            {
                predicate = predicate.And(x => x.TERMRULEID == terminationRuleId);
            }

            var query = context.EMS_TERM_RULE.AsExpandable().Where(predicate)
                .Select(x => new TerminationRule()
                {
                    Id = (int)x.TERMRULEID,
                    TerminationAction = x.TERMINATIONACTION,
                    AwardTypes = x.AwardTypes.Select(y => awardTypeSelector.Invoke(y.AWARDTYPECODE).Value).ToList(),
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
                        TerminationAction = y.TERMINATIONACTION,
                        SortOrder = y.SORTORDER,
                    }).ToList(),
                }).OrderBy(x => x.Id);

            return query;
        }

        [Trace]
        private async Task<List<LookupValueDomain>> GetWebsiteObjectCodesAsync(int companyId, string objectGroup, int qtt, string type, CancellationToken ct)
        {
            var result = new List<LookupValueDomain>();
            var records = await context.EMS_WEB_SITE_OBJECTS
                .Where(a => a.COMPANYID == companyId && a.OBJECTTYPE == "F" && a.OBJECTGROUP == objectGroup)
                .OrderBy(a => a.OBJECTID)
                .ToListAsync(ct);

            for (int i = 1; i <= qtt; i++)
            {
                string codeValue = $"{type}CODE{i}";
                var existingRecord = records.FirstOrDefault(r => r.OBJECTKEY == codeValue);

                result.Add(new LookupValueDomain
                {
                    Value = codeValue,
                    Description = existingRecord != null ? existingRecord.OBJECTVALUE : $"{type} FIELD {i}",
                });
            }

            return result;
        }

        [Trace]
        public async Task<ISaveResult> SaveProrationSettingsAsync(ProrationSettings model, int companyId, int userId, CancellationToken ct)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            using (var tr = context.BeginTransaction())
            {
                var entity = await context.EMS_TERM_RULE_PRORATION
                    .FirstOrDefaultAsync(x => x.PRORATIONID == model.Id, ct);

                if (entity == null)
                {
                    entity = new EMS_TERM_RULE_PRORATION
                    {
                        TERMRULEID = model.TermRuleId > 0 ? model.TermRuleId : null,
                        QUALIFICATIONID = model.QualificationId > 0 ? model.QualificationId : null,
                        SYSENTRYDATE = DateTime.UtcNow
                    };

                    context.EMS_TERM_RULE_PRORATION.Add(entity);
                }

                // Update fields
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

                //var recordsChanged = await context.SaveChangesAsync(ct);
                //tr.Commit();

                //return new SaveResult(recordsChanged, (int)entity.PRORATIONID);

                try
                {
                    var recordsChanged = await context.SaveChangesAsync(ct);

                    if (model.Ratio == "Linear")
                    {
                        var linear = await context.EMS_TERM_RULE_PRORATION_LINEAR
                            .FirstOrDefaultAsync(x => x.PRORATIONID == entity.PRORATIONID, ct);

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

                        recordsChanged += await context.SaveChangesAsync(ct);
                    }

                    tr.Commit();
                    return new SaveResult(recordsChanged, (int)entity.PRORATIONID);
                }
                catch (DbEntityValidationException ex)
                {
                    foreach (var failure in ex.EntityValidationErrors)
                    {
                        Debug.WriteLine($"Entity of type {failure.Entry.Entity.GetType()} in state {failure.Entry.State} has validation errors:");
                        foreach (var error in failure.ValidationErrors)
                        {
                            Debug.WriteLine($"- Property: {error.PropertyName}, Error: {error.ErrorMessage}");
                        }
                    }
                    throw; // rethrow or return error result
                }
            }
        }

        [Trace]
        public async Task<ProrationSettings> GetProrationSettingsAsync(int companyId, int termRuleId, CancellationToken ct = default)
        {
            var entity = await context.EMS_TERM_RULE_PRORATION
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.TERMRULEID == termRuleId, ct);

            if (entity == null)
                return null;

            // Determine if it's Linear (ConstantProrationOf is null)
            bool isLinear = entity.CONSTANTRATIOOF == null;

            // Initialize the result object
            var result = new ProrationSettings
            {
                Id = (int)entity.PRORATIONID,
                TermRuleId = entity.TERMRULEID ?? 0,
                QualificationId = entity.QUALIFICATIONID ?? 0,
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
                UseHistoricalPeriods = entity.HISTORICALPERIODS == "Y"
            };

            // If Linear, fetch and map the linear table
            if (isLinear)
            {
                var linear = await context.EMS_TERM_RULE_PRORATION_LINEAR
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.PRORATIONID == entity.PRORATIONID, ct);

                if (linear != null)
                {
                    result.NumeratorRounding = linear.NUMERATORROUNDING;
                    result.NumeratorStartDate = linear.NUMERATORSTARTDATE;
                    result.NumeratorStartDateType = linear.NUMERATORSTARTDATETYPE;
                    result.NumeratorEndDateType = linear.NUMERATORENDDATE;

                    result.DenominatorRounding = linear.DENOMINATORROUNDING;
                    result.DenominatorStartDate = linear.DENOMINATORSTARTDATE;
                    result.DenominatorStartDateType = linear.DENOMINATORSTARTDATETYPE;
                    result.DenominatorEndDate = linear.DENOMINATORENDDATE;
                    result.DenominatorEndDateType = linear.DENOMINATORENDDATETYPE;
                }
            }

            return result;
        }
    }
}
