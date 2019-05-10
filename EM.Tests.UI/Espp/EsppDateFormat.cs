using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Securities;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppDateFormat : BaseDiabloTempCompanyTest
    {
        private Security security;
        private ESPPPlan esppPlan;
        private ESPPOfferingPeriod offeringPeriod;
        private ESPPEnrollmentPeriod enrollmentPeriod;
        private ESPPEnrollment enrollment;

        private OfferingPeriodsDetailsProfile offeringPeriodsDetailsProfile;

        public EsppDateFormat()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = FixtureEntityBin.Security.BusinessObject;

            esppPlan = EsppFactory.CreateEsppPlan(security.Id);
            esppPlan.Id = EsppFixtureTemporaryEntities.CreateEsppPlan(esppPlan);

            offeringPeriod = EsppFactory.CreateOfferingPeriod(esppPlan);
            offeringPeriod.Id = EsppFixtureTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppFixtureTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject);
            enrollment.Id = EsppFixtureTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            offeringPeriodsDetailsProfile = new OfferingPeriodsDetailsProfile(Driver, offeringPeriod.Id, SecuredPage);
        }

        [Priority(2)]
        [TestCase(DateFormatEnum.Ddmmyyyy)]
        [TestCase(DateFormatEnum.Mmddyyyy)]
        public void EsppDateFormatSetting_TC33670(DateFormatEnum dateFormat)
        {
            // Change company date format
            var company = ApiClient.GetCompany(CompanyId);
            company.DateFormat = dateFormat;
            ApiClient.UpdateCompany(company).CheckSuccess();

            // Run UI test
            LoginPage.Load();
            offeringPeriodsDetailsProfile.Load();

            Assert.That(offeringPeriodsDetailsProfile.BeginDateFormat, Is.EqualTo(dateFormat));
            Assert.That(offeringPeriodsDetailsProfile.EndDateFormat, Is.EqualTo(dateFormat));
            Assert.That(DiabloHelper.ParseDate(offeringPeriodsDetailsProfile.BeginDate, dateFormat), Is.EqualTo(offeringPeriod.BeginDate).Within(TimeSpan.FromDays(1)));
            Assert.That(DiabloHelper.ParseDate(offeringPeriodsDetailsProfile.EndDate, dateFormat), Is.EqualTo(offeringPeriod.EndDate).Within(TimeSpan.FromDays(1)));

            var enrollmentPeriods = OfferingPeriodDetailsTabBar.OpenEnrollmentPeriod();
            var openDate = enrollmentPeriods.Grid.GetColumn(OfferingPeriodsDetailsEnrollmentPeriods.Column.OpenDate).Single();
            var closeDate = enrollmentPeriods.Grid.GetColumn(OfferingPeriodsDetailsEnrollmentPeriods.Column.CloseDate).Single();
            Assert.That(DiabloHelper.ParseDate(openDate, dateFormat), Is.EqualTo(enrollmentPeriod.BeginDate).Within(TimeSpan.FromDays(1)));
            Assert.That(DiabloHelper.ParseDate(closeDate, dateFormat), Is.EqualTo(enrollmentPeriod.EndDate).Within(TimeSpan.FromDays(1)));

            var enrollmentPage = OfferingPeriodDetailsTabBar.OpenEnrollment();
            var EnrollmentDate = enrollmentPeriods.Grid.GetColumn(OfferingPeriodsDetailsEnrollment.Column.EnrollmentDate).Single();
            var EnrollmentElectionDate = enrollmentPeriods.Grid.GetColumn(OfferingPeriodsDetailsEnrollment.Column.EnrollmentElectionDate).Single();
            var LastElectionDate = enrollmentPeriods.Grid.GetColumn(OfferingPeriodsDetailsEnrollment.Column.LastElectionDate).Single();
            Assert.That(DiabloHelper.ParseDate(EnrollmentDate, dateFormat), Is.EqualTo(enrollment.AsOfDate));
            Assert.That(DiabloHelper.ParseDate(EnrollmentElectionDate, dateFormat), Is.EqualTo(enrollment.EnrollmentElectionDate));
            Assert.That(DiabloHelper.ParseDate(LastElectionDate, dateFormat), Is.EqualTo(enrollment.EnrollmentElectionDate));

            var modal = enrollmentPage.Actions.NewEnrollment();
            Assert.That(modal.EnrollmentDateFormat, Is.EqualTo(dateFormat));
            Assert.That(modal.ElectionDateFormat, Is.EqualTo(dateFormat));

            Assert.That(SecuredPage.CompanyDateFormatAsEnum, Is.EqualTo(dateFormat));
        }
    }
}
