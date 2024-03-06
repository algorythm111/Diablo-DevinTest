using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.DTO.Companies;
using EM.DTO.Plans;
using EM.Entities.Companies;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Z.EntityFramework.Plus;

namespace EM.Entities.Repositories
{
    public class CompanyPlanRuleRepository : SessionInfoRepository, ICompanyPlanRuleRepository
    {
        private const string RuleNotFound = "Could not find the rule to delete.";

        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<CompanyPlanRuleRepository>();
        public CompanyPlanRuleRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        public List<CompanyRuleDTO> GetRules(int companyID)
        {
            var rules = context.BS__EMS_Company_Rule.Where(a => a.ISDELETED != "Y").OrderBy(x => x.CREATIONDATE).Select(x => new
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
                .ToList()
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
                companyRuleDTOs.Add(companyRuleDTO);
            }
            return companyRuleDTOs;
        }
        public CompanyRuleDTO GetRule(Guid ruleUID)
        {
            var rule = context.BS__EMS_Company_Rule.Where(a => a.ISDELETED != "Y" && a.RULEUID == ruleUID).Select(x => new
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
                CompanyRuleDTOGrantTypeMappings = context.BS__EMS_Rule_Grant_Type_Mapping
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
                .ToList()

            }).ToList().FirstOrDefault();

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
            }

            return companyRuleDTO;
        }

        [Transaction]
        public ISaveResult<Guid> CreateRule(CompanyRuleDTO CompanyRuleDTO, int userId)
        {
            var result = new SaveResult<Guid>();
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var CompanyRuleDTOdb = new BS__EMS_COMPANY_RULE();
                    CompanyRuleDTOdb.RULEUID = Guid.NewGuid();
                    CompanyRuleDTOdb.ISDELETED = "N";
                    MapRulesToEntity(CompanyRuleDTO, userId, CompanyRuleDTOdb);
                    context.BS__EMS_Company_Rule.Add(CompanyRuleDTOdb);
                    result.RecordsChanged = context.SaveChanges();
                    result.CreatedIds = new List<Guid> { CompanyRuleDTOdb.RULEUID };

                    foreach (var ruleGrantTypeMapping in CompanyRuleDTO.CompanyRuleGrantTypeMappings)
                    {
                        var ruleGrantTypeMappingdb = new BS__EMS_RULE_GRANT_TYPE_MAPPING();
                        ruleGrantTypeMappingdb.EMSAWARDTYPEID = ruleGrantTypeMapping.EMSAwardTypeID;
                        ruleGrantTypeMappingdb.RULEUID = CompanyRuleDTOdb.RULEUID;

                        context.BS__EMS_Rule_Grant_Type_Mapping.Add(ruleGrantTypeMappingdb);
                        context.SaveChanges();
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

        [Transaction]
        public ISaveResult UpdateRule(CompanyRuleDTO CompanyRuleDTO, int userId)
        {
            var result = new SaveResult();
            if (CompanyRuleDTO != null && CompanyRuleDTO.RuleUID != null)
            {
                using (var trans = context.Database.BeginTransaction())
                {
                    try
                    {
                        var CompanyRuleDTOdb =
                        context.BS__EMS_Company_Rule.FirstOrDefault(
                         x => x.RULEUID == CompanyRuleDTO.RuleUID && x.ISDELETED == "N");
                        if (CompanyRuleDTOdb == null)
                        {
                            result.AddError("Cannot find company rule");
                            return result;
                        }

                        CompanyRuleDTOdb.ISDELETED = "N";
                        MapRulesToEntity(CompanyRuleDTO, userId, CompanyRuleDTOdb);
                        result.RecordsChanged = context.SaveChanges();

                        //delete existing grant types and re-add
                        var typesmapped = context.BS__EMS_Rule_Grant_Type_Mapping.Where(x => x.RULEUID == CompanyRuleDTO.RuleUID);
                        context.BS__EMS_Rule_Grant_Type_Mapping.RemoveRange(typesmapped);
                        context.SaveChanges();

                        foreach (var ruleGrantTypeMapping in CompanyRuleDTO.CompanyRuleGrantTypeMappings)
                        {
                            var ruleGrantTypeMappingdb = new BS__EMS_RULE_GRANT_TYPE_MAPPING();
                            ruleGrantTypeMappingdb.EMSAWARDTYPEID = ruleGrantTypeMapping.EMSAwardTypeID;
                            ruleGrantTypeMappingdb.RULEUID = CompanyRuleDTOdb.RULEUID;

                            context.BS__EMS_Rule_Grant_Type_Mapping.Add(ruleGrantTypeMappingdb);
                            context.SaveChanges();
                        }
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

        public List<CompanyRuleGrantTypeMappingDTO> GetGrantTypes()
        {
            var awardListEntities = context.EMS_AWARD_TYPES.Distinct(x => x.SECONDARYCODE).Select(x => new
            {
                AwardTypeName = x.SECONDARYCODE,
                EMSAwardTypeID = x.EMSAWARDTYPEID
            }).ToList();

            List<CompanyRuleGrantTypeMappingDTO> companyRuleGrantTypeMappings = new List<CompanyRuleGrantTypeMappingDTO>();
            foreach (var award in awardListEntities)
            {
                CompanyRuleGrantTypeMappingDTO companyRuleGrantTypeMappingDTO = new CompanyRuleGrantTypeMappingDTO();
                companyRuleGrantTypeMappingDTO.AwardTypeName = award.AwardTypeName;
                companyRuleGrantTypeMappingDTO.EMSAwardTypeID = award.EMSAwardTypeID.ToInt();
                companyRuleGrantTypeMappings.Add(companyRuleGrantTypeMappingDTO);
            }
            return companyRuleGrantTypeMappings;
        }

        private static void MapRulesToEntity(CompanyRuleDTO companyRuleDTO, int userId, BS__EMS_COMPANY_RULE companyRuleDTOdb)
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
            companyRuleDTOdb.GRANTDATE  = companyRuleDTO.GrantDate;
            companyRuleDTOdb.GRANTDATESELECTIONTYPE  = companyRuleDTO.GrantDateSelectionType;
            companyRuleDTOdb.APPLYTOFRRE = companyRuleDTO.ApplyToFRRE ? "Y" : "N";
            companyRuleDTOdb.APPLYTOTAXATIONRE = companyRuleDTO.ApplyToTaxationRE ? "Y" : "N";
            companyRuleDTOdb.CREATEDBYUSERID = userId;
            companyRuleDTOdb.LASTMODUSERID = userId;
        }

        /// <inheritdoc cref="ICompanyPlanRuleRepository.DeleteCompanyLevelPlanRuleAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeleteCompanyLevelPlanRuleAsync(int companyId, int userId, Guid ruleId)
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
                rule.ISDELETED = "Y";
                rule.LASTMODUSERID = userId;
                rule.LASTMODDATETIME = DateTime.Now;

                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting company level plan's rule with id {ruleIds}", string.Join(",", ruleId));
                result.Errors.Add("There was an error while deleting company level plan's rule(s).");
                return result;
            }
            return result;
        }

        /// <inheritdoc cref="ICompanyPlanRuleRepository.GetCompanyLevelPlanRuleAsync"/>
        [Transaction]
        public async Task<(Guid, string)> GetCompanyLevelPlanRuleAsync(int companyId, Guid ruleId)
        {
            var rule = await GetCompanyLevelPlanRuleQuery(companyId, ruleId).AsNoTracking()
                .Select(s => new
                {
                    ruleId = s.RULEUID,
                    planNames = s.BS__EMS_PLAN_COMPANY_RULE.Select(x => x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME)
                })
                .FirstOrDefaultAsync();

            return rule == default ? (Guid.Empty, string.Empty) : (rule.ruleId, string.Join(", ", rule.planNames));
        }

        /// <summary>
        /// Query the company level plan's rule(s).
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        [Trace]
        private IQueryable<BS__EMS_COMPANY_RULE> GetCompanyLevelPlanRuleQuery(int companyId, Guid ruleId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_COMPANY_RULE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.RULEUID == ruleId);
            predicate = predicate.And(x => x.ISDELETED == "N");
            return context.BS__EMS_Company_Rule.AsExpandable()
                 .Where(predicate);
        }

        public List<PlanRuleDTO> GetPlanRules(int planId)
        {
            var rules = context.BS__EMS_Plan_Company_Rule.Where(a => a.ISDELETED != "Y" && a.STOCKOPTIONPLANID == planId).OrderBy(x => x.CREATIONDATE).Select(x => new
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
                .ToList()
            }).ToList();

            List<PlanRuleDTO> planRuleDTOs = new List<PlanRuleDTO>();

            foreach (var rule in rules)
            {

                CompanyRuleDTO companyRuleDTO = new CompanyRuleDTO();
                companyRuleDTO.RuleUID = rule.RuleUID;
                companyRuleDTO.CompanyId = rule.CompanyId.ToInt();
                companyRuleDTO.RuleId = rule.RuleId;
                companyRuleDTO.AgeRangeType = rule.AgeRangeType;
                companyRuleDTO.AgeRangeFrom = rule.AgeRangeFrom.ToInt();
                companyRuleDTO.AgeRangeTo = rule.AgeRangeTo.ToInt();
                companyRuleDTO.YearsOfServiceType = rule.YearsOfServiceType;
                companyRuleDTO.YearsOfServiceFrom = rule.YearsOfServiceFrom.ToInt();
                companyRuleDTO.YearsOfServiceTo = rule.YearsOfServiceTo.ToInt();
                companyRuleDTO.GrantHoldingPeriodType = rule.GrantHoldingPeriodType;
                companyRuleDTO.GrantHoldingPeriodFrom = rule.GrantHoldingPeriodFrom.ToInt();
                companyRuleDTO.GrantHoldingPeriodTo = rule.GrantHoldingPeriodTo.ToInt();
                companyRuleDTO.AgeRangeDerivation = rule.AgeRangeDerivation.ToInt();
                companyRuleDTO.AgeRangeTypeDerivation = rule.AgeRangeTypeDerivation;
                companyRuleDTO.GrantDate = rule.GrantDate;
                companyRuleDTO.GrantDateSelectionType = rule.GrantDateSelectionType;
                companyRuleDTO.YearsOfServiceDerivation = rule.YearsOfServiceDerivation.ToInt();
                companyRuleDTO.YearsOfServiceTypeDerivation = rule.YearsOfServiceTypeDerivation;
                companyRuleDTO.GrantHoldingPeriodDerivation = rule.GrantHoldingPeriodDerivation.ToInt();
                companyRuleDTO.GrantHoldingPeriodTypeDerivation = rule.GrantHoldingPeriodTypeDerivation;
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
                PlanRuleDTO planRuleDTO = new PlanRuleDTO();
                planRuleDTO.CompanyRuleDTO = companyRuleDTO;
                planRuleDTO.Priority = rule.Priority.ToInt();
                planRuleDTO.RuleUId = rule.RuleUID; 
                planRuleDTO.StockOptionPlanId = rule.StockOptionPlanId.ToInt();
                planRuleDTOs.Add(planRuleDTO);
            }
            return planRuleDTOs;
        }

        public ISaveResult AddRule(PlanRuleDTO planRuleDTO, int userId)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var planRuleDb = new BS__EMS_PLAN_COMPANY_RULE();
                    planRuleDb.RULEUID = planRuleDTO.RuleUId;
                    planRuleDb.STOCKOPTIONPLANID = planRuleDTO.StockOptionPlanId;
                    planRuleDb.PRIORITYOFRULE = planRuleDTO.Priority;
                    planRuleDb.ISDELETED = "N";
                    planRuleDb.CREATEDBYUSERID = userId;
                    planRuleDb.LASTMODUSERID = userId;
                    context.BS__EMS_Plan_Company_Rule.Add(planRuleDb);
                    result.RecordsChanged = context.SaveChanges();

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error creating plan rule");
                    result.Errors.Add("Error creating plan rule");
                    trans.Rollback();
                    return result;
                }

                result.RecordsChanged += context.SaveChanges();
                trans.Commit();
            }
            return result;
        }

        public ISaveResult UpdatePriority(PlanRuleDTO planRuleDTO, int userId)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var planRuleDb =
                        context.BS__EMS_Plan_Company_Rule.FirstOrDefault(
                         x => x.RULEUID == planRuleDTO.RuleUId && x.STOCKOPTIONPLANID == planRuleDTO.StockOptionPlanId && x.ISDELETED == "N");
                    if (planRuleDb == null)
                    {
                        result.AddError("Cannot find plan rule");
                        return result;
                    }
                    planRuleDb.PRIORITYOFRULE = planRuleDTO.Priority;
                    planRuleDb.ISDELETED = "N";
                    planRuleDb.LASTMODUSERID = userId;
                    result.RecordsChanged = context.SaveChanges();

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error creating plan rule");
                    result.Errors.Add("Error creating plan rule");
                    trans.Rollback();
                    return result;
                }

                result.RecordsChanged += context.SaveChanges();
                trans.Commit();
            }
            return result;
        }

        public ISaveResult RemoveRule(PlanRuleDTO planRuleDTO, int userId)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var planRuleDb =
                        context.BS__EMS_Plan_Company_Rule.FirstOrDefault(
                         x => x.RULEUID == planRuleDTO.RuleUId && x.STOCKOPTIONPLANID == planRuleDTO.StockOptionPlanId && x.ISDELETED == "N");
                    if (planRuleDb == null)
                    {
                        result.AddError("Cannot find plan rule to remove.");
                        return result;
                    }
                    planRuleDb.ISDELETED = "Y";
                    planRuleDb.LASTMODUSERID = userId;
                    result.RecordsChanged = context.SaveChanges();

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error removing plan rule");
                    result.Errors.Add("Error removing plan rule");
                    trans.Rollback();
                    return result;
                }

                result.RecordsChanged += context.SaveChanges();
                trans.Commit();
            }
            return result;
        }
    }
}