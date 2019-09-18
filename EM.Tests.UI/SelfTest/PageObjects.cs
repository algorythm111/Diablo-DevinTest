using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.Login;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.OldPortal;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs.PlanDetailsTermination;

namespace EM.Tests.UI.SelfTest
{
    [Category(TestCategory.SelfTest)]
    public class PageObjects : BaseDiabloTest
    {
        [Test]
        public void ReportLaunchPage_AddReportFilter_Throw()
        {
            var page = ReportsManager.Load(ReportsEnum.CommonEquivalentsDilutionSummary);
            Assert.That(() => page.AddReportFilter(ReportFilterFactory.Grantee("_nonexistingeqholder")), Throws.TypeOf<EquityHolderNotFoundException>());
        }

        [Test]
        public void ReportLaunchPage_AddGetReportFilterGraph()
        {
            var graph = new ReportFilterGraph() { IsSummary = true, };
            graph.Filters.Add(ReportFilterFactory.ReportType(ReportResponseFormat.Csv));
            graph.Filters.Add(ReportFilterFactory.ReportDateRange(DateTime.Today, DateTime.Today.AddMonths(1)));
            graph.Filters.Add(ReportFilterFactory.MonthQuarter("Monthly"));
            graph.Filters.Add(ReportFilterFactory.PlanAwardDates(DateTime.Today, DateTime.Today.AddMonths(1)));
            graph.Filters.Add(ReportFilterFactory.AwardNumber("80"));
            graph.Filters.Add(ReportFilterFactory.Grantee(
                ApiClient.GetEquityHolder(TestData.EquityHolderId.Lcalresien).LastName,
                ApiClient.GetEquityHolder(TestData.EquityHolderId.Cchewbaca).LastName,
                ApiClient.GetEquityHolder(TestData.EquityHolderId.Mclego).LastName
            ));
            graph.Filters.Add(ReportFilterFactory.ForfeitPercent("7"));
            graph.Filters.Add(ReportFilterFactory.TaxRate("1.25"));
            graph.Filters.Add(ReportFilterFactory.HypoMarketPrice("42"));
            graph.Filters.Add(ReportFilterFactory.AcctStandard("IFRS"));
            graph.Filters.Add(ReportFilterFactory.TwoClass("All but Participating Awards"));
            graph.Filters.Add(ReportFilterFactory.EmployeeStatus("Leave", true));
            graph.Filters.Add(ReportFilterFactory.Dividends("Include Dividends (Non Forfeitable)"));
            graph.Filters.Add(ReportFilterFactory.FairValue("Exclude Awards when FV = 0"));
            graph.Filters.Add(ReportFilterFactory.PlanName(TestData.PlanName.OptionPlan));
            graph.Filters.Add(ReportFilterFactory.AwardType(AwardType.ISO, AwardType.NQSO));
            graph.Filters.Add(ReportFilterFactory.Department("Empire"));
            graph.Filters.Add(ReportFilterFactory.Title("Captain"));
            graph.Filters.Add(ReportFilterFactory.Branch("Coruscant"));
            graph.Filters.Add(ReportFilterFactory.Section("East"));
            graph.Filters.Add(ReportFilterFactory.AwardLabel(TestData.GrantLabel.HceLabel));
            graph.Filters.Add(ReportFilterFactory.ExperienceGroup(TestData.ExperienceGroup.Good));
            graph.Filters.Add(ReportFilterFactory.Subsidiary("BOE"));
            graph.Filters.Add(ReportFilterFactory.Country(TestData.Country.Germany));
            graph.Filters.Add(ReportFilterFactory.State(TestData.State.Alabama));
            graph.Filters.Add(ReportFilterFactory.TaxEntity(TestData.CorporateTaxEntity.NorthEast));
            graph.Filters.Add(ReportFilterFactory.GranteeType("Executive"));

            var page = ReportsManager.Load(ReportsEnum.CommonEquivalentsDilutionSummary);
            page.SetReportFilterGraph(graph);

            var observedReportFilterGraph = page.GetReportFilterGraph(true);

            foreach (var f in graph.Filters)
            {
                if (f.FilterName != "Participant Name:")
                {
                    var observedReportFilter = page.GetReportFilter(f.FilterName);
                    Assert.That(observedReportFilter.ReportFilterItems.Select(x => x.Value), Is.EquivalentTo(f.ReportFilterItems.Select(x => x.Value)));
                }
            }
        }

        [Test]
        public void ReportLaunchPage_GetReportFilterGraph()
        {
            ReportsEnum reportsEnum = ReportsEnum.CommonEquivalentsDilutionSummary;
            ReportLaunchPage page = ReportsManager.Load(reportsEnum);
            ReportFilterGraph graph = page.GetReportFilterGraph(false);
            Assert.That(graph.ReportCode, Is.EqualTo(reportsEnum.Code()));
            Assert.That(graph.IsSummary, Is.False);
            Assert.That(graph.Filters, Has.Exactly(27).Items);
            Assert.That(graph.Filters.Where(x => x.FilterName == "Report Type:"), Has.Exactly(1).Items);
            Assert.That(graph.Filters.Where(x => x.FilterName == "Monthly/Quarterly/Yearly:"), Has.Exactly(1).Items);
            Assert.That(graph.Filters.Where(x => x.FilterName == "Grant Number:"), Has.Exactly(1).Items);
            Assert.That(graph.Filters.Where(x => x.FilterName == "Participant Name:"), Has.Exactly(1).Items);
            Assert.That(graph.Filters.Where(x => x.FilterName == "Forfeiture Percentage:txt"), Has.Exactly(1).Items);
            Assert.That(graph.Filters.Where(x => x.FilterName == "Tax Rate (e.g. 35.2):txt"), Has.Exactly(1).Items);
            Assert.That(graph.Filters.Where(x => x.FilterName == "Hypothetical Market Price:txt"), Has.Exactly(1).Items);
            Assert.That(graph.Filters.Where(x => x.FilterName == "Accounting Standard:"), Has.Exactly(1).Items);
            Assert.That(graph.Filters.Where(x => x.FilterName == "Two Class Method:"), Has.Exactly(1).Items);
            Assert.That(graph.Filters.Where(x => x.FilterName == "Participant Status:"), Has.Exactly(1).Items);
            Assert.That(graph.Filters.Where(x => x.FilterName == "Dividends:"), Has.Exactly(1).Items);
        }

        [Test]
        public void WindowManagerTest()
        {
            var wndManager = new WindowManager(Driver);
            wndManager.TakeFullSizeScreenshots = true;
            wndManager.RememberWindows();

            DashboardPage.Load();
            ReportsManager.RunStandard(ReportsEnum.ParticipantSummary);

            wndManager.RestoreWindows(true);
            wndManager.SaveScreenshots("e:/screenshot");
        }

        [Test]
        public void GetDotNetLogsTest()
        {
            TimeSpan interval = TimeSpan.FromMinutes(10);
            var entities = Db.GetDotNetLogs(interval);
            var sysdate = Db.SysDate();
            log.Debug($"sysdate = {sysdate}");
            entities.ForEach(x => log.Debug(x.ToString()));
            Assert.That(entities.Select(x => sysdate - x.LOGENTRY), Is.All.LessThanOrEqualTo(interval));
        }

        [TestCase(1)]
        [TestCase(100)]
        public void SequentialLogin(int num)
        {
            for (var i = num; i > 0; i--)
            {
                Driver.Navigate().GoToUrl("about:blank");
                LoginPage.Load();
                LoginPage.Login(Username, Password);
            }
        }

        [TestCase(1)]
        [TestCase(100)]
        public void SequentialLoadParticipantsList(int num)
        {
            for (var i = num; i > 0; i--)
            {
                Driver.Navigate().GoToUrl("about:blank");
                ParticipantsList.Load();
            }
        }

        [Test]
        public void CanHandleTwoDrivers()
        {
            var d1 = Driver;
            var d2 = Driver2;
            var d3 = Driver2;
            Assert.That(d1, Is.Not.EqualTo(d2));
            Assert.That(d1, Is.Not.EqualTo(d3));
            Assert.That(d3, Is.EqualTo(d2));
        }

        [Test]
        public void ThrowOnOpenTransactionForInvalidGrantNumber()
        {
            Assert.Throws<WebDriverTimeoutException>(() =>
                    EquityTransactionsList.Load().OpenTransaction("123")
                );
        }

        [Test]
        public void OpenOnlyTransaction()
        {
            EquityTransactionsList.Load().OpenTransaction("33");
        }

        [Test]
        public void CanLoadPage()
        {
            ParticipantsList.Load();
        }

        [Test]
        public void CanFilter1000Shares()
        {
            GrantsList.Load().FilterBySharesGranted("1000");
        }


        [Test]
        public void CanFetchLongListOfVestingSegments()
        {
            var p = new GrantDetailsVestingSchedule(Driver, "ISO", "7615531", SecuredPage).Load();
            var s = p.GetSegments();
            Assert.That(s.Count, Is.EqualTo(36));
        }

        [TestCase(AwardType.ISO, AwardPaymentMethod.FromAccount, TaxPaymentMethod.Loan)]
        [TestCase(AwardType.ISO, AwardPaymentMethod.PayrollWithholding, TaxPaymentMethod.StockSwap)]
        [TestCase(AwardType.ISO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.CashCheck)]
        [TestCase(AwardType.NQSO, AwardPaymentMethod.CashCheck, TaxPaymentMethod.SellToCover)]
        [TestCase(AwardType.NQSO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.StockSwap)]
        [TestCase(AwardType.NQSO, AwardPaymentMethod.FromSaleProceeds, TaxPaymentMethod.CashCheck)]
        [TestCase(AwardType.SSAR, AwardPaymentMethod.FromSaleProceeds, TaxPaymentMethod.CashCheck)]
        [TestCase(AwardType.SSAR, AwardPaymentMethod.Undefined, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(AwardType.SSAR, AwardPaymentMethod.Undefined, TaxPaymentMethod.SellToCover)]
        [TestCase(AwardType.CSAR, AwardPaymentMethod.CashCheck, TaxPaymentMethod.PayrollWithholding)]
        public void ProcessOptionExercise(AwardType awardType, AwardPaymentMethod paymentMethod, TaxPaymentMethod taxPaymentMethod)
        {
            var awardDate = DateTime.Today.AddYears(-1);
            var exerciseDate = awardDate.AddMonths(2).AddDays(StaticRandom.GetInt(0, 200));
            var grantedShares = StaticRandom.GetInt(100, 200);
            var sharesToExercise = StaticRandom.GetInt(1, grantedShares);
            ExerciseStatus exerciseMode = ExerciseStatus.Settled;
            decimal fmvForExerciseDate = StaticRandom.GetInt(1, 100);
            decimal salePrice = StaticRandom.GetInt(1, 100);
            StockSwapMethod stockSwapMethod = StockSwapMethod.Surrender;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, null, awardDate);
            award.SetSharesGranted(grantedShares);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process an exercise
            var exercisePage = NewOptionExercisePage.Reload().Process(equityHolder.EquityHolderCode, award.AwardNumber, exerciseDate, sharesToExercise, exerciseMode, paymentMethod, taxPaymentMethod, fmvForExerciseDate, salePrice, stockSwapMethod);

            // Verify values on the exercise page
            Assert.That(exercisePage.ExerciseDateAsDateTime, Is.EqualTo(exerciseDate));
            Assert.That(exercisePage.SharesExercisedAsDecimal, Is.EqualTo(sharesToExercise));
            Assert.That(exercisePage.ExerciseStatusAsEnum, Is.EqualTo(exerciseMode));
            Assert.That(exercisePage.FmvOnExerciseDateAsDecimal, Is.EqualTo(fmvForExerciseDate));
            if (paymentMethod != AwardPaymentMethod.FromSaleProceeds)
            {
                if (awardType != AwardType.CSAR)
                    Assert.That(exercisePage.GrantPriceMethodAsEnum, Is.EqualTo(paymentMethod));
                Assert.That(exercisePage.TaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
            }
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        public void ProcessOptionExerciseWithDefaultSettings(AwardType awardType)
        {
            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, null, DateTime.Today.AddYears(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process an exercise
            NewOptionExercisePage.Reload().Process(equityHolder.EquityHolderCode, award.AwardNumber);
        }

        [Test]
        public void QuickLogin()
        {
            var securedPage = new SecuredPage(Driver, ApiClient.AccessToken);
            new DashboardPage(Driver, securedPage).Load();
        }

        [Test]
        public void QuickPortalLogin()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var apiClient = WebApiClient.LoginToPortal(account.LoginId, account.Password);
            var secured = new PortalSecured(Driver, equityHolder.EquityHolderCode, apiClient.SUID, apiClient.Cookies.ToWebDriverCookies());
            new PortalDashboard(Driver, secured).Load();
        }

        [TestCase("AADAMS4")]
        [TestCase("AVEERS")]
        [TestCase("JALLEN57")]
        [TestCase("bblock4")]
        public void QuickPortalLoginAs(string loginId)
        {
            var password = Db.UserRepository.GetPassword(loginId.ToUpper());
            var userId = Db.Database.BS__EMS_USERS.Single(x => string.Equals(x.LOGINID.ToUpper(), loginId.ToUpper())).USERID;
            var equityHolder = Db.Database.EMS_EQUITYHOLDERS.Single(x => x.USERID == userId);

            var apiClient = WebApiClient.LoginToPortal(loginId, password);
            var secured = new PortalSecured(Driver, equityHolder.EQUITYHOLDERCODE, apiClient.SUID, apiClient.Cookies.ToWebDriverCookies());
            new PortalDashboard(Driver, secured).Load();
        }

        private void CanChangePlanTerminationSettings(string grant, string action, string periodType)
        {
            var page = new PlanDetailsTermination(Driver, 97481, SecuredPage).Load();
            var num = StaticRandom.GetIntAsString(1, 100);
            var cfg = page.GetConfig(grant);

            cfg.SelectForCauseAction(action);
            Assert.That(cfg.ForCauseAction, Is.EqualTo(action));

            cfg.SelectVoluntaryAction(action);
            Assert.That(cfg.VoluntaryActionAction, Is.EqualTo(action));

            cfg.SelectInvoluntaryAction(action);
            Assert.That(cfg.InvoluntaryActionAction, Is.EqualTo(action));

            cfg.SelectDeathAction(action);
            Assert.That(cfg.DeathAction, Is.EqualTo(action));

            cfg.SelectDisabilityAction(action);
            Assert.That(cfg.DisabilityAction, Is.EqualTo(action));

            cfg.SelectRetirementAction(action);
            Assert.That(cfg.RetirementAction, Is.EqualTo(action));

            var ex = cfg as ExercisableTerminationConfig;
            if (ex != null)
            {
                ex.EnterForCausePeriodNumber(num);
                ex.SelectForCausePeriodType(periodType);

                ex.EnterVoluntaryPeriodNumber(num);
                ex.SelectVoluntaryPeriodType(periodType);

                ex.EnterInvoluntaryPeriodNumber(num);
                ex.SelectInvoluntaryPeriodType(periodType);

                ex.EnterDeathPeriodNumber(num);
                ex.SelectDeathPeriodType(periodType);

                ex.EnterDisabilityPeriodNumber(num);
                ex.SelectDisabilityPeriodType(periodType);

                ex.EnterRetirementPeriodNumber(num);
                ex.SelectRetirementPeriodType(periodType);
            }
        }
    }
}
