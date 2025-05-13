using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Plans.Enums;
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
            return await QueryTerminationRules(companyId, terminationRuleId).FirstOrDefaultAsync(ct);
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

                // Clean up previous state if switching types
                if (model.Action.ProrationSettings?.ConstantProrationOf != null && entity.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION?.EMS_TERM_RULE_PRORATION_LINEAR != null)
                {
                    context.EMS_TERM_RULE_PRORATION_LINEAR.Remove(entity.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION.EMS_TERM_RULE_PRORATION_LINEAR);
                    entity.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION.EMS_TERM_RULE_PRORATION_LINEAR = null;
                }
            }
            else
            {
                entity = new EMS_TERM_RULE()
                {
                    COMPANYID = companyId,
                    EMS_TERM_RULE_ACTION = new EMS_TERM_RULE_ACTION(),
                };

                if (model.Action.ProrationSettings != null)
                {
                    entity.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION = new EMS_TERM_RULE_PRORATION();

                    if (!model.Action.ProrationSettings.ConstantProrationOf.HasValue)
                    {
                        entity.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION.EMS_TERM_RULE_PRORATION_LINEAR = new EMS_TERM_RULE_PRORATION_LINEAR();
                    }
                }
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

            if (model.Action.ProrationSettings != null)
            {
                if (entity.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION == null)
                {
                    entity.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION = new EMS_TERM_RULE_PRORATION();
                }

                UpdateProrationSettings(entity.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION, model.Action.ProrationSettings, userId);
            }

            // Update many-to-many relationships
            UpdateQualifications(entity, model, userId);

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

            return new SaveResult(recordsChanged, (int)entity.TERMRULEID);
        }

        [Trace]
        private void UpdateQualifications(EMS_TERM_RULE entity, TerminationRule model, int userId)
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
                var qualificationEntity = existing.FirstOrDefault(eq => eq.QUALIFICATIONID == mq.Id);
                if (qualificationEntity is null)
                {
                    qualificationEntity = new EMS_TERM_RULE_QLF()
                    {
                        EMS_TERM_RULE = entity
                    };
                    entity.Qualifications.Add(qualificationEntity);
                }

                qualificationEntity.SORTORDER = i;
                qualificationEntity.EXPRESSION = mq.Expression;

                if (qualificationEntity.EMS_TERM_RULE_ACTION is null)
                {
                    qualificationEntity.EMS_TERM_RULE_ACTION = new EMS_TERM_RULE_ACTION();
                }

                qualificationEntity.EMS_TERM_RULE_ACTION.TERMINATIONACTION = mq.Action.TerminationAction?.Substring(0, 1).ToUpper();
                qualificationEntity.EMS_TERM_RULE_ACTION.GRACEPERIOD = mq.Action.GracePeriod;
                qualificationEntity.EMS_TERM_RULE_ACTION.GRACEPERIODUNIT = CommonEnumTranslator.MapCommonDateType(mq.Action.GracePeriodUnit);
                qualificationEntity.EMS_TERM_RULE_ACTION.OPTIONEXPIRATION = mq.Action.OptionExpiration;
                qualificationEntity.EMS_TERM_RULE_ACTION.OPTIONEXPIRATIONUNIT = CommonEnumTranslator.MapCommonDateType(mq.Action.OptionExpirationUnit);

                if (mq.Action.ProrationSettings is null)
                {
                    if (qualificationEntity.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION != null)
                    {
                        context.Entry(qualificationEntity.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION).State = EntityState.Deleted;
                    }
                }
                else
                {
                    if (qualificationEntity.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION == null)
                    {
                        qualificationEntity.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION = new EMS_TERM_RULE_PRORATION();
                    }

                    UpdateProrationSettings(qualificationEntity.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION, mq.Action.ProrationSettings, userId);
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
                        ProrationSettings = terminationRuleId.HasValue && x.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION != null
                            ? ProrationSettingsQuery.Invoke(x.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION)
                            : default,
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
                            ProrationSettings = terminationRuleId.HasValue && y.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION != null
                                ? ProrationSettingsQuery.Invoke(y.EMS_TERM_RULE_ACTION.EMS_TERM_RULE_PRORATION)
                                : default,
                        }
                    }).ToList(),
                }).OrderBy(x => x.Id);

            return query;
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

        [Trace]
        private void UpdateProrationSettings(EMS_TERM_RULE_PRORATION entity, ProrationSettings model, int userId)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            // Update main fields
            entity.CONSTANTRATIOOF = model.ConstantProrationOf;
            entity.TRANCHESPRORATE = model.TranchesToProrate;
            entity.VESTINGONPRORATEDSHARES = model.VestingOnProratedShares;
            entity.ROUNDINGRULE = model.RoundingRule == RoundingRule.Down ? "FLOOR"
                                : model.RoundingRule == RoundingRule.Up ? "CEIL" : "FIVE4";
            entity.ROUNDINGBASE = model.RoundingBase;
            entity.TERMINATIONDATEPLUSMONTHS = model.TerminationDatePlusMonths;
            entity.LASTMODDATETIME = DateTime.UtcNow;
            entity.LASTMODUSERID = userId;

            // Handle linear fields
            if (!model.ConstantProrationOf.HasValue)
            {
                if (entity.EMS_TERM_RULE_PRORATION_LINEAR is null)
                {
                    entity.EMS_TERM_RULE_PRORATION_LINEAR = new EMS_TERM_RULE_PRORATION_LINEAR();
                }
                entity.EMS_TERM_RULE_PRORATION_LINEAR.NUMERATORROUNDING = model.NumeratorRounding;
                entity.EMS_TERM_RULE_PRORATION_LINEAR.NUMERATORSTARTDATE = model.NumeratorStartDate;
                entity.EMS_TERM_RULE_PRORATION_LINEAR.NUMERATORSTARTDATETYPE = model.NumeratorStartDateType;
                entity.EMS_TERM_RULE_PRORATION_LINEAR.NUMERATORENDDATE = model.NumeratorEndDateType;

                entity.EMS_TERM_RULE_PRORATION_LINEAR.DENOMINATORROUNDING = model.DenominatorRounding;
                entity.EMS_TERM_RULE_PRORATION_LINEAR.DENOMINATORENDDATE = model.DenominatorEndDate;
                entity.EMS_TERM_RULE_PRORATION_LINEAR.DENOMINATORENDDATETYPE = model.DenominatorEndDateType;
                entity.EMS_TERM_RULE_PRORATION_LINEAR.MONTHSCONSTANT = model.MonthsConstant;
                entity.EMS_TERM_RULE_PRORATION_LINEAR.USEPERFORMANCEPERIODFLAG = model.UsePerformancePeriodFlag ? "Y" : "N";
                entity.EMS_TERM_RULE_PRORATION_LINEAR.INCLUDEENDDATEINPRORATION = model.IncludeEndDateInProrationPeriod ? "Y" : "N";
                entity.EMS_TERM_RULE_PRORATION_LINEAR.CREDITFORMONTHOFSERVICEDAY = model.CreditForMonthOfServiceDay;
            }
        }

        private static readonly Expression<Func<EMS_TERM_RULE_PRORATION, ProrationSettings>> ProrationSettingsQuery =
            x => new ProrationSettings()
            {
                ConstantProrationOf = x.CONSTANTRATIOOF,
                VestingOnProratedShares = x.VESTINGONPRORATEDSHARES,
                TerminationDatePlusMonths = x.TERMINATIONDATEPLUSMONTHS,
                TranchesToProrate = x.TRANCHESPRORATE,
                RoundingRule = x.ROUNDINGRULE.ToUpper().Equals("FLOOR") ? RoundingRule.Down
                             : x.ROUNDINGRULE.ToUpper().Equals("CEIL") ? RoundingRule.Up : RoundingRule.Standard54,
                RoundingBase = x.ROUNDINGBASE,
                NumeratorRounding = x.EMS_TERM_RULE_PRORATION_LINEAR.NUMERATORROUNDING,
                NumeratorStartDate = x.EMS_TERM_RULE_PRORATION_LINEAR.NUMERATORSTARTDATE,
                NumeratorStartDateType = x.EMS_TERM_RULE_PRORATION_LINEAR.NUMERATORSTARTDATETYPE,
                NumeratorEndDateType = x.EMS_TERM_RULE_PRORATION_LINEAR.NUMERATORENDDATE,
                DenominatorRounding = x.EMS_TERM_RULE_PRORATION_LINEAR.DENOMINATORROUNDING,
                DenominatorEndDate = x.EMS_TERM_RULE_PRORATION_LINEAR.DENOMINATORENDDATE,
                DenominatorEndDateType = x.EMS_TERM_RULE_PRORATION_LINEAR.DENOMINATORENDDATETYPE,
                MonthsConstant = x.EMS_TERM_RULE_PRORATION_LINEAR.MONTHSCONSTANT,
                UsePerformancePeriodFlag = x.EMS_TERM_RULE_PRORATION_LINEAR.USEPERFORMANCEPERIODFLAG == "Y",
                IncludeEndDateInProrationPeriod = x.EMS_TERM_RULE_PRORATION_LINEAR.INCLUDEENDDATEINPRORATION == "Y",
                CreditForMonthOfServiceDay = x.EMS_TERM_RULE_PRORATION_LINEAR.CREDITFORMONTHOFSERVICEDAY,
            };
    }
}
