using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Portal2.Espp
{
    public class EsppTests : BasePortal2Test
    {
        [Test]
        public void EsppTest()
        {
            // Create Security (SOA)
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.TickerSymbol = null;
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create ESPPPlan (ESPP Plan Admin)
            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Qualified423Plan = 'B'; // QUALIFIED 423 PLAN = Both
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            // Create OfferingPeriod (ESPP Plan Admin)
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            // Create EnrollmentPeriod (ESPP Plan Admin)
            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod);
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            // Create Enrollment (ESPP Plan Admin)
            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, EquityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            Page.Espp.Load();
            Assert.That(Page.Espp.Rows, Has.Exactly(1).Items);
            Assert.That(Page.Espp.Rows.First().OfferingNumber, Is.EqualTo(offeringPeriod.OfferingPeriodNumber));
            Assert.That(Page.Espp.Rows.First().Status, Is.EqualTo(enrollment.Status));

            Page.Espp.Rows.First().ChangeWithdrow().Enroll();
            Page.Espp.Rows.First().ChangeWithdrow().Close();
            Page.Espp.Rows.First().ChangeWithdrow().X();
        }
    }
}
