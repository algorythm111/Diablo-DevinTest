using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Espp
{
    public class RoleEsppPlanAdminRO : BaseDiabloTest
    {
        public RoleEsppPlanAdminRO() :
            base(LoginRole.ESPPPlanAdmin, false)
        { }

        [Test]
        public void RoleEsppPlanAdminROPreviewPurchase_TC35305()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppFixtureTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriodBeginDate = DateTime.Today.AddMonths(1);
            var offeringPeriodEndDate = DateTime.Today.AddMonths(4);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.BeginDate = offeringPeriodBeginDate;
            offeringPeriod.EndDate = offeringPeriodEndDate;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject, offeringPeriod.BeginDate);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var purchasePeriodId = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).Single().Id;

            var contribution = EsppFactory.CreateContribution(purchasePeriodId, FixtureEntityBin.EquityHolder.BusinessObject, offeringPeriodBeginDate);
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriodId, contribution);

            var purchasePeriodPurchases = new OfferingPeriodsPurchasePeriodPurchases(Driver, offeringPeriod.Id, purchasePeriodId, SecuredPage);

            purchasePeriodPurchases.Load();
            purchasePeriodPurchases.Actions.Load();
            Assert.That(purchasePeriodPurchases.Actions.ApproveProcessPurchaseDisplayed, Is.False);
            Assert.That(purchasePeriodPurchases.Actions.DeleteEntirePurchaseDisplayed, Is.False);
            Assert.That(purchasePeriodPurchases.Actions.DeleteSelectedDisplayed, Is.False);
            Assert.That(purchasePeriodPurchases.Actions.ExportSelectedDisplayed, Is.True);
            Assert.That(purchasePeriodPurchases.Actions.PreviewPurchaseDisplayed, Is.True);

            purchasePeriodPurchases.Actions.PreviewPurchase().EnterPurchasePrice(10).Preview();
            purchasePeriodPurchases.Actions.Load();
            Assert.That(purchasePeriodPurchases.Actions.ApproveProcessPurchaseDisplayed, Is.False);
            Assert.That(purchasePeriodPurchases.Actions.DeleteEntirePurchaseDisplayed, Is.False);
            Assert.That(purchasePeriodPurchases.Actions.DeleteSelectedDisplayed, Is.False);
            Assert.That(purchasePeriodPurchases.Actions.ExportSelectedDisplayed, Is.True);
            Assert.That(purchasePeriodPurchases.Actions.PreviewPurchaseDisplayed, Is.True);
        }
    }
}
