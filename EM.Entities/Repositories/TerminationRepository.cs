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

                // Validate duplicate names.
                if (await dupeQuery.AnyAsync(x => x.TERMRULENAME.ToUpper() == model.TerminationRuleName.ToUpper(), ct))
                {
                    return ResultErrorFactory.GetErrorResult("Termination rule name already exists.");
                }

                // Validate duplicate award types, plans, and termination reasons.
                var awardTypeCodes = model.AwardTypes.Select(x => _awardEnumTranslator.TranslateAwardType(x)).ToList();
                var planIds = model.Plans.Select(x => Convert.ToDecimal(x.Id)).ToList();
                var termReasonIds = model.TerminationReasons.Select(x => Convert.ToDecimal(x.Id)).ToList();
                if (await dupeQuery.AnyAsync(
                    x => x.AwardTypes.Any(y => awardTypeCodes.Contains(y.AWARDTYPECODE))
                      && x.Plans.Any(y => planIds.Contains(y.STOCKOPTIONPLANID))
                      && x.TerminationReasons.Any(y => termReasonIds.Contains(y.TERMREASONLOOKUPID)), ct))
                {
                    return ResultErrorFactory.GetErrorResult("Termination rule with the same award type, plan, and termination reason already exists.");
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
                    };
                    context.EMS_TERM_RULE.Add(entity);
                }

                entity.TERMRULENAME = model.TerminationRuleName;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;

                // Update many-to-many relationships
                UpdateAwardTypes(entity, model);
                await UpdatePlans(entity, model, ct);
                await UpdateTerminationReasons(entity, model, ct);

                // verify
                if (entity.AwardTypes.Count == 0)
                {
                    return ResultErrorFactory.GetErrorResult("Termination rule must be associated with an award type.");
                }

                if (entity.Plans.Count == 0)
                {
                    return ResultErrorFactory.GetErrorResult("Termination rule must be associated with a plan.");
                }

                if (entity.TerminationReasons.Count == 0)
                {
                    return ResultErrorFactory.GetErrorResult("Termination rule must be associated with a termination reason.");
                }

                var recordsChanged = await context.SaveChangesAsync(ct);
                tr.Commit();

                return new SaveResult(recordsChanged, (int)entity.TERMRULEID);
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
        private async Task UpdateTerminationReasons(EMS_TERM_RULE entity, TerminationRule model, CancellationToken ct)
        {
            // Filter out invalid lookups coming from the user (e.g. from other company or category)
            List<decimal> ids = model.TerminationReasons.Select(x => Convert.ToDecimal(x.Id)).ToList();
            List<decimal> validIds = await context.BS__LOOKUP_VALUES
                .Where(x => (x.COMPANYID == entity.COMPANYID || !x.COMPANYID.HasValue) && x.LOOKUPCATEGORYID == (int)LookupCategory.TerminationReason)
                .Select(x => x.LOOKUPID)
                .Where(x => ids.Contains(x))
                .ToListAsync(ct);

            // delete removed termination reasons
            foreach (var termReason in entity.TerminationReasons.ToList())
            {
                if (!validIds.Contains(termReason.TERMREASONLOOKUPID))
                {
                    context.Entry(termReason).State = EntityState.Deleted;
                }
            }

            // add new termination reasons
            foreach (decimal id in validIds)
            {
                if (!entity.TerminationReasons.Any(x => x.TERMREASONLOOKUPID == id))
                {
                    entity.TerminationReasons.Add(new EMS_TERM_RULE_TERMREASON()
                    {
                        EMS_TERM_RULE = entity,
                        TERMREASONLOOKUPID = id,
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
                    TerminationRuleName = x.TERMRULENAME,
                    AwardTypes = x.AwardTypes.Select(y => awardTypeSelector.Invoke(y.AWARDTYPECODE).Value).ToList(),
                    Plans = x.Plans.OrderBy(y => y.BS__EMS_STOCK_OPTION_PLAN.SEQUENCENUM).Select(y => new LookupValueDomain()
                    {
                        Id = (int)y.STOCKOPTIONPLANID,
                        Value = y.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME,
                        Description = null,
                    }).ToList(),
                    TerminationReasons = x.TerminationReasons.OrderBy(y => y.BS__LOOKUP_VALUE.VALUE.ToUpper()).Select(y => new LookupValueDomain()
                    {
                        Id = (int)y.TERMREASONLOOKUPID,
                        Value = y.BS__LOOKUP_VALUE.VALUE,
                        Description = y.BS__LOOKUP_VALUE.DESCRIPTION,
                    }).ToList(),
                }).OrderBy(x => x.TerminationRuleName.ToUpper());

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
    }
}
