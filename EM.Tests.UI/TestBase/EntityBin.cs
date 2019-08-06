using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Enums;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.TestBase
{
    public class EntityBin
    {
        private const string COUNTRY = "United States";
        private const string STATE = "California";

        public EquityHolderBin EquityHolder { get; }
        public SecurityBin Security { get; }
        public PlanBin Plan { get; }
        public VestingTemplateBin VestingTemplateCliff { get; }
        public VestingTemplateBin VestingTemplateOneMonth { get; }
        public VestingTemplateBin VestingTemplateOneYear { get; }
        public VestingTemplateBin VestingTemplateFourYear25 { get; }
        public PerformanceCycleBin PerformanceCycleCliff { get; }
        public PerformanceCycleBin PerformanceCycleOneMonth { get; }
        public PerformanceCycleBin PerformanceCycleOneYear { get; }
        public IsoBin Iso { get; }
        public IsoExerciseBin IsoExercise { get; }
        public RsaBin Rsa { get; }
        public RsaRsEventBin RsaRsEvent { get; }
        public RsuBin Rsu { get; }
        public RsuRsEventBin RsuRsEvent { get; }
        public PssmBin Pssm { get; }
        public PssmEventBin PssmEvent { get; }
        public WarrantBin Warrant { get; }
        public SecurityTransactionBin SecurityTransaction { get; }
        public GrantPackageCodeBin GrantPackageCode { get; }
        public TaxItemBin TaxItem { get; }

        public EntityBin(TemporaryEntities temporaryEntities, int companyId, IWebDriver driver, ILoadableComponent securedPage)
        {
            EquityHolder = new EquityHolderBin(driver, securedPage, temporaryEntities, companyId);
            Security = new SecurityBin(driver, securedPage, temporaryEntities, companyId);
            Plan = new PlanBin(driver, securedPage, temporaryEntities, companyId, Security);

            VestingTemplateCliff = new VestingTemplateBin(driver, securedPage, temporaryEntities,
                () => VestingTemplateFactory.CreateOneDay());
            VestingTemplateOneMonth = new VestingTemplateBin(driver, securedPage, temporaryEntities,
                () => VestingTemplateFactory.CreateOneMonth());
            VestingTemplateOneYear = new VestingTemplateBin(driver, securedPage, temporaryEntities,
                () => VestingTemplateFactory.CreateYears(100));
            VestingTemplateFourYear25 = new VestingTemplateBin(driver, securedPage, temporaryEntities,
                () => VestingTemplateFactory.CreateYears(25, 25, 25, 25));

            PerformanceCycleCliff = new PerformanceCycleBin(driver, securedPage, temporaryEntities, Plan,
                (planId, planName) => PerformanceCycleFactory.PerformanceCycle(planId, planName));
            PerformanceCycleOneMonth = new PerformanceCycleBin(driver, securedPage, temporaryEntities, Plan,
                (planId, planName) => PerformanceCycleFactory.CreatePerformanceCycleOneMonth(planId, planName));
            PerformanceCycleOneYear = new PerformanceCycleBin(driver, securedPage, temporaryEntities, Plan,
                (planId, planName) => PerformanceCycleFactory.CreatePerformanceCycleOneYear(planId, planName));

            Iso = new IsoBin(driver, securedPage, temporaryEntities, EquityHolder, Plan, VestingTemplateCliff);
            IsoExercise = new IsoExerciseBin(driver, securedPage, temporaryEntities, Iso);

            Rsa = new RsaBin(driver, securedPage, temporaryEntities, EquityHolder, Plan, VestingTemplateCliff);
            RsaRsEvent = new RsaRsEventBin(driver, securedPage, temporaryEntities, Rsa);

            Rsu = new RsuBin(driver, securedPage, temporaryEntities, EquityHolder, Plan, VestingTemplateCliff);
            RsuRsEvent = new RsuRsEventBin(driver, securedPage, temporaryEntities, Rsu);

            Pssm = new PssmBin(driver, securedPage, temporaryEntities, EquityHolder, Plan, VestingTemplateCliff);
            PssmEvent = new PssmEventBin(driver, securedPage, temporaryEntities, Pssm);

            Warrant = new WarrantBin(driver, securedPage, temporaryEntities, EquityHolder, Security);
            SecurityTransaction = new SecurityTransactionBin(driver, securedPage, temporaryEntities, EquityHolder, Security);

            TaxItem = new TaxItemBin(driver, securedPage, temporaryEntities);
            GrantPackageCode = new GrantPackageCodeBin(driver, securedPage, temporaryEntities);
        }

        public IAward GetAward(AwardType awardType)
        {
            switch (awardType)
            {
                case AwardType.ISO: return Iso.BusinessObject;
                case AwardType.RSA: return Rsa.BusinessObject;
                case AwardType.RSU: return Rsu.BusinessObject;
                case AwardType.PSSM: return Pssm.BusinessObject;
                default: throw new NotSupportedException();
            }
        }

        public class SecurityBin
        {
            public Security BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;
            public string SecurityName => BusinessObject.SecurityName;

            private Lazy<Security> lazyBusinessObject;

            public SecurityBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, int companyId)
            {
                lazyBusinessObject = new Lazy<Security>(() =>
                {
                    var security = SecurityFactory.CreateSecurity(companyId, BusinessLogic.Securities.Enums.SecurityType.CommonStock);
                    security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddYears(-1), DateTime.Today.AddYears(1));
                    security.Id = temporaryEntities.CreateSecurity(security);
                    return security;
                });
            }
        }

        public class PlanBin
        {
            public StockIncentivePlan BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;
            public string PlanName => BusinessObject.PlanName;

            private Lazy<StockIncentivePlan> lazyBusinessObject;

            public PlanBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, int companyId, SecurityBin securityBin)
            {
                lazyBusinessObject = new Lazy<StockIncentivePlan>(() =>
                {
                    var plan = PlanFactory.CreateStockIncentivePlan(companyId, securityBin.BusinessObject.Id);
                    plan.Id = temporaryEntities.CreatePlan(plan);
                    return plan;
                });
            }
        }

        public class EquityHolderBin
        {
            public EquityHolder BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;
            public string EquityHolderCode => BusinessObject.EquityHolderCode;

            private Lazy<EquityHolder> lazyBusinessObject;

            public EquityHolderBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, int companyId)
            {
                lazyBusinessObject = new Lazy<EquityHolder>(() =>
                {
                    var equityHolder = EquityHolderFactory.CreateEquityHolder(companyId);
                    equityHolder.WithAddress(AddressType.Residential, COUNTRY, STATE);
                    equityHolder.Id = temporaryEntities.CreateEquityHolder(equityHolder);
                    return equityHolder;
                });
            }
        }

        public class VestingTemplateBin
        {
            public VestingTemplate BusinessObject => lazyBusinessObject.Value;

            public int Id => BusinessObject.Id;
            public string ScheduleName => BusinessObject.ScheduleName;

            private Lazy<VestingTemplate> lazyBusinessObject;

            public VestingTemplateBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities)
                : this(driver, securedPage, temporaryEntities, () => VestingTemplateFactory.CreateOneDay())
            {
            }

            public VestingTemplateBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, Func<VestingTemplate> vestingTemplateCreator)
            {
                lazyBusinessObject = new Lazy<VestingTemplate>(() =>
                {
                    var vestingTemplate = vestingTemplateCreator();
                    vestingTemplate.Id = temporaryEntities.CreateVestingTemplate(vestingTemplate);
                    return vestingTemplate;
                });
            }
        }

        public class PerformanceCycleBin
        {
            public PerformanceCycleParameter BusinessObject => lazyBusinessObject.Value;

            public int Id => BusinessObject.Id;
            public string CycleScheduleName => BusinessObject.CycleScheduleName;

            private Lazy<PerformanceCycleParameter> lazyBusinessObject;

            public PerformanceCycleBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, PlanBin planBin)
                : this(driver, securedPage, temporaryEntities, planBin,
                (planId, planName) => PerformanceCycleFactory.PerformanceCycle(planId, planName))
            {
            }

            public PerformanceCycleBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, PlanBin planBin, Func<int, string, PerformanceCycleParameter> performanceCycleCreator)
            {
                lazyBusinessObject = new Lazy<PerformanceCycleParameter>(() =>
                {
                    var cycle = performanceCycleCreator(planBin.BusinessObject.Id, planBin.BusinessObject.PlanName);
                    PerformanceCycleFactory.PerformanceCycle(planBin.BusinessObject.Id, planBin.BusinessObject.PlanName);
                    cycle.Id = temporaryEntities.CreatePerformanceCycleParameter(cycle);
                    return cycle;
                });
            }
        }

        public class TaxItemBin
        {
            public TaxItem BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;
            public string Name => BusinessObject.Name;

            private Lazy<TaxItem> lazyBusinessObject { get; }
            public TaxItemBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities)
            {
                lazyBusinessObject = new Lazy<TaxItem>(() =>
                {
                    var taxItem = TaxItemFactory.CreateTaxItem(COUNTRY, STATE);
                    taxItem.AddRate(new DateTime(2000, 1, 1), 5);
                    taxItem.Id = temporaryEntities.CreateTaxItem(taxItem);
                    return taxItem;
                });
            }
        }

        public class IsoBin
        {
            public ISO BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;

            private Lazy<ISO> lazyBusinessObject;

            public IsoBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, EquityHolderBin equityHolderBin, PlanBin planBin, VestingTemplateBin vestingTemplateBin)
            {
                lazyBusinessObject = new Lazy<ISO>(() =>
                {
                    int equityHolderId = equityHolderBin.BusinessObject.Id;
                    int planId = planBin.BusinessObject.Id;
                    int vestingTemplateId = vestingTemplateBin.BusinessObject.Id;
                    DateTime awardDate = DateTime.Today.AddMonths(-1);
                    var award = AwardFactory.CreateISO(equityHolderId, planId, vestingTemplateId, awardDate);
                    award = temporaryEntities.CreateAndGetAward(award, true);
                    return award;
                });
            }
        }

        public class IsoExerciseBin
        {
            public ExerciseSubmission BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;

            private Lazy<ExerciseSubmission> lazyBusinessObject;

            public IsoExerciseBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, IsoBin isoBin)
            {
                lazyBusinessObject = new Lazy<ExerciseSubmission>(() =>
                {
                    var exercise = TransactionFactory.CreateExerciseSubmission(isoBin.BusinessObject);
                    exercise.ExerciseStatus = ExerciseStatus.Settled;
                    exercise.Id = temporaryEntities.CreateExercise(exercise);
                    return exercise;
                });
            }
        }

        public class RsaBin
        {
            public RSA BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;

            private Lazy<RSA> lazyBusinessObject;

            public RsaBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, EquityHolderBin equityHolderBin, PlanBin planBin, VestingTemplateBin vestingTemplateBin)
            {
                lazyBusinessObject = new Lazy<RSA>(() =>
                {
                    int equityHolderId = equityHolderBin.BusinessObject.Id;
                    int planId = planBin.BusinessObject.Id;
                    int vestingTemplateId = vestingTemplateBin.BusinessObject.Id;
                    DateTime awardDate = DateTime.Today.AddMonths(-1);
                    var award = AwardFactory.CreateRSA(equityHolderId, planId, vestingTemplateId, awardDate);
                    award.AwardNumber = StaticRandom.GetString();
                    award = temporaryEntities.CreateAndGetAward(award, true);
                    return award;
                });
            }
        }

        public class RsaRsEventBin
        {
            public ExerciseAndEvent BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;

            private Lazy<ExerciseAndEvent> lazyBusinessObject;

            public RsaRsEventBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, RsaBin rsaBin)
            {
                lazyBusinessObject = new Lazy<ExerciseAndEvent>(() =>
                {
                    var award = rsaBin.BusinessObject;
                    var r = temporaryEntities.ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithRelease, award.Id, award.AwardNumber, award.GrantDate.AddDays(1)).CheckSuccess();
                    var filter = new Dictionary<string, List<string>>()
                        {
                            { "grantId", new [] { award.Id.ToString() }.ToList() }
                        };
                    return temporaryEntities.ApiClient.GetExercisesAndEvents(filter).Single();
                });
            }
        }

        public class RsuBin
        {
            public RSU BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;

            private Lazy<RSU> lazyBusinessObject;

            public RsuBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, EquityHolderBin equityHolderBin, PlanBin planBin, VestingTemplateBin vestingTemplateBin)
            {
                lazyBusinessObject = new Lazy<RSU>(() =>
                {
                    var award = AwardFactory.CreateRSU(equityHolderBin.BusinessObject.Id, planBin.BusinessObject.Id, vestingTemplateBin.BusinessObject.Id, DateTime.Today.AddDays(-7));
                    award = temporaryEntities.CreateAndGetAward(award, true);
                    return award;
                });
            }
        }

        public class RsuRsEventBin
        {
            public ExerciseAndEvent BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;

            private Lazy<ExerciseAndEvent> lazyBusinessObject;

            public RsuRsEventBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, RsuBin rsaBin)
            {
                lazyBusinessObject = new Lazy<ExerciseAndEvent>(() =>
                {
                    var award = rsaBin.BusinessObject;
                    var r = temporaryEntities.ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithRelease, award.Id, award.AwardNumber, award.GrantDate.AddDays(1)).CheckSuccess();
                    var filter = new Dictionary<string, List<string>>()
                        {
                            { "grantId", new [] { award.Id.ToString() }.ToList() }
                        };
                    return temporaryEntities.ApiClient.GetExercisesAndEvents(filter).Single();
                });
            }
        }

        public class PssmBin
        {
            public PSSM BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;

            private Lazy<PSSM> lazyBusinessObject;

            public PssmBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, EquityHolderBin equityHolderBin, PlanBin planBin, VestingTemplateBin vestingTemplateBin)
            {
                lazyBusinessObject = new Lazy<PSSM>(() =>
                {
                    var award = AwardFactory.CreatePSSM(equityHolderBin.BusinessObject.Id, planBin.BusinessObject.Id/*, vestingTemplateBin.BusinessObject.Id*/);
                    award = temporaryEntities.CreateAndGetAward(award, true);
                    return award;
                });
            }
        }

        public class PssmEventBin
        {
            public ExerciseAndEvent BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;

            private Lazy<ExerciseAndEvent> lazyBusinessObject;

            public PssmEventBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, PssmBin pssmBin)
            {
                lazyBusinessObject = new Lazy<ExerciseAndEvent>(() =>
                {
                    // Find process inerim
                    var model = temporaryEntities.ApiClient.GetPerformanceAwards(new ProcessPerfAwardFilters()
                    {
                        PerformanceFactor = 100,
                        PerformanceModel = PerformanceAwardType.Multiplier,
                        PerformanceEventType = PerformanceEventType.VestWithRelease,
                        VestBeginDate = new DateTime(1990, 1, 1),
                        VestEndDate = DateTime.Now.AddDays(7),
                        GrantTypes = new List<AwardType>() { pssmBin.BusinessObject.AwardType }
                    });
                    model.Awards = model.Awards.Where(x => x.AwardNumber == pssmBin.BusinessObject.AwardNumber).ToList();

                    // process
                    temporaryEntities.ApiClient.ProcessPerformanceEvents(model, PerformanceAwardType.Multiplier, PerformanceEventType.VestWithRelease, 100).CheckSuccess();

                    //Fild transaction
                    var filters = new Dictionary<string, List<string>>() { { "grantId", new List<string> { pssmBin.BusinessObject.Id.ToString() } } };
                    var exercisesAndEvents = temporaryEntities.ApiClient.GetExercisesAndEvents(filters);
                    return exercisesAndEvents.Single(x => x.GrantNumber == pssmBin.BusinessObject.AwardNumber);
                });
            }
        }

        public class WarrantBin
        {
            public Warrant BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;

            private Lazy<Warrant> lazyBusinessObject;

            public WarrantBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, EquityHolderBin equityHolder, SecurityBin security)
            {
                lazyBusinessObject = new Lazy<Warrant>(() =>
                {
                    var warrantNumber = StaticRandom.GetInt(0, int.MaxValue);
                    var warrant = TransactionFactory.CreateWarrant(equityHolder.BusinessObject, security.BusinessObject.Id, warrantNumber);
                    warrant.Id = temporaryEntities.CreateWarrant(warrant);
                    return warrant;
                });
            }
        }

        public class SecurityTransactionBin
        {
            public SecurityTransaction BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;

            private Lazy<SecurityTransaction> lazyBusinessObject;

            public SecurityTransactionBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, EquityHolderBin equityHolder, SecurityBin security)
            {
                lazyBusinessObject = new Lazy<SecurityTransaction>(() =>
                {
                    var securityTransaction = TransactionFactory.CreateSecurityTransaction(equityHolder.BusinessObject, security.BusinessObject);
                    securityTransaction.Id = temporaryEntities.CreateSecurityTransactions(securityTransaction);
                    return securityTransaction;
                });
            }
        }

        public class GrantPackageCodeBin
        {
            public LookupCategoryValueDomain BusinessObject => lazyBusinessObject.Value;
            public int Id => BusinessObject.Id;

            public Lazy<LookupCategoryValueDomain> lazyBusinessObject;

            public GrantPackageCodeBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities)
            {
                lazyBusinessObject = new Lazy<LookupCategoryValueDomain>(() =>
                {
                    var lookup = LookupFactory.CreateLookup(LookupCategory.GrantPackageCode);
                    lookup.Id = temporaryEntities.CreateLookup(lookup);
                    return lookup;
                });
            }
        }
    }
}
