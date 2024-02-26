using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Companies;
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
                ApplyToFRRE = x.APPLYTOFRRE,
                ApplyToTaxFicaRE = x.APPLYTOTAXFICARE,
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
                companyRuleDTO.YearsOfServiceDerivation = rule.YearsOfServiceDerivation.ToInt();
                companyRuleDTO.YearsOfServiceTypeDerivation = rule.YearsOfServiceTypeDerivation;
                companyRuleDTO.GrantHoldingPeriodDerivation = rule.GrantHoldingPeriodDerivation.ToInt();
                companyRuleDTO.GrantHoldingPeriodTypeDerivation = rule.GrantHoldingPeriodTypeDerivation;
                companyRuleDTO.ApplyToFRRE = rule.ApplyToFRRE == "Y" ? true : false;
                companyRuleDTO.ApplyToTaxFicaRE = rule.ApplyToTaxFicaRE == "Y" ? true : false;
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
                ApplyToFRRE = x.APPLYTOFRRE,
                ApplyToTaxFicaRE = x.APPLYTOTAXFICARE,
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
                companyRuleDTO.YearsOfServiceDerivation = rule.YearsOfServiceDerivation.ToInt();
                companyRuleDTO.YearsOfServiceTypeDerivation = rule.YearsOfServiceTypeDerivation;
                companyRuleDTO.GrantHoldingPeriodDerivation = rule.GrantHoldingPeriodDerivation.ToInt();
                companyRuleDTO.GrantHoldingPeriodTypeDerivation = rule.GrantHoldingPeriodTypeDerivation;
                companyRuleDTO.ApplyToFRRE = rule.ApplyToFRRE == "Y" ? true : false;
                companyRuleDTO.ApplyToTaxFicaRE = rule.ApplyToTaxFicaRE == "Y" ? true : false;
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
        public ISaveResult CreateRule(CompanyRuleDTO CompanyRuleDTO, int userId)
        {
            var result = new SaveResult();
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

        private static void MapRulesToEntity(CompanyRuleDTO CompanyRuleDTO, int userId, BS__EMS_COMPANY_RULE CompanyRuleDTOdb)
        {
            CompanyRuleDTOdb.COMPANYID = CompanyRuleDTO.CompanyId;
            CompanyRuleDTOdb.RULEID = CompanyRuleDTO.RuleId;
            CompanyRuleDTOdb.AGERANGETYPE = CompanyRuleDTO.AgeRangeType;
            CompanyRuleDTOdb.AGERANGEFROM = CompanyRuleDTO.AgeRangeFrom;
            CompanyRuleDTOdb.AGERANGETO = CompanyRuleDTO.AgeRangeTo;
            CompanyRuleDTOdb.YEARSOFSERVICETYPE = CompanyRuleDTO.YearsOfServiceType;
            CompanyRuleDTOdb.YEARSOFSERVICEFROM = CompanyRuleDTO.YearsOfServiceFrom;
            CompanyRuleDTOdb.YEARSOFSERVICETO = CompanyRuleDTO.YearsOfServiceTo;
            CompanyRuleDTOdb.GRANTHOLDINGPERIODTYPE = CompanyRuleDTO.GrantHoldingPeriodType;
            CompanyRuleDTOdb.GRANTHOLDINGPERIODFROM = CompanyRuleDTO.GrantHoldingPeriodFrom;
            CompanyRuleDTOdb.GRANTHOLDINGPERIODTO = CompanyRuleDTO.GrantHoldingPeriodTo;
            CompanyRuleDTOdb.AGERANGEDERIVATION = CompanyRuleDTO.AgeRangeDerivation;
            CompanyRuleDTOdb.AGERANGETYPEDERIVATION = CompanyRuleDTO.AgeRangeTypeDerivation;
            CompanyRuleDTOdb.YEARSOFSERVICEDERIVATION = CompanyRuleDTO.YearsOfServiceDerivation;
            CompanyRuleDTOdb.YEARSOFSERVICETYPEDERIVATION = CompanyRuleDTO.YearsOfServiceTypeDerivation;
            CompanyRuleDTOdb.GRANTHOLDINGPERIODDERIVATION = CompanyRuleDTO.GrantHoldingPeriodDerivation;
            CompanyRuleDTOdb.GRANTHOLDINGPERIODTYPEDERIVATION = CompanyRuleDTO.GrantHoldingPeriodTypeDerivation;
            CompanyRuleDTOdb.APPLYTOFRRE = CompanyRuleDTO.ApplyToFRRE ? "Y" : "N";
            CompanyRuleDTOdb.APPLYTOTAXFICARE = CompanyRuleDTO.ApplyToTaxFicaRE ? "Y" : "N";
            CompanyRuleDTOdb.CREATEDBYUSERID = userId;
            CompanyRuleDTOdb.LASTMODUSERID = userId;
        }

        /// <summary>
        ///  Delete Company level plan's rule.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<ISaveResult> DeleteCompanyLevelPlanRuleAsync(int companyId, Guid ruleId)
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

        /// <summary>
        /// Get the company level plan's rule(s).
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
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

            return rule == default ? (Guid.Empty, string.Empty) : (rule.ruleId, string.Join(",", rule.planNames));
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
    }
}