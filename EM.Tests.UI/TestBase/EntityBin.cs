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
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.VestingTemplates;
using EM.Utilities.Extensions;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.TransactionDetails;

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
            public SecurityDetailGeneral SecurityDetailGeneral => lazySecurityDetailGeneral.Value;
            public SecurityDetailPrices SecurityDetailPrices => lazySecurityDetailPrices.Value;
            public SecurityDetailSplits SecurityDetailSplits => lazySecurityDetailSplits.Value;
            public SecurityDetailAuthorizedShares SecurityDetailAuthorizedShares => lazySecurityDetailAuthorizedShares.Value;
            public SecurityDetailBlackoutPeriods SecurityDetailBlackoutPeriods => lazySecurityDetailBlackoutPeriods.Value;
            public int Id => BusinessObject.Id;
            public string SecurityName => BusinessObject.SecurityName;

            private Lazy<Security> lazyBusinessObject;
            private Lazy<SecurityDetailGeneral> lazySecurityDetailGeneral;
            private Lazy<SecurityDetailPrices> lazySecurityDetailPrices;
            private Lazy<SecurityDetailSplits> lazySecurityDetailSplits;
            private Lazy<SecurityDetailAuthorizedShares> lazySecurityDetailAuthorizedShares;
            private Lazy<SecurityDetailBlackoutPeriods> lazySecurityDetailBlackoutPeriods;

            public SecurityBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, int companyId)
            {
                lazyBusinessObject = new Lazy<Security>(() =>
                {
                    var security = SecurityFactory.CreateSecurity(companyId, BusinessLogic.Securities.Enums.SecurityType.CommonStock);
                    security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddYears(-1), DateTime.Today.AddYears(1));
                    security.Id = temporaryEntities.CreateSecurity(security);
                    return security;
                });

                lazySecurityDetailGeneral = new Lazy<SecurityDetailGeneral>(() =>
                    new SecurityDetailGeneral(driver, BusinessObject.Id, securedPage));

                lazySecurityDetailPrices = new Lazy<SecurityDetailPrices>(() =>
                    new SecurityDetailPrices(driver, BusinessObject.Id, securedPage));

                lazySecurityDetailSplits = new Lazy<SecurityDetailSplits>(() =>
                    new SecurityDetailSplits(driver, BusinessObject.Id, securedPage));

                lazySecurityDetailAuthorizedShares = new Lazy<SecurityDetailAuthorizedShares>(() =>
                    new SecurityDetailAuthorizedShares(driver, BusinessObject.Id, securedPage));

                lazySecurityDetailBlackoutPeriods = new Lazy<SecurityDetailBlackoutPeriods>(() =>
                    new SecurityDetailBlackoutPeriods(driver, BusinessObject.Id, securedPage));
            }
        }

        public class PlanBin
        {
            public StockIncentivePlan BusinessObject => lazyBusinessObject.Value;
            public PlanDetailsGeneral PlanDetailsGeneral => lazyPlanDetailsGeneral.Value;
            public PlanDetailsAccounting PlanDetailsAccounting => lazyPlanDetailsAccounting.Value;
            public PlanDetailsFmv PlanDetailsFmv => lazyPlanDetailsFmv.Value;
            public PlanDetailsRounding PlanDetailsRounding => lazyPlanDetailsRounding.Value;
            public DividendEquivalents PlanDetailsDividendEquivalents => lazyPlanDetailsDividendEquivalents.Value;
            public PlanDetailsTransactions PlanDetailsTransactions => lazyPlanDetailsTransactions.Value;
            public PlanDetailsTermination PlanDetailsTermination => lazyPlanDetailsTermination.Value;
            public int Id => BusinessObject.Id;
            public string PlanName => BusinessObject.PlanName;

            private Lazy<StockIncentivePlan> lazyBusinessObject;
            private Lazy<PlanDetailsGeneral> lazyPlanDetailsGeneral;
            private Lazy<PlanDetailsAccounting> lazyPlanDetailsAccounting;
            private Lazy<PlanDetailsFmv> lazyPlanDetailsFmv;
            private Lazy<PlanDetailsRounding> lazyPlanDetailsRounding;
            private Lazy<DividendEquivalents> lazyPlanDetailsDividendEquivalents;
            private Lazy<PlanDetailsTransactions> lazyPlanDetailsTransactions;
            private Lazy<PlanDetailsTermination> lazyPlanDetailsTermination;

            public PlanBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, int companyId, SecurityBin securityBin)
            {
                lazyBusinessObject = new Lazy<StockIncentivePlan>(() =>
                {
                    var plan = PlanFactory.CreateStockIncentivePlan(companyId, securityBin.BusinessObject.Id);
                    plan.Id = temporaryEntities.CreatePlan(plan);
                    return plan;
                });

                lazyPlanDetailsGeneral = new Lazy<PlanDetailsGeneral>(() =>
                    new PlanDetailsGeneral(driver, BusinessObject.Id.ToString(), securedPage));

                lazyPlanDetailsAccounting = new Lazy<PlanDetailsAccounting>(() =>
                    new PlanDetailsAccounting(driver, BusinessObject.Id, securedPage));

                lazyPlanDetailsFmv = new Lazy<PlanDetailsFmv>(() =>
                    new PlanDetailsFmv(driver, BusinessObject.Id, securedPage));

                lazyPlanDetailsRounding = new Lazy<PlanDetailsRounding>(() =>
                    new PlanDetailsRounding(driver, BusinessObject.Id, securedPage));

                lazyPlanDetailsDividendEquivalents = new Lazy<DividendEquivalents>(() =>
                    new DividendEquivalents(driver, BusinessObject.Id.ToString(), securedPage));

                lazyPlanDetailsTransactions = new Lazy<PlanDetailsTransactions>(() =>
                    new PlanDetailsTransactions(driver, BusinessObject.Id, securedPage));

                lazyPlanDetailsTermination = new Lazy<PlanDetailsTermination>(() =>
                    new PlanDetailsTermination(driver, BusinessObject.Id.ToString(), securedPage));
            }
        }

        public class EquityHolderBin
        {
            public EquityHolder BusinessObject => lazyBusinessObject.Value;
            public ParticipantDetailsProfile ParticipantDetailsProfile => lazyParticipantDetailsProfile.Value;
            public ParticipantDetailsEmpl ParticipantDetailsEmpl => lazyParticipantDetailsEmpl.Value;
            public ParticipantDetailsContact ParticipantDetailsContact => lazyParticipantDetailsContact.Value;
            public ParticipantDetailsCompensation ParticipantDetailsCompensation => lazyParticipantDetailsCompensation.Value;
            public ParticipantDetailsTax ParticipantDetailsTax => lazyParticipantDetailsTax.Value;
            public int Id => BusinessObject.Id;
            public string EquityHolderCode => BusinessObject.EquityHolderCode;

            private Lazy<EquityHolder> lazyBusinessObject;
            private Lazy<ParticipantDetailsProfile> lazyParticipantDetailsProfile;
            private Lazy<ParticipantDetailsEmpl> lazyParticipantDetailsEmpl;
            private Lazy<ParticipantDetailsContact> lazyParticipantDetailsContact;
            private Lazy<ParticipantDetailsCompensation> lazyParticipantDetailsCompensation;
            private Lazy<ParticipantDetailsTax> lazyParticipantDetailsTax;

            public EquityHolderBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, int companyId)
            {
                lazyBusinessObject = new Lazy<EquityHolder>(() =>
                {
                    var equityHolder = EquityHolderFactory.CreateEquityHolder(companyId);
                    equityHolder.WithAddress(AddressType.Residential, COUNTRY, STATE);
                    equityHolder.Id = temporaryEntities.CreateEquityHolder(equityHolder);
                    return equityHolder;
                });

                lazyParticipantDetailsProfile = new Lazy<ParticipantDetailsProfile>(() =>
                    new ParticipantDetailsProfile(driver, BusinessObject.Id, securedPage));

                lazyParticipantDetailsEmpl = new Lazy<ParticipantDetailsEmpl>(() =>
                    new ParticipantDetailsEmpl(driver, BusinessObject.Id.ToString(), securedPage));

                lazyParticipantDetailsContact = new Lazy<ParticipantDetailsContact>(() =>
                    new ParticipantDetailsContact(driver, BusinessObject.Id.ToString(), securedPage));

                lazyParticipantDetailsCompensation = new Lazy<ParticipantDetailsCompensation>(() =>
                    new ParticipantDetailsCompensation(driver, BusinessObject.Id.ToString(), securedPage));

                lazyParticipantDetailsTax = new Lazy<ParticipantDetailsTax>(() =>
                    new ParticipantDetailsTax(driver, BusinessObject.Id.ToString(), securedPage));
            }
        }

        public class VestingTemplateBin
        {
            public VestingTemplate BusinessObject => lazyBusinessObject.Value;

            public int Id => BusinessObject.Id;
            public string ScheduleName => BusinessObject.ScheduleName;

            private Lazy<VestingTemplate> lazyBusinessObject;
            private Lazy<VestingTemplateDetails> lazyVestingTemplateDetails;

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

                lazyVestingTemplateDetails = new Lazy<VestingTemplateDetails>(() =>
                    new VestingTemplateDetails(driver, securedPage, BusinessObject.Id.ToString()));
            }
        }

        public class PerformanceCycleBin
        {
            public PerformanceCycleParameter BusinessObject => lazyBusinessObject.Value;

            public int Id => BusinessObject.Id;
            public string CycleScheduleName => BusinessObject.CycleScheduleName;

            private Lazy<PerformanceCycleParameter> lazyBusinessObject;
            private Lazy<PerformanceCyclesDetails> lazyPerformanceCyclesDetails;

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

                lazyPerformanceCyclesDetails = new Lazy<PerformanceCyclesDetails>(() =>
                    new PerformanceCyclesDetails(driver, securedPage, BusinessObject.Id));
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

                var lazyTaxItemDetail = new Lazy<TaxItemDetail>(() =>
                    new TaxItemDetail(driver, BusinessObject.Id, securedPage));
            }
        }

        public class IsoBin
        {
            public ISO BusinessObject => lazyBusinessObject.Value;
            public GrantDetailsProfile GrantDetailsProfile => lazyGrantDetailsProfile.Value;
            public GrantDetailsVestingSchedule GrantDetailsVestingSchedule => lazyGrantDetailsVestingSchedule.Value;
            public GrantDetailsOverrides GrantDetailsOverrides => lazyGrantDetailsOverrides.Value;
            public GrantDetailsTransactions GrantDetailsTransactions => lazyGrantDetailsTransactions.Value;
            public GrantDetailsCancellations GrantDetailsCancellations => lazyGrantDetailsCancellations.Value;

            private Lazy<ISO> lazyBusinessObject;
            private Lazy<GrantDetailsProfile> lazyGrantDetailsProfile;
            private Lazy<GrantDetailsVestingSchedule> lazyGrantDetailsVestingSchedule;
            private Lazy<GrantDetailsOverrides> lazyGrantDetailsOverrides;
            private Lazy<GrantDetailsTransactions> lazyGrantDetailsTransactions;
            private Lazy<GrantDetailsCancellations> lazyGrantDetailsCancellations;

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

                lazyGrantDetailsProfile = new Lazy<GrantDetailsProfile>(() =>
                    new GrantDetailsProfile(driver, BusinessObject.AwardType, BusinessObject.Id, securedPage));

                lazyGrantDetailsVestingSchedule = new Lazy<GrantDetailsVestingSchedule>(() =>
                    new GrantDetailsVestingSchedule(driver, BusinessObject.AwardType.GetDescription(), BusinessObject.Id.ToString(), securedPage));

                lazyGrantDetailsOverrides = new Lazy<GrantDetailsOverrides>(() =>
                    new GrantDetailsOverrides(driver, BusinessObject.AwardType, BusinessObject.Id, securedPage));

                lazyGrantDetailsTransactions = new Lazy<GrantDetailsTransactions>(() =>
                    new GrantDetailsTransactions(driver, BusinessObject.AwardType.GetDescription(), BusinessObject.Id.ToString(), securedPage));

                lazyGrantDetailsCancellations = new Lazy<GrantDetailsCancellations>(() =>
                    new GrantDetailsCancellations(driver, BusinessObject.AwardType.GetDescription(), BusinessObject.Id.ToString(), securedPage));
            }
        }

        public class IsoExerciseBin
        {
            public ExerciseSubmission BusinessObject => lazyBusinessObject.Value;
            public TransactionDetails TransactionDetails => lazyTransactionDetails.Value;
            public ExerciseOrderDetails ExerciseOrderDetails => lazyExerciseOrderDetails.Value;

            private Lazy<ExerciseSubmission> lazyBusinessObject;
            private Lazy<TransactionDetails> lazyTransactionDetails;
            private Lazy<ExerciseOrderDetails> lazyExerciseOrderDetails;

            public IsoExerciseBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, IsoBin isoBin)
            {
                lazyBusinessObject = new Lazy<ExerciseSubmission>(() =>
                {
                    var exercise = TransactionFactory.CreateExerciseSubmission(isoBin.BusinessObject);
                    exercise.ExerciseStatus = ExerciseStatus.Settled;
                    exercise.Id = temporaryEntities.CreateExercise(exercise);
                    return exercise;
                });

                lazyTransactionDetails = new Lazy<TransactionDetails>(() =>
                    new TransactionDetails(driver, securedPage, BusinessObject.Id, TransactionDetailsType.Detail));

                lazyExerciseOrderDetails = new Lazy<ExerciseOrderDetails>(() =>
                    new ExerciseOrderDetails(driver, BusinessObject.Id, securedPage));
            }
        }

        public class RsaBin
        {
            public RSA BusinessObject => lazyBusinessObject.Value;
            public GrantDetailsProfile GrantDetailsProfile => lazyGrantDetailsProfile.Value;
            public GrantDetailsVestingSchedule GrantDetailsVestingSchedule => lazyGrantDetailsVestingSchedule.Value;
            public GrantDetailsOverrides GrantDetailsOverrides => lazyGrantDetailsOverrides.Value;
            public GrantDetailsTransactions GrantDetailsTransactions => lazyGrantDetailsTransactions.Value;
            public GrantDetailsCancellations GrantDetailsCancellations => lazyGrantDetailsCancellations.Value;

            private Lazy<RSA> lazyBusinessObject;
            private Lazy<GrantDetailsProfile> lazyGrantDetailsProfile;
            private Lazy<GrantDetailsVestingSchedule> lazyGrantDetailsVestingSchedule;
            private Lazy<GrantDetailsOverrides> lazyGrantDetailsOverrides;
            private Lazy<GrantDetailsTransactions> lazyGrantDetailsTransactions;
            private Lazy<GrantDetailsCancellations> lazyGrantDetailsCancellations;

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

                lazyGrantDetailsProfile = new Lazy<GrantDetailsProfile>(() =>
                    new GrantDetailsProfile(driver, BusinessObject.AwardType, BusinessObject.Id, securedPage));

                lazyGrantDetailsVestingSchedule = new Lazy<GrantDetailsVestingSchedule>(() =>
                    new GrantDetailsVestingSchedule(driver, BusinessObject.AwardType.GetDescription(), BusinessObject.Id.ToString(), securedPage));

                lazyGrantDetailsOverrides = new Lazy<GrantDetailsOverrides>(() =>
                    new GrantDetailsOverrides(driver, BusinessObject.AwardType, BusinessObject.Id, securedPage));

                lazyGrantDetailsTransactions = new Lazy<GrantDetailsTransactions>(() =>
                    new GrantDetailsTransactions(driver, BusinessObject.AwardType.GetDescription(), BusinessObject.Id.ToString(), securedPage));

                lazyGrantDetailsCancellations = new Lazy<GrantDetailsCancellations>(() =>
                    new GrantDetailsCancellations(driver, BusinessObject.AwardType.GetDescription(), BusinessObject.Id.ToString(), securedPage));
            }
        }

        public class RsaRsEventBin
        {
            public ExerciseAndEvent BusinessObject => lazyBusinessObject.Value;
            public TransactionDetails TransactionDetails => lazyTransactionDetails.Value;

            private Lazy<ExerciseAndEvent> lazyBusinessObject;
            private Lazy<TransactionDetails> lazyTransactionDetails;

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

                lazyTransactionDetails = new Lazy<TransactionDetails>(() =>
                    new TransactionDetails(driver, securedPage, BusinessObject.Id, TransactionDetailsType.RSEvent));
            }
        }

        public class RsuBin
        {
            public RSU BusinessObject => lazyBusinessObject.Value;
            public GrantDetailsProfile GrantDetailsProfile => lazyGrantDetailsProfile.Value;
            public GrantDetailsVestingSchedule GrantDetailsVestingSchedule => lazyGrantDetailsVestingSchedule.Value;
            public GrantDetailsOverrides GrantDetailsOverrides => lazyGrantDetailsOverrides.Value;
            public GrantDetailsTransactions GrantDetailsTransactions => lazyGrantDetailsTransactions.Value;
            public GrantDetailsCancellations GrantDetailsCancellations => lazyGrantDetailsCancellations.Value;

            private Lazy<RSU> lazyBusinessObject;
            private Lazy<GrantDetailsProfile> lazyGrantDetailsProfile;
            private Lazy<GrantDetailsVestingSchedule> lazyGrantDetailsVestingSchedule;
            private Lazy<GrantDetailsOverrides> lazyGrantDetailsOverrides;
            private Lazy<GrantDetailsTransactions> lazyGrantDetailsTransactions;
            private Lazy<GrantDetailsCancellations> lazyGrantDetailsCancellations;

            public RsuBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, EquityHolderBin equityHolderBin, PlanBin planBin, VestingTemplateBin vestingTemplateBin)
            {
                lazyBusinessObject = new Lazy<RSU>(() =>
                {
                    var award = AwardFactory.CreateRSU(equityHolderBin.BusinessObject.Id, planBin.BusinessObject.Id, vestingTemplateBin.BusinessObject.Id, DateTime.Today.AddDays(-7));
                    award = temporaryEntities.CreateAndGetAward(award, true);
                    return award;
                });

                lazyGrantDetailsProfile = new Lazy<GrantDetailsProfile>(() =>
                    new GrantDetailsProfile(driver, BusinessObject.AwardType, BusinessObject.Id, securedPage));

                lazyGrantDetailsVestingSchedule = new Lazy<GrantDetailsVestingSchedule>(() =>
                    new GrantDetailsVestingSchedule(driver, BusinessObject.AwardType.GetDescription(), BusinessObject.Id.ToString(), securedPage));

                lazyGrantDetailsOverrides = new Lazy<GrantDetailsOverrides>(() =>
                    new GrantDetailsOverrides(driver, BusinessObject.AwardType, BusinessObject.Id, securedPage));

                lazyGrantDetailsTransactions = new Lazy<GrantDetailsTransactions>(() =>
                    new GrantDetailsTransactions(driver, BusinessObject.AwardType.GetDescription(), BusinessObject.Id.ToString(), securedPage));

                lazyGrantDetailsCancellations = new Lazy<GrantDetailsCancellations>(() =>
                    new GrantDetailsCancellations(driver, BusinessObject.AwardType.GetDescription(), BusinessObject.Id.ToString(), securedPage));
            }
        }

        public class RsuRsEventBin
        {
            public ExerciseAndEvent BusinessObject => lazyBusinessObject.Value;
            public TransactionDetails TransactionDetails => lazyTransactionDetails.Value;

            private Lazy<ExerciseAndEvent> lazyBusinessObject;
            private Lazy<TransactionDetails> lazyTransactionDetails;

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

                lazyTransactionDetails = new Lazy<TransactionDetails>(() =>
                    new TransactionDetails(driver, securedPage, BusinessObject.Id, TransactionDetailsType.RSEvent));
            }
        }

        public class PssmBin
        {
            public PSSM BusinessObject => lazyBusinessObject.Value;
            public GrantDetailsProfile GrantDetailsProfile => lazyGrantDetailsProfile.Value;
            public GrantDetailsVestingSchedule GrantDetailsVestingSchedule => lazyGrantDetailsVestingSchedule.Value;
            public GrantDetailsOverrides GrantDetailsOverrides => lazyGrantDetailsOverrides.Value;
            public GrantDetailsTransactions GrantDetailsTransactions => lazyGrantDetailsTransactions.Value;
            public GrantDetailsCancellations GrantDetailsCancellations => lazyGrantDetailsCancellations.Value;

            private Lazy<PSSM> lazyBusinessObject;
            private Lazy<GrantDetailsProfile> lazyGrantDetailsProfile;
            private Lazy<GrantDetailsVestingSchedule> lazyGrantDetailsVestingSchedule;
            private Lazy<GrantDetailsOverrides> lazyGrantDetailsOverrides;
            private Lazy<GrantDetailsTransactions> lazyGrantDetailsTransactions;
            private Lazy<GrantDetailsCancellations> lazyGrantDetailsCancellations;

            public PssmBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, EquityHolderBin equityHolderBin, PlanBin planBin, VestingTemplateBin vestingTemplateBin)
            {
                lazyBusinessObject = new Lazy<PSSM>(() =>
                {
                    var award = AwardFactory.CreatePSSM(equityHolderBin.BusinessObject.Id, planBin.BusinessObject.Id/*, vestingTemplateBin.BusinessObject.Id*/);
                    award = temporaryEntities.CreateAndGetAward(award, true);
                    return award;
                });

                lazyGrantDetailsProfile = new Lazy<GrantDetailsProfile>(() =>
                    new GrantDetailsProfile(driver, BusinessObject.AwardType, BusinessObject.Id, securedPage));

                lazyGrantDetailsVestingSchedule = new Lazy<GrantDetailsVestingSchedule>(() =>
                    new GrantDetailsVestingSchedule(driver, BusinessObject.AwardType.GetDescription(), BusinessObject.Id.ToString(), securedPage));

                lazyGrantDetailsOverrides = new Lazy<GrantDetailsOverrides>(() =>
                    new GrantDetailsOverrides(driver, BusinessObject.AwardType.GetDescription(), BusinessObject.Id.ToString(), securedPage));

                lazyGrantDetailsTransactions = new Lazy<GrantDetailsTransactions>(() =>
                    new GrantDetailsTransactions(driver, BusinessObject.AwardType.GetDescription(), BusinessObject.Id.ToString(), securedPage));

                lazyGrantDetailsCancellations = new Lazy<GrantDetailsCancellations>(() =>
                    new GrantDetailsCancellations(driver, BusinessObject.AwardType.GetDescription(), BusinessObject.Id.ToString(), securedPage));
            }
        }

        public class PssmEventBin
        {
            public ExerciseAndEvent BusinessObject => lazyBusinessObject.Value;
            public TransactionDetails TransactionDetails => lazyTransactionDetails.Value;

            private Lazy<ExerciseAndEvent> lazyBusinessObject;
            private Lazy<TransactionDetails> lazyTransactionDetails;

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

                lazyTransactionDetails = new Lazy<TransactionDetails>(() =>
                    new TransactionDetails(driver, securedPage, BusinessObject.Id, TransactionDetailsType.PerformanceEvent)
                );
            }
        }

        public class WarrantBin
        {
            public Warrant BusinessObject => lazyBusinessObject.Value;
            public WarrantDetails WarrantDetails => lazyWarrantDetails.Value;

            private Lazy<Warrant> lazyBusinessObject;
            private Lazy<WarrantDetails> lazyWarrantDetails;

            public WarrantBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, EquityHolderBin equityHolder, SecurityBin security)
            {
                lazyBusinessObject = new Lazy<Warrant>(() =>
                {
                    var warrantNumber = StaticRandom.GetInt(0, int.MaxValue);
                    var warrant = TransactionFactory.CreateWarrant(equityHolder.BusinessObject, security.BusinessObject.Id, warrantNumber);
                    warrant.Id = temporaryEntities.CreateWarrant(warrant);
                    return warrant;
                });

                lazyWarrantDetails = new Lazy<WarrantDetails>(() =>
                    new WarrantDetails(driver, securedPage, BusinessObject.Id.ToString()));
            }
        }

        public class SecurityTransactionBin
        {
            public SecurityTransaction BusinessObject => lazyBusinessObject.Value;
            public SecurityTransactionDetails SecurityTransactionDetails => lazySecurityTransactionDetails.Value;

            private Lazy<SecurityTransaction> lazyBusinessObject;
            private Lazy<SecurityTransactionDetails> lazySecurityTransactionDetails;

            public SecurityTransactionBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities, EquityHolderBin equityHolder, SecurityBin security)
            {
                lazyBusinessObject = new Lazy<SecurityTransaction>(() =>
                {
                    var securityTransaction = TransactionFactory.CreateSecurityTransaction(equityHolder.BusinessObject, security.BusinessObject);
                    securityTransaction.Id = temporaryEntities.CreateSecurityTransactions(securityTransaction);
                    return securityTransaction;
                });

                lazySecurityTransactionDetails = new Lazy<SecurityTransactionDetails>(() =>
                    new SecurityTransactionDetails(driver, securedPage, BusinessObject.Id.ToString()));
            }
        }

        public class GrantPackageCodeBin
        {
            public LookupCategoryValueDomain BusinessObject => lazyBusinessObject.Value;
            public LookupDetails LookupDetails => lazyLookupDetails.Value;

            public Lazy<LookupCategoryValueDomain> lazyBusinessObject;
            public Lazy<LookupDetails> lazyLookupDetails;

            public GrantPackageCodeBin(IWebDriver driver, ILoadableComponent securedPage, TemporaryEntities temporaryEntities)
            {
                lazyBusinessObject = new Lazy<LookupCategoryValueDomain>(() =>
                {
                    var lookup = LookupFactory.CreateLookup(LookupCategory.GrantPackageCode);
                    lookup.Id = temporaryEntities.CreateLookup(lookup);
                    return lookup;
                });

                lazyLookupDetails = new Lazy<LookupDetails>(() =>
                    new LookupDetails(driver, securedPage, BusinessObject.Id));
            }
        }
    }
}
