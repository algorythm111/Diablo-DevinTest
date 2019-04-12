using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Data;
using System.Linq;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppReportsTmpCompany : BaseDiabloTempCompanyTest
    {
        private Security security;
        private ESPPPlan plan;
        private ESPPOfferingPeriod offeringPeriod;
        private ESPPEnrollmentPeriod enrollmentPeriod;
        private EquityHolder equityHolder;
        private ESPPEquityholderPayrollData payrollData;
        private ESPPEnrollment enrollment;
        private ESPPContribution contribution;
        private ESPPPurchasePeriod purchasePeriod;

        public EsppReportsTmpCompany()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddYears(-10).AddDays(-7), DateTime.Today.AddYears(-10).AddDays(7));
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppFixtureTemporaryEntities.CreateEsppPlan(plan);

            offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.Id = EsppFixtureTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppFixtureTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var offeringPeriod2 = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod2.BeginDate = offeringPeriod.EndDate;
            offeringPeriod2.EndDate = offeringPeriod2.BeginDate.Value.AddMonths(1);
            offeringPeriod2.Id = EsppFixtureTemporaryEntities.CreateOfferingPeriod(offeringPeriod2);

            var enrollmentPeriod2 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod2, GetNextName());
            enrollmentPeriod2.Id = EsppFixtureTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod2.Id, enrollmentPeriod2);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            payrollData = EsppFactory.CraeteESPPEquityholderPayrollData(equityHolder);
            payrollData.Id = EsppFixtureTemporaryEntities.CreateEspPayrollData(payrollData);

            enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.PayrollElections.ForEach(x => x.ElectionDate = offeringPeriod.BeginDate.Value);
            enrollment.Id = EsppFixtureTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            purchasePeriod = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();

            contribution = EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder, purchasePeriod.BeginDate.Value);
            contribution.Id = EsppFixtureTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution);

            EsppApiClient.CreatePurchasePeriodPurchases(plan.Id, offeringPeriod.Id, purchasePeriod.Id, DateTime.Today, 10, false);
            EsppFixtureTemporaryEntities.QueueDisposal(c => c.DeleteEntirePurchase(purchasePeriod.Id));
        }

        [Priority(1)]
        [Test]
        public void EsppExpenseAccrualByTaxEntityPlanFilter_TC30674()
        {
            var page = ReportsManager.Load(ReportsEnum.EsppExpenseAccrualByTaxEntity);
            page.SelectReportType(ReportResponseFormat.Html);
            page.SelectPeriod("Exact Dates");
            page.SelectEsppPlan(plan.PlanName);

            var launcher = ReportLaunchActions.RunStandard();
            Assert.That(launcher.TitleParametersAsString, Does.Contain($"EsppPlan={plan.PlanName}"));
            Assert.That(launcher.CompanyName, Is.EqualTo(CompanyName));
            Assert.That(launcher.NoElementsDisplayed, Is.False);
            Assert.That(launcher.Contains("This report has no data."), Is.False);
            Assert.That(launcher.Data.AsEnumerable().Count(x => x.StringField("ID") == equityHolder.EquityHolderCode), Is.AtLeast(1));
        }

        [Priority(2)]
        [TestCase(33333, ReportsEnum.EsppPurchasesInformationStatement, new[] { "Plan Name", "Offering Period", "Grant Date", "FMV @ Grant", "Exercise Date", "FMV @ Exercise", "Purchase Price", "Amount of Discount", "Legal Title Transfer Date", "Shares Transferred", })]
        [TestCase(33333, ReportsEnum.ShareIssuanceRequestEspp, new[] { "Participant", "Tax ID", "Address", "Plan Name", "423 Plan", "Offering Period Dates", "Offering Period Number", "Award Type", "Grant Date", "Event Type", "Issue Date", "Shares Issued", "Transfer Agent Account #", })]
        public void EsppReportWebColumns(int TC, ReportsEnum reportsEnum, string[] expected)
        {
            var report = ReportsManager.RunStandard(reportsEnum);
            Assert.That(report.Tables, Is.Not.Empty);
            foreach (var table in report.Tables)
            {
                Assert.That(table.Columns, Is.EquivalentTo(expected));
            }
        }

        [ExcludeBrowser(Browser.Firefox)]
        [Priority(2)]
        [TestCase(33333, ReportsEnum.EsppPurchasesInformationStatement, new[] { "ADDRESS", "NAME", "PLANNAME", "OFFERINGPERIODDATES", "GRANTDATE", "FMVATGRANT", "PURCHASEDATE", "MKTPRICEATPURCHASE", "PURCHASEPRICE", "DISCOUNTRATE", "EXERCISEDATE", "SHARES", "EQUITYHOLDERCODE", "ORDINARYINCOME", "PURCHASEDOLLARS", "PURCHASEWORTH", })]
        [TestCase(33333, ReportsEnum.ShareIssuanceRequestEspp, new[] { "FULLNAME", "EQUITYHOLDERCODE", "TAXID", "ADDRESS", "PLANNAME", "OFFERINGPERIODDATES", "AWARDTYPE", "GRANTDATE", "ISSUEDATE", "SHARESISSUED", "DEPARTMENT", "SECTION", "BRANCH", "TITLE", "EXPGROUP", "PARTICIPANTTYPE", "PARTICIPANTTYPECODE", "COUNTRY", "SUBSIDIARY", "TAXENTITY", "PLAN423", "EVENTTYPE", "HEADERINFO", "TXFERAGENTACCTNR", "OFFERINGPERIODNUM", })]
        public void EsppReportCsvColumns(int TC, ReportsEnum reportsEnum, string[] expected)
        {
            var report = ReportsManager.RunCsv(reportsEnum);
            Assert.That(report.Columns.Cast<DataColumn>().Select(x => x.ColumnName), Is.EquivalentTo(expected));
        }

        [Priority(2)]
        [TestCase(35257, ReportsEnum.Purchases)]
        public void EsppReportRunWebWithPlanFilter(int TC, ReportsEnum reportsEnum)
        {
            var page = ReportsManager.Load(reportsEnum);
            page.SelectEsppPlan(plan.PlanName);
            var launcher = page.Actions.RunStandard();
            Assert.That(launcher.ReportCode, Is.EqualTo(reportsEnum.Code()));
            Assert.That(launcher.CompanyName, Is.EqualTo(CompanyName));
            Assert.That(launcher.TitleParametersAsString, Does.Contain($"EsppPlan={plan.PlanName}"));
            Assert.That(launcher.Data.AsEnumerable().Count(x => x.StringField("Employee ID") == equityHolder.EquityHolderCode), Is.AtLeast(1));
        }

        [TestCase(37117, ReportsEnum.EquityHolderContributions)]
        [Priority(2)]
        public void EsppReportToShowDuplicateContributions(int TC, ReportsEnum reportsEnum)
        {
            const int contributionCount = 5;
            const decimal contributionAmount = 500;
            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var purchasePeriod = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).Single();

            var contributions = Enumerable.Range(0, contributionCount)
                .Select(i => EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder, purchasePeriod.BeginDate.Value.AddDays(1), contributionAmount))
                .Select(c => EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, c)).ToList();

            var report = ReportsManager.RunStandard(reportsEnum);

            var rows = report.Data.AsEnumerable().Where(r => r.StringField("Employee ID") == equityHolder.EquityHolderCode).ToList();
            Assume.That(rows, Has.Exactly(contributions.Count).Items, "Bug 36185: IS4979 Equity Holder Contributions report is not displaying duplicate contribution records");
            Assert.That(rows.Select(x => x.StringField("Plan")), Is.All.EqualTo(plan.PlanName));
            Assert.That(rows.Select(x => x.DecimalField("Contribution Amount")), Is.All.EqualTo(contributionAmount));
        }

        [ExcludeBrowser(Browser.Firefox)]
        [TestCase(37115, ReportsEnum.EsppElectionsReportForPayroll)]
        [Priority(2)]
        public void EsppReportToPopulateLocation(int TC, ReportsEnum reportsEnum)
        {
            const string country = TestData.Country.UnitedStates;
            const string countryCode = TestData.CountryCode.UnitedStates;
            const string state = TestData.State.Alabama;
            const string stateCode = TestData.StateCode.Alabama;
            string district = GetNextName();

            // If the lookup value fo Alabama doesn't exist, create it
            var countryLookupId = ApiClient.GetLookupCategory((int)LookupCategory.Country).LookupValues
                .Single(l => l.Value == countryCode).Id;
            var stateLookupExists = ApiClient.GetLookupCategory((int)LookupCategory.State).LookupValues
                .Any(l => l.Value == stateCode && l.ParentLookupValue.Value == countryCode);
            if (!stateLookupExists)
            {
                var lookup = new LookupCategoryValueDomain
                {
                    Id = (int)LookupCategory.State,
                    Value = stateCode,
                    Description = state,
                    ParentLookupValueId = countryLookupId
                };
                lookup.Id = TestTemporaryEntities.CreateLookup(lookup);
            }

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.WithAddress(BusinessLogic.Enums.AddressType.Residential, country, state, district);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var report = ReportsManager.RunDsv(reportsEnum, ReportResponseFormat.Csv);
            var record = report.DataTable.AsEnumerable().Single(x => x.StringField("EQUITYHOLDERCODE") == equityHolder.EquityHolderCode);
            Assert.That(record.StringField("COUNTRYCODE"), Is.EqualTo(countryCode));
            Assert.That(record.StringField("STATEORPROVINCECODE"), Is.EqualTo(stateCode));
            Assert.That(record.StringField("DISTRICTORREGION"), Is.EqualTo(district));
        }

        [ExcludeBrowser(Browser.Firefox)]
        [TestCase(37001, ReportsEnum.Purchases)]
        [Priority(2)]
        public void EsppReportToShowResidualAndContributionsAmounts(int TC, ReportsEnum reportsEnum)
        {
            const int amount1 = 1000;
            const int amount2 = 200;
            const int purchasePrice = 99;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var contribution1 = EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder, purchasePeriod.BeginDate.Value.AddDays(1), amount1);
            contribution1.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution1);
            EsppApiClient.CreatePurchasePeriodPurchases(plan.Id, offeringPeriod.Id, purchasePeriod.Id, purchasePeriod.BeginDate.Value.AddDays(1), purchasePrice, false);

            var contribution2 = EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder, purchasePeriod.BeginDate.Value.AddDays(1), amount2);
            contribution2.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution2);
            EsppApiClient.CreatePurchasePeriodPurchases(plan.Id, offeringPeriod.Id, purchasePeriod.Id, purchasePeriod.BeginDate.Value.AddDays(1), purchasePrice, false);

            EsppTestTemporaryEntities.QueueDisposal(c =>
            {
                var p = c.GetPurchasePeriodPurchases(offeringPeriod.Id, purchasePeriod.Id, 0);
                var myPurchases = p.Where(x => x.EquityholderCode == equityHolder.EquityHolderCode).ToList();
                myPurchases.ForEach(x => c.DeletePurchase(offeringPeriod.Id, purchasePeriod.Id, x.Id));
            });

            var purchases = EsppApiClient.GetPurchasePeriodPurchases(offeringPeriod.Id, purchasePeriod.Id, 0);
            var purchase1 = purchases.Single(x => x.TotalContributionsCollected == amount1 && x.EquityholderCode == equityHolder.EquityHolderCode);
            var purchase2 = purchases.Single(x => x.TotalContributionsCollected == amount2 && x.EquityholderCode == equityHolder.EquityHolderCode);

            var report = ReportsManager.Load(reportsEnum);
            report.SelectReportType(ReportResponseFormat.Csv);
            report.AddReportFilter(ReportFilterFactory.Grantee(new[] { equityHolder.LastName }));
            var reportData = report.Actions.RunStandard(ReportResponseFormat.Csv).DataTable.AsEnumerable();
            var r1 = reportData.Single(x => x.DecimalField("CONTRIBUTIONS") == amount1);
            var r2 = reportData.Single(x => x.DecimalField("CONTRIBUTIONS") == amount2);

            Assert.That(reportData, Has.Exactly(2).Items);
            Assert.That(r1.DecimalField("PURCHASEPRICE"), Is.EqualTo(purchasePrice));
            Assert.That(r1.DecimalField("CONTRIBUTIONS"), Is.EqualTo(amount1));
            Assert.That(r1.DecimalField("TRANSACTIONSHARES"), Is.EqualTo(purchase1.TransactionShares));
            Assert.That(r1.DecimalField("FRACTIONALRESIDUAL"), Is.EqualTo(purchase1.FractionResidual));

            Assert.That(r2.DecimalField("PURCHASEPRICE"), Is.EqualTo(purchasePrice));
            Assert.That(r2.DecimalField("CONTRIBUTIONS"), Is.EqualTo(amount2));
            Assert.That(r2.DecimalField("TRANSACTIONSHARES"), Is.EqualTo(purchase2.TransactionShares));
            Assert.That(r2.DecimalField("FRACTIONALRESIDUAL"), Is.EqualTo(purchase2.FractionResidual));
        }
    }
}
