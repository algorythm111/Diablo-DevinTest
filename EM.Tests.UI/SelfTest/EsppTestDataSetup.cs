using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.SelfTest
{
    [Category(TestCategory.SelfTest)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppTestDataSetup : BaseWebDriverTest
    {
        private const string PlanName = "Primary ESPP Plan";

        public EsppTestDataSetup() : base(EnvironmentManager.Instance.CompanyId)
        {
            ServicePointManager.ServerCertificateValidationCallback = (s, certificate, chain, sslPolicyErrors) => true;
        }

        [Test]
        public void SetupEverything()
        {
            SetupSecurityAndPlan();
            SetupOfferingPeriods();
            SetupParticipants();
            SetupEnrollments();
            SetupContributions();
            SetupPurchases();
            SetupDispositions();
        }

        [Test]
        public void SetupSecurityAndPlan()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = "BAML Shares";
            security.DateCreated = DateTime.SpecifyKind(new DateTime(2001, 1, 1), DateTimeKind.Unspecified);
            security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddYears(-3), DateTime.Today.AddYears(4));
            security.Id = ApiClient.CreateSecurity(security).CheckSuccess().CreatedIds.Single();

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.PlanName = "Primary ESPP Plan";
            plan.ClientPlanID = "998877";
            plan.EffectiveDate = new DateTime(2001, 1, 1);
            plan.ExpirationDate = new DateTime(2099, 12, 31);
            plan.Qualified423Plan = 'Y';
            plan.UseCertentforEligibility = true;
            plan.OfferingPeriodDurationMonths = 6;
            plan.OfferingPeriodUnits = "M";
            plan.EnrollmentsRollForward = "Y";
            plan.DiscountRate = 15;
            plan.PurchaseDurationMonths = 6;
            plan.AllowAmountContrib = true;
            plan.AmountContribMin = 10;
            plan.AmountContribMax = 800;
            plan.AllowPercentContrib = true;
            plan.PercentContribMin = 1;
            plan.PercentContribMax = 5;
            plan.MidcycleChanges = ESPPMidCycleChange.UnlimitedChanges;
            plan.AllowWithdrawals = true;
            plan.ParticipantWdContribSuspendOption = ESPPPlanParticpantWdSuspendRefund.Suspend;
            plan.PlanReserves = new List<ESPPPlanReserve>
            {
                new ESPPPlanReserve
                {
                    ReserveDate = new DateTime(2001, 1, 1),
                    ReserveShares = 1000000
                }
            };
            EsppApiClient.CreateEsppPlan(plan);
        }

        [Test]
        public void SetupOfferingPeriods()
        {
            CreateOfferingPeriod("OFR201801", new DateTime(2018, 1, 1));
            CreateOfferingPeriod("OFR201807", new DateTime(2018, 7, 1));
            CreateOfferingPeriod("OFR201901", new DateTime(2019, 1, 1));
            CreateOfferingPeriod("OFR201907", new DateTime(2019, 7, 1));
        }

        [Test]
        public void SetupParticipants()
        {
            string[] names = {
                "Athena",
                "Hera",
                "Poseidon",
                "Hermes",
                "Hephaestus",
                "Thetis",
                "Abantes",
                "Acamas",
                "Achilles",
                "Agamemnon",
                "Agapenor",
                "Alcmaeon",
                "Amphidamas",
                "Amphimachus",
                "Anticlus",
                "Antilochus",
                "Antimachus",
                "Antiphates",
                "Antiphus",
                "Arcesilaus",
                "Ascalaphus",
                "Asclepius",
                "Automedon",
                "Calchas",
                "Canopus",
                "Clonius",
                "Cyanippus",
                "Demophon",
                "Diomedes",
                "Diores",
                "Echion",
                "Epeius",
                "Epistrophus",
                "Eumelus",
                "Eurymedon",
                "Euryalus",
                "Eurybates",
                "Eurydamas",
                "Eurymachus",
                "Eurypylus",
                "Guneus",
                "Halaesus",
                "Ialmenus",
                "Iasus",
                "Idomeneus",
                "Iphidamas",
                "Leitus",
                "Leonteus",
                "Lycomedes",
                "Machaon",
                "Medon",
                "Meges",
                "Meleager",
                "Menelaus",
                "Menestheus",
                "Meriones",
                "Neoptolemus",
                "Nestor",
                "Nireus",
                "Odysseus",
                "Patroclus",
                "Peneleos",
                "Pheidippus",
                "Philoctetes",
                "Podalirius",
                "Podarces",
                "Polypoetes",
                "Protesilaus",
                "Prothoenor",
                "Prothous",
                "Schedius",
                "Sinon",
                "Stentor",
                "Sthenelus",
                "Talthybius",
                "Teucer",
                "Thalpius",
                "Thersander",
                "Thersites",
                "Thoas",
                "Thrasymedes",
                "Tlepolemus",
                "Aphrodite",
                "Ares",
                "Apollo",
                "Artemis",
                "Scamander",
                "Leto",
                "Phobos",
                "Deimos",
                "Eris",
                "Zeus",
                "Adrestus",
                "Aeneas",
                "Ainia",
                "Agenor",
                "Amphius",
                "Anchises",
                "Andromache",
                "Antenor",
                "Antibrote",
                "Archilochus",
                "Ascanius",
                "Asius",
                "Asteropaios",
                "Astyanax",
                "Axylus",
                "Calesius",
                "Caletor",
                "Cassandra",
                "Cebriones",
                "Chromis",
                "Clete",
                "Coroebus",
                "Cycnus",
                "Deiphobus",
                "Dolon",
                "Ennomus",
                "Eteoneus",
                "Euphemus",
                "Euphorbus",
                "Eurytion",
                "Glaucus",
                "Gorgythion",
                "Hector",
                "Hecuba",
                "Helenus",
                "Hicetaon",
                "Hippothous",
                "Iapyx",
                "Ilioneus",
                "Imbrius",
                "Laocoon",
                "Lycaon",
                "Memnon",
                "Mesthles",
                "Mygdon of Phrygia",
                "Mynes",
                "Nastes",
                "Odius",
                "Othryoneus",
                "Pandarus",
                "Panthous",
                "Paris",
                "Pedasus",
                "Peirous",
                "Penthesilea",
                "Phorcys",
                "Polites",
                "Poludamas",
                "Polyxena",
                "Priam",
                "Pylaemenes",
                "Pylaeus",
                "Pyraechmes",
                "Rhesus",
                "Sarpedon",
                "Scylaceus",
                "Tenes",
                "Troilus",
                "Ucalegon",
                "Hades",
                "Dionysus",
                "Hestia",
                "Demeter"
            };

            foreach (var name in names)
            {
                var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
                equityHolder.FirstName = name;
                equityHolder.LastName = RandomLastName();
                equityHolder.EquityHolderCode = Regex.Replace(name, @"[^\w ]", "").Replace(" ", "_");
                equityHolder.DateOfBirth = DateTime.Today.AddDays(StaticRandom.GetInt(7000, 33000));
                ApiClient.CreateEquityHolder(equityHolder).CheckSuccess();
            }
        }

        [Test]
        public void SetupEnrollments()
        {
            var planId = EsppApiClient.GetEsppPlanList().Single(p => p.PlanName == PlanName).Id;
            var offeringPeriods = EsppApiClient.GetOfferingPeriodsByPlan(planId);

            var equityHolders = ApiClient.GetEquityHolders();
            foreach (var offeringPeriod in offeringPeriods)
            {
                var enrollmentPeriod = EsppApiClient.GetEnrollmentPeriodsByOfferingPeriod(offeringPeriod.Id).First();
                if (enrollmentPeriod.BeginDate <= DateTime.Today)
                {
                    foreach (var equityHolder in equityHolders)
                    {
                        if (StaticRandom.GetInt(0, 3) != 0)
                        {
                            var eligibility = EsppFactory.CreateEligibility(equityHolder, offeringPeriod.Id, enrollmentPeriod.Id, enrollmentPeriod.EnrollmentNumber);
                            EsppApiClient.CreateEligibility(eligibility);

                            if (StaticRandom.GetInt(0, 3) != 0)
                            {
                                var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
                                enrollment.Id = EsppApiClient.CreateEnrollment(offeringPeriod.Id, enrollment).CheckSuccess().CreatedIds.Single();
                            }
                        }
                    }
                }
            }
        }

        [Test]
        public void SetupContributions()
        {
            var planId = EsppApiClient.GetEsppPlanList().Single(p => p.PlanName == PlanName).Id;
            var offeringPeriods = EsppApiClient.GetOfferingPeriodsByPlan(planId);

            var equityHolders = ApiClient.GetEquityHolders();
            foreach (var offeringPeriod in offeringPeriods)
            {
                var purchasePeriod = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();
                var enrollmentPeriod = EsppApiClient.GetEnrollmentPeriodsByOfferingPeriod(offeringPeriod.Id).First();
                //var enrolledEquityHolders = EsppApiClient.GetEnrollmentParticipantList(offeringPeriod.Id, enrollmentPeriod.Id);
                var enrolledEquityHolderCodes = EsppApiClient.GetOfferingPeriodEnrollmentsList(offeringPeriod.Id).Select(t => t.EquityholderCode);
                foreach (var equityHolderCode in enrolledEquityHolderCodes)
                {
                    if (StaticRandom.GetInt(0, 3) != 0)
                    {
                        var contributionDate = purchasePeriod.BeginDate.Value.AddDays(StaticRandom.GetInt(0, (int)(purchasePeriod.EndDate - purchasePeriod.BeginDate).Value.TotalDays - 1));
                        EsppApiClient.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, new ESPPContribution
                        {
                            EquityHolder = ApiClient.GetEquityHolderByCode(equityHolderCode),
                            EquityHolderCode = equityHolderCode,
                            Amount = StaticRandom.GetInt(5000, 50001) / 100m,
                            PurchasePeriodId = purchasePeriod.Id,
                            TransactionType = ESPPEmployeeTransactionType.EmployeeContribution,
                            EsppContributionType = ESPPContributionType.LumpSum,
                            ContributionDate = contributionDate
                        });
                    }
                }
            }
        }

        [Test]
        public void SetupPurchases()
        {
            const int purchasePrice = 35;

            var planId = EsppApiClient.GetEsppPlanList().Single(p => p.PlanName == PlanName).Id;
            var offeringPeriods = EsppApiClient.GetOfferingPeriodsByPlan(planId);

            foreach (var offeringPeriod in offeringPeriods)
            {
                if (offeringPeriod.Status == ESPPOfferingPeriodStatus.Ended)
                {
                    var purchasePeriod = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();
                    EsppApiClient.CreatePurchasePeriodPurchases(planId, offeringPeriod.Id, purchasePeriod.Id, purchasePeriod.PurchaseDate.Value, purchasePrice, false).CheckSuccess();
                }
            }
        }

        [Test]
        public void SetupDispositions()
        {
            var planId = EsppApiClient.GetEsppPlanList().Single(p => p.PlanName == PlanName).Id;
            var offeringPeriods = EsppApiClient.GetOfferingPeriodsByPlan(planId);

            var equityHolders = ApiClient.GetEquityHolders();
            foreach (var equityHolder in equityHolders)
            {
                var lots = EsppApiClient.GetEsppPurchaseLots(equityHolder.Id, DateTime.Today);
                foreach (var lot in lots)
                {
                    if (StaticRandom.GetInt(0, 2) == 0)
                    {
                        lot.LotShares = StaticRandom.GetInt(1, (int)lot.SharesAvailableToSell + 1);
                        var disposition = EsppFactory.CreateDisposition(equityHolder, (int)lot.LotShares, StaticRandom.GetInt(5, 55));
                        var daysAfterPurchase = StaticRandom.GetInt(0, (int)(DateTime.Today - lot.PurchaseDate).TotalDays);
                        disposition.DispositionDate = lot.PurchaseDate.AddDays(daysAfterPurchase);
                        disposition.DispositionPurchaseLots.Add(lot);
                        disposition.EquityHolder = equityHolder;
                        EsppApiClient.CreateEsppDisposition(disposition).CheckSuccess();
                    }
                }
            }
        }

        private string RandomLastName()
        {
            var consonants = "QWRTPSDFGHJKLZXCVBNM";
            var vowels = "eyuioa";
            return consonants[StaticRandom.GetInt(0, consonants.Length)] + vowels[StaticRandom.GetInt(0, vowels.Length)].ToString();
        }

        private void CreateOfferingPeriod(string name, DateTime date)
        {
            var planId = EsppApiClient.GetEsppPlanList().Single(p => p.PlanName == PlanName).Id;
            var plan = EsppApiClient.GetEsppPlan(planId);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, name);
            offeringPeriod.BeginDate = date;
            offeringPeriod.EndDate = date.AddMonths(6).AddDays(-1);
            offeringPeriod.OfferingPeriodDuration = 6;
            offeringPeriod.OfferingPeriodUnits = "M";
            offeringPeriod.PurchasePeriodDuration = 6;
            offeringPeriod.UseCertentForEligibility = true;
            offeringPeriod.RollForwardEnrollments = "Y";
            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = true;
            offeringPeriod.ElectionSettings.MinimumAmountBasedContribution = 10;
            offeringPeriod.ElectionSettings.MaximumAmountBasedContribution = 800;
            offeringPeriod.ElectionSettings.AllowPercentBasedContributions = true;
            offeringPeriod.ElectionSettings.MinimumPercentBasedContribution = 1;
            offeringPeriod.ElectionSettings.MaximumPercentBasedContribution = 5;
            offeringPeriod.ElectionSettings.MidcycleChanges = ESPPMidCycleChange.UnlimitedChanges;
            offeringPeriod.ElectionSettings.AllowWithdrawals = true;
            offeringPeriod.ElectionSettings.ParticipantWdContribSuspendOption = ESPPPlanParticpantWdSuspendRefund.Suspend;
            offeringPeriod.Id = EsppApiClient.CreateOfferingPeriod(offeringPeriod).CheckSuccess().CreatedIds.Single();

            EsppApiClient.CreateEnrollmentPeriod(offeringPeriod.Id, new ESPPEnrollmentPeriod
            {
                OfferingPeriodId = offeringPeriod.Id,
                BeginDate = date,
                EndDate = date.AddMonths(1),
                CloseDayCutOffTime = "11:30p",
                AppliesToPurchasePeriod = "Entire Offering Period",
                EnrollmentNumber = date.Year * 100 + date.Month
            });
        }
    }
}
