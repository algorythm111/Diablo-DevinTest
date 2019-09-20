using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Components;
using static EM.Tests.UI.Model.Diablo.SharedPages.UiGrid;
using System.Data;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods;
using EM.Tests.UI.Model.Diablo.Administration.EsppDispositions;
using EM.Tests.UI.Model.Diablo.Administration.EsppTransactions;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc.TemporaryCompany
{
    public class HideParticipantId : BaseDiabloTempCompanyTest
    {
        private Security security;
        private ESPPPlan plan;
        private List<EquityHolder> equityHolders;
        private ESPPOfferingPeriod offeringPeriod;
        private List<ESPPPurchasePeriod> purchasePeriods;
        private ESPPEnrollmentPeriod enrollmentPeriod;
        private ESPPEnrollment enrollment;
        private ESPPContribution contribution;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            Db.AddCompanyRoleUser(CompanyId, (int)LoginRole.ESPPPlanAdminAS, UserId);
            Db.AddCompanyRoleUser(EnvironmentManager.Instance.CompanyId, (int)LoginRole.ESPPPlanAdminAS, UserId);

            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppFixtureTemporaryEntities.CreateEsppPlan(plan);

            // Create OfferingPeriod (ESPP Plan Admin)
            offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.Id = EsppFixtureTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            // Create EnrollmentPeriod (ESPP Plan Admin)
            enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppFixtureTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            // Create an upcoming OfferingPeriod (ESPP Plan Admin)
            var offeringPeriod2 = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod2.BeginDate = offeringPeriod.EndDate;
            offeringPeriod2.EndDate = offeringPeriod2.BeginDate.Value.AddMonths(1);
            offeringPeriod2.Id = EsppFixtureTemporaryEntities.CreateOfferingPeriod(offeringPeriod2);

            // Create an upcoming EnrollmentPeriod (ESPP Plan Admin)
            var enrollmentPeriod2 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod2, GetNextName());
            enrollmentPeriod2.Id = EsppFixtureTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod2.Id, enrollmentPeriod2);

            purchasePeriods = EsppFixtureTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id);

            // Create EquityHolders
            equityHolders = new List<EquityHolder>();
            for (int i = 0; i < 20; ++i)
            {
                var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
                equityHolder.AsOfDate = new DateTime(2001, 1, 1).AddDays(StaticRandom.GetInt(0, 1000));
                equityHolder.EquityHolderCompanyInfo.HireDate = equityHolder.AsOfDate;
                equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
                equityHolders.Add(equityHolder);

                enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
                enrollment.Id = EsppFixtureTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

                contribution = EsppFactory.CreateContribution(purchasePeriods.First().Id, equityHolder, purchasePeriods.First().BeginDate.Value);
                contribution.Id = EsppFixtureTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriods.First().Id, contribution);
            }

            EsppApiClient.CreatePurchasePeriodPurchases(plan.Id, offeringPeriod.Id, purchasePeriods.First().Id, purchasePeriods.First().PurchaseDate.Value, 1, false).CheckSuccess();

            foreach (var equityHolder in equityHolders)
            {
                var lot = EsppApiClient.GetEsppPurchaseLots(equityHolder.Id, DateTime.Today).FirstOrDefault();
                if (lot != null)
                {
                    lot.LotShares = lot.SharesAvailableToSell;
                    var disposition = EsppFactory.CreateDisposition(equityHolder, lot.LotShares.Value, 25);
                    disposition.DispositionPurchaseLots.Add(lot);
                    disposition.EquityHolder = equityHolder;
                    EsppApiClient.CreateEsppDisposition(disposition).CheckSuccess();
                }
            }
        }

        [TestCase(LoginRole.ESPPPlanAdmin, true)]
        [TestCase(LoginRole.ESPPPlanAdmin, false)]
        //[TestCase(LoginRole.ESPPPlanAdminAS, true)]
        //[TestCase(LoginRole.ESPPPlanAdminAS, false)]
        [TestCase(LoginRole.StockOptionAdmin, true)]
        [TestCase(LoginRole.StockOptionAdmin, false)]
        [Priority(2)]
        public void ParticipantIdsShouldOnlyBeHiddenWhenFlagIsOnAndRoleIsEsppPlanAdmin_TC38330(LoginRole role, bool hideEquityholderCode)
        {
            var idsShouldBeHidden = hideEquityholderCode && (role == LoginRole.ESPPPlanAdmin || role == LoginRole.ESPPPlanAdminAS);

            var allEquityholderCodes = ApiClient.GetEquityHolders().Select(eh => eh.EquityHolderCode);

            var company = Db.Database.BS__EMS_COMPANIES.Single(c => c.COMPANYID == CompanyId);
            company.HIDEPARTICIPANTID = hideEquityholderCode ? "Y" : "N";
            Db.Database.SaveChanges();

            SecuredPage.Login(Username, Password, role, CompanyName);

            ParticipantsList.Load();
            if (idsShouldBeHidden)
                Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.ParticipantId), Has.All.EqualTo("**********"));
            else
                Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.ParticipantId), Is.EquivalentTo(equityHolders.Select(eh => eh.EquityHolderCode)));

            ParticipantsList.Grid.SortBy(ParticipantsList.Column.ParticipantId, SortMode.Descending);
            Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.ParticipantId), Is.Ordered.Descending);
            ParticipantsList.Grid.SortBy(ParticipantsList.Column.ParticipantId, SortMode.Ascending);
            Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.ParticipantId), Is.Ordered.Ascending);

            ParticipantsList.Grid.SortBy(ParticipantsList.Column.HireDate, SortMode.Descending);
            Assert.That(ParticipantsList.Grid.GetColumnOfDates(ParticipantsList.Column.HireDate), Is.Ordered.Descending);
            ParticipantsList.Grid.SortBy(ParticipantsList.Column.HireDate, SortMode.Ascending);
            Assert.That(ParticipantsList.Grid.GetColumnOfDates(ParticipantsList.Column.HireDate), Is.Ordered.Ascending);

            ParticipantsList.FilterReset();
            ParticipantsList.FilterByName("a");
            Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.Name), Has.All.Contains("a").IgnoreCase);

            ParticipantsList.FilterReset();
            ParticipantsList.FilterById("a");
            if (idsShouldBeHidden)
                Assert.That(ParticipantsList.Grid.Count, Is.Zero);
            else
                Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.ParticipantId), Has.All.Contains("a").IgnoreCase);

            ParticipantsList.FilterReset();
            ParticipantsList.Grid.SelectAll();
            var exportedRows = ParticipantsList.Actions.ExportSelected().AsEnumerable();
            Assert.That(exportedRows.Select(r => r.DateField("HIRE DATE")), Is.EquivalentTo(ParticipantsList.Grid.GetColumnOfDates(ParticipantsList.Column.HireDate)));
            if (idsShouldBeHidden)
                Assert.That(exportedRows.Select(r => r.StringField("PARTICIPANT ID")), Has.All.EqualTo("**********"));
            else
                Assert.That(exportedRows.Select(r => r.StringField("PARTICIPANT ID")), Is.EquivalentTo(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.ParticipantId)));

            Assert.That(ParticipantsList.Actions.Load().RevealParticipantIdDisplayed, Is.EqualTo(idsShouldBeHidden));

            if (role == LoginRole.ESPPPlanAdmin || role == LoginRole.ESPPPlanAdminAS)
            {
                var enrollmentPage = new OfferingPeriodsDetailsEnrollment(Driver, offeringPeriod.Id, SecuredPage).Load();
                if (idsShouldBeHidden)
                    Assert.That(enrollmentPage.Grid.GetColumn(OfferingPeriodsDetailsEnrollment.Column.ParticipantId), Has.All.EqualTo("**********"));
                else
                    Assert.That(enrollmentPage.Grid.GetColumn(OfferingPeriodsDetailsEnrollment.Column.ParticipantId), Is.SubsetOf(allEquityholderCodes));
                Assert.That(enrollmentPage.Actions.Load().RevealParticipantIdDisplayed, Is.EqualTo(idsShouldBeHidden));

                var contributionsPage = new OfferingPeriodsPurchasePeriodContributions(Driver, offeringPeriod.Id, purchasePeriods.First().Id, SecuredPage).Load();
                if (idsShouldBeHidden)
                    Assert.That(contributionsPage.Grid.GetColumn(OfferingPeriodsPurchasePeriodContributions.Column.ParticipantId), Has.All.EqualTo("**********"));
                else
                    Assert.That(contributionsPage.Grid.GetColumn(OfferingPeriodsPurchasePeriodContributions.Column.ParticipantId), Is.SubsetOf(allEquityholderCodes));
                Assert.That(contributionsPage.Actions.Load().RevealParticipantIdDisplayed, Is.EqualTo(idsShouldBeHidden));

                var purchasesPage = new OfferingPeriodsPurchasePeriodPurchases(Driver, offeringPeriod.Id, purchasePeriods.First().Id, SecuredPage).Load();
                if (idsShouldBeHidden)
                    Assert.That(purchasesPage.Grid.GetColumn(OfferingPeriodsPurchasePeriodPurchases.Column.ParticipantId), Has.All.EqualTo("**********"));
                else
                    Assert.That(purchasesPage.Grid.GetColumn(OfferingPeriodsPurchasePeriodPurchases.Column.ParticipantId), Is.SubsetOf(allEquityholderCodes));
                Assert.That(purchasesPage.Actions.Load().RevealParticipantIdDisplayed, Is.EqualTo(idsShouldBeHidden));

                var dispositionsPage = new EsppDispositionList(Driver, SecuredPage).Load();
                if (idsShouldBeHidden)
                    Assert.That(dispositionsPage.Grid.GetColumn(EsppDispositionList.Column.ParticipantId), Has.All.EqualTo("**********"));
                else
                    Assert.That(dispositionsPage.Grid.GetColumn(EsppDispositionList.Column.ParticipantId), Is.SubsetOf(allEquityholderCodes));
                Assert.That(dispositionsPage.Actions.Load().RevealParticipantIdDisplayed, Is.EqualTo(idsShouldBeHidden));

                var transactionsPage = new EsppTransactionList(Driver, SecuredPage).Load();
                if (idsShouldBeHidden)
                    Assert.That(transactionsPage.Grid.GetColumn(EsppTransactionList.Column.ParticipantId), Has.All.EqualTo("**********"));
                else
                    Assert.That(new HashSet<string>(transactionsPage.Grid.GetColumn(EsppTransactionList.Column.ParticipantId)), Is.SubsetOf(allEquityholderCodes));
                Assert.That(transactionsPage.Actions.Load().RevealParticipantIdDisplayed, Is.EqualTo(idsShouldBeHidden));

                var enrollmentsPage = new EsppEnrollmentList(Driver, SecuredPage).Load();
                if (idsShouldBeHidden)
                    Assert.That(enrollmentsPage.Grid.GetColumn(EsppEnrollmentList.Column.ParticipantId), Has.All.EqualTo("**********"));
                else
                    Assert.That(new HashSet<string>(enrollmentsPage.Grid.GetColumn(EsppEnrollmentList.Column.ParticipantId)), Is.SubsetOf(allEquityholderCodes));
                Assert.That(enrollmentsPage.Actions.Load().RevealParticipantIdDisplayed, Is.EqualTo(idsShouldBeHidden));
            }
        }

        [Test]
        [Priority(2)]
        public void RevealParticipantIds_TC38330()
        {
            var allEquityholderCodes = ApiClient.GetEquityHolders().Select(eh => eh.EquityHolderCode);

            var company = Db.Database.BS__EMS_COMPANIES.Single(c => c.COMPANYID == CompanyId);
            company.HIDEPARTICIPANTID = "Y";
            Db.Database.SaveChanges();

            SecuredPage.Login(Username, Password, LoginRole.ESPPPlanAdmin, CompanyName);

            ParticipantsList.Load();
            ParticipantsList.Grid.SelectRow(0);
            ParticipantsList.Grid.SelectRow(1);
            ParticipantsList.Actions.RevealParticipantId();
            Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.ParticipantId).Take(2), Is.SubsetOf(allEquityholderCodes));
            Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.ParticipantId).Skip(2), Has.All.EqualTo("**********"));
            ParticipantsList.Reload();
            Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.ParticipantId), Has.All.EqualTo("**********"));
        }

        [Test]
        [Priority(2)]
        public void RevealAllParticipantIds()
        {
            var allEquityholderCodes = ApiClient.GetEquityHolders().Select(eh => eh.EquityHolderCode);

            var company = Db.Database.BS__EMS_COMPANIES.Single(c => c.COMPANYID == CompanyId);
            company.HIDEPARTICIPANTID = "Y";
            Db.Database.SaveChanges();

            SecuredPage.Login(Username, Password, LoginRole.ESPPPlanAdmin, CompanyName);

            ParticipantsList.Load();
            Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.ParticipantId), Has.All.EqualTo("**********"));
            ParticipantsList.Actions.RevealAllParticipantIds();
            Assert.That(ParticipantsList.Grid.GetColumn(ParticipantsList.Column.ParticipantId), Has.All.Not.Empty.And.None.Contains("*"));
        }
    }
}
