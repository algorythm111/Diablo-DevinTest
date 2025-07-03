using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Termination;
using EM.DTO.GrantAttribute.Enums;
using EM.Entities.DataAccess;
using EM.Entities.Enums;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Entities.Termination;
using LinqKit;
using Medallion.Threading;

namespace EM.Entities.Repositories
{
    public class TerminationRepository : BaseRepository, ITerminationRepository
    {
        private readonly AwardEnumTranslator _awardEnumTranslator = new AwardEnumTranslator();
        private readonly PlanEnumTranslator _planEnumTranslator = new PlanEnumTranslator();

        private readonly IDistributedLockProvider _synchronizationProvider;

        public TerminationRepository(IOracleContext dbContext, IDistributedLockProvider synchronizationProvider)
            : base(dbContext)
        {
            _synchronizationProvider = synchronizationProvider;
        }

        [Trace]
        public async Task<TerminationRuleOptions> GetTerminationRuleOptionsAsync(int companyId, CancellationToken ct = default)
        {
            var query = context.BS__EMS_COMPANIES.AsExpandable()
                .Where(x => x.COMPANYID == companyId)
                .Select(x => new TerminationRuleOptions()
                {
                    Plans = x.BS__EMS_SECURITIES
                        .SelectMany(y => y.BS__EMS_STOCK_OPTION_PLAN)
                        .OrderBy(y => y.SEQUENCENUM)
                        .Select(y => new LookupValueDomain()
                        {
                            Id = (int)y.STOCKOPTIONPLANID,
                            Value = y.STOCKOPTIONPLANNAME,
                            Description = y.CLIENTPLANNAME,
                        }).ToList(),

                    TerminationReasons = x.BS__LOOKUP_VALUE
                        .Where(y => y.LOOKUPCATEGORYID == (int)LookupCategory.TerminationReason)
                        .OrderBy(y => y.VALUE)
                        .Select(y => LookupDal.LookupValueSelector.Invoke(y)).ToList(),

                    Countries = x.BS__LOOKUP_VALUE
                        .Where(y => y.LOOKUPCATEGORYID == (int)LookupCategory.Country)
                        .OrderBy(y => y.VALUE)
                        .Select(y => LookupDal.LookupValueSelector.Invoke(y)).ToList(),

                    EquityHolderAttributes = x.EMS_EQUITYHOLDER_ATTRIBUTES
                        .OrderBy(a => a.DISABLE.ToUpper().Equals("Y"))
                        .ThenBy(a => a.DISPLAYORDER)
                        .Select(a => new EquityHolderAttributeResult()
                        {
                            Id = a.ID,
                            Description = a.DESCRIPTION,
                            Name = a.ATTRIBUTENAME,
                            Disable = a.DISABLE.ToUpper().Equals("Y"),
                            IsTracked = a.ISTRACKED.ToUpper().Equals("Y"),
                            SecurityMatrixEnabled = a.SECURITYMATRIXENABLED.ToUpper().Equals("Y"),
                        }).ToList(),

                    GrantAttributes = x.EMS_GRANT_ATTRIBUTES
                        .OrderBy(a => a.Disable.ToUpper().Equals("Y"))
                        .ThenBy(a => a.DisplayOrder)
                        .Select(a => new GrantAttributeResult()
                        {
                            Id = a.Id,
                            Name = a.AttributeName,
                            Description = a.Description,
                            DataTypeId = (GrantAttributeDataType)a.EMS_GRANT_ATTRIBUTE_DATATYPE.Id,
                            Disable = a.Disable.ToUpper().Equals("Y"),
                            ListValue = a.ListValue.ToUpper().Equals("Y"),
                            ListOfValues = a.EMS_GRANT_ATTRIBUTE_LIST_VALUE
                                .Select(val => new GrantAttributeListValueResult { Value = val.Value })
                                .OrderBy(y => y.Value.ToUpper()).ThenBy(o => o.Value)
                                .ToList()
                        }).ToList(),

                    CriteriaMetadata = context.EMS_TERM_RULE_QLF_CRIT
                        .OrderBy(m => m.DISPLAYVALUE)
                        .Select(m => new CriteriaMetadata()
                        {
                            CriteriaKey = m.CRITERIAKEY,
                            DisplayValue = m.DISPLAYVALUE,
                            DataType = m.DATATYPE,
                        }).ToList(),
                });

            var result = await query.FirstOrDefaultAsync(ct);

            return result;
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
        public async Task<ISaveResult> DeleteTerminationRuleAsync(int companyId, int terminationRuleId, int? qualificationIndex, CancellationToken ct = default)
        {
            var result = new SaveResult();

            using (await _synchronizationProvider.AcquireLockAsync($"EMS_TERM_RULE-{terminationRuleId}", null, ct))
            using (var transaction = context.Database.BeginTransaction())
            {
                var entity = await context.EMS_TERM_RULE
                    .Include(x => x.Qualifications)
                    .Where(x => x.TERMRULEID == terminationRuleId && x.COMPANYID == companyId)
                    .FirstOrDefaultAsync(ct);

                if (entity == null) return result;

                if (qualificationIndex.HasValue)
                {
                    var qualificationToDelete = entity.Qualifications
                        .FirstOrDefault(q => q.SORTORDER == qualificationIndex.Value);

                    if (qualificationToDelete != null)
                    {
                        context.Entry(qualificationToDelete).State = EntityState.Deleted;

                        var qualificationsToReorder = entity.Qualifications
                            .Where(q => q.SORTORDER > qualificationToDelete.SORTORDER)
                            .ToList();

                        result.RecordsChanged += await context.SaveChangesAsync(ct);

                        foreach (var q in qualificationsToReorder)
                        {
                            q.SORTORDER--; // Decrement the SORTORDER for subsequent items
                        }
                    }
                }
                else
                {
                    context.EMS_TERM_RULE.Remove(entity);
                }

                result.RecordsChanged += await context.SaveChangesAsync(ct);

                transaction.Commit();
            }

            return result;
        }

        [Trace]
        public async Task<ISaveResult> SaveTerminationRuleAsync(TerminationRule model, int companyId, int userId, CancellationToken ct = default)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            var dupeQuery = context.EMS_TERM_RULE.Where(x => x.COMPANYID == companyId && x.TERMRULEID != model.Id);

            // Validate duplicate award types, plans, and termination reason.
            var awardTypeCodes = model.AwardTypes.Select(x => _awardEnumTranslator.TranslateAwardType(x)).ToList();
            var planIds = model.Plans.Select(x => Convert.ToDecimal(x.Id)).ToList();

            using (await _synchronizationProvider.AcquireLockAsync($"EMS_TERM_RULE-{model.Id}", null, ct))
            {
                // Validate duplicates
                if (await dupeQuery.AnyAsync(
                    x => x.AwardTypes.Any(y => awardTypeCodes.Contains(y.AWARDTYPECODE))
                      && x.Plans.Any(y => planIds.Contains(y.STOCKOPTIONPLANID))
                      && x.TERMREASONLOOKUPID == model.TerminationReason.Id, ct))
                {
                    return ResultErrorFactory.GetErrorResult("Termination rule with the same award type, plan, and termination reason already exists.");
                }

                // Validate termination reason lookup ids
                var incomingTermReasonIds = new HashSet<decimal>(model.Qualifications.Select(x => (decimal)x.Action.FlipTerminationReason.Id).AsEnumerable())
                {
                    model.TerminationReason.Id
                };
                var validTermReasonCount = await context.BS__LOOKUP_VALUES
                    .Where(x => x.COMPANYID == companyId
                             && incomingTermReasonIds.Contains(x.LOOKUPID)
                             && x.LOOKUPCATEGORYID == (int)LookupCategory.TerminationReason)
                    .Select(x => x.LOOKUPID)
                    .Distinct()
                    .CountAsync(ct);

                if (validTermReasonCount != incomingTermReasonIds.Count)
                {
                    return ResultErrorFactory.GetErrorResult("One or more of the selected termination reasons are invalid.");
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

                entity.TERMREASONLOOKUPID = model.TerminationReason.Id;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;

                UpdateTerminationAction(entity.EMS_TERM_RULE_ACTION, model.Action, userId);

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

                // Build a lookup for criteria keys to IDs to avoid repeated DB calls
                var criteriaKeyToId = await context.EMS_TERM_RULE_QLF_CRIT.AsNoTracking()
                    .ToDictionaryAsync(r => r.CRITERIAKEY, r => r.CRITERIAID, ct);

                UpdateQualifications(entity, model, userId, criteriaKeyToId);

                var recordsChanged = await context.SaveChangesAsync(ct);

                return new SaveResult(recordsChanged, (int)entity.TERMRULEID);
            }
        }

        [Trace]
        private void UpdateQualifications(EMS_TERM_RULE entity, TerminationRule model, int userId, Dictionary<string, long> criteriaKeyToId)
        {
            // Identify qualifications to remove
            var modelQualificationSortOrders = new HashSet<int>(
                model.Qualifications.Select((q, idx) => idx)
            );
            var qualificationsToRemove = entity.Qualifications
                .Where(q => q.QUALIFICATIONID != 0 && !modelQualificationSortOrders.Contains(q.SORTORDER))
                .ToList();

            foreach (var q in qualificationsToRemove)
            {
                context.Entry(q).State = EntityState.Deleted;
            }

            // Prepare a dictionary for fast lookup of existing qualifications.
            var entityQualificationsBySortOrder = entity.Qualifications
                .Where(q => context.Entry(q).State != EntityState.Deleted)
                .ToDictionary(q => q.SORTORDER);

            for (int i = 0; i < model.Qualifications.Count; i++)
            {
                var modelQualification = model.Qualifications[i];

                if (modelQualification.Action.FlipTerminationReason.Id == model.TerminationReason.Id)
                {
                    // Clear the flip termination reason if it's identical to the main termination reason.
                    // The flip termination reason is only relevant and stored when it represents a *different* term reason.
                    modelQualification.Action.FlipTerminationReason = null;
                }

                if (!entityQualificationsBySortOrder.TryGetValue(i, out var qualificationEntity))
                {
                    qualificationEntity = new EMS_TERM_RULE_QLF() { SORTORDER = i };
                    entity.Qualifications.Add(qualificationEntity);
                }

                if (qualificationEntity.EMS_TERM_RULE_ACTION == null)
                {
                    qualificationEntity.EMS_TERM_RULE_ACTION = new EMS_TERM_RULE_ACTION();
                }
                UpdateTerminationAction(qualificationEntity.EMS_TERM_RULE_ACTION, modelQualification.Action, userId);

                // Identify conditions to remove from the current qualificationEntity
                var modelConditionSortOrders = new HashSet<int>(
                    modelQualification.Conditions.Select((c, idx) => idx)
                );
                var conditionsToRemove = qualificationEntity.Conditions
                    .Where(c => c.CONDITIONID != 0 && !modelConditionSortOrders.Contains(c.SORTORDER))
                    .ToList();

                foreach (var c in conditionsToRemove)
                {
                    context.Entry(c).State = EntityState.Deleted;
                }

                // Prepare a dictionary for fast lookup of existing conditions by SORTORDER
                var conditionEntitiesBySortOrder = qualificationEntity.Conditions
                    .Where(c => context.Entry(c).State != EntityState.Deleted)
                    .ToDictionary(c => c.SORTORDER);

                for (int j = 0; j < modelQualification.Conditions.Count; j++)
                {
                    var modelCondition = modelQualification.Conditions[j];

                    if (!criteriaKeyToId.TryGetValue(modelCondition.Criteria.CriteriaKey, out var criteriaId))
                    {
                        throw new InvalidOperationException(
                            $"Criteria key '{modelCondition.Criteria.CriteriaKey}' " +
                            $"within condition at sort order {j} of qualification at sort order {i} not found."
                        );
                    }

                    if (!conditionEntitiesBySortOrder.TryGetValue(j, out var conditionEntity))
                    {
                        conditionEntity = new EMS_TERM_RULE_QLF_COND() { SORTORDER = j };
                        qualificationEntity.Conditions.Add(conditionEntity);
                    }

                    conditionEntity.CRITERIAID = criteriaId;
                    conditionEntity.LOGICOPERATOR = modelCondition.Logic;
                    conditionEntity.OPERATOR = modelCondition.Operator;
                    conditionEntity.NUMBERVALUE = modelCondition.NumberValue;
                    conditionEntity.NUMBERVALUEUNIT = CommonEnumTranslator.MapCommonDateType(modelCondition.NumberValueUnit);
                    conditionEntity.DATEAVALUE = modelCondition.DateAValue;
                    conditionEntity.DATEBVALUE = modelCondition.DateBValue;
                    conditionEntity.TEXTVALUE = modelCondition.TextValue;
                    conditionEntity.EQUITYHOLDERATTRIBUTEID = modelCondition.EquityHolderAttributeId;
                    conditionEntity.GRANTATTRIBUTEID = modelCondition.GrantAttributeId;

                    // Identify arguments to remove from the current conditionEntity
                    var modelArgumentSortOrders = new HashSet<int>(
                        modelCondition.FuncArguments?.Select((a, idx) => idx) ?? Enumerable.Empty<int>()
                    );
                    var argumentsToRemove = conditionEntity.Arguments
                        .Where(a => a.ARGUMENTID != 0 && !modelArgumentSortOrders.Contains(a.SORTORDER))
                        .ToList();

                    foreach (var a in argumentsToRemove)
                    {
                        context.Entry(a).State = EntityState.Deleted;
                    }

                    // Prepare a dictionary for fast lookup of existing arguments by SORTORDER
                    var argumentEntitiesBySortOrder = conditionEntity.Arguments
                        .Where(a => context.Entry(a).State != EntityState.Deleted)
                        .ToDictionary(a => a.SORTORDER);

                    if (modelCondition.FuncArguments != null)
                    {
                        for (int k = 0; k < modelCondition.FuncArguments.Count; k++)
                        {
                            var modelArgument = modelCondition.FuncArguments[k];
                            if (!criteriaKeyToId.TryGetValue(modelArgument.CriteriaKey, out var argCriteriaId))
                            {
                                throw new InvalidOperationException(
                                    $"Criteria key '{modelArgument.CriteriaKey}' for argument at index {k} " +
                                    $"within condition at sort order {j} of qualification at sort order {i} not found."
                                );
                            }

                            if (!argumentEntitiesBySortOrder.TryGetValue(k, out var argumentEntity))
                            {
                                argumentEntity = new EMS_TERM_RULE_QLF_COND_ARG();
                                conditionEntity.Arguments.Add(argumentEntity);
                            }

                            argumentEntity.SORTORDER = k;
                            argumentEntity.CRITERIAID = argCriteriaId;
                        }
                    }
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
                if (entity.AwardTypes.All(x => x.AWARDTYPECODE != code))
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
                if (entity.Plans.All(x => x.STOCKOPTIONPLANID != id))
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

            // Use the selector that includes proration settings only when viewing a specific termination rule (details page).
            // Otherwise, use the standard selector for the list page.
            var actionSelector = terminationRuleId.HasValue ? ActionWithProrationSelector : ActionSelector;

            var predicate = PredicateBuilder.True<EMS_TERM_RULE>().And(x => x.COMPANYID == companyId);
            if (terminationRuleId.HasValue)
            {
                predicate = predicate.And(x => x.TERMRULEID == terminationRuleId);
            }

            var query = context.EMS_TERM_RULE.AsExpandable().Where(predicate)
                .Select(x => new TerminationRule()
                {
                    Id = (int)x.TERMRULEID,
                    AwardTypes = x.AwardTypes.Select(y => awardTypeSelector.Invoke(y.AWARDTYPECODE).Value).ToList(),
                    Action = actionSelector.Invoke(x.EMS_TERM_RULE_ACTION),
                    TerminationReason = new LookupValueDomain()
                    {
                        Id = (int)x.TERMREASONLOOKUPID,
                        Value = x.BS__LOOKUP_VALUE.VALUE,
                        Description = x.BS__LOOKUP_VALUE.DESCRIPTION
                    },
                    Plans = x.Plans.OrderBy(y => y.BS__EMS_STOCK_OPTION_PLAN.SEQUENCENUM)
                        .Select(y => new LookupValueDomain()
                        {
                            Id = (int)y.STOCKOPTIONPLANID,
                            Value = y.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME,
                            Description = y.BS__EMS_STOCK_OPTION_PLAN.CLIENTPLANNAME,
                        }).ToList(),
                    Qualifications = x.Qualifications.OrderBy(y => y.SORTORDER)
                        .Select(y => new Qualification()
                        {
                            Id = (int)y.QUALIFICATIONID,
                            Action = actionSelector.Invoke(y.EMS_TERM_RULE_ACTION),
                            Conditions = y.Conditions.OrderBy(c => c.SORTORDER)
                                .Select(c => new QualificationCondition
                                {
                                    Logic = c.LOGICOPERATOR,
                                    Criteria = CriteriaMetadataSelector.Invoke(c.Criteria),
                                    Operator = c.OPERATOR,
                                    TextValue = c.TEXTVALUE,
                                    NumberValue = c.NUMBERVALUE,
                                    NumberValueUnit = CommonEnumTranslator.CommonDateTypeTranslator.Invoke(c.NUMBERVALUEUNIT),
                                    DateAValue = c.DATEAVALUE,
                                    DateBValue = c.DATEBVALUE,
                                    EquityHolderAttributeId = c.EquityHolderAttribute.ID,
                                    GrantAttributeId = c.GrantAttribute.Id,
                                    FuncArguments = c.Arguments
                                        .Select(a => CriteriaMetadataSelector.Invoke(a.Criteria))
                                        .ToList(),
                                }).ToList(),
                        }).ToList(),
                }).OrderBy(x => x.TerminationReason.Value);

            return query;
        }

        [Trace]
        private void UpdateTerminationAction(EMS_TERM_RULE_ACTION entity, TerminationRuleAction action, int userId)
        {
            if (action is null) throw new ArgumentNullException(nameof(action));
            if (entity is null) throw new ArgumentNullException(nameof(entity));

            entity.TERMINATIONACTION = TerminationEnumTranslator.TranslateComplexTerminationAction(action.TerminationAction);
            entity.GRACEPERIOD = action.GracePeriod;
            entity.GRACEPERIODUNIT = CommonEnumTranslator.MapCommonDateType(action.GracePeriodUnit);
            entity.OPTIONEXPIRATION = action.OptionExpiration;
            entity.OPTIONEXPIRATIONUNIT = CommonEnumTranslator.MapCommonDateType(action.OptionExpirationUnit);
            entity.FLIPTERMTYPELOOKUPID = action.FlipTerminationReason?.Id;

            if (action.ProrationSettings is null)
            {
                if (entity.EMS_TERM_RULE_PRORATION != null)
                {
                    context.Entry(entity.EMS_TERM_RULE_PRORATION).State = EntityState.Deleted;
                }
            }
            else
            {
                if (entity.EMS_TERM_RULE_PRORATION == null)
                {
                    entity.EMS_TERM_RULE_PRORATION = new EMS_TERM_RULE_PRORATION();
                }

                UpdateProrationSettings(entity.EMS_TERM_RULE_PRORATION, action.ProrationSettings, userId);
            }
        }

        [Trace]
        private void UpdateProrationSettings(EMS_TERM_RULE_PRORATION entity, ProrationSettings model, int userId)
        {
            if (model is null) throw new ArgumentNullException(nameof(model));
            if (entity is null) throw new ArgumentNullException(nameof(entity));

            // Update main fields
            entity.CONSTANTRATIOOF = model.ConstantProrationOf;
            entity.TRANCHESPRORATE = model.TranchesToProrate;
            entity.VESTINGONPRORATEDSHARES = model.VestingOnProratedShares;
            entity.ROUNDINGRULE = _planEnumTranslator.TranslateRoundingRule(model.RoundingRule, "EMS_RS_AWARD");
            entity.ROUNDINGBASE = model.RoundingBase;
            entity.TERMINATIONDATEPLUSMONTHS = model.TerminationDatePlusMonths;
            entity.LASTMODDATETIME = DateTime.UtcNow;
            entity.LASTMODUSERID = userId;

            if (model.ConstantProrationOf.HasValue)
            {
                if (entity.EMS_TERM_RULE_PRORATION_LINEAR != null)
                {
                    // Clean up previous state if switching types
                    context.Entry(entity.EMS_TERM_RULE_PRORATION_LINEAR).State = EntityState.Deleted;
                }
            }
            else
            {
                // Handle linear fields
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
                RoundingRule = PlanEnumTranslator.RoundingRuleSelector.Invoke(x.ROUNDINGRULE),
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

        private static readonly Expression<Func<EMS_TERM_RULE_QLF_CRIT, CriteriaMetadata>> CriteriaMetadataSelector =
            x => new CriteriaMetadata()
            {
                CriteriaKey = x.CRITERIAKEY,
                DataType = x.DATATYPE,
            };

        private static readonly Expression<Func<EMS_TERM_RULE_ACTION, TerminationRuleAction>> ActionSelector =
            x => new TerminationRuleAction()
            {
                TerminationAction = TerminationEnumTranslator.TerminationActionSelector.Invoke(x.TERMINATIONACTION).Value,
                GracePeriod = x.GRACEPERIOD,
                GracePeriodUnit = CommonEnumTranslator.CommonDateTypeTranslator.Invoke(x.GRACEPERIODUNIT),
                OptionExpiration = x.OPTIONEXPIRATION,
                OptionExpirationUnit = CommonEnumTranslator.CommonDateTypeTranslator.Invoke(x.OPTIONEXPIRATIONUNIT),
                FlipTerminationReason = LookupDal.LookupValueSelector.Invoke(x.BS__LOOKUP_VALUE),
            };

        private static readonly Expression<Func<EMS_TERM_RULE_ACTION, TerminationRuleAction>> ActionWithProrationSelector =
            x => new TerminationRuleAction()
            {
                TerminationAction = TerminationEnumTranslator.TerminationActionSelector.Invoke(x.TERMINATIONACTION).Value,
                GracePeriod = x.GRACEPERIOD,
                GracePeriodUnit = CommonEnumTranslator.CommonDateTypeTranslator.Invoke(x.GRACEPERIODUNIT),
                OptionExpiration = x.OPTIONEXPIRATION,
                OptionExpirationUnit = CommonEnumTranslator.CommonDateTypeTranslator.Invoke(x.OPTIONEXPIRATIONUNIT),
                FlipTerminationReason = LookupDal.LookupValueSelector.Invoke(x.BS__LOOKUP_VALUE),
                ProrationSettings = x.EMS_TERM_RULE_PRORATION != null
                    ? ProrationSettingsQuery.Invoke(x.EMS_TERM_RULE_PRORATION)
                    : default,
            };
    }
}
