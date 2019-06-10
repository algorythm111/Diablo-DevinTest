using System;
using System.Collections.Generic;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppControllerTest : BaseWebDriverTest
    {
        public EsppControllerTest()
            : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [Test]
        public void Api_EsppController_GetEsppPlanList()
        {
            var userAccounts = EsppApiClient.GetEsppPlanList();
            Assert.That(userAccounts.Select(x => x.Id), Is.All.GreaterThan(0));
        }

        [Test]
        public void Api_EsppController_CreateEsppPlan()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var receivedPlan = EsppApiClient.GetEsppPlan(plan.Id);
            Assert.That(receivedPlan.Id, Is.EqualTo(plan.Id));
            Assert.That(receivedPlan.PlanName, Is.EqualTo(plan.PlanName));
        }

        [Test]
        public void Api_EsppController_UpdateOfferingPeriod()
        {
            // Create Security (SOA)
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create ESPPPlan (ESPP Plan Admin)
            var plan = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            // Create OfferingPeriod (ESPP Plan Admin)
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = true;
            offeringPeriod.ElectionSettings.MinimumAmountBasedContribution = 5;
            offeringPeriod.ElectionSettings.MaximumAmountBasedContribution = 100;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            // Change contribution limits and update the offering period
            offeringPeriod.ElectionSettings.MinimumAmountBasedContribution = 222;
            offeringPeriod.ElectionSettings.MaximumAmountBasedContribution = 333;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            // Check that the offering period has been updated
            var receivedOfferingPeriod = EsppApiClient.GetOfferingPeriod(offeringPeriod.Id);
            Assert.That(receivedOfferingPeriod.ElectionSettings.MinimumAmountBasedContribution, Is.EqualTo(offeringPeriod.ElectionSettings.MinimumAmountBasedContribution));
            Assert.That(receivedOfferingPeriod.ElectionSettings.MaximumAmountBasedContribution, Is.EqualTo(offeringPeriod.ElectionSettings.MaximumAmountBasedContribution));
        }

        [Test]
        public void Api_EsppController_CreateAndRemoveEsppEntities()
        {
            // Create Security (SOA)
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create EquityHolder (SOA)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create ESPPPlan (ESPP Plan Admin)
            var plan = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            // Create OfferingPeriod (ESPP Plan Admin)
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);
            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();

            // Create EnrollmentPeriod (ESPP Plan Admin)
            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            // Create Enrollment (ESPP Plan Admin)
            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            // Create Contribution (ESPP Plan Admin)
            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder, purchasePeriod.BeginDate.Value);
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution);
        }

        [Test]
        public void Api_EsppController_CreateAndDeletePurchase()
        {
            // Create Security (SOA)
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create EquityHolder (SOA)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create ESPPPlan (ESPP Plan Admin)
            var plan = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            // Create OfferingPeriod (ESPP Plan Admin)
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);
            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();

            // Create EnrollmentPeriod (ESPP Plan Admin)
            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            // Create Enrollment (ESPP Plan Admin)
            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            // Create Contribution (ESPP Plan Admin)
            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder, purchasePeriod.BeginDate.Value);
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution);

            // Process Purchase (ESPP Plan Admin)
            var purchases = EsppTestTemporaryEntities.CreatePurchase(plan.Id, offeringPeriod.Id, purchasePeriod.Id, DateTime.Today, 5, false);
            Assert.That(purchases, Has.One.Items);
            Assert.That(purchases.Single().EquityholderCode, Is.EqualTo(equityHolder.EquityHolderCode));

            // There should be two transactions: a contribution and a purchase
            var filters = new Dictionary<string, List<string>> { { "equityHolderCode", new List<string> { equityHolder.EquityHolderCode } } };
            var transactions = EsppApiClient.GetTransactionAmounts(filters);
            Assert.That(transactions.Select(t => t.EventTypeDesc), Has.One.EqualTo(ESPPEmployeeTransactionType.EmployeeContribution));
            Assert.That(transactions.Select(t => t.EventTypeDesc), Has.One.EqualTo(ESPPEmployeeTransactionType.Purchase));
        }

        [Test]
        public void Api_EsppController_CreateAndDeleteEligibility()
        {
            // Create Security (SOA)
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create EquityHolder (SOA)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create ESPPPlan (ESPP Plan Admin)
            var plan = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            // Create OfferingPeriod (ESPP Plan Admin)
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.UseCertentForEligibility = true;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            // Create EnrollmentPeriod (ESPP Plan Admin)
            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            // Create Eligibility (ESPP Plan Admin)
            var eligibility = EsppFactory.CreateEligibility(equityHolder, offeringPeriod.Id, enrollmentPeriod.Id, enrollmentPeriod.EnrollmentNumber);
            eligibility.Id = EsppTestTemporaryEntities.CreateEligibility(eligibility);
        }

        [Test]
        public void Api_EsppController_CreateAndDeleteDisposition()
        {
            // Create Security (SOA)
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create EquityHolder (SOA)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create ESPPPlan (ESPP Plan Admin)
            var plan = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            // Create OfferingPeriod (ESPP Plan Admin)
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);
            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();

            // Create EnrollmentPeriod (ESPP Plan Admin)
            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            // Create Enrollment (ESPP Plan Admin)
            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            // Create disposition (ESPP Plan Admin)
            var disposition = EsppFactory.CreateDisposition(equityHolder);
            disposition.Id = EsppTestTemporaryEntities.CreateEsppDisposition(disposition);
        }
    }
}
