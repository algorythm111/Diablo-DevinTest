using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.EsppDispositions;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppDispositions : BaseDiabloTest
    {
        private Security security;
        private EquityHolder equityHolder;
        private ESPPPlan plan;
        private ESPPOfferingPeriod offeringPeriod;
        private List<ESPPPurchasePeriod> purchasePeriods;
        private ESPPEnrollmentPeriod enrollmentPeriod;
        private ESPPEnrollment enrollment;
        private ESPPContribution contribution;

        public EsppDispositions()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var name = GetNextName();

            // Create Security (SOA)
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock, name);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            // Create EquityHolder (SOA)
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, name);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create ESPPPlan (ESPP Plan Admin)
            plan = EsppFactory.CreateEsppPlan(security.Id, name);
            plan.Qualified423Plan = 'B'; // QUALIFIED 423 PLAN = Both
            plan.Id = EsppFixtureTemporaryEntities.CreateEsppPlan(plan);

            // Create OfferingPeriod (ESPP Plan Admin)
            offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, name);
            offeringPeriod.Id = EsppFixtureTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            // Create EnrollmentPeriod (ESPP Plan Admin)
            enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, name);
            enrollmentPeriod.Id = EsppFixtureTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            // Create an upcoming OfferingPeriod (ESPP Plan Admin)
            var offeringPeriod2 = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod2.BeginDate = offeringPeriod.EndDate;
            offeringPeriod2.EndDate = offeringPeriod2.BeginDate.Value.AddMonths(1);
            offeringPeriod2.Id = EsppFixtureTemporaryEntities.CreateOfferingPeriod(offeringPeriod2);

            // Create an upcoming EnrollmentPeriod (ESPP Plan Admin)
            var enrollmentPeriod2 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod2, GetNextName());
            enrollmentPeriod2.Id = EsppFixtureTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod2.Id, enrollmentPeriod2);

            // Create Enrollment (ESPP Plan Admin)
            enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppFixtureTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            purchasePeriods = EsppFixtureTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id);

            // Create Contribution (ESPP Plan Admin)
            contribution = EsppFactory.CreateContribution(purchasePeriods.First().Id, equityHolder, purchasePeriods.First().BeginDate.Value);
            contribution.Id = EsppFixtureTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriods.First().Id, contribution);
        }

        [Test]
        [Priority(2)]
        public void EsppNewDispositionStockJournalEntryAndUsercodeFieldsRemoved_TC33558()
        {
            var shares = 2;
            var purchasePrice = contribution.Amount / shares;
            var purchaseDate = offeringPeriod.BeginDate.Value.AddDays(1);

            EsppTestTemporaryEntities.CreatePurchase(plan.Id, offeringPeriod.Id, purchasePeriods.First().Id, purchaseDate, purchasePrice, false);

            NewEsppDisposition.Reload();
            NewEsppDisposition.EnterParticipant(equityHolder.EquityHolderCode);
            var newDispositionLabels = NewEsppDisposition.LabelElements.Select(e => e.Value());
            Assert.That(newDispositionLabels.Count(), Is.AtLeast(10));
            Assert.That(newDispositionLabels, Is.All.Matches<string>(s => s.IndexOf("Stock Journal Entry", StringComparison.OrdinalIgnoreCase) < 0));
            Assert.That(newDispositionLabels, Is.All.Matches<string>(s => s.IndexOf("Usercode", StringComparison.OrdinalIgnoreCase) < 0));
        }

        [Test]
        [Priority(2)]
        public void EsppDispositionDetailsStockJournalEntryAndUsercodeFieldsRemoved_TC33558()
        {
            var disposition = EsppFactory.CreateDisposition(equityHolder);
            disposition.Id = EsppTestTemporaryEntities.CreateEsppDisposition(disposition);
            var esppDispositionsDetail = new EsppDispositionsDetail(Driver, disposition.Id, SecuredPage).Load();

            var dispositionDetailsLabels = esppDispositionsDetail.LabelElements.Select(e => e.Value());
            Assert.That(dispositionDetailsLabels.Count(), Is.AtLeast(10));
            Assert.That(dispositionDetailsLabels, Is.All.Matches<string>(s => s.IndexOf("Stock Journal Entry", StringComparison.OrdinalIgnoreCase) < 0));
            Assert.That(dispositionDetailsLabels, Is.All.Matches<string>(s => s.IndexOf("Usercode", StringComparison.OrdinalIgnoreCase) < 0));
        }

        [Priority(1)]
        [TestCase(10.01, 10.02, 10.03, 10.04, "40.10")]
        public void EsppDispositionFeeCalculation_TC33908(decimal brokerFee, decimal commission, decimal secFee, decimal transactionFee, string expectedTotalFees)
        {
            // Create disposition (ESPP Plan Admin)
            var disposition = EsppFactory.CreateDisposition(equityHolder);
            disposition.Id = EsppTestTemporaryEntities.CreateEsppDisposition(disposition);
            var esppDispositionsDetail = new EsppDispositionsDetail(Driver, disposition.Id, SecuredPage);

            esppDispositionsDetail.Load();
            esppDispositionsDetail.EnterBrokerFee(brokerFee);
            esppDispositionsDetail.EnterCommission(commission);
            esppDispositionsDetail.EnterSecFee(secFee);
            esppDispositionsDetail.EnterTransactionFee(transactionFee);

            Assume.That(esppDispositionsDetail.TotalFees, Is.EqualTo(expectedTotalFees), "Bug 34792:Fees calculation");
        }

        [Test]
        [Priority(2)]
        public void EsppDispositionCreateWithFullNumberOfPurchasedShares_TC36256()
        {
            var shares = 2;
            var purchasePrice = contribution.Amount / shares;
            var purchaseDate = offeringPeriod.BeginDate.Value.AddDays(1);

            EsppTestTemporaryEntities.CreatePurchase(plan.Id, offeringPeriod.Id, purchasePeriods.First().Id, purchaseDate, purchasePrice, false);

            NewEsppDisposition.Load();
            var newEsppDisposition = NewEsppDisposition.EnterParticipant(equityHolder.EquityHolderCode);
            newEsppDisposition.EnterDispositionDate(DateTime.Today);
            newEsppDisposition.EnterNumberOfShares(shares);
            newEsppDisposition.EnterDispositionPrice(purchasePrice);
            var newLot = newEsppDisposition.DispositionLots.Single();
            Assert.That(newLot.SharesAvailableAsDecimal, Is.EqualTo(shares));
            newLot.EnterLotShares(shares);
            Assert.That(newLot.SharesAvailableAsDecimal, Is.Zero);
            var details = newEsppDisposition.Actions.Save();
            var dispositionId = details.Id;

            EsppTestTemporaryEntities.QueueDisposal(c => c.DeleteEsppDisposition(dispositionId));

            Assert.That(details.ParticipantId, Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(details.SharesAsDecimal, Is.EqualTo(shares));
            Assert.That(details.DispositionPriceAsDecimal, Is.EqualTo(purchasePrice));
            Assert.That(details.DispositionLots, Has.Exactly(1).Items);
            var lot = details.DispositionLots.Single();
            Assert.That(lot.LotSharesAsDecimal, Is.EqualTo(shares));
            Assert.That(lot.SharesAvailableAsDecimal, Is.Zero);
        }

        [Test]
        [Priority(2)]
        public void EsppDispositionInternationalDispositionsToShowCorrectStatus_TC36288()
        {
            Assert.That(plan.Qualified423Plan, Is.EqualTo('B'));

            var shares = 50;
            var purchasePrice = contribution.Amount / shares;
            var purchaseDate = offeringPeriod.BeginDate.Value.AddDays(1);

            EsppTestTemporaryEntities.CreatePurchase(plan.Id, offeringPeriod.Id, purchasePeriods.First().Id, purchaseDate, purchasePrice, false);

            var sql = @"INSERT INTO ESPP_EQH_PP_QUALIFIEDSTATUS (EQHQUALIFIEDSTATUSID, OFFERINGPERIODID, PURCHASEPERIODID, EQUITYHOLDERID, QUALIFIED423, LASTMODUSERID, LASTMODDATETIME)
                        VALUES (SEQ_EQH_PP_QUALIFIEDSTATUS.NextVal, :offeringPeriodId, :purchasePeriodId, :equityHolderId, :qualified423, :lastModUserId, :lastModDateTime)";

            var parameters = new object[]
            {
                new OracleParameter("offeringPeriodId", offeringPeriod.Id),
                new OracleParameter("purchasePeriodId", purchasePeriods.First().Id),
                new OracleParameter("equityHolderId", equityHolder.Id),
                new OracleParameter("qualified423", 'N'),
                new OracleParameter("lastModUserId", OracleDbType.Int32, 0),
                new OracleParameter("lastModDateTime", DateTime.UtcNow),
            };

            Db.Database.Database.ExecuteSqlCommand(sql, parameters);
            Db.Database.SaveChanges();

            NewEsppDisposition.Reload();
            NewEsppDisposition.EnterParticipant(equityHolder.EquityHolderCode);
            NewEsppDisposition.EnterDispositionDate(DateTime.Today);
            NewEsppDisposition.EnterNumberOfShares(shares);
            NewEsppDisposition.EnterDispositionPrice(purchasePrice);
            var lot = NewEsppDisposition.DispositionLots.Single();
            Assert.That(lot.TaxTreatment, Is.EqualTo("NQ"));
            lot.EnterLotShares(shares);
            var details = NewEsppDisposition.Actions.Save();
            var id = details.Id;
            EsppTestTemporaryEntities.QueueDisposal(c => c.DeleteEsppDisposition(id));

            Assert.That(details.DispositionLots.Single().TaxTreatment, Is.EqualTo("NQ"));
            details.Reload();
            Assert.That(details.DispositionLots.Single().TaxTreatment, Is.EqualTo("NQ"));
        }

        [Test]
        [Priority(2)]
        public void EsppDispositionDateFilter_TC33669()
        {
            var purchaseDate = purchasePeriods.First().PurchaseDate.Value;
            EsppTestTemporaryEntities.CreatePurchase(plan.Id, offeringPeriod.Id, purchasePeriods.First().Id, purchaseDate, 1, false);

            NewEsppDisposition.Load();
            var newEsppDisposition = NewEsppDisposition.EnterParticipant(equityHolder.EquityHolderCode);

            newEsppDisposition.EnterDispositionDate(purchaseDate);
            Assert.That(newEsppDisposition.DispositionLots, Has.One.Items);
            newEsppDisposition.EnterDispositionDate(purchaseDate.AddDays(-1));
            Assert.That(newEsppDisposition.DispositionLots, Is.Empty);
            newEsppDisposition.EnterDispositionDate(purchaseDate);
            Assert.That(newEsppDisposition.DispositionLots, Has.One.Items);
        }
    }
}
