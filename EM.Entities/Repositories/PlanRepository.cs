using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.DTO.Documents.Enums;
using EM.Entities.Awards;
using EM.Entities.Enums;
using EM.Entities.Helpers;
using EM.Entities.Plans;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using NewRelic.Api.Agent;
using Oracle.ManagedDataAccess.Client;

namespace EM.Entities.Repositories
{
    public class PlanRepository : SessionInfoRepository, IPlanRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<PlanRepository>();
        private readonly ISecuritiesRepository _securitiesRepository;
        private readonly IAwardRepository _awardRepository;
        private readonly IDocumentManagementRepository _documentManagementRepository;
        private readonly ICompanyRepository _companyRepo;

        public PlanRepository(
            IOracleContext databaseContext,
            ISecuritiesRepository securitiesRepository,
            IAwardRepository awardRepository,
            IDocumentManagementRepository documentManagementRepository,
            ICompanyRepository companyRepository
            ) : base(databaseContext)
        {
            _securitiesRepository = securitiesRepository;
            _awardRepository = awardRepository;
            _documentManagementRepository = documentManagementRepository;
            _companyRepo = companyRepository;
        }

        [Transaction]
        public int PlansWithoutFMVRecords(int companyId)
        {
            //TODO - EF this up
            var count =
                context.Database.SqlQuery<decimal>(
                    "SELECT COUNT(*) FROM (SELECT STOCKOPTIONPLANID, FMVTYPE FROM BS__EMS_STOCK_OPTION_PLAN P, EMS_PLAN_FMV_DEFINITION_TYPE T, BS__EMS_SECURITIES S WHERE P.SECURITYID = S.SECURITYID AND S.COMPANYID = :COMPANYID AND T.CATEGORY NOT IN ('A','E')) C, EMS_PLAN_FMV_DEFINITION D WHERE D.FMVTYPE (+) = C.FMVTYPE AND D.STOCKOPTIONPLANID(+) = C.STOCKOPTIONPLANID AND D.FMVTYPE IS NULL",
                    companyId).FirstOrDefault().ToInt();

            return count;
        }

        [Transaction]
        public int PlansWithoutexercisePaymentRounding(int companyId)
        {
            //TODO - EF this up
            var count =
                context.Database.SqlQuery<decimal>(
                    "SELECT COUNT(*) FROM (SELECT STOCKOPTIONPLANID, ROUNDINGPURPOSECODE FROM BS__EMS_STOCK_OPTION_PLAN P, EMS_ROUNDING_PURPOSE  T, BS__EMS_SECURITIES S WHERE P.SECURITYID = S.SECURITYID AND S.COMPANYID = :COMPANYID AND ROUNDINGCATEGORY='P' AND   ROUNDINGPURPOSECODE <> 3) C, EMS_ROUNDING D WHERE D.ROUNDINGPURPOSECODE (+) = C.ROUNDINGPURPOSECODE AND D.STOCKOPTIONPLANID(+) = C.STOCKOPTIONPLANID AND D.SHPAYRESCODE IS NULL AND D.RULE IS NULL",
                    companyId).FirstOrDefault().ToInt();

            return count;

        }

        [Transaction]
        public List<StockIncentivePlan> GetPlans(int companyId, bool includeProposed = false)
        {
            var plans = QueryPlans(companyId, null) ?? new List<StockIncentivePlan>();
            if (includeProposed)
            {
                var proposedPlans = QueryProposedPlans(companyId, null) ?? new List<StockIncentivePlan>();
                plans.AddRange(proposedPlans);
            }

            return plans;

        }

        [Transaction]
        public StockIncentivePlan GetPlan(int planId, int companyId, bool isProposed)
        {
            var plan = isProposed
                ? QueryProposedPlans(companyId, planId).FirstOrDefault() ?? new StockIncentivePlan()
                : QueryPlans(companyId, planId).FirstOrDefault() ?? new StockIncentivePlan();
            return plan;
        }

        [Transaction]
        public string GetPlanSecurityCurrency(int planId, int companyId)
        {
            // Do we need to union this with proposed plans?

            return context.BS__EMS_STOCK_OPTION_PLANS.AsExpandable()
                .FirstOrDefault(x => x.BS__EMS_SECURITIES.COMPANYID == companyId 
                    && x.STOCKOPTIONPLANID == planId)?.BS__EMS_SECURITIES?.STOCKEXCHANGECURRENCY;
        }

        [Transaction]
        public List<GrantNamingRule> GetPlanOptionGrantNamingRules(int planId, int companyId, bool isProposed)
        {
            if (isProposed)
            {
                return GetProposedPlanOptionGrantNamingRules(planId, companyId);
            }
            // intentionally leaving out P, as that is plan level and only options are stored in Grant Naming Rules
            var planLevelSettings = context.BS__EMS_STOCK_OPTION_PLANS
                .Where(
                    x => x.STOCKOPTIONPLANID == planId && x.BS__EMS_SECURITIES.COMPANYID == companyId).Select(x => new
                    {
                        GrantNumberLocation = x.NEXTGRANTNBRLOCATION,
                        GrantPrefixLocation = x.GRANTNBRPREFIXLOCATION,
                        GrantSuffixLocation = x.GRANTNBRSUFFIXLOCATION
                    }).First();


            var entities = from nextnums in context.BS__EMS_OPTION_GRANT_NEXT_NUMS
                           where nextnums.STOCKOPTIONPLANID == planId
                                 && nextnums.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId && nextnums.OPTIONTYPECODE.Trim() != "Plan"
                           select new
                           {
                               NextNumber = nextnums.NEXTNUMBER,
                               OptionCode = nextnums.OPTIONTYPECODE
                           };


            var namingRules = new List<GrantNamingRule>();
            var translator = new AwardEnumTranslator();
            var isPIUEnabled = _companyRepo.IsPIUEnabled(companyId);
            // get next number for options only, next number for plan stored elsewhere
            foreach (var entity in entities.ToList())
            {
                var rule = new GrantNamingRule();
                rule.NextNumber = planLevelSettings.GrantNumberLocation == "O" ? entity.NextNumber.ToInt() : (int?)null;
                rule.AwardType = translator.TranslateAwardType(entity.OptionCode);

                if (isPIUEnabled || entity.OptionCode.Trim() != "PIU")
                {
                    namingRules.Add(rule);
                }
            }


            var namingEntities = GetPlanProvisionsQuery(companyId, planId).Select(x => new
            {
                OptionCode = x.OPTIONTYPECODE,
                Prefix = x.GRANTNBRPREFIX,
                Suffix = x.GRANTNBRSUFFIX
            }).ToList();

            if (!isPIUEnabled)
            {
                namingEntities.Remove(namingEntities.Find(x => x.OptionCode == "PIU"));
            }
            // get prefix and suffix for options only, plan level stored elsewhere
            foreach (var entity in namingEntities)
            {
                var awardType = translator.TranslateAwardType(entity.OptionCode);
                var rule = namingRules.FirstOrDefault(x => x.AwardType == awardType);
                if (rule != null)
                {
                    rule.Prefix = planLevelSettings.GrantPrefixLocation == "O" ? entity.Prefix : "";
                    rule.Suffix = planLevelSettings.GrantSuffixLocation == "O" ? entity.Suffix : "";
                }
                else
                {
                    rule = new GrantNamingRule();
                    rule.AwardType = awardType;
                    rule.Prefix = planLevelSettings.GrantPrefixLocation == "O" ? entity.Prefix : "";
                    rule.Suffix = planLevelSettings.GrantSuffixLocation == "O" ? entity.Suffix : "";
                    namingRules.Add(rule);
                }
            }
            return namingRules;
        }

        [Transaction]
        public List<PlanProvision> GetPlanProvisions(int planId, int companyId, bool isProposed)
        {
            var qry = isProposed
                ? GetProposedPlanProvisionsQuery(companyId, planId)
                    .Select(x => new
                    {
                        OptionCode = x.OPTIONTYPECODE,
                        AllowEarlyExercise = x.ALLOWEARLYEXERCISE == "Y",
                        RequireExerciseApproval = x.REQUIREEXERCISEAPPROVAL == "Y",
                        ExpirationDays = x.EXPIRATIONDAYS,
                        ExpirationMonths = x.EXPIRATIONMONTHS,
                        ExpirationYears = x.EXPIRATIONYEARS
                    })
                : GetPlanProvisionsQuery(companyId, planId)
                    .Select(x => new
                    {
                        OptionCode = x.OPTIONTYPECODE,
                        AllowEarlyExercise = x.ALLOWEARLYEXERCISE == "Y",
                        RequireExerciseApproval = x.REQUIREEXERCISEAPPROVAL == "Y",
                        ExpirationDays = x.EXPIRATIONDAYS,
                        ExpirationMonths = x.EXPIRATIONMONTHS,
                        ExpirationYears = x.EXPIRATIONYEARS
                    });
            var entities = qry.ToList();

            var provisions = new List<PlanProvision>();
            var translator = new AwardEnumTranslator();
            foreach (var entity in entities)
            {
                // P is a hard coded value from sys that means "plan" level instead of an award type
                // which we don't care about here. 
                if (entity.OptionCode == "p") continue;

                var provision = new PlanProvision();
                provision.AllowEarlyExercise = entity.AllowEarlyExercise;
                provision.RequireExerciseApproval = entity.RequireExerciseApproval;
                provision.ExpirationDays = entity.ExpirationDays.ToInt();
                provision.ExpirationMonths = entity.ExpirationMonths.ToInt();
                provision.ExpirationYears = entity.ExpirationYears.ToInt();
                provision.AwardType = translator.TranslateAwardType(entity.OptionCode);

                provisions.Add(provision);
            }


            return provisions;
        }

        [Trace]
        private IQueryable<BS__EMS_STK_OPT_PLAN_PROVISION> GetPlanProvisionsQuery(int companyId, int planId)
        {
            var optionCodesFilter = new string[] { "PSA", "UKA", "UKU" };

            return context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Where(
                     x =>
                         x.STOCKOPTIONPLANID == planId &&
                         x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId)
                                                    .Where(x => !optionCodesFilter.Contains(x.OPTIONTYPECODE));
        }

        [Transaction]
        public List<FairMarketValueDefinition> GetFairMarketValueDefinitions(int planId, int companyId)
        {
            var entities =
                context.EMS_PLAN_FMV_DEFINITIONS.Where(
                    x =>
                        x.STOCKOPTIONPLANID == planId &&
                        x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId)
                    .OrderBy(dt => dt.EMS_PLAN_FMV_DEFINITION_TYPE.SORTORDER)
                    .Select(x => new
                    {
                        BasisCode = x.FMVBASIS,
                        DayRuleCode = x.FMVDAYRULE,
                        ExchangeClosedCode = x.FMVCLOSEDMARKETRULE,
                        Category = x.EMS_PLAN_FMV_DEFINITION_TYPE.CATEGORY,
                        Description = x.EMS_PLAN_FMV_DEFINITION_TYPE.FMVDESCRIPTION
                    });

            var translator = new PlanEnumTranslator();
            var defs = new List<FairMarketValueDefinition>();
            foreach (var entity in entities.ToList())
            {
                var def = new FairMarketValueDefinition();
                def.FairMarketValueType = new FairMarketValueType
                {
                    ValueType = entity.Description,
                    FairMarketValueCategory = translator.TranslateFairMarketValueCategory(entity.Category)
                };
                def.Basis = translator.TranslateFMVBasis(entity.BasisCode);
                def.ExchangeClosedRule = translator.TranslateExchangeClosedRule(entity.ExchangeClosedCode);
                def.PriceDay = translator.TranslatePriceDay(entity.DayRuleCode);

                defs.Add(def);
            }

            return defs;
        }

        [Transaction]
        public List<RoundingRuleDefinition> GetRoundingRuleDefinitions(int companyId, int? planId = null)
        {
            var query = context.EMS_ROUNDINGS.Where(x => x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId);

            if (planId.HasValue)
                query = query.Where(o => o.STOCKOPTIONPLANID == planId);

            var entities = query.Select(x => new
            {
                RuleCode = x.RULE,
                StockOptionPlanId = x.STOCKOPTIONPLANID,
                RoundingPurposeCode = x.EMS_ROUNDING_PURPOSE.ROUNDINGPURPOSECODE,
                RoundingPurpose = x.EMS_ROUNDING_PURPOSE.ROUNDINGPURPOSE,
                CategoryCode = x.EMS_ROUNDING_PURPOSE.ROUNDINGCATEGORY,
                ResidualTreatmentCode = x.SHPAYRESCODE
            });

            var translator = new PlanEnumTranslator();
            var defs = new List<RoundingRuleDefinition>();
            foreach (var entity in entities.ToList())
            {
                var def = new RoundingRuleDefinition();
                def.RoundingPurposeCode = translator.TranslateRoundingPurposeCode(entity.RoundingPurposeCode);
                def.RoundingPurpose = entity.RoundingPurpose;
                def.StockOptionPlanId = entity.StockOptionPlanId;
                def.RoundingCategory = translator.TranslateRoundingCategory(entity.CategoryCode);
                def.RoundingRule = translator.TranslateRoundingRule(entity.RuleCode);
                if (!string.IsNullOrEmpty(entity.ResidualTreatmentCode))
                {
                    def.RoundingResidualTreatment = translator.TranslateRoundingResidualTreatment(entity.ResidualTreatmentCode);
                }

                defs.Add(def);
            }

            // vesting rounding is handled special
            var vestRoundingEntity = context.BS__EMS_STOCK_OPTION_PLANS.Where(
                x =>
                    x.STOCKOPTIONPLANID == planId &&
                    x.BS__EMS_SECURITIES.COMPANYID == companyId).Select(x => new
                    {
                        VestingRounding = x.VESTROUNDING
                    }).FirstOrDefault();
            if (vestRoundingEntity != null)
            {
                var vestingDef = new RoundingRuleDefinition();
                vestingDef.RoundingPurpose = "Vesting";
                vestingDef.RoundingCategory = RoundingCategory.ShareCalculation;
                try
                {
                    vestingDef.RoundingRule = translator.TranslateRoundingRule(vestRoundingEntity.VestingRounding);
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "Cannot load Vesting Rounding Rule. [PlanId={PlanId}, CompanyId={CompanyId}]", planId, companyId);
                }
                defs.Add(vestingDef);
            }


            return defs;
        }

        [Transaction]
        public List<TaxPaymentConfiguration> GetPlanTaxPaymentConfigurations(int planId, int companyId, bool isProposed)
        {
            if (isProposed)
            {
                return GetProposedPlanTaxPaymentConfigurations(planId, companyId);
            }
            var hasBlackoutPeriods = context.EMS_BLACKOUT_PERIODS.Any(x => x.SECURITYID == context.BS__EMS_STOCK_OPTION_PLANS.FirstOrDefault(s => s.STOCKOPTIONPLANID == planId).BS__EMS_SECURITIES.SECURITYID);
            //var hasBlackoutPeriods1 = context.BS__EMS_STOCK_OPTION_PLANS.FirstOrDefault(x => x.STOCKOPTIONPLANID == planId)?.BS__EMS_SECURITIES.EMS_BLACKOUT_PERIOD.Count > 0;

            var methods = context.EMS_RS_TAX_PMNT_METHODS.Where(a => a.STOCKOPTIONPLANID == planId).Select(a => new
            {
                a.TRANSACTIONTYPECODE,
                a.RESTRICTEDSTOCKTYPECODE,
                DefaultPaymentMethodCode = a.DEFAULTPAYMENTMETHOD,
                DefaultDuringBlackoutCode = a.BACKUPPAYMENTMETHOD,
                ParticipantElectionPermitted = a.ALLOWPARTELECTION == "Y",
                DaysOpen = a.ELECTIONPERIODOPENDAYS,
                DaysClose = a.ELECTIONPERIODCLOSEDAYS,
                AllowedMethods = a.EMS_TAX_PAYMENT_METHOD_TYPE,
                PiuVestingType = a.PIUVESTINGTYPE
            });

            var entities = from trn in context.EMS_AWARDTYPE_TRNXTYPES
                           join trntype in context.EMS_TRANSACTION_TYPES on trn.TRANSACTIONTYPECODE equals trntype.TRANSACTIONTYPECODE
                           join m in methods on new { A = trn.AWARDTYPECODE, B = trn.TRANSACTIONTYPECODE } equals new { A = m.RESTRICTEDSTOCKTYPECODE, B = m.TRANSACTIONTYPECODE } into mm
                           from method in mm.DefaultIfEmpty()
                           where new[] { "A", "P", "U", "PSS", "PSU", "CRSU", "CPSU" }.Contains(trn.AWARDTYPECODE)
                           select new
                           {
                               AwardCode = trn.AWARDTYPECODE,
                               TaxEvent = trntype.DESCRIPTION,
                               method
                           };

            // commented to not show invalid transaction type "CRSU-Normal Vest w/Release Plan" is not showing in transaction tab for plan "CRSU-Normal Vest w/Release Plan"

            //var entities =
            //    context.EMS_RS_TAX_PMNT_METHODS.Where(
            //        x =>
            //            x.STOCKOPTIONPLANID == planId &&
            //            x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId).Select(x => new
            //            {
            //                AwardCode = x.RESTRICTEDSTOCKTYPECODE,
            //                TaxEvent = x.EMS_TRANSACTION_TYPE.DESCRIPTION,
            //                DefaultPaymentMethodCode = x.DEFAULTPAYMENTMETHOD ?? "",
            //                DefaultDuringBlackoutCode = x.BACKUPPAYMENTMETHOD ?? "",
            //                ParticipantElectionPermitted = x.ALLOWPARTELECTION == "Y",
            //                DaysOpen = x.ELECTIONPERIODOPENDAYS,
            //                DaysClose = x.ELECTIONPERIODCLOSEDAYS,
            //                AllowedMethods = x.EMS_TAX_PAYMENT_METHOD_TYPE
            //            });

            var awardTranslator = new AwardEnumTranslator();
            var taxTranslator = new TaxEnumTranslator();
            var planTranslator = new PlanEnumTranslator();
            var defs = new List<TaxPaymentConfiguration>();

            foreach (var entity in entities.ToList())
            {
                var def = new TaxPaymentConfiguration();
                def.PlanSecurityHasBlackout = hasBlackoutPeriods;
                def.AwardType = awardTranslator.TranslateAwardType(entity.AwardCode);
                def.TaxEvent = entity.TaxEvent;

                try
                {
                    if (!string.IsNullOrEmpty(entity.method.DefaultPaymentMethodCode))
                    {
                        def.DefaultTaxPaymentMethod = taxTranslator.TranslateTaxPaymentMethod(entity.method.DefaultPaymentMethodCode);
                    }
                    if (!string.IsNullOrEmpty(entity.method.DefaultDuringBlackoutCode))
                    {
                        def.DefaultTaxPaymentMethodDuringBlackout = taxTranslator.TranslateTaxPaymentMethod(entity.method.DefaultDuringBlackoutCode);
                    }
                    def.ParticipantTaxPaymentElectionPermitted = entity.method.ParticipantElectionPermitted;
                    def.OpenElectionDaysBeforeTaxEvent = entity.method.DaysOpen.HasValue ? entity.method.DaysOpen.Value.ToInt() : 0;
                    def.CloseElectionDaysBeforeTaxEvent = entity.method.DaysClose.HasValue ? entity.method.DaysClose.Value.ToInt() : 0;
                    def.PiuVestingType = planTranslator.TranslatePiuVestingType(entity.method.PiuVestingType);
                    if (entity.method.AllowedMethods.Any())
                    {
                        foreach (var methodInner in entity.method.AllowedMethods)
                        {
                            def.TaxPaymentElectionChoices.Add(taxTranslator.TranslateTaxPaymentMethod(methodInner.TAXPAYMENTMETHOD));
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "Cannot load Payment Method for Tax Payment Configuration. [PlanId={PlanId}, CompanyId={CompanyId}, AwardCode={AwardCode}, TaxEvent={TaxEvent}]", planId, companyId, entity.AwardCode, entity.TaxEvent);
                }

                defs.Add(def);
            }

            // Go get PIU-related tax configurations if they exist
            IEnumerable<TaxPaymentConfiguration> piuTaxConfigs = context.EMS_RS_TAX_PMNT_METHODS
                .Join(context.EMS_TRANSACTION_TYPES,
                    tpm => tpm.TRANSACTIONTYPECODE,
                    tt => tt.TRANSACTIONTYPECODE,
                    (tpm, tt) => new
                    {
                        TaxPaymentMethod = tpm,
                        TransactionType = tt
                    })
                .Join(methods,
                    x => new { A = x.TaxPaymentMethod.RESTRICTEDSTOCKTYPECODE, B = x.TaxPaymentMethod.TRANSACTIONTYPECODE, C = x.TaxPaymentMethod.PIUVESTINGTYPE },
                    m => new { A = m.RESTRICTEDSTOCKTYPECODE, B = m.TRANSACTIONTYPECODE, C = m.PiuVestingType },
                    (x, m) => new
                    {
                        x.TaxPaymentMethod,
                        x.TransactionType,
                        Method = m
                    })
                .Where(tpm => tpm.TaxPaymentMethod.STOCKOPTIONPLANID == planId && tpm.TaxPaymentMethod.RESTRICTEDSTOCKTYPECODE == "PIU")
                .ToList()
                .Select(x => new TaxPaymentConfiguration()
                {
                    PlanSecurityHasBlackout = hasBlackoutPeriods,
                    AwardType = awardTranslator.TranslateAwardType(x.TaxPaymentMethod.RESTRICTEDSTOCKTYPECODE),
                    TaxEvent = x.TransactionType.DESCRIPTION,
                    DefaultTaxPaymentMethod = taxTranslator.TranslateTaxPaymentMethod(x.Method.DefaultPaymentMethodCode),
                    DefaultTaxPaymentMethodDuringBlackout = taxTranslator.TranslateTaxPaymentMethod(x.Method.DefaultDuringBlackoutCode),
                    ParticipantTaxPaymentElectionPermitted = x.Method.ParticipantElectionPermitted,
                    OpenElectionDaysBeforeTaxEvent = x.Method.DaysOpen?.ToInt() ?? 0,
                    CloseElectionDaysBeforeTaxEvent = x.Method.DaysClose?.ToInt() ?? 0,
                    PiuVestingType = planTranslator.TranslatePiuVestingType(x.Method.PiuVestingType),
                    TaxPaymentElectionChoices = x.Method.AllowedMethods.Select(am => taxTranslator.TranslateTaxPaymentMethod(am.TAXPAYMENTMETHOD)).ToList()
                })
                .ToList();

            defs.AddRange(piuTaxConfigs);

            return defs;
        }

        [Transaction]
        public List<DividendEquivalentConfiguration> GetPlanDividendEquivalentConfigurations(int planId, int companyId)
        {

            var entities = context.EMS_PLAN_DIV_EQUIV.Where(
                x =>
                    x.STOCKOPTIONPLANID == planId &&
                    x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId).Select(x => new
                    {
                        AwardCode = x.RESTRICTEDSTOCKTYPECODE,
                        DivEquivCode = x.DIVEQUIV,
                        DevestingCode = x.DEVESTINGMETHOD
                    });


            var awardTranslator = new AwardEnumTranslator();
            var defs = new List<DividendEquivalentConfiguration>();
            foreach (var entity in entities.ToList())
            {
                var def = new DividendEquivalentConfiguration();
                def.AwardType = awardTranslator.TranslateAwardType(entity.AwardCode);
                def.DividendEquivalentType = awardTranslator.TranslateDividendEquivalentType(entity.DivEquivCode);
                def.DividendEquivalentVestingMethod = awardTranslator.TranslateDividendEquivalentVestingMethod(entity.DevestingCode);

                defs.Add(def);
            }

            return defs;
        }

        [Transaction]
        public List<AwardTerminationConfiguration> GetPlanTerminationConfigurations(int planId, int companyId, bool isProposed)
        {
            var awardCodes = new List<string>()
            {
                "A", "CPSU", "CRSU", "P", "PSS", "PSU", "U", "PIU"
            };
            var entities = isProposed
                ? context.EMS_PROP_PLAN_PROVISIONS.Where(x => x.PROPOSEDPLANID == planId && x.EMS_PROPOSED_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId)
                    .Select(x => new
                    {
                        AwardCode = x.OPTIONTYPECODE,
                        TermDaysForCause = x.TERMCAUSEEXPDAYS ?? 0,
                        TermDaysVoluntary = x.TERMVOLUNTARYEXPDAYS ?? 0,
                        TermDaysInvoluntary = x.TERMINVOLUNTARYEXPDAYS ?? 0,
                        TermDaysDeath = x.TERMDEATHEXPDAYS ?? 0,
                        TermDaysDisability = x.TERMDISABILITYEXPDAYS ?? 0,
                        TermDaysRetirement = x.TERMRETIREMENTEXPDAYS ?? 0,
                        TermMonthsForCause = x.TERMCAUSEEXPMOS ?? 0,
                        TermMonthsVoluntary = x.TERMVOLUNTARYEXPMOS ?? 0,
                        TermMonthsInvoluntary = x.TERMINVOLUNTARYEXPMOS ?? 0,
                        TermMonthsDeath = x.TERMDEATHEXPMOS ?? 0,
                        TermMonthsDisability = x.TERMDISABILITYEXPMOS ?? 0,
                        TermMonthsRetirement = x.TERMRETIREMENTEXPMOS ?? 0,
                        TerminationActions = context.EMS_PROP_PLAN_TERM_ACTIONS.Where(y => y.PROPOSEDPLANID == planId && y.EMSAWARDTYPECODE == x.OPTIONTYPECODE).Select(y => new
                        {
                            TermActionCode = y.TERMINATIONACTION,
                            TermTypeCode = y.TERMINATIONTYPELOOKUPID
                        })
                    })
                : context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Where(x => x.STOCKOPTIONPLANID == planId && x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId &&
                                                                !awardCodes.Contains(x.OPTIONTYPECODE))
                    .Select(x => new
                    {
                        AwardCode = x.OPTIONTYPECODE,
                        TermDaysForCause = x.TERMCAUSEEXPDAYS ?? 0,
                        TermDaysVoluntary = x.TERMVOLUNTARYEXPDAYS ?? 0,
                        TermDaysInvoluntary = x.TERMINVOLUNTARYEXPDAYS ?? 0,
                        TermDaysDeath = x.TERMDEATHEXPDAYS ?? 0,
                        TermDaysDisability = x.TERMDISABILITYEXPDAYS ?? 0,
                        TermDaysRetirement = x.TERMRETIREMENTEXPDAYS ?? 0,
                        TermMonthsForCause = x.TERMCAUSEEXPMOS ?? 0,
                        TermMonthsVoluntary = x.TERMVOLUNTARYEXPMOS ?? 0,
                        TermMonthsInvoluntary = x.TERMINVOLUNTARYEXPMOS ?? 0,
                        TermMonthsDeath = x.TERMDEATHEXPMOS ?? 0,
                        TermMonthsDisability = x.TERMDISABILITYEXPMOS ?? 0,
                        TermMonthsRetirement = x.TERMRETIREMENTEXPMOS ?? 0,
                        TerminationActions = context.EMS_PLAN_TERM_ACTIONS.Where(y => y.STOCKOPTIONPLANID == planId && y.EMSAWARDTYPECODE == x.OPTIONTYPECODE).Select(y => new
                        {
                            TermActionCode = y.TERMINATIONACTION,
                            TermTypeCode = y.TERMINATIONTYPELOOKUPID
                        })
                    });


            var awardTranslator = new AwardEnumTranslator();
            var planTranslator = new PlanEnumTranslator();
            var defs = new List<AwardTerminationConfiguration>();
            foreach (var entity in entities.ToList())
            {
                var def = new AwardTerminationConfiguration();
                def.AwardType = awardTranslator.TranslateAwardType(entity.AwardCode);

                // lookup table have harded coded termination ID's as follows:
                // 1 = for cause
                // 2 = voluntary
                // 3 = involuntary
                // 4 = death
                // 5 = disability
                // 459 = retirement

                var TermForCause = new TerminationConfiguration();
                TermForCause.TerminationExercisePeriod = entity.TermDaysForCause > 0 ? TerminationExercisePeriod.Days : TerminationExercisePeriod.Months;
                TermForCause.TerminationExercisePeriodUnits = entity.TermDaysForCause > 0 ? entity.TermDaysForCause.ToInt() : entity.TermMonthsForCause.ToInt();
                TermForCause.TerminationType = TerminationType.ForCause;
                string forCauseCode = entity.TerminationActions.ToList().Where(x => x.TermTypeCode == 1).Select(x => x.TermActionCode).FirstOrDefault();
                if (!string.IsNullOrEmpty(forCauseCode)) TermForCause.TerminationAction = planTranslator.TranslateTerminationAction(forCauseCode);
                def.TerminationConfigurations.Add(TermForCause);

                var TermVoluntary = new TerminationConfiguration();
                TermVoluntary.TerminationExercisePeriod = entity.TermDaysVoluntary > 0 ? TerminationExercisePeriod.Days : TerminationExercisePeriod.Months;
                TermVoluntary.TerminationExercisePeriodUnits = entity.TermDaysVoluntary > 0 ? entity.TermDaysVoluntary.ToInt() : entity.TermMonthsVoluntary.ToInt();
                TermVoluntary.TerminationType = TerminationType.Voluntary;
                string voluntaryCode = entity.TerminationActions.ToList().Where(x => x.TermTypeCode == 2).Select(x => x.TermActionCode).FirstOrDefault();
                if (!string.IsNullOrEmpty(voluntaryCode)) TermVoluntary.TerminationAction = planTranslator.TranslateTerminationAction(voluntaryCode);
                def.TerminationConfigurations.Add(TermVoluntary);

                var TermInvoluntary = new TerminationConfiguration();
                TermInvoluntary.TerminationExercisePeriod = entity.TermDaysInvoluntary > 0 ? TerminationExercisePeriod.Days : TerminationExercisePeriod.Months;
                TermInvoluntary.TerminationExercisePeriodUnits = entity.TermDaysInvoluntary > 0 ? entity.TermDaysInvoluntary.ToInt() : entity.TermMonthsInvoluntary.ToInt();
                TermInvoluntary.TerminationType = TerminationType.Involuntary;
                string involuntaryCode = entity.TerminationActions.ToList().Where(x => x.TermTypeCode == 3).Select(x => x.TermActionCode).FirstOrDefault();
                if (!string.IsNullOrEmpty(involuntaryCode)) TermInvoluntary.TerminationAction = planTranslator.TranslateTerminationAction(involuntaryCode);
                def.TerminationConfigurations.Add(TermInvoluntary);

                var TermDeath = new TerminationConfiguration();
                TermDeath.TerminationExercisePeriod = entity.TermDaysDeath > 0 ? TerminationExercisePeriod.Days : TerminationExercisePeriod.Months;
                TermDeath.TerminationExercisePeriodUnits = entity.TermDaysDeath > 0 ? entity.TermDaysDeath.ToInt() : entity.TermMonthsDeath.ToInt();
                TermDeath.TerminationType = TerminationType.Death;
                string deathCode = entity.TerminationActions.ToList().Where(x => x.TermTypeCode == 4).Select(x => x.TermActionCode).FirstOrDefault();
                if (!string.IsNullOrEmpty(deathCode)) TermDeath.TerminationAction = planTranslator.TranslateTerminationAction(deathCode);
                def.TerminationConfigurations.Add(TermDeath);

                var TermDisability = new TerminationConfiguration();
                TermDisability.TerminationExercisePeriod = entity.TermDaysDisability > 0 ? TerminationExercisePeriod.Days : TerminationExercisePeriod.Months;
                TermDisability.TerminationExercisePeriodUnits = entity.TermDaysDisability > 0 ? entity.TermDaysDisability.ToInt() : entity.TermMonthsDisability.ToInt();
                TermDisability.TerminationType = TerminationType.Disability;
                string disabilityCode = entity.TerminationActions.ToList().Where(x => x.TermTypeCode == 5).Select(x => x.TermActionCode).FirstOrDefault();
                if (!string.IsNullOrEmpty(disabilityCode)) TermDisability.TerminationAction = planTranslator.TranslateTerminationAction(disabilityCode);
                def.TerminationConfigurations.Add(TermDisability);

                var TermRetirement = new TerminationConfiguration();
                TermRetirement.TerminationExercisePeriod = entity.TermDaysRetirement > 0 ? TerminationExercisePeriod.Days : TerminationExercisePeriod.Months;
                TermRetirement.TerminationExercisePeriodUnits = entity.TermDaysRetirement > 0 ? entity.TermDaysRetirement.ToInt() : entity.TermMonthsRetirement.ToInt();
                TermRetirement.TerminationType = TerminationType.Retirement;
                string retirementCode = entity.TerminationActions.ToList().Where(x => x.TermTypeCode == 459).Select(x => x.TermActionCode).FirstOrDefault();
                if (!string.IsNullOrEmpty(retirementCode)) TermRetirement.TerminationAction = planTranslator.TranslateTerminationAction(retirementCode);
                def.TerminationConfigurations.Add(TermRetirement);


                defs.Add(def);
            }

            // get termination actions for RSA, RSP, RSU, PSU, PSS, CRSU, CPSU, PIU
            var predicate = PredicateBuilder.True<EMS_PLAN_TERM_ACTION>();
            predicate = predicate.And(x => x.STOCKOPTIONPLANID == planId);
            predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId);
            predicate = predicate.And(x => awardCodes.Contains(x.EMSAWARDTYPECODE)); // non-perf only
            var actionEntities =
                context.EMS_PLAN_TERM_ACTIONS.AsExpandable().Where(predicate).Select(x => new
                {
                    awardTypeCode = x.EMSAWARDTYPECODE,
                    TerminationActions = context.EMS_PLAN_TERM_ACTIONS.Where(y => y.STOCKOPTIONPLANID == planId && y.EMSAWARDTYPECODE == x.EMSAWARDTYPECODE).Select(y => new
                    {
                        TermActionCode = y.TERMINATIONACTION,
                        TermTypeCode = y.TERMINATIONTYPELOOKUPID
                    })
                }).Distinct(x => x.awardTypeCode);

            foreach (var actionEntity in actionEntities.ToList())
            {
                var def = new AwardTerminationConfiguration();
                def.AwardType = awardTranslator.TranslateAwardType(actionEntity.awardTypeCode);

                var TermForCause = new TerminationConfiguration();
                TermForCause.TerminationType = TerminationType.ForCause;
                string forCauseCode = actionEntity.TerminationActions.ToList().Where(x => x.TermTypeCode == 1).Select(x => x.TermActionCode).FirstOrDefault();
                if (!string.IsNullOrEmpty(forCauseCode)) TermForCause.TerminationAction = planTranslator.TranslateTerminationAction(forCauseCode);
                def.TerminationConfigurations.Add(TermForCause);

                var TermVoluntary = new TerminationConfiguration();
                TermVoluntary.TerminationType = TerminationType.Voluntary;
                string voluntaryCode = actionEntity.TerminationActions.ToList().Where(x => x.TermTypeCode == 2).Select(x => x.TermActionCode).FirstOrDefault();
                if (!string.IsNullOrEmpty(voluntaryCode)) TermVoluntary.TerminationAction = planTranslator.TranslateTerminationAction(voluntaryCode);
                def.TerminationConfigurations.Add(TermVoluntary);

                var TermInvoluntary = new TerminationConfiguration();
                TermInvoluntary.TerminationType = TerminationType.Involuntary;
                string involuntaryCode = actionEntity.TerminationActions.ToList().Where(x => x.TermTypeCode == 3).Select(x => x.TermActionCode).FirstOrDefault();
                if (!string.IsNullOrEmpty(involuntaryCode)) TermInvoluntary.TerminationAction = planTranslator.TranslateTerminationAction(involuntaryCode);
                def.TerminationConfigurations.Add(TermInvoluntary);

                var TermDeath = new TerminationConfiguration();
                TermDeath.TerminationType = TerminationType.Death;
                string deathCode = actionEntity.TerminationActions.ToList().Where(x => x.TermTypeCode == 4).Select(x => x.TermActionCode).FirstOrDefault();
                if (!string.IsNullOrEmpty(deathCode)) TermDeath.TerminationAction = planTranslator.TranslateTerminationAction(deathCode);
                def.TerminationConfigurations.Add(TermDeath);

                var TermDisability = new TerminationConfiguration();
                TermDisability.TerminationType = TerminationType.Disability;
                string disabilityCode = actionEntity.TerminationActions.ToList().Where(x => x.TermTypeCode == 5).Select(x => x.TermActionCode).FirstOrDefault();
                if (!string.IsNullOrEmpty(disabilityCode)) TermDisability.TerminationAction = planTranslator.TranslateTerminationAction(disabilityCode);
                def.TerminationConfigurations.Add(TermDisability);

                var TermRetirement = new TerminationConfiguration();
                TermRetirement.TerminationType = TerminationType.Retirement;
                string retirementCode = actionEntity.TerminationActions.ToList().Where(x => x.TermTypeCode == 459).Select(x => x.TermActionCode).FirstOrDefault();
                if (!string.IsNullOrEmpty(retirementCode)) TermRetirement.TerminationAction = planTranslator.TranslateTerminationAction(retirementCode);
                def.TerminationConfigurations.Add(TermRetirement);


                defs.Add(def);
            }


            return defs;
        }

        [Transaction]
        public List<ExercisePaymentShareElectionConfiguration> GetPlanExercisePaymentShareElectionConfigurations(int planId, int companyId, bool isProposed)
        {
            var entities = isProposed
                ? context.EMS_PROP_PLAN_PAYMENT_METHODS.Where(x => x.PROPOSEDPLANID == planId
                      && x.EMS_PROPOSED_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId
                    ).Select(x => new
                    {
                        AwardCode = x.AWARDTYPE,
                        ItemCategoryCode = x.ITEM,
                        MethodCode = x.METHOD,
                        IsAllowed = x.ALLOWEDFLAG == "Y"
                    }).ToList()
                : context.EMS_PLAN_PAYMENT_METHODS.Where(x => x.STOCKOPTIONPLANID == planId
                    && x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId
                    ).Select(x => new
                    {
                        AwardCode = x.AWARDTYPE,
                        ItemCategoryCode = x.ITEM,
                        MethodCode = x.METHOD,
                        IsAllowed = x.ALLOWEDFLAG == "Y"
                    }).ToList();


            var awardTranslator = new AwardEnumTranslator();
            var taxTranslator = new TaxEnumTranslator();
            var defs = new List<ExercisePaymentShareElectionConfiguration>();

            var awardCodes = entities.Select(x => x.AwardCode).Distinct();

            foreach (var awardCode in awardCodes)
            {
                var def = new ExercisePaymentShareElectionConfiguration
                {
                    AwardType = awardTranslator.TranslateAwardType(awardCode)
                };
                var grantPaymentMethods = entities.Where(x => x.IsAllowed && x.ItemCategoryCode == "GP" && x.AwardCode == awardCode);
                var taxPaymentMethods = entities.Where(x => x.IsAllowed && x.ItemCategoryCode == "TAX" && x.AwardCode == awardCode);
                var shareElections = entities.Where(x => x.IsAllowed && x.ItemCategoryCode == "SE" && x.AwardCode == awardCode);
                foreach (var item in grantPaymentMethods)
                {
                    def.AllowedGrantPaymentMethods.Add(awardTranslator.TranslateAwardPaymentMethod(item.MethodCode));
                }

                foreach (var item in taxPaymentMethods)
                {
                    def.AllowedTaxPaymentMethods.Add(taxTranslator.TranslateTaxPaymentMethod(item.MethodCode));
                }

                foreach (var item in shareElections)
                {
                    def.AllowedShareElectionMethods.Add(awardTranslator.TranslateShareElectionMethod(item.MethodCode));
                }

                defs.Add(def);
            }

            // backfill missing entries with placeholders. See the default "allowed" flag in EMS_PAYMENT_METHOD to see why some of this is hard code. It's not good.
            var nqso = defs.FirstOrDefault(a => a.AwardType == AwardType.NQSO);
            if (nqso == null)
            {
                var def = new ExercisePaymentShareElectionConfiguration { AwardType = AwardType.NQSO };
                def.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.CashCheck);
                def.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
                defs.Add(def);
            }
            else
            {
                if (!nqso.AllowedGrantPaymentMethods.Any()) nqso.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.CashCheck);
                if (!nqso.AllowedTaxPaymentMethods.Any()) nqso.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
            }

            var pnq = defs.FirstOrDefault(a => a.AwardType == AwardType.PNQ);
            if (pnq == null)
            {
                var def = new ExercisePaymentShareElectionConfiguration { AwardType = AwardType.PNQ };
                def.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.CashCheck);
                def.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
                defs.Add(def);
            }
            else
            {
                if (!pnq.AllowedGrantPaymentMethods.Any()) pnq.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.CashCheck);
                if (!pnq.AllowedTaxPaymentMethods.Any()) pnq.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
            }

            var iso = defs.FirstOrDefault(a => a.AwardType == AwardType.ISO);
            if (iso == null)
            {
                var def = new ExercisePaymentShareElectionConfiguration { AwardType = AwardType.ISO };
                def.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.CashCheck);
                def.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
                defs.Add(def);
            }
            else
            {
                if (!iso.AllowedGrantPaymentMethods.Any()) iso.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.CashCheck);
                if (!iso.AllowedTaxPaymentMethods.Any()) iso.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
            }

            var ssar = defs.FirstOrDefault(a => a.AwardType == AwardType.SSAR);
            if (ssar == null)
            {
                var def = new ExercisePaymentShareElectionConfiguration { AwardType = AwardType.SSAR };
                def.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
                defs.Add(def);
            }
            else
            {
                if (!ssar.AllowedTaxPaymentMethods.Any()) ssar.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
            }

            var csar = defs.FirstOrDefault(a => a.AwardType == AwardType.CSAR);
            if (csar == null)
            {
                var def = new ExercisePaymentShareElectionConfiguration { AwardType = AwardType.CSAR };
                def.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
                defs.Add(def);
            }
            else
            {
                if (!csar.AllowedTaxPaymentMethods.Any()) csar.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
            }

            return defs;
        }

        [Transaction]
        public List<ReserveSharesParameter> GetPlanReserveShareParameters(int planId, int companyId, bool isProposed)
        {
            var entities = isProposed
                ? context.EMS_PROP_PLAN_RESERVE_FACTORS.Where(x => x.PROPOSEDPLANID == planId
                    && x.EMS_PROPOSED_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId)
                .Select(x => new
                {
                    Id = x.PLANRESERVEFACTORID,
                    AwardCode = x.EMS_AWARD_TYPE.EMSAWARDTYPECODE ?? x.EMS_AWARD_TYPE.SECONDARYCODE,
                    AsOfDate = x.ASOFDATE,
                    ReserveFactor = x.RESERVEFACTOR,
                    RoundRuleCode = x.ROUNDINGCHOICE,
                    ApplyMaxPerf = x.APPLYMAXPERFORMANCEFACTOR == "Y",
                    ReturnPerfCalc = x.RETURNPERFCANCELLEDSHARES == "Y"
                })
                : context.EMS_PLAN_RESERVE_FACTORS.Where(x => x.STOCKOPTIONPLANID == planId
                   && x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId)
                .Select(x => new
                {
                    Id = x.PLANRESERVEFACTORID,
                    AwardCode = x.EMS_AWARD_TYPE.EMSAWARDTYPECODE ?? x.EMS_AWARD_TYPE.SECONDARYCODE,
                    AsOfDate = x.ASOFDATE,
                    ReserveFactor = x.RESERVEFACTOR,
                    RoundRuleCode = x.ROUNDINGCHOICE,
                    ApplyMaxPerf = x.APPLYMAXPERFORMANCEFACTOR == "Y",
                    ReturnPerfCalc = x.RETURNPERFCANCELLEDSHARES == "Y"
                });

            var awardTranslator = new AwardEnumTranslator();
            var planTranslator = new PlanEnumTranslator();
            var parameters = new List<ReserveSharesParameter>();
            foreach (var entity in entities.ToList())
            {
                var parameter = new ReserveSharesParameter();
                parameter.Id = entity.Id.ToInt();
                parameter.AwardType = awardTranslator.TranslateAwardType(entity.AwardCode);
                parameter.AsOfDate = entity.AsOfDate.Date;
                parameter.ReserveFactor = entity.ReserveFactor;
                parameter.RoundingRule = planTranslator.TranslateRoundingRule(entity.RoundRuleCode);
                parameter.ApplyMaximumPerformanceFactor = entity.ApplyMaxPerf;
                parameter.ReturnPerformanceCancellations = entity.ReturnPerfCalc;

                parameters.Add(parameter);
            }

            return parameters;
        }

        [Transaction]
        public List<ReserveShares> GetPlanReserveShares(int planId, int companyId, bool isProposed)
        {
            var entities = isProposed
                ? context.EMS_PROP_PLAN_RESERVE_SHARES.Where(x => x.PROPOSEDPLANID == planId
                    && x.EMS_PROPOSED_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId)
                    .Select(x => new
                    {
                        AsOfDate = x.RESERVEDATE,
                        Shares = x.RESERVESHARES ?? 0,
                        Comment = x.COMMENTS ?? ""
                    })
                : context.BS__EMS_PLAN_RESERVE_SHARES.Where(x => x.STOCKOPTIONPLANID == planId
                    && x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId)
                    .Select(x => new
                    {
                        AsOfDate = x.RESERVEDATE,
                        Shares = x.RESERVESHARES ?? 0,
                        Comment = x.COMMENTS ?? ""
                    });

            var reserveShares = new List<ReserveShares>();
            foreach (var entity in entities)
            {
                var reserveShare = new ReserveShares();
                reserveShare.AsOfDate = entity.AsOfDate.Date;
                reserveShare.Shares = entity.Shares;
                reserveShare.Comment = entity.Comment;
                reserveShares.Add(reserveShare);
            }
            return reserveShares;
        }

        [Transaction]
        public ISavePlanResult UpdatePlan(StockIncentivePlan plan, int companyId, int userId)
        {
            var result = new SavePlanResult();

            try
            {
                result = PersistPlan(plan, companyId, false);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save plan: {PlanId}", plan.Id);
                result.Errors.Add("Database error during save operation.");
#if DEBUG
                result.Errors.Add(ex.Message);
#endif
                return result;
            }
            if (plan.IsProposed)
            {
                CreateVestingSchedulesForProposedPlan(result.CreatedPlanId, userId);
            }
            return result;
        }

        [Transaction]
        public ISavePlanResult UpdatePlanRights(StockIncentivePlan plan, int companyId, int userId)
        {
            var result = new SavePlanResult();

            try
            {
                result = PersistPlanRights(plan, companyId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save plan: {PlanId}", plan.Id);
                result.Errors.Add("Database error during save operation.");
#if DEBUG
                result.Errors.Add(ex.Message);
#endif
                return result;
            }
            return result;
        }

        [Transaction]
        public ISavePlanResult CreatePlan(StockIncentivePlan plan, int companyId, int userId)
        {
            var result = new SavePlanResult();
            try
            {
                result = PersistPlan(plan, companyId, true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save plan: {PlanId}", plan.Id);
                result.Errors.Add("Database error during save operation.");
#if DEBUG
                result.Errors.Add(ex.Message);
#endif
                return result;
            }
            if (plan.IsProposed)
            {
                CreateVestingSchedulesForProposedPlan(result.CreatedPlanId, userId);
            }
            return result;
        }

        [Transaction]
        public ISaveResult DeletePlan(int planId, int companyId, int userId, bool isProposed = false)
        {
            return isProposed ? DeleteProposedPlan(planId, companyId, userId) : DeleteRegularPlan(planId, companyId, userId);
        }

        [Transaction]
        private ISaveResult DeleteRegularPlan(int planId, int companyId, int userId)
        {
            var result = new SaveResult();


            // make sure we are associated with the plan
            var entity =
                context.BS__EMS_STOCK_OPTION_PLANS.FirstOrDefault(
                    x => x.STOCKOPTIONPLANID == planId && x.BS__EMS_SECURITIES.COMPANYID == companyId);
            if (entity == null)
            {
                result.AddError("Company not associated with plan.");
                return result;
            }

            var oracleParams = new[]
            {
                new OracleParameter("intablename", OracleDbType.Varchar2).Value = "BS__EMS_STOCK_OPTION_PLAN",
                new OracleParameter("inrefcolname", OracleDbType.Varchar2).Value = "STOCKOPTIONPLANID",
                new OracleParameter("inkeyvalue", OracleDbType.Decimal).Value = planId,
                new OracleParameter("inuserid", OracleDbType.Decimal).Value = userId
            };

            try
            {
                var deleteOp = context.Database.ExecuteSqlCommand("begin pkg_ems_delete_by_key.main(intablename => :intablename,inrefcolname => :inrefcolname,inkeyvalue => :inkeyvalue,inuserid => :inuserid);end;", oracleParams);
                result.RecordsChanged = Math.Abs(deleteOp);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting plan");
                result.AddError("Unable to delete plan");
                return result;
            }

            try
            {
                var deleteResult = _documentManagementRepository
                    .DeleteDocumentPackageRecipientLinks(RecipientLinkType.Plan, planId, companyId);
                result.RecordsChanged += deleteResult;
                Log.Information("Automatically deleted {deleteResult} document package link(s) to Plan ID: {planId} for Company ID: {companyId}",
                    deleteResult, planId, companyId);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Error deleting document package plan links");
                result.Warnings.Add("Unable to delete document package plan links");
            }

            return result;
        }


        [Transaction]
        public List<string> GetPlanNames(int companyId)
        {
            var names =
                context.BS__EMS_STOCK_OPTION_PLANS.Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId)
                    .Select(x => x.STOCKOPTIONPLANNAME)
                    .ToList();
            return names;
        }

        [Transaction]
        public List<string> GetExercisePackages(int companyId)
        {
            var packages =
                context.BS__LOOKUP_VALUES.Where(
                        x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.ExercisePackageCode)
                    .Select(x => x.VALUE)
                    .ToList();
            return packages;
        }

        [Transaction]
        public int GetFactoredShares(DateTime grantDate, int planId, decimal sharesGranted, AwardType optionType)
        {
            var trans = new AwardEnumTranslator();
            var type = trans.TranslateAwardType(optionType, "EMS_AWARD_TYPE");

            var reserveFactors = from factor in context.EMS_PLAN_RESERVE_FACTORS
                                 where factor.ASOFDATE <= grantDate
                                 group factor by factor.PLANRESERVEFACTORID
                into grp
                                 select new
                                 {
                                     PLANRESERVEFACTORID = grp.Key,
                                     ASOFDATE = grp.Max(a => a.ASOFDATE)
                                 };

            var entities = (from plan in context.BS__EMS_STOCK_OPTION_PLANS
                            join reserveFactor in context.EMS_PLAN_RESERVE_FACTORS on plan.STOCKOPTIONPLANID equals
                                reserveFactor.STOCKOPTIONPLANID
                            join awardType in context.EMS_AWARD_TYPES on reserveFactor.EMSAWARDTYPEID equals
                                awardType.EMSAWARDTYPEID
                            join factor in reserveFactors on reserveFactor.PLANRESERVEFACTORID equals factor.PLANRESERVEFACTORID
                            where plan.STOCKOPTIONPLANID == planId
                                  && awardType.EMSAWARDTYPECODE.Equals(type)
                                  && reserveFactor.ASOFDATE == factor.ASOFDATE
                            select new
                            {
                                reserveFactor.ROUNDINGCHOICE,
                                reserveFactor.RESERVEFACTOR
                            }).ToList();


            if (!entities.Any()) return 0;

            var entity = entities.FirstOrDefault();

            if (entity == null) return 0;

            if (entity.ROUNDINGCHOICE.Equals("D")) return (int)Math.Floor(sharesGranted * entity.RESERVEFACTOR);
            if (entity.ROUNDINGCHOICE.Equals("5")) return (int)Math.Round(sharesGranted * entity.RESERVEFACTOR);
            if (entity.ROUNDINGCHOICE.Equals("U")) return (int)Math.Ceiling(sharesGranted * entity.RESERVEFACTOR);

            return 0;
        }

        [Transaction]
        public ISaveResult ConvertProposed(StockIncentivePlan planWithRoundingRules, int companyId, int userId)
        {
            var plan = GetPlan(planWithRoundingRules.Id, companyId, true);
            if (plan == null)
            {
                return new SaveResult() { Errors = new[] { "Proposed plan not found." } };
            }

            plan.Id = 0;
            plan.CompanyId = companyId;
            plan.IsProposed = false;

            plan.RoundingRuleDefinitions = planWithRoundingRules.RoundingRuleDefinitions;
            plan.FairMarketValueDefinitions = planWithRoundingRules.FairMarketValueDefinitions;

            var saveResult = PersistPlan(plan, companyId, true);

            if (!saveResult.Successful)
            {
                return new SaveResult() { Errors = new[] { "Error converting proposed security." } };
            }

            var deleteResult = DeletePlan(planWithRoundingRules.Id, companyId, userId, true);

            if (!deleteResult.Successful)
            {
                return new SaveResult()
                {
                    Errors = new[] {
                    "Plan has been created, but an error occurred while deleting the proposed plan. Please, try to delete it manually or contact customer support."
                    }
                };
            }

            return saveResult;
        }

        [Trace]
        private SavePlanResult PersistPlan(StockIncentivePlan plan, int companyId, bool createNew)
        {
            if (plan.IsProposed)
            {
                return PersistProposedPlan(plan, companyId, createNew);
            }
            var result = new SavePlanResult();
            using (var trans = context.Database.BeginTransaction())
            {
                BS__EMS_STOCK_OPTION_PLAN entity;
                if (createNew)
                {
                    entity = new BS__EMS_STOCK_OPTION_PLAN();
                    var key = context.Database.SqlQuery<Int64>("SELECT SEQ_BS__EMS_STOCK_OPTION_PLAN.NEXTVAL FROM DUAL");
                    entity.STOCKOPTIONPLANID = key.FirstOrDefault();
                    if (plan.SequenceNumber > 0)
                    {
                        entity.SEQUENCENUM = plan.SequenceNumber;
                    }
                    else
                    {
                        var max = GetMaxSeqNumber(companyId);
                        if (max != null)
                        {
                            int nextSeq = max.Value.ToInt() + 1;
                            entity.SEQUENCENUM = nextSeq;
                        }
                    }
                }
                else
                {
                    entity =
                        context.BS__EMS_STOCK_OPTION_PLANS.FirstOrDefault(
                            x => x.STOCKOPTIONPLANID == plan.Id && x.BS__EMS_SECURITIES.COMPANYID == companyId);
                    if (entity == null)
                    {
                        result.AddError("Cannot find plan");
                        return result;
                    }
                }

                int planId = entity.STOCKOPTIONPLANID.ToInt();
                var translator = new PlanEnumTranslator();

                entity.SECURITYID = plan.Security.Id;
                entity.STOCKOPTIONPLANNAME = plan.PlanName;
                entity.CLIENTOPTIONPLANID = plan.CompanyPlanId;
                entity.EFFECTIVEDATE = plan.EffectiveDate.Date;
                entity.EXPIRATIONYEARS = plan.PlanExpirationYears;
                entity.PRICINGMODEL = translator.TranslatePricingModel(plan.PricingModel);
                entity.USEDIVIDENDINPRICING = plan.UseDividendsInPricing ? "Y" : "N";
                entity.PREADOPTIONEXPALLOCMETHOD =
                    translator.TranslateExpenseAllocation(plan.PreAdoptionExpenseAllocation);
                entity.EXPENSEALLOCATIONMETHOD =
                    translator.TranslateExpenseAllocation(plan.PostAdoptionExpenseAllocationNonPerformanceAwards);
                entity.EXPENSEALLOCATIONMETHOD4PERF =
                    translator.TranslateExpenseAllocation(plan.PostAdoptionExpenseAllocationPerformanceAwards);
                entity.GRANTLIFEMODEL = translator.TranslateGrantLifeModel(plan.GrantLifeModel);
                entity.STRAIGHTLINEMETHOD =
                    translator.TranslateStraightLineExpensingMethod(plan.StraightLineExpensingMethod);
                entity.NEXTGRANTNBRLOCATION = translator.TranslateGrantNumberLevel(plan.GrantNumberLevel);
                entity.GRANTNBRPREFIXLOCATION = translator.TranslateGrantNumberLevel(plan.GrantNumberPrefixLevel);
                entity.GRANTNBRSUFFIXLOCATION = translator.TranslateGrantNumberLevel(plan.GrantNumberSuffixLevel);
                entity.GRANTNBRPREFIX = plan.PlanLevelGrantPrefix;
                entity.GRANTNBRSUFFIX = plan.PlanlevelGrantSuffix;
                entity.COMPUTEVOLATILITYDYNAMICALLY = plan.CalculateVolatilityDynamically ? "Y" : "N";
                entity.DYNAMICVOLATILITYYEARS = plan.VolatilityLookbackYears;
                entity.FVASOFGRANTORVESTSTARTDATE =
                    translator.TranslateExpenseStartType(plan.ComputeFairValueForPerformanceAwardsAsOf);
                entity.SHAREHOLDERAPPROVED = plan.ApprovedByShareholders ? "Y" : "N";
                entity.EXPENSINGSTARTDATEFLAG = translator.TranslateExpenseStartType(plan.AmortizeExpenseAsOf);
                entity.FMVGRANTDATEMETHOD = translator.TranslateGrantDateMarketPriceType(plan.GrantDateMarketPriceType);
                entity.GRANTACTIONSETUPCODE = translator.TranslateGrantActionSetup(plan.DefaultGrantActionSetup);
                entity.PARTICIPATEINEARNINGS = plan.ParticipateInEarnings ? "Y" : "N";
                entity.WHENTOAPPLYDEFAULTTAXMETHOD =
                    translator.TranslateRSTaxPaymentMethodTiming(plan.WhenToApplyDefaultRSTaxPaymentMethod);
                entity.RELEASETERM_TYPE = translator.TranslateReleaseTermType(plan.ReleaseTerm.ReleaseTermType);
                entity.RELEASETERM_DATE = plan.ReleaseTerm.ReleaseDate.Date;
                entity.RELEASETERM_YEARS = plan.ReleaseTerm.ReleaseYears;
                entity.OPTUSESALEPRICESELLALLFLAG = plan.UseSalePriceToCalcTaxableCompForSellAll ? "Y" : "N";
                entity.OPTUSESALEPRICESTCFLAG = plan.UseSalePriceToCalcTaxableCompForSellToCover ? "Y" : "N";
                entity.ACCELERATEVESTOVERRIDE = plan.TerminationShouldAccelerateVesting ? "Y" : "N";
                entity.ACCELERATEVESTADDITIONALYEARS = plan.TerminationAccelerationYears;
                entity.RSUSESALEPRICESELLALLFLAG = "N";
                entity.RSUSESALEPRICESTCFLAG = "N";
                entity.RSPORTALSELECTTAXELECTIONMSG = plan.TaxElectionText.InitialTaxElectionText;
                entity.RSPORTALCURRENTTAXELECTIONMSG = plan.TaxElectionText.ChangeTaxElectionText;
                entity.RSPORTALSUBMITTAXELECTIONMSG = plan.TaxElectionText.SubmitTaxElectionText;
                entity.EXERCISEPACKAGECODEID =
                    context.BS__LOOKUP_VALUES.Where(
                            x =>
                                x.VALUE == plan.ExercisePackage && x.COMPANYID == companyId &&
                                x.LOOKUPCATEGORYID == (int)LookupCategory.ExercisePackageCode)
                        .Select(x => x.LOOKUPID)
                        .FirstOrDefault();
                entity.SHAREPRECISION = plan.SharePrecision;
                entity.PIUVESTINGTYPE = translator.TranslatePiuVestingType(plan.PiuVestingType);
                entity.PIUDISTRIBUTIONMETHOD = translator.TranslatePiuDistributionMethod(plan.PiuDistributionMethod);
                entity.PIUREQ100PCTVESTING = plan.PiuReq100PctVesting ? "Y" : "N";
                entity.PIUWITHHOLDDISTATPAYOUT = plan.PiuWithholdDistAtPayout ? "Y" : "N";
                entity.PIUCASHDISTACCOUNTINGTYPE = translator.TranslatePiuDistributionAccountingType(plan.PiuCashDistAccountingType);
                entity.PIUCASHDISTACCOUNTINGMETHOD = translator.TranslatePiuDistributionAccountingMethod(plan.PiuCashDistAccountingMethod);
                entity.PIUSTOCKDISTACCOUNTINGTYPE = translator.TranslatePiuDistributionAccountingType(plan.PiuStockDistAccountingType);
                entity.PIUSTOCKDISTACCOUNTINGMETHOD = translator.TranslatePiuDistributionAccountingMethod(plan.PiuStockDistAccountingMethod);
                entity.PIUINCLUDEREPURCHASEDSHARES = plan.PiuIncludeRepurchaseInReserveSharesCalculations ? "Y" : "N";
                entity.CASHEXERCISEPERMITTED = plan.CashExercisePermitted ? "Y" : "N";
                entity.VESTINGOCCURS = plan.VestingOccurs ? "Y" : "N";
                entity.VESTINGACCELERATES = plan.VestingAccelerates ? "Y" : "N";
                entity.ACCELERATIONPERCENT = plan.AccelerationPercent;
                entity.ENABLEPIU = plan.EnablePiu ? "Y" : "N";
                entity.PLANCURRENCY = plan.PlanCurrency;
                entity.RETIREMENTELIGIBILITY_RETIREMENTAGE = plan.RetirementEligibility.RetirementAge;
                entity.RETIREMENTELIGIBILITY_SERVICEYEARS = plan.RetirementEligibility.ServiceYears;

                // vesting rounding rules have special handling
                var vestingRule =
                    plan.RoundingRuleDefinitions.FirstOrDefault(x => x.RoundingPurpose.ToLower() == "vesting") ??
                    new RoundingRuleDefinition();
                entity.VESTROUNDING = translator.TranslateRoundingRule(vestingRule.RoundingRule,
                    "BS__EMS_STOCK_OPTION_PLAN");

                if (createNew)
                {
                    // save the initial plan so we have an ID to work with
                    try
                    {
                        context.BS__EMS_STOCK_OPTION_PLANS.Add(entity);
                        result.RecordsChanged += context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to save plan: {PlanId}", plan.Id);
                        result.Errors.Add("Database error during save operation.");
#if DEBUG
                        result.Errors.Add("Error saving this plan.");
#endif
                        trans.Rollback();
                        return result;
                    }
                }


                UpdateReserveSharesParameter(plan.ReserveSharesParameters, planId, createNew);
                UpdateReserveShares(plan.ReserveShares, planId);

                foreach (var item in plan.GrantNamingRules)
                {
                    // we need the plan to determine the prefix and suffix location since they are not saved to the db yet
                    UpdateGrantNamingRule(item, planId, plan);
                }

                context.SaveChanges();

                // plan level grant numbers & pre/suffix live in a separate spot
                UpdatePlanLevelNextNumber(plan.PlanLevelNextGrantNumber, planId);

                // plan provisions & terms must be updated at the same time since they touch the same entity
                var termAwardTypes = plan.TerminationConfigurations.Select(x => x.AwardType).Distinct();
                foreach (var item in termAwardTypes)
                {
                    var provItem = plan.PlanProvisions.FirstOrDefault(x => x.AwardType == item);
                    var termItems = plan.TerminationConfigurations.FirstOrDefault(x => x.AwardType == item);
                    UpdatePlanProvisionAndTermination(provItem, planId, termItems, item);
                }

                foreach (var item in plan.FairMarketValueDefinitions)
                {
                    UpdateFairMarketValueDefinitions(item, planId);
                }

                foreach (var item in plan.RoundingRuleDefinitions)
                {
                    UpdateRoundingRuleDefinitions(item, planId);
                }

                foreach (var item in plan.TaxPaymentConfigurations)
                {
                    UpdateTaxPaymentConfiguration(item, planId);
                }

                foreach (var item in plan.DividendEquivalentConfigurations)
                {
                    UpdateDividendEquivalentConfiguration(item, planId);
                }


                var nqso = plan.ExercisePaymentShareElections.FirstOrDefault(a => a.AwardType == AwardType.NQSO);
                if (nqso != null)
                {
                    var pnq = plan.ExercisePaymentShareElections.FirstOrDefault(a => a.AwardType == AwardType.PNQ);
                    if (pnq == null)
                    {
                        pnq = new ExercisePaymentShareElectionConfiguration { AwardType = AwardType.PNQ };
                        plan.ExercisePaymentShareElections.Add(pnq);
                    }
                    pnq.AllowedGrantPaymentMethods.Clear();
                    pnq.AllowedShareElectionMethods.Clear();
                    pnq.AllowedTaxPaymentMethods.Clear();
                    pnq.AllowedGrantPaymentMethods.AddRange(nqso.AllowedGrantPaymentMethods);
                    pnq.AllowedShareElectionMethods.AddRange(nqso.AllowedShareElectionMethods);
                    pnq.AllowedTaxPaymentMethods.AddRange(nqso.AllowedTaxPaymentMethods);
                }

                foreach (var item in plan.ExercisePaymentShareElections)
                {
                    UpdateExercisePaymentShareElection(item, planId);
                }

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                    result.CreatedPlanId = entity.STOCKOPTIONPLANID.ToInt();
                    result.CreatedSequenceNumber = entity.SEQUENCENUM.ToInt();

                    // handle raw ODP stuff after the save
                    ReloadAllowedTaxPayments(plan.TaxPaymentConfigurations, planId);

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to save plan: {PlanId}", plan.Id);
                    result.Errors.Add("Database error during save operation.");
                    trans.Rollback();
                }
            }

            return result;
        }

        [Trace]
        private SavePlanResult PersistPlanRights(StockIncentivePlan plan, int companyId)
        {
            var result = new SavePlanResult();
            using (var trans = context.Database.BeginTransaction())
            {
                BS__EMS_STOCK_OPTION_PLAN entity;

                entity =
                    context.BS__EMS_STOCK_OPTION_PLANS.FirstOrDefault(
                        x => x.STOCKOPTIONPLANID == plan.Id && x.BS__EMS_SECURITIES.COMPANYID == companyId);
                if (entity == null)
                {
                    result.AddError("Cannot find plan");
                    return result;
                }

                int planId = entity.STOCKOPTIONPLANID.ToInt();
                var translator = new PlanEnumTranslator();

                entity.CASHEXERCISEPERMITTED = plan.CashExercisePermitted ? "Y" : "N";
                entity.VESTINGOCCURS = plan.VestingOccurs ? "Y" : "N";
                entity.VESTINGACCELERATES = plan.VestingAccelerates ? "Y" : "N";
                entity.ACCELERATIONPERCENT = plan.AccelerationPercent;

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                    result.CreatedPlanId = entity.STOCKOPTIONPLANID.ToInt();
                    result.CreatedSequenceNumber = entity.SEQUENCENUM.ToInt();

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to save plan: {PlanId}", plan.Id);
                    result.Errors.Add("Database error during save operation.");
                    trans.Rollback();
                }
            }

            return result;
        }

        [Trace]
        private SavePlanResult PersistProposedPlan(StockIncentivePlan plan, int companyId, bool createNew)
        {
            var result = new SavePlanResult();
            using (var trans = context.Database.BeginTransaction())
            {
                EMS_PROPOSED_PLAN entity;
                if (createNew)
                {
                    entity = new EMS_PROPOSED_PLAN();
                    var key = context.Database.SqlQuery<Int64>("SELECT SEQ_BS__EMS_STOCK_OPTION_PLAN.NEXTVAL FROM DUAL");
                    entity.PROPOSEDPLANID = key.FirstOrDefault();
                    var max = GetMaxSeqNumber(companyId);
                    if (max != null)
                    {
                        int nextSeq = max.Value.ToInt() + 1;
                        entity.SEQUENCENUM = nextSeq;
                    }
                }
                else
                {
                    entity =
                        context.EMS_PROPOSED_PLANS.FirstOrDefault(
                            x => x.PROPOSEDPLANID == plan.Id && x.BS__EMS_SECURITIES.COMPANYID == companyId);
                    if (entity == null)
                    {
                        result.AddError("Cannot find plan");
                        return result;
                    }
                }

                int planId = entity.PROPOSEDPLANID.ToInt();
                var translator = new PlanEnumTranslator();

                entity.SECURITYID = plan.Security.Id;
                entity.ASSUMEDVESTINGTEMPLATEID = plan.AssumedVestingTemplate.Id;
                entity.PROPOSEDPLANNAME = plan.PlanName;
                entity.CLIENTOPTIONPLANID = plan.CompanyPlanId;
                entity.EFFECTIVEDATE = plan.EffectiveDate.Date;
                entity.EXPIRATIONYEARS = plan.PlanExpirationYears;
                entity.PRICINGMODEL = translator.TranslatePricingModel(plan.PricingModel);
                entity.USEDIVIDENDINPRICING = plan.UseDividendsInPricing ? "Y" : "N";
                entity.PREADOPTIONEXPALLOCMETHOD =
                    translator.TranslateExpenseAllocation(plan.PreAdoptionExpenseAllocation);
                entity.EXPENSEALLOCATIONMETHOD =
                    translator.TranslateExpenseAllocation(plan.PostAdoptionExpenseAllocationNonPerformanceAwards);
                entity.EXPENSEALLOCATIONMETHOD4PERF =
                    translator.TranslateExpenseAllocation(plan.PostAdoptionExpenseAllocationPerformanceAwards);
                entity.GRANTLIFEMODEL = translator.TranslateGrantLifeModel(plan.GrantLifeModel);
                entity.STRAIGHTLINEMETHOD =
                    translator.TranslateStraightLineExpensingMethod(plan.StraightLineExpensingMethod);
                entity.NEXTGRANTNBRLOCATION = translator.TranslateGrantNumberLevel(plan.GrantNumberLevel);
                entity.GRANTNBRPREFIXLOCATION = translator.TranslateGrantNumberLevel(plan.GrantNumberPrefixLevel);
                entity.GRANTNBRSUFFIXLOCATION = translator.TranslateGrantNumberLevel(plan.GrantNumberSuffixLevel);
                entity.GRANTNBRPREFIX = plan.PlanLevelGrantPrefix;
                entity.GRANTNBRSUFFIX = plan.PlanlevelGrantSuffix;
                entity.COMPUTEVOLATILITYDYNAMICALLY = plan.CalculateVolatilityDynamically ? "Y" : "N";
                entity.DYNAMICVOLATILITYYEARS = plan.VolatilityLookbackYears;
                entity.FVASOFGRANTORVESTSTARTDATE =
                    translator.TranslateExpenseStartType(plan.ComputeFairValueForPerformanceAwardsAsOf);
                entity.SHAREHOLDERAPPROVED = plan.ApprovedByShareholders ? "Y" : "N";
                entity.EXPENSINGSTARTDATEFLAG = translator.TranslateExpenseStartType(plan.AmortizeExpenseAsOf);
                entity.FMVGRANTDATEMETHOD = translator.TranslateGrantDateMarketPriceType(plan.GrantDateMarketPriceType);
                entity.GRANTACTIONSETUPCODE = translator.TranslateGrantActionSetup(plan.DefaultGrantActionSetup);
                entity.PARTICIPATEINEARNINGS = plan.ParticipateInEarnings ? "Y" : "N";
                entity.WHENTOAPPLYDEFAULTTAXMETHOD =
                    translator.TranslateRSTaxPaymentMethodTiming(plan.WhenToApplyDefaultRSTaxPaymentMethod);
                entity.RELEASETERM_TYPE = translator.TranslateReleaseTermType(plan.ReleaseTerm.ReleaseTermType);
                entity.RELEASETERM_DATE = plan.ReleaseTerm.ReleaseDate.Date;
                entity.RELEASETERM_YEARS = plan.ReleaseTerm.ReleaseYears;
                entity.RETIREMENTELIGIBILITY_RETIREMENTAGE = plan.RetirementEligibility.RetirementAge;
                entity.RETIREMENTELIGIBILITY_SERVICEYEARS = plan.RetirementEligibility.ServiceYears;
                entity.OPTUSESALEPRICESELLALLFLAG = plan.UseSalePriceToCalcTaxableCompForSellAll ? "Y" : "N";
                entity.OPTUSESALEPRICESTCFLAG = plan.UseSalePriceToCalcTaxableCompForSellToCover ? "Y" : "N";
                entity.ACCELERATEVESTOVERRIDE = plan.TerminationShouldAccelerateVesting ? "Y" : "N";
                entity.ACCELERATEVESTADDITIONALYEARS = plan.TerminationAccelerationYears;
                entity.RSUSESALEPRICESELLALLFLAG = "N";
                entity.RSUSESALEPRICESTCFLAG = "N";
                entity.RSPORTALSELECTTAXELECTIONMSG = plan.TaxElectionText.InitialTaxElectionText;
                entity.RSPORTALCURRENTTAXELECTIONMSG = plan.TaxElectionText.ChangeTaxElectionText;
                entity.RSPORTALSUBMITTAXELECTIONMSG = plan.TaxElectionText.SubmitTaxElectionText;
                entity.EXERCISEPACKAGECODEID =
                    context.BS__LOOKUP_VALUES.Where(
                            x =>
                                x.VALUE == plan.ExercisePackage && x.COMPANYID == companyId &&
                                x.LOOKUPCATEGORYID == (int)LookupCategory.ExercisePackageCode)
                        .Select(x => x.LOOKUPID)
                        .FirstOrDefault();
                entity.SHAREPRECISION = plan.SharePrecision;
                entity.PIUVESTINGTYPE = translator.TranslatePiuVestingType(plan.PiuVestingType);
                entity.PIUDISTRIBUTIONMETHOD = translator.TranslatePiuDistributionMethod(plan.PiuDistributionMethod);
                entity.PIUREQ100PCTVESTING = plan.PiuReq100PctVesting ? "Y" : "N";
                entity.PIUWITHHOLDDISTATPAYOUT = plan.PiuWithholdDistAtPayout ? "Y" : "N";
                entity.PIUCASHDISTACCOUNTINGTYPE = translator.TranslatePiuDistributionAccountingType(plan.PiuCashDistAccountingType);
                entity.PIUCASHDISTACCOUNTINGMETHOD = translator.TranslatePiuDistributionAccountingMethod(plan.PiuCashDistAccountingMethod);
                entity.PIUSTOCKDISTACCOUNTINGTYPE = translator.TranslatePiuDistributionAccountingType(plan.PiuStockDistAccountingType);
                entity.PIUSTOCKDISTACCOUNTINGMETHOD = translator.TranslatePiuDistributionAccountingMethod(plan.PiuStockDistAccountingMethod);
                entity.PIUINCLUDEREPURCHASEDSHARES = plan.PiuIncludeRepurchaseInReserveSharesCalculations ? "Y" : "N";
                entity.CASHEXERCISEPERMITTED = plan.CashExercisePermitted ? "Y" : "N";
                entity.VESTINGOCCURS = plan.VestingOccurs ? "Y" : "N";
                entity.VESTINGACCELERATES = plan.VestingAccelerates ? "Y" : "N";
                entity.ACCELERATIONPERCENT = plan.AccelerationPercent;
                entity.ASSUMEDGRANTPRICE = plan.AssumedGrantPrice;

                // vesting rounding rules have special handling
                var vestingRule =
                    plan.RoundingRuleDefinitions.FirstOrDefault(x => x.RoundingPurpose.ToLower() == "vesting") ??
                    new RoundingRuleDefinition();
                entity.VESTROUNDING = translator.TranslateRoundingRule(vestingRule.RoundingRule,
                    "BS__EMS_STOCK_OPTION_PLAN");

                if (createNew)
                {
                    // save the initial plan so we have an ID to work with
                    try
                    {
                        context.EMS_PROPOSED_PLANS.Add(entity);
                        result.RecordsChanged += context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to save plan: {PlanId}", plan.Id);
                        result.Errors.Add("Database error during save operation.");
#if DEBUG
                        result.Errors.Add("Error saving this plan.");
#endif
                        trans.Rollback();
                        return result;
                    }
                }

                UpdateProposedReserveSharesParameter(plan.ReserveSharesParameters, planId, createNew);
                UpdateProposedReserveShares(plan.ReserveShares, planId);

                foreach (var item in plan.GrantNamingRules)
                {
                    // we need the plan to determine the prefix and suffix location since they are not saved to the db yet
                    UpdateProposedGrantNamingRule(item, planId, plan);
                }

                context.SaveChanges();

                // plan level grant numbers & pre/suffix live in a separate spot
                UpdateProposedPlanLevelNextNumber(plan.PlanLevelNextGrantNumber, planId);

                // plan provisions & terms must be updated at the same time since they touch the same entity
                var termAwardTypes = plan.TerminationConfigurations.Select(x => x.AwardType).Distinct();
                foreach (var item in termAwardTypes)
                {
                    var provItem = plan.PlanProvisions.FirstOrDefault(x => x.AwardType == item);
                    var termItems = plan.TerminationConfigurations.FirstOrDefault(x => x.AwardType == item);
                    UpdateProposedPlanProvisionAndTermination(provItem, planId, termItems, item);
                }

                foreach (var item in plan.TaxPaymentConfigurations)
                {
                    UpdateProposedTaxPaymentConfiguration(item, planId);
                }

                var nqso = plan.ExercisePaymentShareElections.FirstOrDefault(a => a.AwardType == AwardType.NQSO);
                if (nqso != null)
                {
                    var pnq = plan.ExercisePaymentShareElections.FirstOrDefault(a => a.AwardType == AwardType.PNQ);
                    if (pnq == null)
                    {
                        pnq = new ExercisePaymentShareElectionConfiguration { AwardType = AwardType.PNQ };
                        plan.ExercisePaymentShareElections.Add(pnq);
                    }
                    pnq.AllowedGrantPaymentMethods.Clear();
                    pnq.AllowedShareElectionMethods.Clear();
                    pnq.AllowedTaxPaymentMethods.Clear();
                    pnq.AllowedGrantPaymentMethods.AddRange(nqso.AllowedGrantPaymentMethods);
                    pnq.AllowedShareElectionMethods.AddRange(nqso.AllowedShareElectionMethods);
                    pnq.AllowedTaxPaymentMethods.AddRange(nqso.AllowedTaxPaymentMethods);
                }

                foreach (var item in plan.ExercisePaymentShareElections)
                {
                    UpdateProposedExercisePaymentShareElection(item, planId);
                }


                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                    result.CreatedPlanId = entity.PROPOSEDPLANID.ToInt();
                    result.CreatedSequenceNumber = entity.SEQUENCENUM.ToInt();

                    // handle raw ODP stuff after the save
                    ReloadProposedAllowedTaxPayments(plan.TaxPaymentConfigurations, planId);

                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to save plan: {PlanId}", plan.Id);
                    result.Errors.Add("Database error during save operation.");
                    trans.Rollback();
                }
            }

            return result;
        }

        [Trace]
        private ISaveResult DeleteProposedPlan(int planId, int companyId, int userId)
        {
            var result = new SaveResult();

            // make sure we are associated with the plan
            var entity =
                context.EMS_PROPOSED_PLANS.FirstOrDefault(
                    x => x.PROPOSEDPLANID == planId && x.BS__EMS_SECURITIES.COMPANYID == companyId);
            if (entity == null)
            {
                result.AddError("Company not associated with plan.");
                return result;
            }

            try
            {
                context.EMS_PROPOSED_PLANS.Remove(entity);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting plan");
                result.AddError("Unable to delete plan");
            }
            return result;
        }

        [Trace]
        private void CreateVestingSchedulesForProposedPlan(int planId, int userId)
        {
            _awardRepository.CreateVestingSchedules(planId, userId, "PPLAN");
        }

        [Trace]
        private void UpdateReserveSharesParameter(List<ReserveSharesParameter> items, int planId, bool createNew)
        {
            var existingItems = context.EMS_PLAN_RESERVE_FACTORS.Where(x => x.STOCKOPTIONPLANID == planId);
            var currentKeys = items.Select(x => x.Id.ToDecimal());
            var removalItems = existingItems.Where(x => !currentKeys.Contains(x.PLANRESERVEFACTORID));
            context.EMS_PLAN_RESERVE_FACTORS.RemoveRange(removalItems);

            foreach (var item in items)
            {
                EMS_PLAN_RESERVE_FACTOR entity;
                if (createNew)
                {
                    entity = new EMS_PLAN_RESERVE_FACTOR();
                    var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_PLAN_RESERVE_FACTOR.NEXTVAL FROM DUAL");
                    entity.PLANRESERVEFACTORID = key.FirstOrDefault();
                    entity.STOCKOPTIONPLANID = planId;
                    context.EMS_PLAN_RESERVE_FACTORS.Add(entity);
                }
                else
                {
                    entity = context.EMS_PLAN_RESERVE_FACTORS.FirstOrDefault(x => x.PLANRESERVEFACTORID == item.Id);
                    if (entity == null)
                    {
                        entity = new EMS_PLAN_RESERVE_FACTOR();
                        var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_PLAN_RESERVE_FACTOR.NEXTVAL FROM DUAL");
                        entity.PLANRESERVEFACTORID = key.FirstOrDefault();
                        entity.STOCKOPTIONPLANID = planId;
                        context.EMS_PLAN_RESERVE_FACTORS.Add(entity);
                    }
                }

                var planTranslator = new PlanEnumTranslator();
                var awardTranslator = new AwardEnumTranslator();
                var typeCode = awardTranslator.TranslateAwardType(item.AwardType, "EMS_AWARD_TYPE");
                var emsaward = context.EMS_AWARD_TYPES.FirstOrDefault(x => x.EMSAWARDTYPECODE == typeCode);
                entity.ASOFDATE = item.AsOfDate.Date;
                entity.EMS_AWARD_TYPE = emsaward;
                entity.RESERVEFACTOR = item.ReserveFactor;
                entity.ROUNDINGCHOICE = planTranslator.TranslateRoundingRule(item.RoundingRule,
                    "EMS_PLAN_RESERVE_FACTOR");
                entity.APPLYMAXPERFORMANCEFACTOR = item.ApplyMaximumPerformanceFactor ? "Y" : "N";
                entity.RETURNPERFCANCELLEDSHARES = item.ReturnPerformanceCancellations ? "Y" : "N";
                entity.RETURNSHARESONMEASUREMENTDATE = "Y";
            }
        }

        [Trace]
        private void UpdateReserveShares(List<ReserveShares> items, int planId)
        {
            var existingItems = context.BS__EMS_PLAN_RESERVE_SHARES.Where(x => x.STOCKOPTIONPLANID == planId);
            var coveredAsOfDates = items.Select(x => x.AsOfDate.Date);
            var removalItems = existingItems.Where(x => !coveredAsOfDates.Contains(x.RESERVEDATE));
            context.BS__EMS_PLAN_RESERVE_SHARES.RemoveRange(removalItems);

            foreach (var item in items)
            {
                BS__EMS_PLAN_RESERVE_SHARES entity =
                    context.BS__EMS_PLAN_RESERVE_SHARES.FirstOrDefault(
                        x => x.STOCKOPTIONPLANID == planId && x.RESERVEDATE == item.AsOfDate.Date);
                if (entity == null)
                {
                    entity = new BS__EMS_PLAN_RESERVE_SHARES();
                    entity.RESERVEDATE = item.AsOfDate.Date;
                    entity.STOCKOPTIONPLANID = planId;
                    context.BS__EMS_PLAN_RESERVE_SHARES.Add(entity);
                }

                entity.RESERVESHARES = item.Shares;
                entity.COMMENTS = item.Comment;
            }
        }

        [Trace]
        private void UpdateGrantNamingRule(GrantNamingRule item, int planId, StockIncentivePlan plan)
        {
            var translator = new AwardEnumTranslator();
            var optionCode = translator.TranslateAwardType(item.AwardType, "BS__EMS_OPTION_GRANT_NEXT_NUM");
            BS__EMS_OPTION_GRANT_NEXT_NUM nextnumEntity =
                context.BS__EMS_OPTION_GRANT_NEXT_NUMS.FirstOrDefault(
                    x => x.STOCKOPTIONPLANID == planId && x.OPTIONTYPECODE.Trim() == optionCode);
            BS__EMS_STK_OPT_PLAN_PROVISION provisionEntity =
                context.BS__EMS_STK_OPT_PLAN_PROVISIONS.FirstOrDefault(
                    x => x.STOCKOPTIONPLANID == planId && x.OPTIONTYPECODE.Trim() == optionCode);
            // plan level settings have not been saved to the db yet, we have to get from UI values passed in
            var planLevelSettings = new
            {
                PrefixLocation = plan.GrantNumberPrefixLevel,
                SuffixLocation = plan.GrantNumberSuffixLevel
            };

            if (nextnumEntity == null && item.NextNumber.HasValue)
            {
                nextnumEntity = new BS__EMS_OPTION_GRANT_NEXT_NUM();
                nextnumEntity.STOCKOPTIONPLANID = planId;
                nextnumEntity.OPTIONTYPECODE = optionCode;
                context.BS__EMS_OPTION_GRANT_NEXT_NUMS.Add(nextnumEntity);
            }

            if (provisionEntity == null && (!String.IsNullOrEmpty(item.Prefix) || !String.IsNullOrEmpty(item.Suffix)))
            {
                provisionEntity = new BS__EMS_STK_OPT_PLAN_PROVISION();
                provisionEntity.STOCKOPTIONPLANID = planId;
                provisionEntity.OPTIONTYPECODE = optionCode;
                context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Add(provisionEntity);
            }

            // set nextnumber to 0 if it has no value, this resets any previously entered values
            if (nextnumEntity != null)
            {
                nextnumEntity.LASTMODDATETIME = DateTime.Now;
                nextnumEntity.NEXTNUMBER = item.NextNumber.HasValue ? item.NextNumber.Value : 0;
            }

            if (provisionEntity != null && (item.Prefix != null || item.Suffix != null))
            {
                provisionEntity.GRANTNBRPREFIX = planLevelSettings.PrefixLocation == GrantNumberLevel.OptionType ? item.Prefix : "";
                provisionEntity.GRANTNBRSUFFIX = planLevelSettings.SuffixLocation == GrantNumberLevel.OptionType ? item.Suffix : "";
            }
        }

        [Trace]
        private void UpdatePlanLevelNextNumber(int nextNumber, int planId)
        {
            BS__EMS_OPTION_GRANT_NEXT_NUM nextnumEntity =
                context.BS__EMS_OPTION_GRANT_NEXT_NUMS.FirstOrDefault(x => x.STOCKOPTIONPLANID == planId && x.OPTIONTYPECODE.Trim() == "Plan");

            if (nextnumEntity == null)
            {
                nextnumEntity = new BS__EMS_OPTION_GRANT_NEXT_NUM();
                nextnumEntity.STOCKOPTIONPLANID = planId;
                nextnumEntity.OPTIONTYPECODE = "Plan";
                context.BS__EMS_OPTION_GRANT_NEXT_NUMS.Add(nextnumEntity);
            }

            nextnumEntity.LASTMODDATETIME = DateTime.Now;
            nextnumEntity.NEXTNUMBER = nextNumber;
        }

        [Trace]
        private void UpdatePlanProvisionAndTermination(PlanProvision provItem, int planId, AwardTerminationConfiguration termItem, AwardType awardType)
        {
            var translator = new AwardEnumTranslator();
            var optionCode = translator.TranslateAwardType(awardType, "BS__EMS_STK_OPT_PLAN_PROVISION");
            BS__EMS_STK_OPT_PLAN_PROVISION provisionEntity =
                context.BS__EMS_STK_OPT_PLAN_PROVISIONS.FirstOrDefault(
                    x => x.STOCKOPTIONPLANID == planId && x.OPTIONTYPECODE == optionCode);

            if (provisionEntity == null)
            {
                provisionEntity = new BS__EMS_STK_OPT_PLAN_PROVISION();
                provisionEntity.STOCKOPTIONPLANID = planId;
                provisionEntity.OPTIONTYPECODE = optionCode;

                if (awardType == AwardType.CSAR || awardType == AwardType.ISO || awardType == AwardType.NQSO ||
                    awardType == AwardType.PNQ || awardType == AwardType.SSAR || awardType == AwardType.RSA ||
                    awardType == AwardType.RSU || awardType == AwardType.RSP || awardType == AwardType.CRSU ||
                    awardType == AwardType.CPSU || awardType == AwardType.PSS || awardType == AwardType.PSU ||
                    awardType == AwardType.PIU)
                {
                    context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Add(provisionEntity);
                }

            }

            if (provItem == null)
            {
                provItem = new PlanProvision();
                provItem.AllowEarlyExercise = false;
                provItem.RequireExerciseApproval = false;
                provItem.ExpirationDays = 0;
                provItem.ExpirationMonths = 0;
                provItem.ExpirationYears = 0;
            }

            provisionEntity.ALLOWEARLYEXERCISE = provItem.AllowEarlyExercise ? "Y" : "N";
            provisionEntity.REQUIREEXERCISEAPPROVAL = provItem.RequireExerciseApproval ? "Y" : "N";
            provisionEntity.EXPIRATIONDAYS = provItem.ExpirationDays;
            provisionEntity.EXPIRATIONMONTHS = provItem.ExpirationMonths;
            provisionEntity.EXPIRATIONYEARS = provItem.ExpirationYears;

            if (termItem != null)
            {
                var forCauseAction = termItem.TerminationConfigurations.FirstOrDefault(x => x.TerminationType == TerminationType.ForCause) ?? new TerminationConfiguration();
                var involuntaryAction = termItem.TerminationConfigurations.FirstOrDefault(x => x.TerminationType == TerminationType.Involuntary) ?? new TerminationConfiguration();
                var voluntaryAction = termItem.TerminationConfigurations.FirstOrDefault(x => x.TerminationType == TerminationType.Voluntary) ?? new TerminationConfiguration();
                var disabilityAction = termItem.TerminationConfigurations.FirstOrDefault(x => x.TerminationType == TerminationType.Disability) ?? new TerminationConfiguration();
                var deathAction = termItem.TerminationConfigurations.FirstOrDefault(x => x.TerminationType == TerminationType.Death) ?? new TerminationConfiguration();
                var retirementAction = termItem.TerminationConfigurations.FirstOrDefault(x => x.TerminationType == TerminationType.Retirement) ?? new TerminationConfiguration();

                provisionEntity.TERMCAUSEEXPDAYS = forCauseAction.TerminationExercisePeriod == TerminationExercisePeriod.Days ? forCauseAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMCAUSEEXPMOS = forCauseAction.TerminationExercisePeriod == TerminationExercisePeriod.Months ? forCauseAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMINVOLUNTARYEXPDAYS = involuntaryAction.TerminationExercisePeriod == TerminationExercisePeriod.Days ? involuntaryAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMINVOLUNTARYEXPMOS = involuntaryAction.TerminationExercisePeriod == TerminationExercisePeriod.Months ? involuntaryAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMVOLUNTARYEXPDAYS = voluntaryAction.TerminationExercisePeriod == TerminationExercisePeriod.Days ? voluntaryAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMVOLUNTARYEXPMOS = voluntaryAction.TerminationExercisePeriod == TerminationExercisePeriod.Months ? voluntaryAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMDISABILITYEXPDAYS = disabilityAction.TerminationExercisePeriod == TerminationExercisePeriod.Days ? disabilityAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMDISABILITYEXPMOS = disabilityAction.TerminationExercisePeriod == TerminationExercisePeriod.Months ? disabilityAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMDEATHEXPDAYS = deathAction.TerminationExercisePeriod == TerminationExercisePeriod.Days ? deathAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMDEATHEXPMOS = deathAction.TerminationExercisePeriod == TerminationExercisePeriod.Months ? deathAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMRETIREMENTEXPDAYS = retirementAction.TerminationExercisePeriod == TerminationExercisePeriod.Days ? retirementAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMRETIREMENTEXPMOS = retirementAction.TerminationExercisePeriod == TerminationExercisePeriod.Months ? retirementAction.TerminationExercisePeriodUnits : 0;

                // lookup table have harded coded termination ID's as follows:
                // 1 = for cause
                // 2 = voluntary
                // 3 = involuntary
                // 4 = death
                // 5 = disability
                // 459 = retirement

                var planTranslator = new PlanEnumTranslator();

                var forCauseEntity = context.EMS_PLAN_TERM_ACTIONS.FirstOrDefault(x => x.STOCKOPTIONPLANID == planId && x.EMSAWARDTYPECODE == optionCode && x.TERMINATIONTYPELOOKUPID == 1);
                if (forCauseEntity == null)
                {
                    forCauseEntity = new EMS_PLAN_TERM_ACTION();
                    forCauseEntity.STOCKOPTIONPLANID = planId;
                    forCauseEntity.TERMINATIONTYPELOOKUPID = 1;
                    forCauseEntity.EMSAWARDTYPECODE = optionCode;
                    context.EMS_PLAN_TERM_ACTIONS.Add(forCauseEntity);
                }
                forCauseEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(forCauseAction.TerminationAction);

                var voluntaryEntity = context.EMS_PLAN_TERM_ACTIONS.FirstOrDefault(x => x.STOCKOPTIONPLANID == planId && x.EMSAWARDTYPECODE == optionCode && x.TERMINATIONTYPELOOKUPID == 2);
                if (voluntaryEntity == null)
                {
                    voluntaryEntity = new EMS_PLAN_TERM_ACTION();
                    voluntaryEntity.STOCKOPTIONPLANID = planId;
                    voluntaryEntity.TERMINATIONTYPELOOKUPID = 2;
                    voluntaryEntity.EMSAWARDTYPECODE = optionCode;
                    context.EMS_PLAN_TERM_ACTIONS.Add(voluntaryEntity);
                }
                voluntaryEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(voluntaryAction.TerminationAction);

                var involuntaryEntity = context.EMS_PLAN_TERM_ACTIONS.FirstOrDefault(x => x.STOCKOPTIONPLANID == planId && x.EMSAWARDTYPECODE == optionCode && x.TERMINATIONTYPELOOKUPID == 3);
                if (involuntaryEntity == null)
                {
                    involuntaryEntity = new EMS_PLAN_TERM_ACTION();
                    involuntaryEntity.STOCKOPTIONPLANID = planId;
                    involuntaryEntity.TERMINATIONTYPELOOKUPID = 3;
                    involuntaryEntity.EMSAWARDTYPECODE = optionCode;
                    context.EMS_PLAN_TERM_ACTIONS.Add(involuntaryEntity);
                }
                involuntaryEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(involuntaryAction.TerminationAction);

                var deathEntity = context.EMS_PLAN_TERM_ACTIONS.FirstOrDefault(x => x.STOCKOPTIONPLANID == planId && x.EMSAWARDTYPECODE == optionCode && x.TERMINATIONTYPELOOKUPID == 4);
                if (deathEntity == null)
                {
                    deathEntity = new EMS_PLAN_TERM_ACTION();
                    deathEntity.STOCKOPTIONPLANID = planId;
                    deathEntity.TERMINATIONTYPELOOKUPID = 4;
                    deathEntity.EMSAWARDTYPECODE = optionCode;
                    context.EMS_PLAN_TERM_ACTIONS.Add(deathEntity);
                }
                deathEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(deathAction.TerminationAction);

                var disabilityEntity = context.EMS_PLAN_TERM_ACTIONS.FirstOrDefault(x => x.STOCKOPTIONPLANID == planId && x.EMSAWARDTYPECODE == optionCode && x.TERMINATIONTYPELOOKUPID == 5);
                if (disabilityEntity == null)
                {
                    disabilityEntity = new EMS_PLAN_TERM_ACTION();
                    disabilityEntity.STOCKOPTIONPLANID = planId;
                    disabilityEntity.TERMINATIONTYPELOOKUPID = 5;
                    disabilityEntity.EMSAWARDTYPECODE = optionCode;
                    context.EMS_PLAN_TERM_ACTIONS.Add(disabilityEntity);
                }
                disabilityEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(disabilityAction.TerminationAction);

                var retirementEntity = context.EMS_PLAN_TERM_ACTIONS.FirstOrDefault(x => x.STOCKOPTIONPLANID == planId && x.EMSAWARDTYPECODE == optionCode && x.TERMINATIONTYPELOOKUPID == 459);
                if (retirementEntity == null)
                {
                    retirementEntity = new EMS_PLAN_TERM_ACTION();
                    retirementEntity.STOCKOPTIONPLANID = planId;
                    retirementEntity.TERMINATIONTYPELOOKUPID = 459;
                    retirementEntity.EMSAWARDTYPECODE = optionCode;
                    context.EMS_PLAN_TERM_ACTIONS.Add(retirementEntity);
                }
                retirementEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(retirementAction.TerminationAction);
            }

        }

        [Trace]
        private void UpdateFairMarketValueDefinitions(FairMarketValueDefinition item, int planId)
        {
            var translator = new PlanEnumTranslator();
            var categoryCode = translator.TranslateFairMarketValueCategory(item.FairMarketValueType.FairMarketValueCategory);
            var fmvEntity =
                context.EMS_PLAN_FMV_DEFINITIONS.FirstOrDefault(
                    x => x.STOCKOPTIONPLANID == planId && x.EMS_PLAN_FMV_DEFINITION_TYPE.FMVDESCRIPTION == item.FairMarketValueType.ValueType && x.EMS_PLAN_FMV_DEFINITION_TYPE.CATEGORY == categoryCode);
            if (fmvEntity == null)
            {
                fmvEntity = new EMS_PLAN_FMV_DEFINITION();
                fmvEntity.STOCKOPTIONPLANID = planId;
                fmvEntity.FMVTYPE =
                    context.EMS_PLAN_FMV_DEFINITION_TYPES.Where(
                        x => x.FMVDESCRIPTION == item.FairMarketValueType.ValueType && x.CATEGORY == categoryCode)
                        .Select(x => x.FMVTYPE)
                        .FirstOrDefault();
                context.EMS_PLAN_FMV_DEFINITIONS.Add(fmvEntity);

            }

            fmvEntity.FMVBASIS = translator.TranslateFMVBasis(item.Basis);
            fmvEntity.FMVDAYRULE = translator.TranslatePriceDay(item.PriceDay);
            fmvEntity.FMVCLOSEDMARKETRULE = translator.TranslateExchangeClosedRule(item.ExchangeClosedRule);
        }

        [Trace]
        private void UpdateRoundingRuleDefinitions(RoundingRuleDefinition item, int planId)
        {
            // vesting rounding rule is handled atr the plan level
            if (item.RoundingPurpose.ToLower() == "vesting") return;

            var translator = new PlanEnumTranslator();
            var categoryCode = translator.TranslateRoundingCategory(item.RoundingCategory);

            var roundingEntity =
                context.EMS_ROUNDINGS.FirstOrDefault(
                    x => x.STOCKOPTIONPLANID == planId && x.EMS_ROUNDING_PURPOSE.ROUNDINGPURPOSE == item.RoundingPurpose && x.EMS_ROUNDING_PURPOSE.ROUNDINGCATEGORY == categoryCode);

            if (roundingEntity == null)
            {
                roundingEntity = new EMS_ROUNDING();
                context.EMS_ROUNDINGS.Add(roundingEntity);
                roundingEntity.STOCKOPTIONPLANID = planId;
                roundingEntity.ROUNDINGPURPOSECODE =
                    context.EMS_ROUNDING_PURPOSES.Where(x => x.ROUNDINGPURPOSE == item.RoundingPurpose && x.ROUNDINGCATEGORY == categoryCode)
                        .Select(x => x.ROUNDINGPURPOSECODE)
                        .FirstOrDefault();
            }

            roundingEntity.RULE = translator.TranslateRoundingRule(item.RoundingRule, "EMS_ROUNDING");
            roundingEntity.SHPAYRESCODE = translator.TranslateRoundingResidualTreatment(item.RoundingResidualTreatment, item.RoundingRule, "EMS_ROUNDING");

        }

        [Trace]
        private void UpdateTaxPaymentConfiguration(TaxPaymentConfiguration item, int planId)
        {
            var awardTranslator = new AwardEnumTranslator();
            var planTranslator = new PlanEnumTranslator();

            var optionCode = awardTranslator.TranslateAwardType(item.AwardType, "EMS_RS_TAX_PMNT_METHOD");
            string piuVestingType = planTranslator.TranslatePiuVestingType(item.PiuVestingType);

            var transactionCode = context.EMS_TRANSACTION_TYPES.Where(x => x.DESCRIPTION == item.TaxEvent)
                    .Select(x => x.TRANSACTIONTYPECODE)
                    .FirstOrDefault();

            var taxEntity =
                context.EMS_RS_TAX_PMNT_METHODS.FirstOrDefault(
                    x => x.STOCKOPTIONPLANID == planId && x.RESTRICTEDSTOCKTYPECODE == optionCode && x.TRANSACTIONTYPECODE == transactionCode && x.PIUVESTINGTYPE == piuVestingType);

            if (taxEntity == null)
            {
                taxEntity = new EMS_RS_TAX_PMNT_METHOD();
                taxEntity.STOCKOPTIONPLANID = planId;
                taxEntity.RESTRICTEDSTOCKTYPECODE = optionCode;
                taxEntity.TRANSACTIONTYPECODE = transactionCode;
                context.EMS_RS_TAX_PMNT_METHODS.Add(taxEntity);
            }

            var taxTranslator = new TaxEnumTranslator();

            taxEntity.ALLOWPARTELECTION = item.ParticipantTaxPaymentElectionPermitted ? "Y" : "N";
            taxEntity.DEFAULTPAYMENTMETHOD = item.DefaultTaxPaymentMethod != TaxPaymentMethod.Undefined ? taxTranslator.TranslateTaxPaymentMethod(item.DefaultTaxPaymentMethod) : null;
            taxEntity.BACKUPPAYMENTMETHOD = item.DefaultTaxPaymentMethodDuringBlackout != TaxPaymentMethod.Undefined ? taxTranslator.TranslateTaxPaymentMethod(item.DefaultTaxPaymentMethodDuringBlackout) : null;
            taxEntity.ELECTIONPERIODOPENDAYS = item.OpenElectionDaysBeforeTaxEvent;
            taxEntity.ELECTIONPERIODCLOSEDAYS = item.CloseElectionDaysBeforeTaxEvent;
            taxEntity.LASTMODDATETIME = DateTime.Now;
            taxEntity.PIUVESTINGTYPE = piuVestingType;
        }

        [Trace]
        private void ReloadAllowedTaxPayments(List<TaxPaymentConfiguration> taxConfigurations, int planId)
        {
            var taxTranslator = new TaxEnumTranslator();
            var awardTranslator = new AwardEnumTranslator();
            var planTranslator = new PlanEnumTranslator();

            foreach (TaxPaymentConfiguration taxConfig in taxConfigurations)
            {
                string transactionCode = context.EMS_TRANSACTION_TYPES.Where(x => x.DESCRIPTION == taxConfig.TaxEvent)
                    .Select(x => x.TRANSACTIONTYPECODE)
                    .FirstOrDefault();
                string optionCode = awardTranslator.TranslateAwardType(taxConfig.AwardType, "EMS_RS_TAX_PMNT_METHOD");
                string piuVestingType = planTranslator.TranslatePiuVestingType(taxConfig.PiuVestingType);

                // nuke the data first
                var clearingSql = new StringBuilder();
                clearingSql.Append("DELETE FROM EMS_RS_TAX_PMNT_METHOD_ALLOWED ");
                clearingSql.Append("WHERE STOCKOPTIONPLANID = :STOCKOPTIONPLANID AND RESTRICTEDSTOCKTYPECODE = :RESTRICTEDSTOCKTYPECODE AND TRANSACTIONTYPECODE = :TRANSACTIONTYPECODE ");
                clearingSql.Append("AND PIUVESTINGTYPE = :PIUVESTINGTYPE ");
                var oracleParams = new[]
                {
                    new OracleParameter("STOCKOPTIONPLANID", OracleDbType.Int32).Value = planId,
                    new OracleParameter("RESTRICTEDSTOCKTYPECODE", OracleDbType.Varchar2).Value = optionCode,
                    new OracleParameter("TRANSACTIONTYPECODE", OracleDbType.Varchar2).Value = transactionCode,
                    new OracleParameter("PIUVESTINGTYPE", OracleDbType.Varchar2).Value = piuVestingType
                };
                context.Database.ExecuteSqlCommand(clearingSql.ToString(), oracleParams);

                // reload
                foreach (TaxPaymentMethod paymentType in taxConfig.TaxPaymentElectionChoices)
                {
                    StringBuilder sql = new StringBuilder();
                    sql.Append("INSERT INTO EMS_RS_TAX_PMNT_METHOD_ALLOWED (STOCKOPTIONPLANID,RESTRICTEDSTOCKTYPECODE,TRANSACTIONTYPECODE,TAXPAYMENTMETHODID,PIUVESTINGTYPE) ");
                    sql.Append("VALUES(:planid,:optioncode,:transcode,:taxmethod,:piuvestingtype) ");

                    string taxDesc = paymentType.GetDescription();
                    string taxMethodString = taxTranslator.TranslateTaxPaymentMethod(paymentType);
                    decimal taxMethod = context.EMS_TAX_PAYMENT_METHOD_TYPES.Where(
                        x => x.TAXPAYMENTMETHOD == taxMethodString && x.TAXPAYMENTMETHODDESCRIPTION == taxDesc)
                        .Select(x => x.TAXPAYMENTMETHODID)
                        .FirstOrDefault();

                    oracleParams = new[]
                    {
                        new OracleParameter("planid", OracleDbType.Int32).Value = planId,
                        new OracleParameter("optioncode", OracleDbType.Varchar2).Value = optionCode,
                        new OracleParameter("transcode", OracleDbType.Varchar2).Value = transactionCode,
                        new OracleParameter("taxmethod", OracleDbType.Int32).Value = taxMethod,
                        new OracleParameter("piuvestingtype", OracleDbType.Varchar2).Value = piuVestingType
                    };

                    context.Database.ExecuteSqlCommand(sql.ToString(), oracleParams);
                }
            }

        }

        [Trace]
        private void UpdateDividendEquivalentConfiguration(DividendEquivalentConfiguration item, int planId)
        {
            var awardTranslator = new AwardEnumTranslator();
            var optionCode = awardTranslator.TranslateAwardType(item.AwardType, "BS__EMS_STK_OPT_PLAN_PROVISION");
            var deu =
                context.EMS_PLAN_DIV_EQUIV.FirstOrDefault(
                    x => x.STOCKOPTIONPLANID == planId && x.RESTRICTEDSTOCKTYPECODE == optionCode);

            if (deu == null)
            {
                deu = new EMS_PLAN_DIV_EQUIV();
                context.EMS_PLAN_DIV_EQUIV.Add(deu);
                deu.STOCKOPTIONPLANID = planId;
                deu.RESTRICTEDSTOCKTYPECODE = optionCode;
            }

            deu.DEVESTINGMETHOD = awardTranslator.TranslateDividendEquivalentVestingMethod(item.DividendEquivalentVestingMethod);
            deu.DIVEQUIV = awardTranslator.TranslateDividendEquivalentType(item.DividendEquivalentType);

        }

        [Trace]
        private void UpdateExercisePaymentShareElection(ExercisePaymentShareElectionConfiguration item, int planId)
        {
            var awardTranslator = new AwardEnumTranslator();
            var optionCode = awardTranslator.TranslateAwardType(item.AwardType, "EMS_PLAN_PAYMENT_METHOD");

            var methods = context.EMS_PLAN_PAYMENT_METHODS.Where(x => x.STOCKOPTIONPLANID == planId && x.AWARDTYPE == optionCode);
            foreach (var method in methods)
            {
                context.EMS_PLAN_PAYMENT_METHODS.Remove(method);
            }

            var taxTranslator = new TaxEnumTranslator();
            foreach (var taxPayment in item.AllowedTaxPaymentMethods)
            {
                var code = taxTranslator.TranslateTaxPaymentMethod(taxPayment);
                var method = new EMS_PLAN_PAYMENT_METHOD();
                method.AWARDTYPE = optionCode;
                method.STOCKOPTIONPLANID = planId;
                method.ITEM = "TAX";
                method.ALLOWEDFLAG = "Y";
                method.METHOD = code;
                context.EMS_PLAN_PAYMENT_METHODS.Add(method);
            }

            foreach (var grantPayment in item.AllowedGrantPaymentMethods)
            {
                var code = awardTranslator.TranslateAwardPaymentMethod(grantPayment);
                var method = new EMS_PLAN_PAYMENT_METHOD();
                method.AWARDTYPE = optionCode;
                method.STOCKOPTIONPLANID = planId;
                method.ITEM = "GP";
                method.ALLOWEDFLAG = "Y";
                method.METHOD = code;
                context.EMS_PLAN_PAYMENT_METHODS.Add(method);
            }

            foreach (var election in item.AllowedShareElectionMethods)
            {
                var code = awardTranslator.TranslateShareElectionMethod(election);
                var method = new EMS_PLAN_PAYMENT_METHOD();
                method.AWARDTYPE = optionCode;
                method.STOCKOPTIONPLANID = planId;
                method.ITEM = "SE";
                method.ALLOWEDFLAG = "Y";
                method.METHOD = code;
                context.EMS_PLAN_PAYMENT_METHODS.Add(method);
            }


        }

        [Trace]
        private List<StockIncentivePlan> QueryPlans(int companyId, int? planId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_STOCK_OPTION_PLAN>();
            predicate = predicate.And(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
            if (planId.HasValue) predicate = predicate.And(x => x.STOCKOPTIONPLANID == planId.Value);

            var entities =
                context.BS__EMS_STOCK_OPTION_PLANS.AsExpandable().Where(predicate).Select(x => new
                {
                    Id = x.STOCKOPTIONPLANID,
                    SecurityId = x.SECURITYID ?? 0,
                    PlanName = x.STOCKOPTIONPLANNAME,
                    PlanCurrency = x.PLANCURRENCY, // TODO Default Currency Value - Company Baseline Currency [ Setting>Company>General ]
                    CompanyPlanId = x.CLIENTOPTIONPLANID,
                    EffectiveDate = x.EFFECTIVEDATE,
                    PlanExpirationYears = x.EXPIRATIONYEARS,
                    PricingModel = x.PRICINGMODEL,
                    UseDividendsInPricing = x.USEDIVIDENDINPRICING == "Y",
                    PreAdoptionExpenseAllocation = x.PREADOPTIONEXPALLOCMETHOD ?? "S",
                    PostAdoptionExpenseAllocationNonPerfAwards = x.EXPENSEALLOCATIONMETHOD ?? "S",
                    PostAdoptionExpenseAllocationPerfAwards = x.EXPENSEALLOCATIONMETHOD4PERF ?? "G",
                    GrantLifeModel = x.GRANTLIFEMODEL ?? "S",
                    StraightLineExpensingMethod = x.STRAIGHTLINEMETHOD ?? "GREATER",
                    GrantNumberLevel = x.NEXTGRANTNBRLOCATION ?? "P",
                    GrantNumberPrefixLevel = x.GRANTNBRPREFIXLOCATION ?? "P",
                    GrantNumberSuffixLevel = x.GRANTNBRSUFFIXLOCATION ?? "P",
                    PlanLevelGrantPrefix = x.GRANTNBRPREFIX,
                    PlanLevelNextGrantNumbers = x.BS__EMS_OPTION_GRANT_NEXT_NUM.Where(y => y.OPTIONTYPECODE == "Plan"),
                    PlanlevelGrantSuffix = x.GRANTNBRSUFFIX,
                    CalcVolatilityDynamically = x.COMPUTEVOLATILITYDYNAMICALLY == "Y",
                    VolatilityLookbackYears = x.DYNAMICVOLATILITYYEARS,
                    CalculateSharesGrantedFromSalary = x.CALCSHARESGRANTEDFROMSALARY == "Y",
                    ComputeFVforPerfAsOf = x.FVASOFGRANTORVESTSTARTDATE ?? "G",
                    ApprovedByShareholders = x.SHAREHOLDERAPPROVED == "Y",
                    AmortizeExpenseFrom = x.EXPENSINGSTARTDATEFLAG,
                    AccountingMarketPriceForFMVGrantDate = x.FMVGRANTDATEMETHOD,
                    DefaultGrantActionSetup = x.GRANTACTIONSETUPCODE,
                    ParticipateInEarnings = x.PARTICIPATEINEARNINGS == "Y",
                    WhenApplyDefaultRSTaxPayMethod = x.WHENTOAPPLYDEFAULTTAXMETHOD ?? "G",
                    ReleaseTermSelection = x.RELEASETERM_TYPE,
                    ReleaseTermDate = x.RELEASETERM_DATE,
                    ReleaseTermYears = x.RELEASETERM_YEARS,
                    UseSalePriceCalcTaxableCompIfSellAll = x.OPTUSESALEPRICESELLALLFLAG == "Y",
                    UseSalePriceCalcTaxableCompifSellToCover = x.OPTUSESALEPRICESTCFLAG == "Y",
                    TerminationShouldAccelerateVesting = x.ACCELERATEVESTOVERRIDE == "Y",
                    TerminationAccelerationYears = x.ACCELERATEVESTADDITIONALYEARS,
                    SequenceNumber = x.SEQUENCENUM,
                    PortalInitialTax = x.RSPORTALSELECTTAXELECTIONMSG,
                    PortalChangeTax = x.RSPORTALCURRENTTAXELECTIONMSG,
                    PortalSubmitTax = x.RSPORTALSUBMITTAXELECTIONMSG,
                    SecurityName = x.BS__EMS_SECURITIES.SECURITYNAME,
                    SecurityStockExchangeCurrency = x.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY,
                    ReserveShares = x.BS__EMS_PLAN_RESERVE_SHARES,
                    ExercisePackage = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPCATEGORYID == (int)LookupCategory.ExercisePackageCode && y.COMPANYID == companyId && y.LOOKUPID == x.EXERCISEPACKAGECODEID).Max(y => y.VALUE),
                    SharePrecision = x.SHAREPRECISION,
                    PiuVestingType = x.PIUVESTINGTYPE ?? "T",
                    PiuDistributionMethod = x.PIUDISTRIBUTIONMETHOD,
                    PiuReq100PctVesting = x.PIUREQ100PCTVESTING ?? "N",
                    PiuWithholdDistAtPayout = x.PIUWITHHOLDDISTATPAYOUT ?? "N",
                    PiuCashDistAccountingType = x.PIUCASHDISTACCOUNTINGTYPE,
                    PiuCashDistAccountingMethod = x.PIUCASHDISTACCOUNTINGMETHOD,
                    PiuStockDistAccountingType = x.PIUSTOCKDISTACCOUNTINGTYPE,
                    PiuStockDistAccountingMethod = x.PIUSTOCKDISTACCOUNTINGMETHOD,
                    PiuIncludeRepurchaseInReserveSharesCalculations = x.PIUINCLUDEREPURCHASEDSHARES ?? "N",
                    UseCalculateVolatilityDynamic = x.USE_CALCVOLATILITYDYNAMIC ?? "N",
                    CacheExercisePermitted = x.CASHEXERCISEPERMITTED,
                    VestingOccurs = x.VESTINGOCCURS,
                    VestingAccelerates = x.VESTINGACCELERATES,
                    AccelerationPercent = x.ACCELERATIONPERCENT,
                    EnablePiu = x.ENABLEPIU == "Y",
                    ServiceYears = x.RETIREMENTELIGIBILITY_SERVICEYEARS,
                    RetirementAge = x.RETIREMENTELIGIBILITY_RETIREMENTAGE
                }).ToList();

            var translator = new PlanEnumTranslator();
            var awardTranslator = new AwardEnumTranslator();

            var plans = new List<StockIncentivePlan>();
            foreach (var entity in entities)
            {
                var plan = new StockIncentivePlan();
                plan.Id = entity.Id.ToInt();
                plan.CompanyId = companyId;
                plan.PlanName = entity.PlanName;
                plan.PlanCurrency = entity.PlanCurrency;
                plan.PlanExpirationYears = entity.PlanExpirationYears?.ToInt() ?? 0;
                plan.Security = new Security
                {
                    Id = entity.SecurityId.ToInt(),
                    SecurityName = entity.SecurityName,
                    StockExchangeCurrency = entity.SecurityStockExchangeCurrency,
                };
                plan.EffectiveDate = entity.EffectiveDate?.Date ?? new DateTime();
                plan.PricingModel = translator.TranslatePricingModel(entity.PricingModel);
                plan.UseDividendsInPricing = entity.UseDividendsInPricing;
                plan.PreAdoptionExpenseAllocation = translator.TranslateExpenseAllocation(entity.PreAdoptionExpenseAllocation);
                plan.PostAdoptionExpenseAllocationNonPerformanceAwards = translator.TranslateExpenseAllocation(entity.PostAdoptionExpenseAllocationNonPerfAwards);
                plan.PostAdoptionExpenseAllocationPerformanceAwards = translator.TranslateExpenseAllocation(entity.PostAdoptionExpenseAllocationPerfAwards);
                plan.GrantLifeModel = translator.TranslateGrantLifeModel(entity.GrantLifeModel);
                plan.StraightLineExpensingMethod = translator.TranslateStraightLineExpensingMethod(entity.StraightLineExpensingMethod);
                plan.GrantNumberLevel = translator.TranslateGrantNumberLevel(entity.GrantNumberLevel);
                plan.GrantNumberPrefixLevel = translator.TranslateGrantNumberLevel(entity.GrantNumberPrefixLevel);
                plan.GrantNumberSuffixLevel = translator.TranslateGrantNumberLevel(entity.GrantNumberSuffixLevel);
                plan.PlanLevelGrantPrefix = entity.PlanLevelGrantPrefix ?? "";
                plan.PlanLevelNextGrantNumber = entity.PlanLevelNextGrantNumbers.ToList().Select(x => x.NEXTNUMBER).FirstOrDefault().ToInt();
                plan.PlanlevelGrantSuffix = entity.PlanlevelGrantSuffix ?? "";
                plan.CalculateVolatilityDynamically = entity.CalcVolatilityDynamically;
                plan.VolatilityLookbackYears = entity.VolatilityLookbackYears?.ToDecimal();
                plan.CompanyPlanId = entity.CompanyPlanId ?? "";
                plan.ComputeFairValueForPerformanceAwardsAsOf = translator.TranslateExpenseStartType(entity.ComputeFVforPerfAsOf);
                plan.AmortizeExpenseAsOf = translator.TranslateExpenseStartType(entity.AmortizeExpenseFrom);
                plan.ApprovedByShareholders = entity.ApprovedByShareholders;
                plan.GrantDateMarketPriceType = translator.TranslateGrantDateMarketPriceType(entity.AccountingMarketPriceForFMVGrantDate);
                plan.DefaultGrantActionSetup = translator.TranslateGrantActionSetup(entity.DefaultGrantActionSetup.ToInt());
                plan.ParticipateInEarnings = entity.ParticipateInEarnings;
                plan.WhenToApplyDefaultRSTaxPaymentMethod = translator.TranslateRSTaxPaymentMethodTiming(entity.WhenApplyDefaultRSTaxPayMethod);
                plan.UseSalePriceToCalcTaxableCompForSellAll = entity.UseSalePriceCalcTaxableCompIfSellAll;
                plan.UseSalePriceToCalcTaxableCompForSellToCover = entity.UseSalePriceCalcTaxableCompifSellToCover;
                plan.TerminationShouldAccelerateVesting = entity.TerminationShouldAccelerateVesting;
                plan.TerminationAccelerationYears = entity.TerminationAccelerationYears.ToInt();
                plan.SequenceNumber = entity.SequenceNumber?.ToInt() ?? 0;
                plan.ExercisePackage = entity.ExercisePackage;
                plan.PiuVestingType = translator.TranslatePiuVestingType(entity.PiuVestingType);
                plan.PiuDistributionMethod = translator.TranslatePiuDistributionMethod(entity.PiuDistributionMethod ?? "");
                plan.PiuReq100PctVesting = entity.PiuReq100PctVesting.ToBoolean();
                plan.PiuWithholdDistAtPayout = entity.PiuWithholdDistAtPayout.ToBoolean();
                plan.PiuCashDistAccountingType = translator.TranslatePiuDistributionAccountingType(entity.PiuCashDistAccountingType);
                plan.PiuCashDistAccountingMethod = translator.TranslatePiuDistributionAccountingMethod(entity.PiuCashDistAccountingMethod);
                plan.PiuStockDistAccountingType = translator.TranslatePiuDistributionAccountingType(entity.PiuStockDistAccountingType);
                plan.PiuStockDistAccountingMethod = translator.TranslatePiuDistributionAccountingMethod(entity.PiuStockDistAccountingMethod);
                plan.PiuIncludeRepurchaseInReserveSharesCalculations =
                    entity.PiuIncludeRepurchaseInReserveSharesCalculations.ToBoolean();
                plan.UseCalculateVolatilityDynamic = entity.UseCalculateVolatilityDynamic.ToBoolean();
                plan.CashExercisePermitted = entity.CacheExercisePermitted.ToBoolean();
                plan.VestingOccurs = entity.VestingOccurs.ToBoolean();
                plan.VestingAccelerates = entity.VestingAccelerates.ToBoolean();
                plan.AccelerationPercent = entity.AccelerationPercent;
                plan.EnablePiu = entity.EnablePiu;
                plan.RetirementEligibility.ServiceYears = entity.ServiceYears;
                plan.RetirementEligibility.RetirementAge = entity.RetirementAge;
                // only get Grant Naming Rules if getting a specific plan
                if (planId.ToInt() != 0)
                {
                    plan.GrantNamingRules = GetPlanOptionGrantNamingRules(planId.ToInt(), companyId, false);
                }

                plan.SharePrecision = entity.SharePrecision.ToInt();
                try
                {
                    plan.ReleaseTerm = new ReleaseTerm
                    {
                        ReleaseTermType = translator.TranslateReleaseTermType(entity.ReleaseTermSelection),
                        ReleaseDate = entity.ReleaseTermDate?.Date ?? new DateTime(),
                        ReleaseYears = entity.ReleaseTermYears?.ToInt() ?? 0
                    };
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "Cannot load Release Term. [PlanID={PlanId}, PlanName={PlanName}, CompanyId={CompanyId}]", plan.Id, plan.PlanName, plan.CompanyId);
                }

                plan.TaxElectionText = new TaxElectionText
                {
                    InitialTaxElectionText = entity.PortalInitialTax ?? "",
                    ChangeTaxElectionText = entity.PortalChangeTax ?? "",
                    SubmitTaxElectionText = entity.PortalSubmitTax ?? ""
                };

                // oracle function call
                var reserveShares =
                    entity.ReserveShares.Where(
                        x =>
                            x.RESERVEDATE ==
                            entity.ReserveShares.Where(y => y.RESERVEDATE <= DateTime.Now)
                                .OrderByDescending(y => y.RESERVEDATE).Select(y => y.RESERVEDATE)
                                .FirstOrDefault())
                        .Select(x => x.RESERVESHARES)
                        .FirstOrDefault();
                //var reserveShares = context.Database.SqlQuery<decimal>("SELECT F_BS__EMS_GET_PLAN_RESERVES(:planId,sysdate) FROM DUAL", plan.Id).FirstOrDefault();
                plan.CurrentReserveShares = reserveShares.ToDecimal();

                if (planId.HasValue)
                {
                    // get the linked award types (these have awards already assigned to the plan)
                    var GrantCodes =
                        context.BS__EMS_OPTION_GRANTS.Where(y => y.STOCKOPTIONPLANID == plan.Id)
                            .Select(y => y.OPTIONTYPECODE)
                            .Distinct();
                    var AwardCodes =
                        context.EMS_RS_AWARDS.Where(y => y.STOCKOPTIONPLANID == plan.Id)
                            .Select(y => y.RESTRICTEDSTOCKTYPECODE)
                            .Distinct();
                    foreach (var code in GrantCodes.ToList())
                    {
                        AwardType awardType = awardTranslator.TranslateAwardType(code);
                        if (!plan.LinkedAwardTypes.Contains(awardType)) plan.LinkedAwardTypes.Add(awardType);
                    }
                    foreach (var code in AwardCodes.ToList())
                    {
                        AwardType awardType = awardTranslator.TranslateAwardType(code);
                        if (!plan.LinkedAwardTypes.Contains(awardType)) plan.LinkedAwardTypes.Add(awardType);
                    }
                }



                plans.Add(plan);
            }

            return plans.OrderBy(x => x.SequenceNumber).ToList();
        }

        [Trace]
        private void UpdateProposedReserveSharesParameter(List<ReserveSharesParameter> items, int planId, bool createNew)
        {
            var existingItems = context.EMS_PROP_PLAN_RESERVE_FACTORS.Where(x => x.PROPOSEDPLANID == planId);
            var currentKeys = items.Select(x => x.Id.ToDecimal());
            var removalItems = existingItems.Where(x => !currentKeys.Contains(x.PLANRESERVEFACTORID));
            context.EMS_PROP_PLAN_RESERVE_FACTORS.RemoveRange(removalItems);

            foreach (var item in items)
            {
                EMS_PROP_PLAN_RESERVE_FACTOR entity;
                if (createNew)
                {
                    entity = new EMS_PROP_PLAN_RESERVE_FACTOR();
                    var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_PLAN_RESERVE_FACTOR.NEXTVAL FROM DUAL");
                    entity.PLANRESERVEFACTORID = key.FirstOrDefault();
                    entity.PROPOSEDPLANID = planId;
                    context.EMS_PROP_PLAN_RESERVE_FACTORS.Add(entity);
                }
                else
                {
                    entity = context.EMS_PROP_PLAN_RESERVE_FACTORS.FirstOrDefault(x => x.PLANRESERVEFACTORID == item.Id);
                    if (entity == null)
                    {
                        entity = new EMS_PROP_PLAN_RESERVE_FACTOR();
                        var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_PLAN_RESERVE_FACTOR.NEXTVAL FROM DUAL");
                        entity.PLANRESERVEFACTORID = key.FirstOrDefault();
                        entity.PROPOSEDPLANID = planId;
                        context.EMS_PROP_PLAN_RESERVE_FACTORS.Add(entity);
                    }
                }

                var planTranslator = new PlanEnumTranslator();
                var awardTranslator = new AwardEnumTranslator();
                var typeCode = awardTranslator.TranslateAwardType(item.AwardType, "EMS_AWARD_TYPE");
                var emsaward = context.EMS_AWARD_TYPES.FirstOrDefault(x => x.EMSAWARDTYPECODE == typeCode);
                entity.ASOFDATE = item.AsOfDate.Date;
                entity.EMS_AWARD_TYPE = emsaward;
                entity.RESERVEFACTOR = item.ReserveFactor;
                entity.ROUNDINGCHOICE = planTranslator.TranslateRoundingRule(item.RoundingRule,
                    "EMS_PLAN_RESERVE_FACTOR");
                entity.APPLYMAXPERFORMANCEFACTOR = item.ApplyMaximumPerformanceFactor ? "Y" : "N";
                entity.RETURNPERFCANCELLEDSHARES = item.ReturnPerformanceCancellations ? "Y" : "N";
                entity.RETURNSHARESONMEASUREMENTDATE = "Y";
            }
        }

        [Trace]
        private void UpdateProposedReserveShares(List<ReserveShares> items, int planId)
        {
            var existingItems = context.EMS_PROP_PLAN_RESERVE_SHARES.Where(x => x.PROPOSEDPLANID == planId);
            var coveredAsOfDates = items.Select(x => x.AsOfDate.Date);
            var removalItems = existingItems.Where(x => !coveredAsOfDates.Contains(x.RESERVEDATE));
            context.EMS_PROP_PLAN_RESERVE_SHARES.RemoveRange(removalItems);

            foreach (var item in items)
            {
                EMS_PROP_PLAN_RESERVE_SHARES entity =
                    context.EMS_PROP_PLAN_RESERVE_SHARES.FirstOrDefault(
                        x => x.PROPOSEDPLANID == planId && x.RESERVEDATE == item.AsOfDate.Date);
                if (entity == null)
                {
                    entity = new EMS_PROP_PLAN_RESERVE_SHARES();
                    entity.RESERVEDATE = item.AsOfDate.Date;
                    entity.PROPOSEDPLANID = planId;
                    context.EMS_PROP_PLAN_RESERVE_SHARES.Add(entity);
                }

                entity.RESERVESHARES = item.Shares;
                entity.COMMENTS = item.Comment;
            }
        }

        [Trace]
        private void UpdateProposedGrantNamingRule(GrantNamingRule item, int planId, StockIncentivePlan plan)
        {
            var translator = new AwardEnumTranslator();
            var optionCode = translator.TranslateAwardType(item.AwardType, "BS__EMS_OPTION_GRANT_NEXT_NUM");
            EMS_PROP_OPTION_GRANT_NEXT_NUM nextnumEntity =
                context.EMS_PROP_OPTION_GRANT_NEXT_NUMS.FirstOrDefault(
                    x => x.PROPOSEDPLANID == planId && x.OPTIONTYPECODE.Trim() == optionCode);
            EMS_PROP_PLAN_PROVISION provisionEntity =
                context.EMS_PROP_PLAN_PROVISIONS.FirstOrDefault(
                    x => x.PROPOSEDPLANID == planId && x.OPTIONTYPECODE.Trim() == optionCode);
            // plan level settings have not been saved to the db yet, we have to get from UI values passed in
            var planLevelSettings = new
            {
                PrefixLocation = plan.GrantNumberPrefixLevel,
                SuffixLocation = plan.GrantNumberSuffixLevel
            };

            if (nextnumEntity == null && item.NextNumber.HasValue)
            {
                nextnumEntity = new EMS_PROP_OPTION_GRANT_NEXT_NUM();
                nextnumEntity.PROPOSEDPLANID = planId;
                nextnumEntity.OPTIONTYPECODE = optionCode;
                context.EMS_PROP_OPTION_GRANT_NEXT_NUMS.Add(nextnumEntity);
            }

            if (provisionEntity == null && (!String.IsNullOrEmpty(item.Prefix) || !String.IsNullOrEmpty(item.Suffix)))
            {
                provisionEntity = new EMS_PROP_PLAN_PROVISION();
                provisionEntity.PROPOSEDPLANID = planId;
                provisionEntity.OPTIONTYPECODE = optionCode;
                context.EMS_PROP_PLAN_PROVISIONS.Add(provisionEntity);
            }

            // set nextnumber to 0 if it has no value, this resets any previously entered values
            if (nextnumEntity != null)
            {
                nextnumEntity.LASTMODDATETIME = DateTime.Now;
                nextnumEntity.NEXTNUMBER = item.NextNumber.HasValue ? item.NextNumber.Value : 0;
            }

            if (provisionEntity != null && (item.Prefix != null || item.Suffix != null))
            {
                provisionEntity.GRANTNBRPREFIX = planLevelSettings.PrefixLocation == GrantNumberLevel.OptionType ? item.Prefix : "";
                provisionEntity.GRANTNBRSUFFIX = planLevelSettings.SuffixLocation == GrantNumberLevel.OptionType ? item.Suffix : "";
            }
        }

        [Trace]
        private void UpdateProposedPlanLevelNextNumber(int nextNumber, int planId)
        {
            EMS_PROP_OPTION_GRANT_NEXT_NUM nextnumEntity =
                context.EMS_PROP_OPTION_GRANT_NEXT_NUMS.FirstOrDefault(x => x.PROPOSEDPLANID == planId && x.OPTIONTYPECODE.Trim() == "P");

            if (nextnumEntity == null)
            {
                nextnumEntity = new EMS_PROP_OPTION_GRANT_NEXT_NUM();
                nextnumEntity.PROPOSEDPLANID = planId;
                nextnumEntity.OPTIONTYPECODE = "P";
                context.EMS_PROP_OPTION_GRANT_NEXT_NUMS.Add(nextnumEntity);
            }

            nextnumEntity.LASTMODDATETIME = DateTime.Now;
            nextnumEntity.NEXTNUMBER = nextNumber;
        }

        [Trace]
        private void UpdateProposedPlanProvisionAndTermination(PlanProvision provItem, int planId, AwardTerminationConfiguration termItem, AwardType awardType)
        {
            var translator = new AwardEnumTranslator();
            var optionCode = translator.TranslateAwardType(awardType, "BS__EMS_STK_OPT_PLAN_PROVISION");
            EMS_PROP_PLAN_PROVISION provisionEntity =
                context.EMS_PROP_PLAN_PROVISIONS.FirstOrDefault(
                    x => x.PROPOSEDPLANID == planId && x.OPTIONTYPECODE == optionCode);

            if (provisionEntity == null)
            {
                provisionEntity = new EMS_PROP_PLAN_PROVISION();
                provisionEntity.PROPOSEDPLANID = planId;
                provisionEntity.OPTIONTYPECODE = optionCode;
                // only add the new provision for "option" type awards
                if (awardType == AwardType.CSAR || awardType == AwardType.ISO || awardType == AwardType.NQSO ||
                    awardType == AwardType.PNQ || awardType == AwardType.SSAR)
                {
                    context.EMS_PROP_PLAN_PROVISIONS.Add(provisionEntity);
                }

            }

            if (provItem == null)
            {
                provItem = new PlanProvision();
                provItem.AllowEarlyExercise = false;
                provItem.RequireExerciseApproval = false;
                provItem.ExpirationDays = 0;
                provItem.ExpirationMonths = 0;
                provItem.ExpirationYears = 0;
            }

            provisionEntity.ALLOWEARLYEXERCISE = provItem.AllowEarlyExercise ? "Y" : "N";
            provisionEntity.REQUIREEXERCISEAPPROVAL = provItem.RequireExerciseApproval ? "Y" : "N";
            provisionEntity.EXPIRATIONDAYS = provItem.ExpirationDays;
            provisionEntity.EXPIRATIONMONTHS = provItem.ExpirationMonths;
            provisionEntity.EXPIRATIONYEARS = provItem.ExpirationYears;

            if (termItem != null)
            {
                var forCauseAction = termItem.TerminationConfigurations.FirstOrDefault(x => x.TerminationType == TerminationType.ForCause) ?? new TerminationConfiguration();
                var involuntaryAction = termItem.TerminationConfigurations.FirstOrDefault(x => x.TerminationType == TerminationType.Involuntary) ?? new TerminationConfiguration();
                var voluntaryAction = termItem.TerminationConfigurations.FirstOrDefault(x => x.TerminationType == TerminationType.Voluntary) ?? new TerminationConfiguration();
                var disabilityAction = termItem.TerminationConfigurations.FirstOrDefault(x => x.TerminationType == TerminationType.Disability) ?? new TerminationConfiguration();
                var deathAction = termItem.TerminationConfigurations.FirstOrDefault(x => x.TerminationType == TerminationType.Death) ?? new TerminationConfiguration();
                var retirementAction = termItem.TerminationConfigurations.FirstOrDefault(x => x.TerminationType == TerminationType.Retirement) ?? new TerminationConfiguration();

                provisionEntity.TERMCAUSEEXPDAYS = forCauseAction.TerminationExercisePeriod == TerminationExercisePeriod.Days ? forCauseAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMCAUSEEXPMOS = forCauseAction.TerminationExercisePeriod == TerminationExercisePeriod.Months ? forCauseAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMINVOLUNTARYEXPDAYS = involuntaryAction.TerminationExercisePeriod == TerminationExercisePeriod.Days ? involuntaryAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMINVOLUNTARYEXPMOS = involuntaryAction.TerminationExercisePeriod == TerminationExercisePeriod.Months ? involuntaryAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMVOLUNTARYEXPDAYS = voluntaryAction.TerminationExercisePeriod == TerminationExercisePeriod.Days ? voluntaryAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMVOLUNTARYEXPMOS = voluntaryAction.TerminationExercisePeriod == TerminationExercisePeriod.Months ? voluntaryAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMDISABILITYEXPDAYS = disabilityAction.TerminationExercisePeriod == TerminationExercisePeriod.Days ? disabilityAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMDISABILITYEXPMOS = disabilityAction.TerminationExercisePeriod == TerminationExercisePeriod.Months ? disabilityAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMDEATHEXPDAYS = deathAction.TerminationExercisePeriod == TerminationExercisePeriod.Days ? deathAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMDEATHEXPMOS = deathAction.TerminationExercisePeriod == TerminationExercisePeriod.Months ? deathAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMRETIREMENTEXPDAYS = retirementAction.TerminationExercisePeriod == TerminationExercisePeriod.Days ? retirementAction.TerminationExercisePeriodUnits : 0;
                provisionEntity.TERMRETIREMENTEXPMOS = retirementAction.TerminationExercisePeriod == TerminationExercisePeriod.Months ? retirementAction.TerminationExercisePeriodUnits : 0;

                // lookup table have harded coded termination ID's as follows:
                // 1 = for cause
                // 2 = voluntary
                // 3 = involuntary
                // 4 = death
                // 5 = disability
                // 459 = retirement

                var planTranslator = new PlanEnumTranslator();

                var forCauseEntity = context.EMS_PROP_PLAN_TERM_ACTIONS.FirstOrDefault(x => x.PROPOSEDPLANID == planId && x.EMSAWARDTYPECODE == optionCode && x.TERMINATIONTYPELOOKUPID == 1);
                if (forCauseEntity == null)
                {
                    forCauseEntity = new EMS_PROP_PLAN_TERM_ACTION();
                    forCauseEntity.PROPOSEDPLANID = planId;
                    forCauseEntity.TERMINATIONTYPELOOKUPID = 1;
                    forCauseEntity.EMSAWARDTYPECODE = optionCode;
                    context.EMS_PROP_PLAN_TERM_ACTIONS.Add(forCauseEntity);
                }
                forCauseEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(forCauseAction.TerminationAction);

                var voluntaryEntity = context.EMS_PROP_PLAN_TERM_ACTIONS.FirstOrDefault(x => x.PROPOSEDPLANID == planId && x.EMSAWARDTYPECODE == optionCode && x.TERMINATIONTYPELOOKUPID == 2);
                if (voluntaryEntity == null)
                {
                    voluntaryEntity = new EMS_PROP_PLAN_TERM_ACTION();
                    voluntaryEntity.PROPOSEDPLANID = planId;
                    voluntaryEntity.TERMINATIONTYPELOOKUPID = 2;
                    voluntaryEntity.EMSAWARDTYPECODE = optionCode;
                    context.EMS_PROP_PLAN_TERM_ACTIONS.Add(voluntaryEntity);
                }
                voluntaryEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(voluntaryAction.TerminationAction);

                var involuntaryEntity = context.EMS_PROP_PLAN_TERM_ACTIONS.FirstOrDefault(x => x.PROPOSEDPLANID == planId && x.EMSAWARDTYPECODE == optionCode && x.TERMINATIONTYPELOOKUPID == 3);
                if (involuntaryEntity == null)
                {
                    involuntaryEntity = new EMS_PROP_PLAN_TERM_ACTION();
                    involuntaryEntity.PROPOSEDPLANID = planId;
                    involuntaryEntity.TERMINATIONTYPELOOKUPID = 3;
                    involuntaryEntity.EMSAWARDTYPECODE = optionCode;
                    context.EMS_PROP_PLAN_TERM_ACTIONS.Add(involuntaryEntity);
                }
                involuntaryEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(involuntaryAction.TerminationAction);

                var deathEntity = context.EMS_PROP_PLAN_TERM_ACTIONS.FirstOrDefault(x => x.PROPOSEDPLANID == planId && x.EMSAWARDTYPECODE == optionCode && x.TERMINATIONTYPELOOKUPID == 4);
                if (deathEntity == null)
                {
                    deathEntity = new EMS_PROP_PLAN_TERM_ACTION();
                    deathEntity.PROPOSEDPLANID = planId;
                    deathEntity.TERMINATIONTYPELOOKUPID = 4;
                    deathEntity.EMSAWARDTYPECODE = optionCode;
                    context.EMS_PROP_PLAN_TERM_ACTIONS.Add(deathEntity);
                }
                deathEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(deathAction.TerminationAction);

                var disabilityEntity = context.EMS_PROP_PLAN_TERM_ACTIONS.FirstOrDefault(x => x.PROPOSEDPLANID == planId && x.EMSAWARDTYPECODE == optionCode && x.TERMINATIONTYPELOOKUPID == 5);
                if (disabilityEntity == null)
                {
                    disabilityEntity = new EMS_PROP_PLAN_TERM_ACTION();
                    disabilityEntity.PROPOSEDPLANID = planId;
                    disabilityEntity.TERMINATIONTYPELOOKUPID = 5;
                    disabilityEntity.EMSAWARDTYPECODE = optionCode;
                    context.EMS_PROP_PLAN_TERM_ACTIONS.Add(disabilityEntity);
                }
                disabilityEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(disabilityAction.TerminationAction);

                var retirementEntity = context.EMS_PROP_PLAN_TERM_ACTIONS.FirstOrDefault(x => x.PROPOSEDPLANID == planId && x.EMSAWARDTYPECODE == optionCode && x.TERMINATIONTYPELOOKUPID == 459);
                if (retirementEntity == null)
                {
                    retirementEntity = new EMS_PROP_PLAN_TERM_ACTION();
                    retirementEntity.PROPOSEDPLANID = planId;
                    retirementEntity.TERMINATIONTYPELOOKUPID = 459;
                    retirementEntity.EMSAWARDTYPECODE = optionCode;
                    context.EMS_PROP_PLAN_TERM_ACTIONS.Add(retirementEntity);
                }
                retirementEntity.TERMINATIONACTION = planTranslator.TranslateTerminationAction(retirementAction.TerminationAction);
            }

        }

        [Trace]
        private void UpdateProposedTaxPaymentConfiguration(TaxPaymentConfiguration item, int planId)
        {
            var awardTranslator = new AwardEnumTranslator();
            var planTranslator = new PlanEnumTranslator();

            var optionCode = awardTranslator.TranslateAwardType(item.AwardType, "EMS_RS_TAX_PMNT_METHOD");
            string piuVestingType = planTranslator.TranslatePiuVestingType(item.PiuVestingType);

            var transactionCode = context.EMS_TRANSACTION_TYPES.Where(x => x.DESCRIPTION == item.TaxEvent)
                    .Select(x => x.TRANSACTIONTYPECODE)
                    .FirstOrDefault();

            var taxEntity =
                context.EMS_PROP_RS_TAX_PMNT_METHODS.FirstOrDefault(
                    x => x.PROPOSEDPLANID == planId && x.RESTRICTEDSTOCKTYPECODE == optionCode && x.TRANSACTIONTYPECODE == transactionCode && x.PIUVESTINGTYPE == piuVestingType);

            if (taxEntity == null)
            {
                taxEntity = new EMS_PROP_RS_TAX_PMNT_METHOD();
                taxEntity.PROPOSEDPLANID = planId;
                taxEntity.RESTRICTEDSTOCKTYPECODE = optionCode;
                taxEntity.TRANSACTIONTYPECODE = transactionCode;
                context.EMS_PROP_RS_TAX_PMNT_METHODS.Add(taxEntity);
            }

            var taxTranslator = new TaxEnumTranslator();

            taxEntity.ALLOWPARTELECTION = item.ParticipantTaxPaymentElectionPermitted ? "Y" : "N";
            taxEntity.DEFAULTPAYMENTMETHOD = item.DefaultTaxPaymentMethod != TaxPaymentMethod.Undefined ? taxTranslator.TranslateTaxPaymentMethod(item.DefaultTaxPaymentMethod) : null;
            taxEntity.BACKUPPAYMENTMETHOD = item.DefaultTaxPaymentMethodDuringBlackout != TaxPaymentMethod.Undefined ? taxTranslator.TranslateTaxPaymentMethod(item.DefaultTaxPaymentMethodDuringBlackout) : null;
            taxEntity.ELECTIONPERIODOPENDAYS = item.OpenElectionDaysBeforeTaxEvent;
            taxEntity.ELECTIONPERIODCLOSEDAYS = item.CloseElectionDaysBeforeTaxEvent;
            taxEntity.LASTMODDATETIME = DateTime.Now;
            taxEntity.PIUVESTINGTYPE = piuVestingType;
        }

        [Trace]
        private void ReloadProposedAllowedTaxPayments(List<TaxPaymentConfiguration> taxConfigurations, int planId)
        {
            var taxTranslator = new TaxEnumTranslator();
            var awardTranslator = new AwardEnumTranslator();
            var planTranslator = new PlanEnumTranslator();

            foreach (TaxPaymentConfiguration taxConfig in taxConfigurations)
            {
                string transactionCode = context.EMS_TRANSACTION_TYPES.Where(x => x.DESCRIPTION == taxConfig.TaxEvent)
                    .Select(x => x.TRANSACTIONTYPECODE)
                    .FirstOrDefault();
                string optionCode = awardTranslator.TranslateAwardType(taxConfig.AwardType, "EMS_PROP_RS_TAX_PMNT_METHOD");
                string piuVestingType = planTranslator.TranslatePiuVestingType(taxConfig.PiuVestingType);

                // nuke the data first
                var clearingSql = new StringBuilder();
                clearingSql.Append("DELETE FROM EMS_P_RS_TAX_PMNT_METHOD_ALLOWED ");
                clearingSql.Append("WHERE PROPOSEDPLANID = :STOCKOPTIONPLANID AND RESTRICTEDSTOCKTYPECODE = :RESTRICTEDSTOCKTYPECODE AND TRANSACTIONTYPECODE = :TRANSACTIONTYPECODE ");
                clearingSql.Append("AND PIUVESTINGTYPE = :PIUVESTINGTYPE ");
                var oracleParams = new[]
                {
                    new OracleParameter("PROPOSEDPLANID", OracleDbType.Int32).Value = planId,
                    new OracleParameter("RESTRICTEDSTOCKTYPECODE", OracleDbType.Varchar2).Value = optionCode,
                    new OracleParameter("TRANSACTIONTYPECODE", OracleDbType.Varchar2).Value = transactionCode,
                    new OracleParameter("PIUVESTINGTYPE", OracleDbType.Varchar2).Value = piuVestingType
                };
                context.Database.ExecuteSqlCommand(clearingSql.ToString(), oracleParams);

                // reload
                foreach (TaxPaymentMethod paymentType in taxConfig.TaxPaymentElectionChoices)
                {
                    StringBuilder sql = new StringBuilder();
                    sql.Append("INSERT INTO EMS_P_RS_TAX_PMNT_METHOD_ALLOWED (PROPOSEDPLANID,RESTRICTEDSTOCKTYPECODE,TRANSACTIONTYPECODE,TAXPAYMENTMETHODID,PIUVESTINGTYPE) ");
                    sql.Append("VALUES(:planid,:optioncode,:transcode,:taxmethod,:piuvestingtype) ");

                    string taxDesc = paymentType.GetDescription();
                    string taxMethodString = taxTranslator.TranslateTaxPaymentMethod(paymentType);
                    decimal taxMethod = context.EMS_TAX_PAYMENT_METHOD_TYPES.Where(
                        x => x.TAXPAYMENTMETHOD == taxMethodString && x.TAXPAYMENTMETHODDESCRIPTION == taxDesc)
                        .Select(x => x.TAXPAYMENTMETHODID)
                        .FirstOrDefault();

                    oracleParams = new[]
                    {
                        new OracleParameter("planid", OracleDbType.Int32).Value = planId,
                        new OracleParameter("optioncode", OracleDbType.Varchar2).Value = optionCode,
                        new OracleParameter("transcode", OracleDbType.Varchar2).Value = transactionCode,
                        new OracleParameter("taxmethod", OracleDbType.Int32).Value = taxMethod,
                        new OracleParameter("piuvestingtype", OracleDbType.Varchar2).Value = piuVestingType
                    };

                    context.Database.ExecuteSqlCommand(sql.ToString(), oracleParams);
                }
            }

        }

        [Trace]
        private void UpdateProposedExercisePaymentShareElection(ExercisePaymentShareElectionConfiguration item, int planId)
        {
            var awardTranslator = new AwardEnumTranslator();
            var optionCode = awardTranslator.TranslateAwardType(item.AwardType, "EMS_PLAN_PAYMENT_METHOD");

            var methods = context.EMS_PROP_PLAN_PAYMENT_METHODS.Where(x => x.PROPOSEDPLANID == planId && x.AWARDTYPE == optionCode);
            foreach (var method in methods)
            {
                context.EMS_PROP_PLAN_PAYMENT_METHODS.Remove(method);
            }

            var taxTranslator = new TaxEnumTranslator();
            foreach (var taxPayment in item.AllowedTaxPaymentMethods)
            {
                var code = taxTranslator.TranslateTaxPaymentMethod(taxPayment);
                var method = new EMS_PROP_PLAN_PAYMENT_METHOD();
                method.AWARDTYPE = optionCode;
                method.PROPOSEDPLANID = planId;
                method.ITEM = "TAX";
                method.ALLOWEDFLAG = "Y";
                method.METHOD = code;
                context.EMS_PROP_PLAN_PAYMENT_METHODS.Add(method);
            }

            foreach (var grantPayment in item.AllowedGrantPaymentMethods)
            {
                var code = awardTranslator.TranslateAwardPaymentMethod(grantPayment);
                var method = new EMS_PROP_PLAN_PAYMENT_METHOD();
                method.AWARDTYPE = optionCode;
                method.PROPOSEDPLANID = planId;
                method.ITEM = "GP";
                method.ALLOWEDFLAG = "Y";
                method.METHOD = code;
                context.EMS_PROP_PLAN_PAYMENT_METHODS.Add(method);
            }

            foreach (var election in item.AllowedShareElectionMethods)
            {
                var code = awardTranslator.TranslateShareElectionMethod(election);
                var method = new EMS_PROP_PLAN_PAYMENT_METHOD();
                method.AWARDTYPE = optionCode;
                method.PROPOSEDPLANID = planId;
                method.ITEM = "SE";
                method.ALLOWEDFLAG = "Y";
                method.METHOD = code;
                context.EMS_PROP_PLAN_PAYMENT_METHODS.Add(method);
            }


        }

        [Trace]
        private List<StockIncentivePlan> QueryProposedPlans(int companyId, int? planId)
        {
            var predicate = PredicateBuilder.True<EMS_PROPOSED_PLAN>();
            predicate = predicate.And(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
            if (planId.HasValue) predicate = predicate.And(x => x.PROPOSEDPLANID == planId.Value);

            var entities =
                context.EMS_PROPOSED_PLANS.AsExpandable().Where(predicate).Select(x => new
                {
                    Id = x.PROPOSEDPLANID,
                    SecurityId = x.SECURITYID ?? 0,
                    PlanName = x.PROPOSEDPLANNAME,
                    CompanyPlanId = x.CLIENTOPTIONPLANID,
                    EffectiveDate = x.EFFECTIVEDATE,
                    PlanExpirationYears = x.EXPIRATIONYEARS,
                    PricingModel = x.PRICINGMODEL,
                    UseDividendsInPricing = x.USEDIVIDENDINPRICING == "Y",
                    PreAdoptionExpenseAllocation = x.PREADOPTIONEXPALLOCMETHOD ?? "S",
                    PostAdoptionExpenseAllocationNonPerfAwards = x.EXPENSEALLOCATIONMETHOD ?? "S",
                    PostAdoptionExpenseAllocationPerfAwards = x.EXPENSEALLOCATIONMETHOD4PERF ?? "G",
                    GrantLifeModel = x.GRANTLIFEMODEL ?? "S",
                    StraightLineExpensingMethod = x.STRAIGHTLINEMETHOD ?? "GREATER",
                    GrantNumberLevel = x.NEXTGRANTNBRLOCATION ?? "P",
                    GrantNumberPrefixLevel = x.GRANTNBRPREFIXLOCATION ?? "P",
                    GrantNumberSuffixLevel = x.GRANTNBRSUFFIXLOCATION ?? "P",
                    PlanLevelGrantPrefix = x.GRANTNBRPREFIX,
                    PlanLevelNextGrantNumbers = x.EMS_PROP_OPTION_GRANT_NEXT_NUM.Where(y => y.OPTIONTYPECODE == "P"),
                    PlanlevelGrantSuffix = x.GRANTNBRSUFFIX,
                    CalcVolatilityDynamically = x.COMPUTEVOLATILITYDYNAMICALLY == "Y",
                    VolatilityLookbackYears = x.DYNAMICVOLATILITYYEARS,
                    CalculateSharesGrantedFromSalary = x.CALCSHARESGRANTEDFROMSALARY == "Y",
                    ComputeFVforPerfAsOf = x.FVASOFGRANTORVESTSTARTDATE ?? "G",
                    ApprovedByShareholders = x.SHAREHOLDERAPPROVED == "Y",
                    AmortizeExpenseFrom = x.EXPENSINGSTARTDATEFLAG,
                    AccountingMarketPriceForFMVGrantDate = x.FMVGRANTDATEMETHOD,
                    DefaultGrantActionSetup = x.GRANTACTIONSETUPCODE,
                    ParticipateInEarnings = x.PARTICIPATEINEARNINGS == "Y",
                    WhenApplyDefaultRSTaxPayMethod = x.WHENTOAPPLYDEFAULTTAXMETHOD ?? "G",
                    ReleaseTermSelection = x.RELEASETERM_TYPE,
                    ReleaseTermDate = x.RELEASETERM_DATE,
                    ReleaseTermYears = x.RELEASETERM_YEARS,
                    UseSalePriceCalcTaxableCompIfSellAll = x.OPTUSESALEPRICESELLALLFLAG == "Y",
                    UseSalePriceCalcTaxableCompifSellToCover = x.OPTUSESALEPRICESTCFLAG == "Y",
                    TerminationShouldAccelerateVesting = x.ACCELERATEVESTOVERRIDE == "Y",
                    TerminationAccelerationYears = x.ACCELERATEVESTADDITIONALYEARS,
                    SequenceNumber = x.SEQUENCENUM,
                    PortalInitialTax = x.RSPORTALSELECTTAXELECTIONMSG,
                    PortalChangeTax = x.RSPORTALCURRENTTAXELECTIONMSG,
                    PortalSubmitTax = x.RSPORTALSUBMITTAXELECTIONMSG,
                    SecurityName = x.BS__EMS_SECURITIES.SECURITYNAME,
                    ReserveShares = x.EMS_PROP_PLAN_RESERVE_SHARES,
                    ExercisePackage = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPCATEGORYID == (int)LookupCategory.ExercisePackageCode && y.COMPANYID == companyId && y.LOOKUPID == x.EXERCISEPACKAGECODEID).Max(y => y.VALUE),
                    SharePrecision = x.SHAREPRECISION,
                    PiuVestingType = x.PIUVESTINGTYPE ?? "T",
                    PiuDistributionMethod = x.PIUDISTRIBUTIONMETHOD,
                    PiuReq100PctVesting = x.PIUREQ100PCTVESTING ?? "N",
                    PiuWithholdDistAtPayout = x.PIUWITHHOLDDISTATPAYOUT ?? "N",
                    PiuCashDistAccountingType = x.PIUCASHDISTACCOUNTINGTYPE,
                    PiuCashDistAccountingMethod = x.PIUCASHDISTACCOUNTINGMETHOD,
                    PiuStockDistAccountingType = x.PIUSTOCKDISTACCOUNTINGTYPE,
                    PiuStockDistAccountingMethod = x.PIUSTOCKDISTACCOUNTINGMETHOD,
                    PiuIncludeRepurchaseInReserveSharesCalculations = x.PIUINCLUDEREPURCHASEDSHARES ?? "N",
                    UseCalculateVolatilityDynamic = x.USE_CALCVOLATILITYDYNAMIC ?? "N",
                    CacheExercisePermitted = x.CASHEXERCISEPERMITTED,
                    VestingOccurs = x.VESTINGOCCURS,
                    VestingAccelerates = x.VESTINGACCELERATES,
                    AccelerationPercent = x.ACCELERATIONPERCENT,
                    AssumedGrantPrice = x.ASSUMEDGRANTPRICE,
                    AssumedVestingTemplateId = x.ASSUMEDVESTINGTEMPLATEID,
                    RetirementAge = x.RETIREMENTELIGIBILITY_RETIREMENTAGE,
                    ServiceYears = x.RETIREMENTELIGIBILITY_SERVICEYEARS
                }).ToList();

            var translator = new PlanEnumTranslator();
            var awardTranslator = new AwardEnumTranslator();

            var plans = new List<StockIncentivePlan>();
            foreach (var entity in entities)
            {
                var plan = new StockIncentivePlan();
                plan.Id = entity.Id.ToInt();
                plan.IsProposed = true;
                plan.CompanyId = companyId;
                plan.PlanName = entity.PlanName;
                plan.PlanExpirationYears = entity.PlanExpirationYears?.ToInt() ?? 0;
                plan.Security = new Security { Id = entity.SecurityId.ToInt(), SecurityName = entity.SecurityName };
                plan.EffectiveDate = entity.EffectiveDate?.Date ?? new DateTime();
                plan.PricingModel = translator.TranslatePricingModel(entity.PricingModel);
                plan.UseDividendsInPricing = entity.UseDividendsInPricing;
                plan.PreAdoptionExpenseAllocation = translator.TranslateExpenseAllocation(entity.PreAdoptionExpenseAllocation);
                plan.PostAdoptionExpenseAllocationNonPerformanceAwards = translator.TranslateExpenseAllocation(entity.PostAdoptionExpenseAllocationNonPerfAwards);
                plan.PostAdoptionExpenseAllocationPerformanceAwards = translator.TranslateExpenseAllocation(entity.PostAdoptionExpenseAllocationPerfAwards);
                plan.GrantLifeModel = translator.TranslateGrantLifeModel(entity.GrantLifeModel);
                plan.StraightLineExpensingMethod = translator.TranslateStraightLineExpensingMethod(entity.StraightLineExpensingMethod);
                plan.GrantNumberLevel = translator.TranslateGrantNumberLevel(entity.GrantNumberLevel);
                plan.GrantNumberPrefixLevel = translator.TranslateGrantNumberLevel(entity.GrantNumberPrefixLevel);
                plan.GrantNumberSuffixLevel = translator.TranslateGrantNumberLevel(entity.GrantNumberSuffixLevel);
                plan.PlanLevelGrantPrefix = entity.PlanLevelGrantPrefix ?? "";
                plan.PlanLevelNextGrantNumber = entity.PlanLevelNextGrantNumbers.ToList().Select(x => x.NEXTNUMBER).FirstOrDefault().ToInt();
                plan.PlanlevelGrantSuffix = entity.PlanlevelGrantSuffix ?? "";
                plan.CalculateVolatilityDynamically = entity.CalcVolatilityDynamically;
                plan.VolatilityLookbackYears = entity.VolatilityLookbackYears?.ToDecimal();
                plan.CompanyPlanId = entity.CompanyPlanId ?? "";
                plan.ComputeFairValueForPerformanceAwardsAsOf = translator.TranslateExpenseStartType(entity.ComputeFVforPerfAsOf);
                plan.AmortizeExpenseAsOf = translator.TranslateExpenseStartType(entity.AmortizeExpenseFrom);
                plan.ApprovedByShareholders = entity.ApprovedByShareholders;
                plan.GrantDateMarketPriceType = translator.TranslateGrantDateMarketPriceType(entity.AccountingMarketPriceForFMVGrantDate);
                plan.DefaultGrantActionSetup = translator.TranslateGrantActionSetup(entity.DefaultGrantActionSetup.ToInt());
                plan.ParticipateInEarnings = entity.ParticipateInEarnings;
                plan.WhenToApplyDefaultRSTaxPaymentMethod = translator.TranslateRSTaxPaymentMethodTiming(entity.WhenApplyDefaultRSTaxPayMethod);
                plan.UseSalePriceToCalcTaxableCompForSellAll = entity.UseSalePriceCalcTaxableCompIfSellAll;
                plan.UseSalePriceToCalcTaxableCompForSellToCover = entity.UseSalePriceCalcTaxableCompifSellToCover;
                plan.TerminationShouldAccelerateVesting = entity.TerminationShouldAccelerateVesting;
                plan.TerminationAccelerationYears = entity.TerminationAccelerationYears.ToInt();
                plan.SequenceNumber = entity.SequenceNumber?.ToInt() ?? 0;
                plan.ExercisePackage = entity.ExercisePackage;
                plan.PiuVestingType = translator.TranslatePiuVestingType(entity.PiuVestingType);
                plan.PiuDistributionMethod = translator.TranslatePiuDistributionMethod(entity.PiuDistributionMethod ?? "");
                plan.PiuReq100PctVesting = entity.PiuReq100PctVesting.ToBoolean();
                plan.PiuWithholdDistAtPayout = entity.PiuWithholdDistAtPayout.ToBoolean();
                plan.PiuCashDistAccountingType = translator.TranslatePiuDistributionAccountingType(entity.PiuCashDistAccountingType);
                plan.PiuCashDistAccountingMethod = translator.TranslatePiuDistributionAccountingMethod(entity.PiuCashDistAccountingMethod);
                plan.PiuStockDistAccountingType = translator.TranslatePiuDistributionAccountingType(entity.PiuStockDistAccountingType);
                plan.PiuStockDistAccountingMethod = translator.TranslatePiuDistributionAccountingMethod(entity.PiuStockDistAccountingMethod);
                plan.PiuIncludeRepurchaseInReserveSharesCalculations =
                    entity.PiuIncludeRepurchaseInReserveSharesCalculations.ToBoolean();
                plan.UseCalculateVolatilityDynamic = entity.UseCalculateVolatilityDynamic.ToBoolean();
                plan.CashExercisePermitted = entity.CacheExercisePermitted.ToBoolean();
                plan.VestingOccurs = entity.VestingOccurs.ToBoolean();
                plan.VestingAccelerates = entity.VestingAccelerates.ToBoolean();
                plan.AccelerationPercent = entity.AccelerationPercent;
                plan.AssumedGrantPrice = entity.AssumedGrantPrice;
                plan.AssumedVestingTemplate = entity.AssumedVestingTemplateId.HasValue
                    ? new VestingTemplate() { Id = entity.AssumedVestingTemplateId.ToInt() }
                    : default;
                plan.RetirementEligibility.ServiceYears = entity.ServiceYears;
                plan.RetirementEligibility.RetirementAge = entity.RetirementAge;
                // only get Grant Naming Rules if getting a specific plan
                if (planId.ToInt() != 0)
                {
                    plan.GrantNamingRules = GetPlanOptionGrantNamingRules(planId.ToInt(), companyId, true);
                }

                plan.SharePrecision = entity.SharePrecision.ToInt();
                try
                {
                    plan.ReleaseTerm = new ReleaseTerm
                    {
                        ReleaseTermType = translator.TranslateReleaseTermType(entity.ReleaseTermSelection),
                        ReleaseDate = entity.ReleaseTermDate?.Date ?? new DateTime(),
                        ReleaseYears = entity.ReleaseTermYears?.ToInt() ?? 0
                    };
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "Cannot load Release Term. [PlanID={PlanId}, PlanName={PlanName}, CompanyId={CompanyId}]", plan.Id, plan.PlanName, plan.CompanyId);
                }

                plan.TaxElectionText = new TaxElectionText
                {
                    InitialTaxElectionText = entity.PortalInitialTax ?? "",
                    ChangeTaxElectionText = entity.PortalChangeTax ?? "",
                    SubmitTaxElectionText = entity.PortalSubmitTax ?? ""
                };

                // oracle function call
                var reserveShares =
                    entity.ReserveShares.Where(
                        x =>
                            x.RESERVEDATE ==
                            entity.ReserveShares.Where(y => y.RESERVEDATE <= DateTime.Now)
                                .OrderByDescending(y => y.RESERVEDATE).Select(y => y.RESERVEDATE)
                                .FirstOrDefault())
                        .Select(x => x.RESERVESHARES)
                        .FirstOrDefault();
                //var reserveShares = context.Database.SqlQuery<decimal>("SELECT F_BS__EMS_GET_PLAN_RESERVES(:planId,sysdate) FROM DUAL", plan.Id).FirstOrDefault();
                plan.CurrentReserveShares = reserveShares.ToDecimal();

                if (planId.HasValue)
                {
                    // get the linked award types (these have awards already assigned to the plan)
                    var GrantCodes =
                        context.BS__EMS_OPTION_GRANTS.Where(y => y.STOCKOPTIONPLANID == plan.Id)
                            .Select(y => y.OPTIONTYPECODE)
                            .Distinct();
                    var AwardCodes =
                        context.EMS_RS_AWARDS.Where(y => y.STOCKOPTIONPLANID == plan.Id)
                            .Select(y => y.RESTRICTEDSTOCKTYPECODE)
                            .Distinct();
                    foreach (var code in GrantCodes.ToList())
                    {
                        AwardType awardType = awardTranslator.TranslateAwardType(code);
                        if (!plan.LinkedAwardTypes.Contains(awardType)) plan.LinkedAwardTypes.Add(awardType);
                    }
                    foreach (var code in AwardCodes.ToList())
                    {
                        AwardType awardType = awardTranslator.TranslateAwardType(code);
                        if (!plan.LinkedAwardTypes.Contains(awardType)) plan.LinkedAwardTypes.Add(awardType);
                    }
                }



                plans.Add(plan);
            }

            return plans.OrderBy(x => x.SequenceNumber).ToList();
        }

        [Trace]
        private List<GrantNamingRule> GetProposedPlanOptionGrantNamingRules(int planId, int companyId)
        {
            // intentionally leaving out P, as that is plan level and only options are stored in Grant Naming Rules
            var planLevelSettings = context.EMS_PROPOSED_PLANS
                .Where(x => x.PROPOSEDPLANID == planId && x.BS__EMS_SECURITIES.COMPANYID == companyId)
                .Select(x => new
                {
                    GrantNumberLocation = x.NEXTGRANTNBRLOCATION,
                    GrantPrefixLocation = x.GRANTNBRPREFIXLOCATION,
                    GrantSuffixLocation = x.GRANTNBRSUFFIXLOCATION
                }).First();


            var entities = from nextnums in context.EMS_PROP_OPTION_GRANT_NEXT_NUMS
                           where nextnums.PROPOSEDPLANID == planId
                                 && nextnums.EMS_PROPOSED_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId
                                 && nextnums.OPTIONTYPECODE.Trim() != "P"
                           select new
                           {
                               NextNumber = nextnums.NEXTNUMBER,
                               OptionCode = nextnums.OPTIONTYPECODE
                           };


            var namingRules = new List<GrantNamingRule>();
            var translator = new AwardEnumTranslator();
            // get next number for options only, next number for plan stored elsewhere
            foreach (var entity in entities.ToList())
            {
                var rule = new GrantNamingRule();
                rule.NextNumber = planLevelSettings.GrantNumberLocation == "O" ? entity.NextNumber.ToInt() : (int?)null;
                rule.AwardType = translator.TranslateAwardType(entity.OptionCode);

                namingRules.Add(rule);
            }


            var namingEntities = GetProposedPlanProvisionsQuery(companyId, planId).Select(x => new
            {
                OptionCode = x.OPTIONTYPECODE,
                Prefix = x.GRANTNBRPREFIX,
                Suffix = x.GRANTNBRSUFFIX
            }).ToList();
            // get prefix and suffix for options only, plan level stored elsewhere
            foreach (var entity in namingEntities)
            {
                var awardType = translator.TranslateAwardType(entity.OptionCode);
                var rule = namingRules.FirstOrDefault(x => x.AwardType == awardType);
                if (rule != null)
                {
                    rule.Prefix = planLevelSettings.GrantPrefixLocation == "O" ? entity.Prefix : "";
                    rule.Suffix = planLevelSettings.GrantSuffixLocation == "O" ? entity.Suffix : "";
                }
                else
                {
                    rule = new GrantNamingRule();
                    rule.AwardType = awardType;
                    rule.Prefix = planLevelSettings.GrantPrefixLocation == "O" ? entity.Prefix : "";
                    rule.Suffix = planLevelSettings.GrantSuffixLocation == "O" ? entity.Suffix : "";
                    namingRules.Add(rule);
                }
            }
            return namingRules;
        }

        [Trace]
        private IQueryable<EMS_PROP_PLAN_PROVISION> GetProposedPlanProvisionsQuery(int companyId, int planId)
        {
            var optionCodesFilter = new string[] { "PSA", "UKA", "UKU" };

            return context.EMS_PROP_PLAN_PROVISIONS.Where(
                     x =>
                         x.PROPOSEDPLANID == planId &&
                         x.EMS_PROPOSED_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId)
                                                    .Where(x => !optionCodesFilter.Contains(x.OPTIONTYPECODE));
        }

        [Trace]
        private List<TaxPaymentConfiguration> GetProposedPlanTaxPaymentConfigurations(int planId, int companyId)
        {
            var hasBlackoutPeriods = false;
            var hasBlackoutPeriods0 = context.EMS_BLACKOUT_PERIODS.Any(x => x.SECURITYID == context.EMS_PROPOSED_PLANS.FirstOrDefault(s => s.PROPOSEDPLANID == planId).BS__EMS_SECURITIES.SECURITYID);
            //var hasBlackoutPeriods1 = context.BS__EMS_STOCK_OPTION_PLANS.FirstOrDefault(x => x.STOCKOPTIONPLANID == planId)?.BS__EMS_SECURITIES.EMS_BLACKOUT_PERIOD.Count > 0;

            var methods = context.EMS_PROP_RS_TAX_PMNT_METHODS.Where(a => a.PROPOSEDPLANID == planId).Select(a => new
            {
                a.TRANSACTIONTYPECODE,
                a.RESTRICTEDSTOCKTYPECODE,
                DefaultPaymentMethodCode = a.DEFAULTPAYMENTMETHOD,
                DefaultDuringBlackoutCode = a.BACKUPPAYMENTMETHOD,
                ParticipantElectionPermitted = a.ALLOWPARTELECTION == "Y",
                DaysOpen = a.ELECTIONPERIODOPENDAYS,
                DaysClose = a.ELECTIONPERIODCLOSEDAYS,
                AllowedMethods = a.EMS_TAX_PAYMENT_METHOD_TYPE,
                PiuVestingType = a.PIUVESTINGTYPE
            });

            var entities = from trn in context.EMS_AWARDTYPE_TRNXTYPES
                           join trntype in context.EMS_TRANSACTION_TYPES on trn.TRANSACTIONTYPECODE equals trntype.TRANSACTIONTYPECODE
                           join m in methods on new { A = trn.AWARDTYPECODE, B = trn.TRANSACTIONTYPECODE } equals new { A = m.RESTRICTEDSTOCKTYPECODE, B = m.TRANSACTIONTYPECODE } into mm
                           from method in mm.DefaultIfEmpty()
                           where new[] { "A", "P", "U", "PSS", "PSU", "CRSU", "CPSU" }.Contains(trn.AWARDTYPECODE)
                           select new
                           {
                               AwardCode = trn.AWARDTYPECODE,
                               TaxEvent = trntype.DESCRIPTION,
                               method
                           };

            var awardTranslator = new AwardEnumTranslator();
            var taxTranslator = new TaxEnumTranslator();
            var planTranslator = new PlanEnumTranslator();
            var defs = new List<TaxPaymentConfiguration>();

            foreach (var entity in entities.ToList())
            {
                var def = new TaxPaymentConfiguration();
                def.PlanSecurityHasBlackout = hasBlackoutPeriods;
                def.AwardType = awardTranslator.TranslateAwardType(entity.AwardCode);
                def.TaxEvent = entity.TaxEvent;

                try
                {
                    if (!string.IsNullOrEmpty(entity.method.DefaultPaymentMethodCode))
                    {
                        def.DefaultTaxPaymentMethod = taxTranslator.TranslateTaxPaymentMethod(entity.method.DefaultPaymentMethodCode);
                    }
                    if (!string.IsNullOrEmpty(entity.method.DefaultDuringBlackoutCode))
                    {
                        def.DefaultTaxPaymentMethodDuringBlackout = taxTranslator.TranslateTaxPaymentMethod(entity.method.DefaultDuringBlackoutCode);
                    }
                    def.ParticipantTaxPaymentElectionPermitted = entity.method.ParticipantElectionPermitted;
                    def.OpenElectionDaysBeforeTaxEvent = entity.method.DaysOpen.HasValue ? entity.method.DaysOpen.Value.ToInt() : 0;
                    def.CloseElectionDaysBeforeTaxEvent = entity.method.DaysClose.HasValue ? entity.method.DaysClose.Value.ToInt() : 0;
                    def.PiuVestingType = planTranslator.TranslatePiuVestingType(entity.method.PiuVestingType);
                    if (entity.method.AllowedMethods.Any())
                    {
                        foreach (var methodInner in entity.method.AllowedMethods)
                        {
                            def.TaxPaymentElectionChoices.Add(taxTranslator.TranslateTaxPaymentMethod(methodInner.TAXPAYMENTMETHOD));
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "Cannot load Payment Method for Tax Payment Configuration. [PlanId={PlanId}, CompanyId={CompanyId}, AwardCode={AwardCode}, TaxEvent={TaxEvent}]", planId, companyId, entity.AwardCode, entity.TaxEvent);
                }

                defs.Add(def);
            }

            // Go get PIU-related tax configurations if they exist
            IEnumerable<TaxPaymentConfiguration> piuTaxConfigs = context.EMS_PROP_RS_TAX_PMNT_METHODS
                .Join(context.EMS_TRANSACTION_TYPES,
                    tpm => tpm.TRANSACTIONTYPECODE,
                    tt => tt.TRANSACTIONTYPECODE,
                    (tpm, tt) => new
                    {
                        TaxPaymentMethod = tpm,
                        TransactionType = tt
                    })
                .Join(methods,
                    x => new { A = x.TaxPaymentMethod.RESTRICTEDSTOCKTYPECODE, B = x.TaxPaymentMethod.TRANSACTIONTYPECODE, C = x.TaxPaymentMethod.PIUVESTINGTYPE },
                    m => new { A = m.RESTRICTEDSTOCKTYPECODE, B = m.TRANSACTIONTYPECODE, C = m.PiuVestingType },
                    (x, m) => new
                    {
                        x.TaxPaymentMethod,
                        x.TransactionType,
                        Method = m
                    })
                .Where(tpm => tpm.TaxPaymentMethod.PROPOSEDPLANID == planId && tpm.TaxPaymentMethod.RESTRICTEDSTOCKTYPECODE == "PIU")
                .ToList()
                .Select(x => new TaxPaymentConfiguration()
                {
                    PlanSecurityHasBlackout = hasBlackoutPeriods,
                    AwardType = awardTranslator.TranslateAwardType(x.TaxPaymentMethod.RESTRICTEDSTOCKTYPECODE),
                    TaxEvent = x.TransactionType.DESCRIPTION,
                    DefaultTaxPaymentMethod = taxTranslator.TranslateTaxPaymentMethod(x.Method.DefaultPaymentMethodCode),
                    DefaultTaxPaymentMethodDuringBlackout = taxTranslator.TranslateTaxPaymentMethod(x.Method.DefaultDuringBlackoutCode),
                    ParticipantTaxPaymentElectionPermitted = x.Method.ParticipantElectionPermitted,
                    OpenElectionDaysBeforeTaxEvent = x.Method.DaysOpen?.ToInt() ?? 0,
                    CloseElectionDaysBeforeTaxEvent = x.Method.DaysClose?.ToInt() ?? 0,
                    PiuVestingType = planTranslator.TranslatePiuVestingType(x.Method.PiuVestingType),
                    TaxPaymentElectionChoices = x.Method.AllowedMethods.Select(am => taxTranslator.TranslateTaxPaymentMethod(am.TAXPAYMENTMETHOD)).ToList()
                })
                .ToList();

            defs.AddRange(piuTaxConfigs);

            return defs;
        }

        [Trace]
        private decimal? GetMaxSeqNumber(int companyId)
        {
            var planQry = context.BS__EMS_STOCK_OPTION_PLANS
                .Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId)
                .Select(x => x.SEQUENCENUM);
            var propPlanQry = context.EMS_PROPOSED_PLANS
                .Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId)
                .Select(x => x.SEQUENCENUM);
            var max = planQry.Union(propPlanQry)
                .Max(x => x);
            return max;
        }
    }
}
