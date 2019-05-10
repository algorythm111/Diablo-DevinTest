using EM.BusinessLogic.ESPP;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EncryptedFields : BaseWebDriverTest
    {
        public EncryptedFields() : base(EnvironmentManager.Instance.CompanyId)
        {
        }

        [Test]
        public void LoginTest()
        {
            string userName = EnvironmentManager.Instance.TestingEnvironment.Users[TestingEnvironmentUserId.MultipleRolesRW].Name;
            string password = EnvironmentManager.Instance.TestingEnvironment.Users[TestingEnvironmentUserId.MultipleRolesRW].Password;
            WebApiClient.Login(userName, password, (int)LoginRole.ESPPPlanAdmin, CompanyId);
        }

        [Test]
        public void ChangePassword()
        {
            var portalPassword = "ZZZ000" + StaticRandom.GetString();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();

            var users = Db.Database.Database.SqlQuery<int>("SELECT USERID FROM BS__EMS_USER_PASSWORDS WHERE USERID = :USERID AND PASSWORD = CRYPT(:NEWPASSWORD)", account.Id, portalPassword);
            Assert.That(users, Is.Not.Empty);
        }

        [Test]
        public void EquityHolderTaxId()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.TaxID = StaticRandom.GetInt(100000000, 1000000000).ToString();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var receivedEquityHolder = ApiClient.GetEquityHolder(equityHolder.Id);
            Assert.That(receivedEquityHolder.TaxID, Is.EqualTo(equityHolder.TaxID));
        }

        [Test]
        public void EligibilityTaxId()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod);
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var eligibility = EsppFactory.CreateEligibility(equityHolder, offeringPeriod.Id, enrollmentPeriod.Id, enrollmentPeriod.EnrollmentNumber);
            eligibility.TaxId = StaticRandom.GetInt(100000000, 1000000000).ToString();
            eligibility.Id = EsppTestTemporaryEntities.CreateEligibility(eligibility);

            var receivedEligibility = EsppApiClient.GetEsppEligibility(eligibility.Id);
            Assert.That(receivedEligibility.TaxId, Is.EqualTo(eligibility.TaxId));
        }
    }
}
