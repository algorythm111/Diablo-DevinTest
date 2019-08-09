using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.Tests.Core.Factory;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.Baml.WcfTests
{
    public class AwardConfirmationTests : BaseBamlWcfTest
    {
        private const string OfferingPeriodNumber = "1002201904";
        private ESPPOfferingPeriod offeringPeriod;
        private ESPPEnrollmentPeriod enrollmentPeriod;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var offeringPeriodId = EsppApiClient.FindOfferingPeriodByNumber(OfferingPeriodNumber);
            if (offeringPeriodId == null)
                throw new InvalidOperationException($"Offering Period not found: {OfferingPeriodNumber}");

            offeringPeriod = EsppApiClient.GetOfferingPeriod(offeringPeriodId.Value);
            enrollmentPeriod = EsppApiClient.GetEnrollmentPeriodsByOfferingPeriod(offeringPeriod.Id).Single();
        }

        [Test]
        public void AwardConfirmationWithAmountBasedContributionsDisallowed()
        {
            offeringPeriod.ElectionSettings.AllowPercentBasedContributions = true;
            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = false;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(OfferingPeriodNumber), ClientCompanyId, "Money", 100, false, equityHolder.EquityHolderCode);

            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.EqualTo(1047), response.ErrorDescription);
            Assert.That(response.ErrorDescription, Is.EqualTo("Amount contributions prohibited."));
        }

        [Test]
        public void AwardConfirmationWithOnlyPercentBasedContributionsAllowed()
        {
            offeringPeriod.ElectionSettings.AllowPercentBasedContributions = true;
            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = false;
            offeringPeriod.ElectionSettings.MinimumPercentBasedContribution = 1;
            offeringPeriod.ElectionSettings.MaximumPercentBasedContribution = 20;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(OfferingPeriodNumber), ClientCompanyId, "Percentage", 10, false, equityHolder.EquityHolderCode);

            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.Zero, response.ErrorDescription);
        }

        [Test]
        public void AwardConfirmationWithPercentageBelowMinimum()
        {
            offeringPeriod.ElectionSettings.AllowPercentBasedContributions = true;
            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = false;
            offeringPeriod.ElectionSettings.MinimumPercentBasedContribution = 1;
            offeringPeriod.ElectionSettings.MaximumPercentBasedContribution = 20;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(OfferingPeriodNumber), ClientCompanyId, "Percentage", 0, false, equityHolder.EquityHolderCode);

            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.EqualTo(1062), response.ErrorDescription);
            Assert.That(response.ErrorDescription, Does.StartWith("Percent contribution is below the minimum "));
        }

        [Test]
        public void AwardConfirmationWithPercentageAboveMaximum()
        {
            offeringPeriod.ElectionSettings.AllowPercentBasedContributions = true;
            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = false;
            offeringPeriod.ElectionSettings.MinimumPercentBasedContribution = 1;
            offeringPeriod.ElectionSettings.MaximumPercentBasedContribution = 20;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(OfferingPeriodNumber), ClientCompanyId, "Percentage", 25, false, equityHolder.EquityHolderCode);

            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.EqualTo(1061), response.ErrorDescription);
            Assert.That(response.ErrorDescription, Does.StartWith("Percent contribution is above the maximum "));
        }

        [Test]
        public void AwardConfirmationWithPercentBasedContributionsDisallowed()
        {
            offeringPeriod.ElectionSettings.AllowPercentBasedContributions = false;
            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = true;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(OfferingPeriodNumber), ClientCompanyId, "Percentage", 10, false, equityHolder.EquityHolderCode);

            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.EqualTo(1063), response.ErrorDescription);
            Assert.That(response.ErrorDescription, Is.EqualTo("Percent contributions are prohibited."));
        }

        [Test]
        public void AwardConfirmationWithOnlyAmountBasedContributionsAllowed()
        {
            offeringPeriod.ElectionSettings.AllowPercentBasedContributions = false;
            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = true;
            offeringPeriod.ElectionSettings.MinimumAmountBasedContribution = 10;
            offeringPeriod.ElectionSettings.MaximumAmountBasedContribution = 500;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(OfferingPeriodNumber), ClientCompanyId, "Money", 100, false, equityHolder.EquityHolderCode);

            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.Zero, response.ErrorDescription);
        }

        [Test]
        public void AwardConfirmationWithAmountBelowMinimum()
        {
            offeringPeriod.ElectionSettings.AllowPercentBasedContributions = false;
            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = true;
            offeringPeriod.ElectionSettings.MinimumAmountBasedContribution = 10;
            offeringPeriod.ElectionSettings.MaximumAmountBasedContribution = 500;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(OfferingPeriodNumber), ClientCompanyId, "Money", 5, false, equityHolder.EquityHolderCode);

            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.EqualTo(1046), response.ErrorDescription);
            Assert.That(response.ErrorDescription, Does.StartWith("Amount contribution is below the minimum "));
        }

        [Test]
        public void AwardConfirmationWithAmountAboveMaximum()
        {
            offeringPeriod.ElectionSettings.AllowPercentBasedContributions = false;
            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = true;
            offeringPeriod.ElectionSettings.MinimumAmountBasedContribution = 10;
            offeringPeriod.ElectionSettings.MaximumAmountBasedContribution = 500;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(OfferingPeriodNumber), ClientCompanyId, "Money", 700, false, equityHolder.EquityHolderCode);

            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.EqualTo(1045), response.ErrorDescription);
            Assert.That(response.ErrorDescription, Does.StartWith("Amount contribution is above the maximum "));
        }

        [Test]
        public void AwardConfirmationAmountBasedContributionWithBothTypesAllowed()
        {
            offeringPeriod.ElectionSettings.AllowPercentBasedContributions = true;
            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = true;
            offeringPeriod.ElectionSettings.MinimumPercentBasedContribution = 1;
            offeringPeriod.ElectionSettings.MaximumPercentBasedContribution = 20;
            offeringPeriod.ElectionSettings.MinimumAmountBasedContribution = 10;
            offeringPeriod.ElectionSettings.MaximumAmountBasedContribution = 500;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(OfferingPeriodNumber), ClientCompanyId, "Money", 100, false, equityHolder.EquityHolderCode);

            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.Zero, response.ErrorDescription);
        }

        [Test]
        public void AwardConfirmationPercentBasedContributionWithBothTypesAllowed()
        {
            offeringPeriod.ElectionSettings.AllowPercentBasedContributions = true;
            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = true;
            offeringPeriod.ElectionSettings.MinimumPercentBasedContribution = 1;
            offeringPeriod.ElectionSettings.MaximumPercentBasedContribution = 20;
            offeringPeriod.ElectionSettings.MinimumAmountBasedContribution = 10;
            offeringPeriod.ElectionSettings.MaximumAmountBasedContribution = 500;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(OfferingPeriodNumber), ClientCompanyId, "Percentage", 10, false, equityHolder.EquityHolderCode);

            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.Zero, response.ErrorDescription);
        }

        [Test]
        public void AwardConfirmationDuringEnrollmentPeriod()
        {
            const int percentage1 = 5;
            const int percentage2 = 10;
            const int percentage3 = 15;

            offeringPeriod.ElectionSettings.AllowPercentBasedContributions = true;
            offeringPeriod.ElectionSettings.MinimumPercentBasedContribution = 1;
            offeringPeriod.ElectionSettings.MaximumPercentBasedContribution = 20;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.PayrollElections.Single().ElectionAmount = percentage1;
            enrollment.PayrollElections.Single().ElectionContributionMethod = ElectionContributionMethod.Percentage;
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(OfferingPeriodNumber), ClientCompanyId, "Percentage", percentage2, false, equityHolder.EquityHolderCode);
            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.Zero, response.ErrorDescription);

            enrollment = EsppApiClient.GetEnrollment(offeringPeriod.Id, enrollment.Id);
            Assert.That(enrollment.PayrollElections, Has.One.Items);
            Assert.That(enrollment.PayrollElections.Single().ElectionAmount, Is.EqualTo(percentage2));

            var electionHistory = EsppApiClient.GetOfferingPeriodEnrollmentHistory(offeringPeriod.Id, enrollment.Id);
            Assert.That(electionHistory, Has.Exactly(2).Items);

            response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(OfferingPeriodNumber), ClientCompanyId, "Percentage", percentage3, false, equityHolder.EquityHolderCode);
            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.Zero, response.ErrorDescription);

            enrollment = EsppApiClient.GetEnrollment(offeringPeriod.Id, enrollment.Id);
            Assert.That(enrollment.PayrollElections, Has.One.Items);
            Assert.That(enrollment.PayrollElections.Single().ElectionAmount, Is.EqualTo(percentage3));

            electionHistory = EsppApiClient.GetOfferingPeriodEnrollmentHistory(offeringPeriod.Id, enrollment.Id);
            Assert.That(electionHistory, Has.Exactly(3).Items);
        }

        [Test]
        public void AwardConfirmationMidCycle()
        {
            const string NumberOfActiveOfferingPeriodWithClosedEnrollmentPeriod = "1008201905";

            const int amount1 = 200;
            const int amount2 = 300;

            var offeringPeriodId = EsppApiClient.FindOfferingPeriodByNumber(NumberOfActiveOfferingPeriodWithClosedEnrollmentPeriod);
            if (offeringPeriodId == null)
                throw new InvalidOperationException($"Offering Period not found: {NumberOfActiveOfferingPeriodWithClosedEnrollmentPeriod}");

            var offeringPeriod = EsppApiClient.GetOfferingPeriod(offeringPeriodId.Value);
            var enrollmentPeriod = EsppApiClient.GetEnrollmentPeriodsByOfferingPeriod(offeringPeriod.Id).Single();

            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = true;
            offeringPeriod.ElectionSettings.MinimumAmountBasedContribution = 10;
            offeringPeriod.ElectionSettings.MaximumAmountBasedContribution = 500;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.PayrollElections.Single().ElectionAmount = amount1;
            enrollment.PayrollElections.Single().ElectionContributionMethod = ElectionContributionMethod.Dollar;
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(NumberOfActiveOfferingPeriodWithClosedEnrollmentPeriod), ClientCompanyId, "Money", amount2, false, equityHolder.EquityHolderCode);
            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.Zero, response.ErrorDescription);

            enrollment = EsppApiClient.GetEnrollment(offeringPeriod.Id, enrollment.Id);
            Assert.That(enrollment.PayrollElections, Has.Exactly(2).Items);
            Assert.That(enrollment.PayrollElections.First().ElectionAmount, Is.EqualTo(amount1));
            Assert.That(enrollment.PayrollElections.Last().ElectionAmount, Is.EqualTo(amount2));

            var electionHistory = EsppApiClient.GetOfferingPeriodEnrollmentHistory(offeringPeriod.Id, enrollment.Id);
            Assert.That(electionHistory, Has.Exactly(2).Items);
        }

        [Test]
        public void AwardConfirmationAfterPurchasePeriod()
        {
            const string NumberOfActiveOfferingPeriodWithClosedEnrollmentPeriod = "1009201810";

            const int amount1 = 200;
            const int amount2 = 300;

            var offeringPeriodId = EsppApiClient.FindOfferingPeriodByNumber(NumberOfActiveOfferingPeriodWithClosedEnrollmentPeriod);
            if (offeringPeriodId == null)
                throw new InvalidOperationException($"Offering Period not found: {NumberOfActiveOfferingPeriodWithClosedEnrollmentPeriod}");

            var offeringPeriod = EsppApiClient.GetOfferingPeriod(offeringPeriodId.Value);
            var enrollmentPeriod = EsppApiClient.GetEnrollmentPeriodsByOfferingPeriod(offeringPeriod.Id).Single();

            offeringPeriod.ElectionSettings.AllowAmountBasedContributions = true;
            offeringPeriod.ElectionSettings.MinimumAmountBasedContribution = 10;
            offeringPeriod.ElectionSettings.MaximumAmountBasedContribution = 500;
            EsppApiClient.UpdateOfferingPeriod(offeringPeriod);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.PayrollElections.Single().ElectionAmount = amount1;
            enrollment.PayrollElections.Single().ElectionContributionMethod = ElectionContributionMethod.Dollar;
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var response = BamlWcfHelper.AwardConfirmation(
                bamlClient, NumericPortion(NumberOfActiveOfferingPeriodWithClosedEnrollmentPeriod), ClientCompanyId, "Money", amount2, false, equityHolder.EquityHolderCode);
            Assert.That(response.SystemError, Is.False);
            Assert.That(response.ErrorCode, Is.EqualTo(1041), response.ErrorDescription);
            Assert.That(response.ErrorDescription, Is.EqualTo("Award has ended."));

            enrollment = EsppApiClient.GetEnrollment(offeringPeriod.Id, enrollment.Id);
            Assert.That(enrollment.PayrollElections, Has.One.Items);
            Assert.That(enrollment.PayrollElections.Single().ElectionAmount, Is.EqualTo(amount1));

            var electionHistory = EsppApiClient.GetOfferingPeriodEnrollmentHistory(offeringPeriod.Id, enrollment.Id);
            Assert.That(electionHistory, Has.Exactly(1).Items);
        }
    }
}
