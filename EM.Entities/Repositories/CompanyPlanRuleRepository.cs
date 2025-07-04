using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Companies;
using EM.DTO.Plans;
using EM.Entities.BatchStatus;
using EM.Entities.Companies;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using Datadog.Trace.Annotations;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Z.EntityFramework.Plus;
using EM.BusinessLogic.Plans;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EM.Entities.Repositories
{
    public class CompanyPlanRuleRepository : SessionInfoRepository, ICompanyPlanRuleRepository
    {
        private const string RuleNotFound = "Could not find the rule to delete.";

        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<CompanyPlanRuleRepository>();

        public CompanyPlanRuleRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        public string GetRuleId(long RuleUid)
        {
            return context.BS__EMS_COMPANY_RULE.FirstOrDefault(y => y.RULEUID == RuleUid)?.RULEID;
        }
        public List<CompanyRuleDTO> GetRules(int companyID)
        {
            var rules = context.BS__EMS_COMPANY_RULE.Where(a => a.COMPANYID == companyID).OrderBy(x => x.CREATIONDATE).Select(
                x => new
                {
                    RuleUID = x.RULEUID,
                    CompanyId = x.COMPANYID,
                    RuleId = x.RULEID,
                    AgeRangeType = x.AGERANGETYPE,
                    AgeRangeFrom = x.AGERANGEFROM,
                    AgeRangeTo = x.AGERANGETO,
                    YearsOfServiceType = x.YEARSOFSERVICETYPE,
                    YearsOfServiceFrom = x.YEARSOFSERVICEFROM,
                    YearsOfServiceTo = x.YEARSOFSERVICETO,
                    GrantHoldingPeriodType = x.GRANTHOLDINGPERIODTYPE,
                    GrantHoldingPeriodFrom = x.GRANTHOLDINGPERIODFROM,
                    GrantHoldingPeriodTo = x.GRANTHOLDINGPERIODTO,
                    GrantDate = x.GRANTDATE,
                    GrantDateSelectionType = x.GRANTDATESELECTIONTYPE,
                    ApplyToFRRE = x.APPLYTOFRRE,
                    ApplyToTaxFicaRE = x.APPLYTOTAXATIONRE,
                    AgeRangeDerivation = x.AGERANGEDERIVATION,
                    AgeRangeTypeDerivation = x.AGERANGETYPEDERIVATION,
                    YearsOfServiceDerivation = x.YEARSOFSERVICEDERIVATION,
                    YearsOfServiceTypeDerivation = x.YEARSOFSERVICETYPEDERIVATION,
                    GrantHoldingPeriodDerivation = x.GRANTHOLDINGPERIODDERIVATION,
                    GrantHoldingPeriodTypeDerivation = x.GRANTHOLDINGPERIODTYPEDERIVATION,
                    CompanyRuleDTOGrantTypeMappings = x.BS__EMS_RULE_GRANT_TYPE_MAPPING
                        .Join(context.EMS_AWARD_TYPES,
                            mapping => mapping.EMSAWARDTYPEID,
                            awardType => awardType.EMSAWARDTYPEID,
                            (mapping, awardType) => new
                            {
                                mapping,
                                awardType
                            })
                        .Select(joinResult => new
                        {
                            AwardTypeId = joinResult.mapping.EMSAWARDTYPEID,
                            AwardTypeValue = joinResult.awardType.SECONDARYCODE
                        })
                        .ToList(),
                    ParticipantAttributes = context.BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING
                        .Where(y => y.RULEUID == x.RULEUID)
                        .Join(context.EMS_EQUITYHOLDER_ATTRIBUTE,
                        paMapping => paMapping.EQUITYHOLDERATTRIBUTEID,
                        participantAttribute => participantAttribute.ID,
                        (paMapping, participantAttribute) => new
                        {
                            paMapping,
                            participantAttribute
                        })
                        .GroupBy(joiningResult => joiningResult.paMapping.EQUITYHOLDERATTRIBUTEID,
                        (key, group) => new
                        {
                            ParticipantAttributeId = key,
                            ParticipantAttributeName = group.Select(y => y.participantAttribute.ATTRIBUTENAME).FirstOrDefault(),
                            ParticipantAttributeValues = group.Select(y => y.paMapping.EQUITYHOLDERATTRIBUTEVALUE).ToList()
                        }).ToList()
                }).ToList();

            List<CompanyRuleDTO> companyRuleDTOs = new List<CompanyRuleDTO>();

            foreach (var rule in rules)
            {
                CompanyRuleDTO companyRuleDTO = new CompanyRuleDTO();
                companyRuleDTO.RuleUID = rule.RuleUID;
                companyRuleDTO.CompanyId = rule.CompanyId.ToInt();
                companyRuleDTO.RuleId = rule.RuleId;
                companyRuleDTO.AgeRangeType = rule.AgeRangeType;
                companyRuleDTO.AgeRangeFrom = rule.AgeRangeFrom?.ToInt();
                companyRuleDTO.AgeRangeTo = rule.AgeRangeTo?.ToInt();
                companyRuleDTO.YearsOfServiceType = rule.YearsOfServiceType;
                companyRuleDTO.YearsOfServiceFrom = rule.YearsOfServiceFrom?.ToInt();
                companyRuleDTO.YearsOfServiceTo = rule.YearsOfServiceTo?.ToInt();
                companyRuleDTO.GrantHoldingPeriodType = rule.GrantHoldingPeriodType;
                companyRuleDTO.GrantHoldingPeriodFrom = rule.GrantHoldingPeriodFrom?.ToInt();
                companyRuleDTO.GrantHoldingPeriodTo = rule.GrantHoldingPeriodTo?.ToInt();
                companyRuleDTO.AgeRangeDerivation = rule.AgeRangeDerivation?.ToInt();
                companyRuleDTO.AgeRangeTypeDerivation = rule.AgeRangeTypeDerivation;
                companyRuleDTO.YearsOfServiceDerivation = rule.YearsOfServiceDerivation?.ToInt();
                companyRuleDTO.YearsOfServiceTypeDerivation = rule.YearsOfServiceTypeDerivation;
                companyRuleDTO.GrantHoldingPeriodDerivation = rule.GrantHoldingPeriodDerivation?.ToInt();
                companyRuleDTO.GrantHoldingPeriodTypeDerivation = rule.GrantHoldingPeriodTypeDerivation;
                companyRuleDTO.GrantDate = rule.GrantDate;
                companyRuleDTO.GrantDateSelectionType = rule.GrantDateSelectionType;
                companyRuleDTO.ApplyToFRRE = rule.ApplyToFRRE == "Y" ? true : false;
                companyRuleDTO.ApplyToTaxationRE = rule.ApplyToTaxFicaRE == "Y" ? true : false;
                companyRuleDTO.CompanyRuleGrantTypeMappings = new List<CompanyRuleGrantTypeMappingDTO>();
                foreach (var awardType in rule.CompanyRuleDTOGrantTypeMappings)
                {
                    var awd = new CompanyRuleGrantTypeMappingDTO()
                    {
                        EMSAwardTypeID = awardType.AwardTypeId.ToInt(),
                        AwardTypeName = awardType.AwardTypeValue
                    };
                    companyRuleDTO.CompanyRuleGrantTypeMappings.Add(awd);
                }
                var paMapping = rule.ParticipantAttributes
                    .Select(pa => new EquityHolderAttributeDTO
                    {
                        ParticipantAttributeId = pa.ParticipantAttributeId.ToInt(),
                        ParticipantAttributeName = pa.ParticipantAttributeName,
                        ParticipantAttributeValues = new List<string>(pa.ParticipantAttributeValues)
                    })
                    .ToList();
                companyRuleDTO.ParticipantAttributes = paMapping;

                companyRuleDTOs.Add(companyRuleDTO);
            }

            return companyRuleDTOs;
        }

        public CompanyRuleDTO GetRule(long ruleUID)
        {
            var rule = context.BS__EMS_COMPANY_RULE.Where(a => a.RULEUID == ruleUID).Select(x =>
                new
                {
                    RuleUID = x.RULEUID,
                    CompanyId = x.COMPANYID,
                    RuleId = x.RULEID,
                    AgeRangeType = x.AGERANGETYPE,
                    AgeRangeFrom = x.AGERANGEFROM,
                    AgeRangeTo = x.AGERANGETO,
                    YearsOfServiceType = x.YEARSOFSERVICETYPE,
                    YearsOfServiceFrom = x.YEARSOFSERVICEFROM,
                    YearsOfServiceTo = x.YEARSOFSERVICETO,
                    GrantHoldingPeriodType = x.GRANTHOLDINGPERIODTYPE,
                    GrantHoldingPeriodFrom = x.GRANTHOLDINGPERIODFROM,
                    GrantHoldingPeriodTo = x.GRANTHOLDINGPERIODTO,
                    GrantDate = x.GRANTDATE,
                    GrantDateSelectionType = x.GRANTDATESELECTIONTYPE,
                    ApplyToFRRE = x.APPLYTOFRRE,
                    ApplyToTaxFicaRE = x.APPLYTOTAXATIONRE,
                    AgeRangeDerivation = x.AGERANGEDERIVATION,
                    AgeRangeTypeDerivation = x.AGERANGETYPEDERIVATION,
                    YearsOfServiceDerivation = x.YEARSOFSERVICEDERIVATION,
                    YearsOfServiceTypeDerivation = x.YEARSOFSERVICETYPEDERIVATION,
                    GrantHoldingPeriodDerivation = x.GRANTHOLDINGPERIODDERIVATION,
                    GrantHoldingPeriodTypeDerivation = x.GRANTHOLDINGPERIODTYPEDERIVATION,
                    CompanyRuleDTOGrantTypeMappings = context.BS__EMS_RULE_GRANT_TYPE_MAPPING
                        .Where(y => y.RULEUID == ruleUID)
                        .Join(context.EMS_AWARD_TYPES,
                            mapping => mapping.EMSAWARDTYPEID,
                            awardType => awardType.EMSAWARDTYPEID,
                            (mapping, awardType) => new
                            {
                                mapping,
                                awardType
                            })
                        .Select(joinResult => new
                        {
                            AwardTypeId = joinResult.mapping.EMSAWARDTYPEID,
                            AwardTypeValue = joinResult.awardType.SECONDARYCODE
                        })
                        .ToList(),
                    ParticipantAttributes = context.BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING
                        .Where(y => y.RULEUID == ruleUID)
                        .Join(context.EMS_EQUITYHOLDER_ATTRIBUTE,
                        paMapping => paMapping.EQUITYHOLDERATTRIBUTEID,
                        participantAttribute => participantAttribute.ID,
                        (paMapping, participantAttribute) => new
                        {
                            paMapping,
                            participantAttribute
                        })
                        .GroupBy(joiningResult => joiningResult.paMapping.EQUITYHOLDERATTRIBUTEID,
                        (key, group) => new
                        {
                            ParticipantAttributeId = key,
                            ParticipantAttributeName = group.Select(y => y.participantAttribute.ATTRIBUTENAME).FirstOrDefault(),
                            ParticipantAttributeValues = group.Select(y => y.paMapping.EQUITYHOLDERATTRIBUTEVALUE).ToList()
                        }).ToList()
                }).AsEnumerable().FirstOrDefault();

            CompanyRuleDTO companyRuleDTO = new CompanyRuleDTO();
            if (rule != null)
            {
                companyRuleDTO.RuleUID = rule.RuleUID;
                companyRuleDTO.CompanyId = rule.CompanyId.ToInt();
                companyRuleDTO.RuleId = rule.RuleId;
                companyRuleDTO.AgeRangeType = rule.AgeRangeType;
                companyRuleDTO.AgeRangeFrom = rule.AgeRangeFrom?.ToInt();
                companyRuleDTO.AgeRangeTo = rule.AgeRangeTo?.ToInt();
                companyRuleDTO.YearsOfServiceType = rule.YearsOfServiceType;
                companyRuleDTO.YearsOfServiceFrom = rule.YearsOfServiceFrom?.ToInt();
                companyRuleDTO.YearsOfServiceTo = rule.YearsOfServiceTo?.ToInt();
                companyRuleDTO.GrantHoldingPeriodType = rule.GrantHoldingPeriodType;
                companyRuleDTO.GrantHoldingPeriodFrom = rule.GrantHoldingPeriodFrom?.ToInt();
                companyRuleDTO.GrantHoldingPeriodTo = rule.GrantHoldingPeriodTo?.ToInt();
                companyRuleDTO.AgeRangeDerivation = rule.AgeRangeDerivation?.ToInt();
                companyRuleDTO.AgeRangeTypeDerivation = rule.AgeRangeTypeDerivation;
                companyRuleDTO.YearsOfServiceDerivation = rule.YearsOfServiceDerivation?.ToInt();
                companyRuleDTO.YearsOfServiceTypeDerivation = rule.YearsOfServiceTypeDerivation;
                companyRuleDTO.GrantHoldingPeriodDerivation = rule.GrantHoldingPeriodDerivation?.ToInt();
                companyRuleDTO.GrantHoldingPeriodTypeDerivation = rule.GrantHoldingPeriodTypeDerivation;
                companyRuleDTO.ApplyToFRRE = rule.ApplyToFRRE == "Y" ? true : false;
                companyRuleDTO.ApplyToTaxationRE = rule.ApplyToTaxFicaRE == "Y" ? true : false;
                companyRuleDTO.GrantDate = rule.GrantDate;
                companyRuleDTO.GrantDateSelectionType = rule.GrantDateSelectionType;
                var companytypemapping = new List<CompanyRuleGrantTypeMappingDTO>();
                foreach (var type in rule.CompanyRuleDTOGrantTypeMappings)
                {
                    var mappingType = new CompanyRuleGrantTypeMappingDTO();
                    mappingType.EMSAwardTypeID = type.AwardTypeId.ToInt();
                    mappingType.AwardTypeName = type.AwardTypeValue;
                    mappingType.RuleUID = ruleUID;
                    companytypemapping.Add(mappingType);
                }
                companyRuleDTO.CompanyRuleGrantTypeMappings = companytypemapping;
                var paMapping = new List<EquityHolderAttributeDTO>();
                foreach (var pa in rule.ParticipantAttributes)
                {
                    var paType = new EquityHolderAttributeDTO();
                    paType.ParticipantAttributeId = pa.ParticipantAttributeId.ToInt();
                    paType.ParticipantAttributeName = pa.ParticipantAttributeName;
                    paType.ParticipantAttributeValues = new List<string>();
                    foreach (string value in pa.ParticipantAttributeValues)
                    {
                        paType.ParticipantAttributeValues.Add(value);
                    }
                    paMapping.Add(paType);
                }
                companyRuleDTO.ParticipantAttributes = paMapping;
            }

            return companyRuleDTO;
        }

        [Trace]
        public ISaveResult<long> CreateRule(CompanyRuleDTO CompanyRuleDTO, int userId)
        {
            var result = new SaveResult<long>();
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var CompanyRuleDTOdb = new BS__EMS_COMPANY_RULE();
                    MapRulesToEntity(CompanyRuleDTO, userId, CompanyRuleDTOdb);
                    context.BS__EMS_COMPANY_RULE.Add(CompanyRuleDTOdb);
                    result.RecordsChanged = context.SaveChanges();
                    result.CreatedIds = new List<long> { CompanyRuleDTOdb.RULEUID };

                    foreach (var ruleGrantTypeMapping in CompanyRuleDTO.CompanyRuleGrantTypeMappings)
                    {
                        var ruleGrantTypeMappingdb = new BS__EMS_RULE_GRANT_TYPE_MAPPING();
                        ruleGrantTypeMappingdb.EMSAWARDTYPEID = ruleGrantTypeMapping.EMSAwardTypeID;
                        ruleGrantTypeMappingdb.RULEUID = CompanyRuleDTOdb.RULEUID;

                        context.BS__EMS_RULE_GRANT_TYPE_MAPPING.Add(ruleGrantTypeMappingdb);
                        context.SaveChanges();
                    }

                    foreach (var paMapping in CompanyRuleDTO.ParticipantAttributes)
                    {
                        foreach (var paValue in paMapping.ParticipantAttributeValues)
                        {
                            var rulePAMappingDb = new BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING();
                            rulePAMappingDb.RULEUID = CompanyRuleDTOdb.RULEUID;
                            rulePAMappingDb.EQUITYHOLDERATTRIBUTEID = paMapping.ParticipantAttributeId;
                            rulePAMappingDb.EQUITYHOLDERATTRIBUTEVALUE = paValue;

                            context.BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING.Add(rulePAMappingDb);
                            context.SaveChanges();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error creating company rule");
                    result.Errors.Add("Error creating company rule");
                    trans.Rollback();
                    return result;
                }

                result.RecordsChanged += context.SaveChanges();
                trans.Commit();
            }

            return result;
        }

        [Trace]
        public async Task<ISaveResult> UpdateRule(CompanyRuleDTO CompanyRuleDTO, int userId)
        {
            var result = new SaveResult();
            if (CompanyRuleDTO != null)
            {
                List<PlanRuleDTO> impactedPlanRulesDTOS = new List<PlanRuleDTO>();
                using (var trans = context.Database.BeginTransaction())
                {
                    try
                    {
                        var CompanyRuleDTOdb =
                            context.BS__EMS_COMPANY_RULE.FirstOrDefault(
                                x => x.RULEUID == CompanyRuleDTO.RuleUID);
                        if (CompanyRuleDTOdb == null)
                        {
                            result.AddError("Cannot find company rule");
                            return result;
                        }

                        MapRulesToEntity(CompanyRuleDTO, userId, CompanyRuleDTOdb);
                        result.RecordsChanged = await context.SaveChangesAsync();

                        //delete existing grant types and re-add
                        var typesmapped =
                            context.BS__EMS_RULE_GRANT_TYPE_MAPPING.Where(x => x.RULEUID == CompanyRuleDTO.RuleUID);
                        context.BS__EMS_RULE_GRANT_TYPE_MAPPING.RemoveRange(typesmapped);
                        await context.SaveChangesAsync();

                        foreach (var ruleGrantTypeMapping in CompanyRuleDTO.CompanyRuleGrantTypeMappings)
                        {
                            var ruleGrantTypeMappingdb = new BS__EMS_RULE_GRANT_TYPE_MAPPING();
                            ruleGrantTypeMappingdb.EMSAWARDTYPEID = ruleGrantTypeMapping.EMSAwardTypeID;
                            ruleGrantTypeMappingdb.RULEUID = CompanyRuleDTOdb.RULEUID;

                            context.BS__EMS_RULE_GRANT_TYPE_MAPPING.Add(ruleGrantTypeMappingdb);
                            await context.SaveChangesAsync();
                        }

                        //delete existing values for a specific participantID and RULEUID types and re-add
                        var paMapped = context.BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING.Where(x => x.RULEUID == CompanyRuleDTO.RuleUID);

                        foreach (var pa in CompanyRuleDTO.ParticipantAttributes)
                        {
                            var paMappingsToRemove = paMapped.Where(x => x.EQUITYHOLDERATTRIBUTEID == pa.ParticipantAttributeId);
                            context.BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING.RemoveRange(paMappingsToRemove);
                            await context.SaveChangesAsync();
                        }


                        foreach (var paMapping in CompanyRuleDTO.ParticipantAttributes.SelectMany(mapping => mapping.ParticipantAttributeValues.Select(value => new { Mapping = mapping, Value = value })))
                        {
                            var rulePAMappingDb = new BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING();
                            rulePAMappingDb.RULEUID = CompanyRuleDTO.RuleUID;
                            rulePAMappingDb.EQUITYHOLDERATTRIBUTEID = paMapping.Mapping.ParticipantAttributeId;
                            rulePAMappingDb.EQUITYHOLDERATTRIBUTEVALUE = paMapping.Value;

                            context.BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING.Add(rulePAMappingDb);
                        }

                        await context.SaveChangesAsync();

                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Error updating company rule");
                        result.Errors.Add("Error updating company rule");
                        trans.Rollback();
                        return result;
                    }
                    trans.Commit();

                }
            }

            return result;
        }

        [Trace]
        public async Task<ISaveResult> RecalculateCompanyRules(int companyId, int userId, long[] ruleUids)
        {
            var result = new SaveResult();
            try
            {
                //FOR ALL PLANS
                var plans = context.BS__EMS_STOCK_OPTION_PLANS
                .Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId)
                .Select(x => x.STOCKOPTIONPLANID)
                .ToList();

                if (plans.Any())
                {
                    var distinctPlanIds = plans.Distinct();
                    var planRules = context.BS__EMS_PLAN_COMPANY_RULE
                        .Where(p => distinctPlanIds.Contains(p.STOCKOPTIONPLANID))
                        .ToList();

                    foreach (var planId in distinctPlanIds)
                    {
                        var planRulesForPlan = planRules.Where(pr => pr.STOCKOPTIONPLANID == planId);
                        var planRulesForPlanToupdate = planRules.Where(pr => pr.STOCKOPTIONPLANID == planId && ruleUids.Contains(pr.RULEUID));
                        await PlanRulesUpdate(companyId, userId, planId, planRulesForPlan, planRulesForPlanToupdate);
                    }

                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in re-calculating rule");
                result.Errors.Add("Error in re-calculating rule");
                return result;
            }

            return result;
        }
        /// <inheritdoc cref="ICompanyPlanRuleRepository.SaveShareSettings"/>

        [Trace]
        public async Task<ISaveResult> SaveShareSettings(PlanRetirementEligibilitySetting planRetirementEligibilitySetting, long companyId, long userId)
        {
            var result = new SaveResult();
            try
            {
                string prorationType = planRetirementEligibilitySetting.ProrationType.HasValue ? PlanEnumTranslator.TranslateProrationType(planRetirementEligibilitySetting.ProrationType.Value) : null;
                string eligibleSharesSetting = PlanEnumTranslator.TranslateTranchesProRate(planRetirementEligibilitySetting.TranchesProRate);
                var plan = context.EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS.FirstOrDefault(x => x.PLANID == planRetirementEligibilitySetting.PlanId && x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId);

                if (plan is null)
                {
                    plan = new EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS();
                    context.EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS.Add(plan);
                }

                plan.PLANID = planRetirementEligibilitySetting.PlanId;
                plan.ELIGIBLESHARESSETTING = eligibleSharesSetting;
                plan.PRORATIONTYPE = prorationType;
                plan.CONSTANTRATIOOF = planRetirementEligibilitySetting.ConstantRatioOf;
                plan.NUMERATORROUNDING = planRetirementEligibilitySetting.NumeratorRounding;
                plan.NUMERATORSTARTDATE = planRetirementEligibilitySetting.NumeratorStartDate;
                plan.NUMERATORENDDATE = planRetirementEligibilitySetting.NumeratorEndDate;
                plan.NUMERATORSTARTDATE = planRetirementEligibilitySetting.NumeratorStartDate;
                plan.NUMERATORSTARTDATETYPE = planRetirementEligibilitySetting.NumeratorStartDateType;
                plan.DENOMINATORSTARTDATE = planRetirementEligibilitySetting.DenominatorStartDate;
                plan.DENOMINATORENDDATE = planRetirementEligibilitySetting.DenominatorEndDate;
                plan.DENOMINATORSTARTDATETYPE = planRetirementEligibilitySetting.DenominatorStartDateType;
                plan.DENOMINATORENDDATETYPE = planRetirementEligibilitySetting.DenominatorEndDateType;
                plan.DENOMINATORROUNDING = planRetirementEligibilitySetting.DenominatorRounding;
                plan.MONTHSCONSTANT = planRetirementEligibilitySetting.MonthsConstant;
                plan.INCLUDEENDDATEINPRORATION = planRetirementEligibilitySetting.IncludeEndDateInProrationPeriod ? "Y" : "N";
                plan.LASTMODUSERID = userId;
                plan.LASTMODDATETIME = DateTime.Now;

                result.RecordsChanged = await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in saving share settings");
                result.Errors.Add("Error in saving share settings");
                return result;
            }

            return result;
        }

        private async Task PlanRulesUpdate(int companyId, int userId, decimal planId, IEnumerable<BS__EMS_PLAN_COMPANY_RULE> planRulesForPlan, IEnumerable<BS__EMS_PLAN_COMPANY_RULE> planRulesForPlanToupdate)
        {
            if (planRulesForPlanToupdate.Any())
            {
                // Find the least priority number for the current plan and then ger ids greater or equal
                var leastPriorityNumber = planRulesForPlanToupdate.Min(x => x.PRIORITYOFRULE);
                var ruleuids = planRulesForPlan
                    .Where(x => x.PRIORITYOFRULE >= leastPriorityNumber).Select(x => x.RULEUID).ToList();

                foreach (var ruleidinplan in ruleuids)
                {
                    var p1 = new OracleParameter("ruleuid", OracleDbType.Decimal, ruleidinplan, ParameterDirection.Input);
                    var p2 = new OracleParameter("companyId", companyId);
                    var parameters = new object[] { p1, p2 };
                    await context.Database.ExecuteSqlCommandAsync("UPDATE BS__EMS_OPTION_GRANT SET RETELIGIBILITYDATE = NULL, RULEUID = NULL WHERE RULEUID = :ruleuid and COMPANYID=:companyId", parameters);
                    await context.Database.ExecuteSqlCommandAsync("UPDATE EMS_RS_AWARD SET RETELIGIBILITYDATE = NULL, RULEUID = NULL WHERE RULEUID = :ruleuid and COMPANYID=:companyId", parameters);
                    await context.Database.ExecuteSqlCommandAsync("UPDATE EMS_RS_AWARD SET TAXATIONREDATE = NULL, TAXATIONRULEUID = NULL  WHERE TAXATIONRULEUID = :ruleuid and COMPANYID=:companyId", parameters);
                }

                if (ruleuids.Count > 0)
                {
                    await InitiateRuleEngine((int)planId, companyId, userId);
                }
            }
        }

        public List<CompanyRuleGrantTypeMappingDTO> GetGrantTypes()
        {
            var awardListEntities = context.EMS_AWARD_TYPES.Distinct(x => x.SECONDARYCODE).Where(y => y.SECONDARYCODE != "DIV" && y.SECONDARYCODE != "DSU" && y.SECONDARYCODE != "PIU").Select(x => new
            {
                AwardTypeName = x.SECONDARYCODE,
                EMSAwardTypeID = x.EMSAWARDTYPEID
            }).ToList();

            List<CompanyRuleGrantTypeMappingDTO> companyRuleGrantTypeMappings =
                new List<CompanyRuleGrantTypeMappingDTO>();
            foreach (var award in awardListEntities)
            {
                CompanyRuleGrantTypeMappingDTO companyRuleGrantTypeMappingDTO = new CompanyRuleGrantTypeMappingDTO();
                companyRuleGrantTypeMappingDTO.AwardTypeName = award.AwardTypeName;
                companyRuleGrantTypeMappingDTO.EMSAwardTypeID = award.EMSAwardTypeID.ToInt();
                companyRuleGrantTypeMappings.Add(companyRuleGrantTypeMappingDTO);
            }

            return companyRuleGrantTypeMappings;
        }

        private static void MapRulesToEntity(CompanyRuleDTO companyRuleDTO, int userId,
            BS__EMS_COMPANY_RULE companyRuleDTOdb)
        {
            companyRuleDTOdb.COMPANYID = companyRuleDTO.CompanyId;
            companyRuleDTOdb.RULEID = companyRuleDTO.RuleId;
            companyRuleDTOdb.AGERANGETYPE = companyRuleDTO.AgeRangeType;
            companyRuleDTOdb.AGERANGEFROM = companyRuleDTO.AgeRangeFrom;
            companyRuleDTOdb.AGERANGETO = companyRuleDTO.AgeRangeTo;
            companyRuleDTOdb.YEARSOFSERVICETYPE = companyRuleDTO.YearsOfServiceType;
            companyRuleDTOdb.YEARSOFSERVICEFROM = companyRuleDTO.YearsOfServiceFrom;
            companyRuleDTOdb.YEARSOFSERVICETO = companyRuleDTO.YearsOfServiceTo;
            companyRuleDTOdb.GRANTHOLDINGPERIODTYPE = companyRuleDTO.GrantHoldingPeriodType;
            companyRuleDTOdb.GRANTHOLDINGPERIODFROM = companyRuleDTO.GrantHoldingPeriodFrom;
            companyRuleDTOdb.GRANTHOLDINGPERIODTO = companyRuleDTO.GrantHoldingPeriodTo;
            companyRuleDTOdb.AGERANGEDERIVATION = companyRuleDTO.AgeRangeDerivation;
            companyRuleDTOdb.AGERANGETYPEDERIVATION = companyRuleDTO.AgeRangeTypeDerivation;
            companyRuleDTOdb.YEARSOFSERVICEDERIVATION = companyRuleDTO.YearsOfServiceDerivation;
            companyRuleDTOdb.YEARSOFSERVICETYPEDERIVATION = companyRuleDTO.YearsOfServiceTypeDerivation;
            companyRuleDTOdb.GRANTHOLDINGPERIODDERIVATION = companyRuleDTO.GrantHoldingPeriodDerivation;
            companyRuleDTOdb.GRANTHOLDINGPERIODTYPEDERIVATION = companyRuleDTO.GrantHoldingPeriodTypeDerivation;
            companyRuleDTOdb.GRANTDATE = companyRuleDTO.GrantDate;
            companyRuleDTOdb.GRANTDATESELECTIONTYPE = companyRuleDTO.GrantDateSelectionType;
            companyRuleDTOdb.APPLYTOFRRE = companyRuleDTO.ApplyToFRRE ? "Y" : "N";
            companyRuleDTOdb.APPLYTOTAXATIONRE = companyRuleDTO.ApplyToTaxationRE ? "Y" : "N";
            companyRuleDTOdb.CREATEDBYUSERID = userId;
            companyRuleDTOdb.LASTMODUSERID = userId;
        }

        /// <inheritdoc cref="ICompanyPlanRuleRepository.DeleteCompanyLevelPlanRuleAsync"/>
        [Trace]
        public async Task<ISaveResult> DeleteCompanyLevelPlanRuleAsync(int companyId, int userId, long ruleId)
        {
            var result = new SaveResult();
            try
            {
                var rule = await GetCompanyLevelPlanRuleQuery(companyId, ruleId).FirstOrDefaultAsync();
                if (rule == default)
                {
                    result.Errors.Add(RuleNotFound);
                    return result;
                }

                context.BS__EMS_COMPANY_RULE.Remove(rule);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting company level plan's rule with id {ruleIds}",
                    string.Join(",", ruleId));
                result.Errors.Add("There was an error while deleting company level plan's rule(s).");
                return result;
            }

            return result;
        }

        /// <inheritdoc cref="ICompanyPlanRuleRepository.GetCompanyLevelPlanRuleAsync"/>
        [Trace]
        public async Task<(long, string)> GetCompanyLevelPlanRuleAsync(int companyId, long ruleId)
        {
            var rule = await GetCompanyLevelPlanRuleQuery(companyId, ruleId).AsNoTracking()
                .Select(s => new
                {
                    ruleId = s.RULEUID,
                    planNames = s.BS__EMS_PLAN_COMPANY_RULE.Select(x => x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME)
                })
                .FirstOrDefaultAsync();

            return rule == default ? (0, string.Empty) : (rule.ruleId, string.Join(", ", rule.planNames));
        }

        /// <summary>
        /// Query the company level plan's rule(s).
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        [Trace]
        private IQueryable<BS__EMS_COMPANY_RULE> GetCompanyLevelPlanRuleQuery(int companyId, long ruleId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_COMPANY_RULE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.RULEUID == ruleId);
            return context.BS__EMS_COMPANY_RULE.AsExpandable()
                .Where(predicate);
        }

        public PlanSettingDTO GetPlanRules(int planId)
        {
            var rules = context.BS__EMS_PLAN_COMPANY_RULE
                .Where(a => a.STOCKOPTIONPLANID == planId).OrderBy(x => x.PRIORITYOFRULE).Select(
                    x => new
                    {
                        RuleUID = x.RULEUID,
                        StockOptionPlanId = x.STOCKOPTIONPLANID,
                        Priority = x.PRIORITYOFRULE,
                        RuleId = x.BS__EMS_Company_Rule.RULEID,
                        CompanyId = x.BS__EMS_Company_Rule.COMPANYID,
                        AgeRangeType = x.BS__EMS_Company_Rule.AGERANGETYPE,
                        AgeRangeFrom = x.BS__EMS_Company_Rule.AGERANGEFROM,
                        AgeRangeTo = x.BS__EMS_Company_Rule.AGERANGETO,
                        YearsOfServiceType = x.BS__EMS_Company_Rule.YEARSOFSERVICETYPE,
                        YearsOfServiceFrom = x.BS__EMS_Company_Rule.YEARSOFSERVICEFROM,
                        YearsOfServiceTo = x.BS__EMS_Company_Rule.YEARSOFSERVICETO,
                        GrantHoldingPeriodType = x.BS__EMS_Company_Rule.GRANTHOLDINGPERIODTYPE,
                        GrantHoldingPeriodFrom = x.BS__EMS_Company_Rule.GRANTHOLDINGPERIODFROM,
                        GrantHoldingPeriodTo = x.BS__EMS_Company_Rule.GRANTHOLDINGPERIODTO,
                        GrantDate = x.BS__EMS_Company_Rule.GRANTDATE,
                        GrantDateSelectionType = x.BS__EMS_Company_Rule.GRANTDATESELECTIONTYPE,
                        ApplyToFRRE = x.BS__EMS_Company_Rule.APPLYTOFRRE,
                        ApplyToTaxFicaRE = x.BS__EMS_Company_Rule.APPLYTOTAXATIONRE,
                        AgeRangeDerivation = x.BS__EMS_Company_Rule.AGERANGEDERIVATION,
                        AgeRangeTypeDerivation = x.BS__EMS_Company_Rule.AGERANGETYPEDERIVATION,
                        YearsOfServiceDerivation = x.BS__EMS_Company_Rule.YEARSOFSERVICEDERIVATION,
                        YearsOfServiceTypeDerivation = x.BS__EMS_Company_Rule.YEARSOFSERVICETYPEDERIVATION,
                        GrantHoldingPeriodDerivation = x.BS__EMS_Company_Rule.GRANTHOLDINGPERIODDERIVATION,
                        GrantHoldingPeriodTypeDerivation = x.BS__EMS_Company_Rule.GRANTHOLDINGPERIODTYPEDERIVATION,
                        CompanyRuleDTOGrantTypeMappings = x.BS__EMS_Company_Rule.BS__EMS_RULE_GRANT_TYPE_MAPPING
                            .Join(context.EMS_AWARD_TYPES,
                                mapping => mapping.EMSAWARDTYPEID,
                                awardType => awardType.EMSAWARDTYPEID,
                                (mapping, awardType) => new
                                {
                                    mapping,
                                    awardType
                                })
                            .Select(joinResult => new
                            {
                                AwardTypeId = joinResult.mapping.EMSAWARDTYPEID,
                                AwardTypeValue = joinResult.awardType.SECONDARYCODE
                            })
                            .ToList(),
                        ParticipantAttributes = context.BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING
                            .Where(y => y.RULEUID == x.RULEUID)
                            .Join(context.EMS_EQUITYHOLDER_ATTRIBUTE,
                                paMapping => paMapping.EQUITYHOLDERATTRIBUTEID,
                                participantAttribute => participantAttribute.ID,
                                (paMapping, participantAttribute) => new
                                {
                                    paMapping,
                                    participantAttribute
                                })
                            .GroupBy(joiningResult => joiningResult.paMapping.EQUITYHOLDERATTRIBUTEID,
                                (key, group) => new
                            {
                                    ParticipantAttributeId = key,
                                    ParticipantAttributeName = group.Select(y => y.participantAttribute.ATTRIBUTENAME).FirstOrDefault(),
                                    ParticipantAttributeValues = group.Select(y => y.paMapping.EQUITYHOLDERATTRIBUTEVALUE).ToList()
                                }).ToList()     
                    }).ToList();

            var retirementEligibilitySetting = context.EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS
                .Where(y => y.PLANID == planId)
                .AsExpandable()
                .AsNoTracking()
                .AsEnumerable()
                .Select(y =>
                {
                    string tranchesProRate = null;
                    switch (y.ELIGIBLESHARESSETTING)
                    {
                        case "F":
                        case "C":
                        case "A":
                            tranchesProRate = "Prorated";
                            break;
                        case "N":
                            tranchesProRate = "OnlyNextVestingDate";
                            break;
                        case "O":
                            tranchesProRate = "OnlyOutstanding";
                            break;
                    }
                    string prorationType = null;
                    switch (y.PRORATIONTYPE)
                    {
                        case "C":
                            prorationType = "Constant";
                            break;
                        case "L":
                            prorationType = "Linear";
                            break;
                    }

                    return new PlanRetirementEligibilitySettingDTO
                    {
                        PlanId = (long)y.PLANID,
                        TranchesProRate = tranchesProRate,
                        TranchesProRateType = y.ELIGIBLESHARESSETTING,
                        ProrationType = prorationType,
                        ConstantRatioOf = (long?)y.CONSTANTRATIOOF,
                        NumeratorRounding = y.NUMERATORROUNDING,    
                        NumeratorStartDate = y.NUMERATORSTARTDATE,
                        NumeratorEndDate = y.NUMERATORENDDATE,
                        NumeratorStartDateType = y.NUMERATORSTARTDATETYPE,
                        DenominatorStartDate = y.DENOMINATORSTARTDATE,
                        DenominatorEndDate = y.DENOMINATORENDDATE,
                        DenominatorStartDateType = y.DENOMINATORSTARTDATETYPE,
                        DenominatorEndDateType = y.DENOMINATORENDDATETYPE,
                        DenominatorRounding = y.DENOMINATORROUNDING,
                        MonthsConstant = y.MONTHSCONSTANT,
                        IncludeEndDateInProrationPeriod = y.INCLUDEENDDATEINPRORATION == "Y" ? true : false,
                    };
                });

            var planSettingDTO = new PlanSettingDTO();
            planSettingDTO.Rules = rules.Select(x => new PlanRuleDTO
            {
                RuleUId = x.RuleUID,
                Priority = (int)x.Priority,
                StockOptionPlanId = (int)x.StockOptionPlanId,
                CompanyRuleDTO = new CompanyRuleDTO
                {
                    RuleId = x.RuleId,
                    RuleUID = x.RuleUID,
                    CompanyId = (int)x.CompanyId,
                    AgeRangeType = x.AgeRangeType,
                    AgeRangeFrom = (int?)x.AgeRangeFrom,
                    AgeRangeTo = (int?)x.AgeRangeTo,
                    YearsOfServiceType = x.YearsOfServiceType,
                    YearsOfServiceFrom = (int?)x.YearsOfServiceFrom,
                    YearsOfServiceTo = (int?)x.YearsOfServiceTo,
                    GrantHoldingPeriodType = x.GrantHoldingPeriodType,
                    GrantHoldingPeriodFrom = (int?)x.GrantHoldingPeriodFrom,
                    GrantHoldingPeriodTo = (int?)x.GrantHoldingPeriodTo,
                    GrantDate = x.GrantDate,
                    GrantDateSelectionType = x.GrantDateSelectionType,
                    ApplyToFRRE = x.ApplyToFRRE == "Y" ? true: false,
                    ApplyToTaxationRE = x.ApplyToTaxFicaRE == "Y" ? true : false,
                    AgeRangeDerivation = (int?)x.AgeRangeDerivation,
                    AgeRangeTypeDerivation = x.AgeRangeTypeDerivation,
                    YearsOfServiceDerivation = (int?)x.YearsOfServiceDerivation,
                    YearsOfServiceTypeDerivation = x.YearsOfServiceTypeDerivation,
                    GrantHoldingPeriodDerivation = (int?)x.GrantHoldingPeriodDerivation,
                    GrantHoldingPeriodTypeDerivation = x.GrantHoldingPeriodTypeDerivation,
                    CompanyRuleGrantTypeMappings = x.CompanyRuleDTOGrantTypeMappings?.Select(mapping => new CompanyRuleGrantTypeMappingDTO
                    {
                        EMSAwardTypeID = (int)mapping.AwardTypeId,
                        AwardTypeName = mapping.AwardTypeValue
                    }).ToList(),
                    ParticipantAttributes = x.ParticipantAttributes?.Select(attribute => new EquityHolderAttributeDTO
                    {
                        ParticipantAttributeId = (int)attribute.ParticipantAttributeId,
                        ParticipantAttributeName = attribute.ParticipantAttributeName,
                        ParticipantAttributeValues = attribute.ParticipantAttributeValues.Select(value => value.ToString()).ToList()
                    }).ToList()
                },
            }).ToList();

            planSettingDTO.RetirementEligibilitySetting = retirementEligibilitySetting.FirstOrDefault();

            return planSettingDTO;
        }

        public async Task<ISaveResult> AddRule(List<PlanRuleDTO> newRules, int userId)
        {
            var result = new SaveResult();
            try
            {
                foreach (var newRule in newRules)
                {
                    var planRuleDb = context.BS__EMS_PLAN_COMPANY_RULE
                        .FirstOrDefault(x => x.RULEUID == newRule.RuleUId && x.STOCKOPTIONPLANID == newRule.StockOptionPlanId);

                    if (planRuleDb != null)
                    {
                        planRuleDb.PRIORITYOFRULE = newRule.Priority;
                        planRuleDb.LASTMODUSERID = userId;
                    }
                    else
                    {
                        planRuleDb = new BS__EMS_PLAN_COMPANY_RULE
                        {
                            RULEUID = newRule.RuleUId,
                            STOCKOPTIONPLANID = newRule.StockOptionPlanId,
                            PRIORITYOFRULE = newRule.Priority,
                            CREATEDBYUSERID = userId,
                            LASTMODUSERID = userId
                        };
                        context.BS__EMS_PLAN_COMPANY_RULE.Add(planRuleDb);
                    }
                }

                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error adding plan rule");
                result.Errors.Add("Error adding plan rule");
            }

            return result;
        }
        public async Task<ISaveResult> UpdateGrantRule(List<PlanRuleDTO> planDtos, int companyId, int userId, bool isUpdate = false)
        {
            var result = new SaveResult();
            if (planDtos != null)
            {
                try
                {
                    List<PlanRuleDTO> getRulesIds;
                    if (isUpdate)
                    {
                        var leastPriorityNumber = planDtos.OrderBy(x => x.Priority).FirstOrDefault()?.Priority;
                        getRulesIds = planDtos.Where(x => x.Priority >= leastPriorityNumber).ToList();
                    }
                    else
                    {
                        getRulesIds = planDtos;
                    }

                    var rulesToUpdate = new List<BS__EMS_PLAN_COMPANY_RULE>();
                    var rulesToRemove = new List<BS__EMS_PLAN_COMPANY_RULE>();
                    UpdateGrantRulePrivate(userId, isUpdate, result, getRulesIds, rulesToUpdate, rulesToRemove);

                    await context.SaveChangesAsync();

                    foreach (var rule in getRulesIds)
                    {
                        await UnmapRule(companyId, rule.RuleUId);
                    }

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error updating plan rule");
                    result.Errors.Add("Error updating plan rule");
                }
            }

            return result;
        }

        private void UpdateGrantRulePrivate(int userId, bool isUpdate, SaveResult result, List<PlanRuleDTO> getRulesIds, List<BS__EMS_PLAN_COMPANY_RULE> rulesToUpdate, List<BS__EMS_PLAN_COMPANY_RULE> rulesToRemove)
        {
            foreach (var ruleDto in getRulesIds)
            {
                var rule = context.BS__EMS_PLAN_COMPANY_RULE
                    .FirstOrDefault(x => x.RULEUID == ruleDto.RuleUId && x.STOCKOPTIONPLANID == ruleDto.StockOptionPlanId);

                if (rule != null)
                {
                    if (isUpdate)
                    {
                        rule.PRIORITYOFRULE = ruleDto.Priority;
                        rule.LASTMODUSERID = userId;
                        context.Entry(rule).State = EntityState.Modified;
                        rulesToUpdate.Add(rule);
                    }
                    else
                    {
                        context.Entry(rule).State = EntityState.Deleted;
                        rulesToRemove.Add(rule);
                    }
                }
                else
                {
                    result.Errors.Add($"Rule with RuleUID {ruleDto.RuleUId} and StockOptionPlanId {ruleDto.StockOptionPlanId} not found.");
                }
            }
        }

        public async Task ReCalculateAll(int companyId, int stockOptionPlanId)
        {
            var planRules = context.BS__EMS_PLAN_COMPANY_RULE.Where(x => x.STOCKOPTIONPLANID == stockOptionPlanId).OrderBy(x => x.PRIORITYOFRULE).ToList();
            foreach (var rule in planRules)
            {
                await UnmapRule(companyId, rule.RULEUID);
            }
            await context.SaveChangesAsync();
        }

        private async Task UnmapRule(int companyId, long ruleUId)
        {
            var p1 = new OracleParameter("ruleid", OracleDbType.Int64, ruleUId, ParameterDirection.Input);
            var p2 = new OracleParameter("companyId", companyId);
            var parameters = new object[] { p1, p2 };
            await context.Database.ExecuteSqlCommandAsync("UPDATE BS__EMS_OPTION_GRANT SET RETELIGIBILITYDATE = NULL, RULEUID = NULL WHERE RULEUID = :ruleid and COMPANYID=:companyId", parameters);
            await context.Database.ExecuteSqlCommandAsync("UPDATE EMS_RS_AWARD SET RETELIGIBILITYDATE = NULL, RULEUID = NULL WHERE RULEUID = :ruleid and COMPANYID=:companyId", parameters);
            await context.Database.ExecuteSqlCommandAsync("UPDATE EMS_RS_AWARD SET TAXATIONREDATE = NULL, TAXATIONRULEUID = NULL  WHERE TAXATIONRULEUID = :ruleid and COMPANYID=:companyId", parameters);
        }

        public async Task<ISaveResult> UpdatePriority(PlanRuleDTO planRuleDTO, int userId)
        {
            var result = new SaveResult();
            try
            {
                var planRuleDb = await context.BS__EMS_PLAN_COMPANY_RULE
                    .FirstOrDefaultAsync(x => x.RULEUID == planRuleDTO.RuleUId && x.STOCKOPTIONPLANID == planRuleDTO.StockOptionPlanId);
                if (planRuleDb == null)
                {
                    result.AddError("Cannot find plan rule");
                    Log.Error("Error updating plan rule");
                    return result;
                }

                planRuleDb.PRIORITYOFRULE = planRuleDTO.Priority;
                planRuleDb.LASTMODUSERID = userId;
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error updating plan rule");
                result.Errors.Add("Error updating plan rule");
            }

            return result;
        }


        public async Task<ISaveResult> RemoveRule(PlanRuleDTO planRuleDTO, int userId)
        {
            var result = new SaveResult();
            try
            {
                var planRuleDb = await context.BS__EMS_PLAN_COMPANY_RULE
                    .FirstOrDefaultAsync(x => x.RULEUID == planRuleDTO.RuleUId && x.STOCKOPTIONPLANID == planRuleDTO.StockOptionPlanId);
                if (planRuleDb == null)
                {
                    result.AddError("Cannot find plan rule to remove.");
                    return result;
                }

                context.BS__EMS_PLAN_COMPANY_RULE.Remove(planRuleDb);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error removing plan rule");
                result.Errors.Add("Error removing plan rule");
            }

            return result;
        }
        public Tuple<DateTime?, long?> GetCalculatedGrantREDate(int planId, int grantOrAwardId, bool isAward, bool isTaxRe)
        {
            var inIsAward = isAward ? 'Y' : 'N';
            var inIsTaxRe = isTaxRe ? 'Y' : 'N';
            var oracleParams = new[]
            {
                new OracleParameter("InPlanId", OracleDbType.Decimal) { Value = planId },
                new OracleParameter("InIsAward", OracleDbType.Varchar2) { Value = inIsAward },
                new OracleParameter("InGrantId", OracleDbType.Decimal) { Value = grantOrAwardId },
                new OracleParameter("InIsTaxRE", OracleDbType.Varchar2) { Value = inIsTaxRe },
                new OracleParameter("OutCalculatedREDate", OracleDbType.Date, ParameterDirection.Output),
                new OracleParameter("OutRuleId", OracleDbType.Int64, ParameterDirection.Output) 
            };

            try
            {
                context.Database.ExecuteSqlCommand("BEGIN " + "PKG_RETIREMENT_ELIGIBILITY_RULEENGINE_PROCESS.GET_RETIREMENT_ELIGIBILITY_FOR_GRANT(" +
                                                                    "InPlanId => :InPlanId," +
                                                                    "InIsAward => :InIsAward," +
                                                                    "InGrantId => :InGrantId," +
                                                                    "InIsTaxRE => :InIsTaxRE," +
                                                                    "OutCalculatedREDate => :OutCalculatedREDate," +
                                                                    "OutRuleId => :OutRuleId);" +
                                                                    "END;", oracleParams);

                DateTime? calculatedREDate = null;
                long? ruleUid = null;

                if (oracleParams[4].Value != null)
                {
                    calculatedREDate = DateTime.ParseExact(oracleParams[4].Value.ToString(), "MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    if (oracleParams[5].Value != null)
                    {
                        ruleUid = oracleParams[5].Value.ToInt64();
                    }
                    return Tuple.Create(calculatedREDate, ruleUid);
                }
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Unable to recalculate Retirement Eligibility Date.");
            }
            return null;
        }

        /// <summary>
        /// This calls rule engine for planid and company id
        /// </summary>
        /// <param name="planId"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ISaveResult> InitiateRuleEngine(int planId, int companyId, int userId)
        {
            var result = new SaveResult();
            try
            {

                var today = DateTime.Today;

                var sqlQuery = @"SELECT COUNT(*)
                         FROM BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS
                         WHERE TRIGGEREDBY = :InUserId
                         AND COMPANYID = :InCompanyId
                         AND PLANID = :InPlanId
                         AND STATUS = 1
                         AND TRUNC(STARTTIME) = TRUNC(SYSDATE)";

                var parameters = new[]
                {
                    new OracleParameter("InCompanyId", OracleDbType.Decimal) { Value = companyId },
                    new OracleParameter("InPlanId", OracleDbType.Decimal) { Value = planId },
                    new OracleParameter("InUserId", OracleDbType.Decimal) { Value = userId }
                };

                // Using a new context for the query to ensure up-to-date data
                using (var queryContext = new OracleContext())
                {
                    var count = await queryContext.Database.SqlQuery<int>(sqlQuery, parameters).FirstOrDefaultAsync();

                    if (count > 0)
                    {
                        return result; // return because If already one job is pending to run with status as 0 then that job will handle all the scenarios which new job will do, Hence new job becomes unnecessary if it been triggered by same user for same plan and company id. 
                    }
                }

                // Generate a new PK
                ISequence seq = context.GetSequence("BATCH_SEQ");
                decimal primaryKey = seq.GetNextVal();

                var entity = new BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS
                {
                    BATCHNO = primaryKey,
                    STARTTIME = DateTime.Now,
                    ENDTIME = null,
                    TRIGGEREDBY = userId,
                    COMPANYID = companyId,
                    PLANID = planId,
                    STATUS = 1
                };
                context.BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS.Add(entity);
                result.RecordsChanged += await context.SaveChangesAsync();


                if (result.RecordsChanged > 0)
                {
                    //Batch Parameters
                    var batchParameters = new[]
                    {
                        new OracleParameter("InBatchNo", OracleDbType.Decimal) { Value = entity.BATCHNO },
                        new OracleParameter("InTriggeredBy", OracleDbType.Decimal) { Value = entity.TRIGGEREDBY }
                    };

                    // Fire and forget batch process
                    _ = Task.Run(() =>
                    {
                        using (var contextTask = new OracleContext())
                        {
                            contextTask.Database.ExecuteSqlCommand("BEGIN " +
                                                                     "PKG_RETIREMENT_ELIGIBILITY_RULEENGINE_PROCESS.PROCESS_BATCH(" +
                                                                     "InBatchNo => :InBatchNo," +
                                                                     "InTriggeredBy => :InTriggeredBy);" +
                                                                     "END;", batchParameters);
                        }

                    });
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error applying rule based Retirement Eligibility date.");
                var errorResult = new SaveResult();
                errorResult.Errors.Add("Error applying rule based Retirement Eligibility date.");
                return errorResult;
            }

        }

        public async Task<ISaveResult> SetGrantRetirementEligibilityAsync(List<int> grantIds, int planId, bool isAward,
            int companyId, int userId)
        {
            var result = new SaveResult();
            var isAwardVal = 'N';
            if (isAward)
                isAwardVal = 'Y';
            try
            {
                var inGrantIdsParam = new OracleParameter("InGrantIds", OracleDbType.Decimal)
                {
                    Direction = ParameterDirection.Input,
                    CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                    Value = grantIds.ToArray(),
                    Size = grantIds.Count,
                    ArrayBindSize = grantIds.ToArray(),
                    ArrayBindStatus = Enumerable.Repeat(OracleParameterStatus.Success, grantIds.Count).ToArray()
                };
                var outIsREDateSetParam = new OracleParameter("OutIsREDateSet", OracleDbType.Boolean, ParameterDirection.Output);

                var parameters = new object[]
                {
                    new OracleParameter("InCompanyId", OracleDbType.Decimal) { Value = companyId },
                    new OracleParameter("InPlanId", OracleDbType.Decimal) { Value = planId },
                    new OracleParameter("InUserId", OracleDbType.Decimal) { Value = userId },
                    new OracleParameter("InIsAward", OracleDbType.Char) { Value = isAwardVal },
                    inGrantIdsParam,
                    outIsREDateSetParam
                };
                var queryTask = context.Database.ExecuteSqlCommandAsync("BEGIN " +
                                                                    "PKG_RETIREMENT_ELIGIBILITY_RULEENGINE_PROCESS.SET_RETIREMENT_ELIGIBILITY_FOR_GRANTS(" +
                                                                    "InCompanyId => :InCompanyId," +
                                                                    "InPlanId => :InPlanId," +
                                                                    "InUserId => :InUserId," +
                                                                    "InIsAward => :InIsAward," +
                                                                    "InGrantIds => :InGrantIds," +
                                                                    "OutIsREDateSet => :OutIsREDateSet);" +
                                                                    "END;", parameters);
                Boolean isREDateset = outIsREDateSetParam.Value.ToBool();
                if (!isREDateset)
                {
                    result.Warnings.Add("Blank Retirement Eligibility Date for created grants");
                }

                await Task.WhenAll(queryTask);

                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error applying Retirement Eligibility on Grants.");
                var errorResult = new SaveResult();
                errorResult.Errors.Add("Error applying Retirement Eligibility on Grants.");
                return errorResult;
            }
        }

        [Trace]
        public async Task<IList<string>> GetRERuleByParticipantAttributeId(decimal ParticipantAttributeId)
        {
            var filtersValue = await context.BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING.AsExpandable()
                .Where(x => x.EQUITYHOLDERATTRIBUTEID == ParticipantAttributeId).Select(x => x.BS__EMS_Company_Rule.RULEID)
                .ToListAsync();
            return filtersValue;
        }

        public async Task<Tuple<bool, StringBuilder>> SavePlanRuleAndRecalculate(
            List<PlanRuleDTO> updateRules,
            List<PlanRuleDTO> removeRules,
            List<PlanRuleDTO> newRules,
            int companyId,
            int userId,
            StringBuilder errors)
        {
            var isSuccess = true;

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    if (updateRules.Any())
                    {
                        var updateResult = await UpdateGrantRule(updateRules, companyId, userId, true);
                        isSuccess = updateResult.Errors.Count == 0;
                        if (updateResult.Errors.Count > 0) errors.Append(updateResult.Errors);
                    }

                    if (removeRules.Any())
                    {
                        var removeResult = await UpdateGrantRule(removeRules, companyId, userId, false);
                        isSuccess = isSuccess && removeResult.Errors.Count == 0;
                        if (removeResult.Errors.Count > 0) errors.Append(removeResult.Errors);
                    }

                    if (newRules.Any())
                    {
                        var addResult = await AddRule(newRules, userId);
                        isSuccess = isSuccess && addResult.Errors.Count == 0;
                        if (addResult.Errors.Count > 0) errors.Append(addResult.Errors);
                    }

                    if (!isSuccess)
                    {
                        trans.Rollback();
                        return new Tuple<bool, StringBuilder>(false, errors);
                    }

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error in Save Plan Rule And Recalculate");
                    trans.Rollback();
                    errors.Append(ex.Message);
                    return new Tuple<bool, StringBuilder>(false, errors);
                }
            }

            return new Tuple<bool, StringBuilder>(true, errors);
        }
    }
}