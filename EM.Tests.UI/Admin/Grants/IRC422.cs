using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Equityholders.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.GrantsList;
using System.Globalization;
using EM.Utilities.Extensions;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Diablo;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class IRC422 : BaseDiabloTest
    {
        readonly string grantDate = "02/02/2016"; // "08/31/2016"; // Security must have a price for this date
        readonly string planName = TestData.PlanName.OptionPlan;
        readonly string vest = TestData.VestingTemplateName.Cliff;
        readonly string price = "70";

        string grantNumber;
        string grantNumberN => grantNumber + "N";

        EquityHolder EquityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            EquityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            EquityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(EquityHolder);
        }

        [Test]
        [Priority(3)]
        public void DefaultWithIRC422Cliff_TC15881()
        {
            string shares = "101100";

            var basic = NewGrantParticipant.Reload().Select(EquityHolder.EquityHolderCode).Next();
            basic.SelectIsoGrantType()
                .EnterSharesGranted(shares)
                .EnterGrantPrice(price);
            basic.SelectPlan(planName)
                .EnterGrantDate(grantDate)
                .SelectVestingTemplate(TestData.VestingTemplateName.Cliff);
            var confirmPage = basic.Next();

            // Verify that for ISO grants works IRS 422 rule, 
            // that say grantee cannot get ISO grants that vests for more than $100,000 per year
            Assert.That(confirmPage.Grantees[0].ErrorMessage,
                Is.EqualTo("Some or all shares must be converted to NQSOs per IRS rule 422(d)."));
        }

        [Test]
        [Priority(2)]
        public void SplitANewISOGrant_TC24284()
        {
            string shares = "100000";

            var basic = NewGrantParticipant.Reload().Select(EquityHolder.EquityHolderCode).Next();
            var details = basic.SelectIsoGrantType();
            basic.EnterGrantDate(grantDate);
            basic.SelectPlan(planName);
            basic.SelectVestingTemplate(vest);
            details.EnterSharesGranted(shares);
            details.EnterGrantPrice(price);

            var list = basic.Next().Validate().Create();

            var filters = new Dictionary<string, string[]>()
            {
                {Column.ParticipantId, new [] { EquityHolder.EquityHolderCode } },
                {Column.SharesGranted, new [] { shares } },
                {Column.GrantType, new [] { "ISO" } },
            };

            list.Select(filters);
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            var grant = list.OpenFirst(filters);
            grantNumber = grant.GrantNumber;

            GrantDetailsActions.Iso422Adjustment().ProcessAdjustment();
            grant.Load();
            var alert = GrantDetailsActions.Iso422Adjustment().ProcessAdjustment();
            Assert.That(alert.MessageText, Is.EqualTo("This award does not need to be split at this time."));
        }


        [Test]
        [Priority(2)]
        public void IsoGrantIRC422Message_TC26785()
        {
            string shares = "100011";

            var basic = NewGrantParticipant.Reload().Select(EquityHolder.EquityHolderCode).Next();
            var details = basic.SelectIsoGrantType();
            basic.EnterGrantDate(grantDate);
            basic.SelectPlan(planName);
            basic.SelectVestingTemplate(vest);
            details.EnterSharesGranted(shares);
            details.EnterGrantPrice(price);
            var conf = basic.Next();
            var alert = new Alert(Driver).ExpectingWarning().Load();
            Assert.That(conf.Grantees.First().ErrorMessage, Is.EqualTo("Some or all shares must be converted to NQSOs per IRS rule 422(d)."));

            var list = conf.Validate().Create();

            var filters = new Dictionary<string, string[]>()
            {
                {Column.ParticipantId, new [] { EquityHolder.EquityHolderCode } },
                {Column.SharesGranted, new [] { shares } },
                {Column.GrantType, new [] { "ISO" } },
            };

            list.Select(filters);
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            var grant = list.OpenFirst(filters);
            grantNumber = grant.GrantNumber;
            alert = GrantDetailsActions.Iso422Adjustment().ProcessAdjustment();
            Assert.That(alert.MessageText, Is.EqualTo("Shares have been appropriately allocated to conform to IRC Section 422 vesting limits."));

            var filters2 = new Dictionary<string, string[]>()
            {
                {Column.ParticipantId, new [] { EquityHolder.EquityHolderCode } },
                {Column.GrantType, new [] { "ISO", "NQSO" } },
                {Column.GrantNumber, new [] { grantNumber } },
            };

            GrantsList.Load().Grid.FilterReset(filters2);
            var col = GrantsList.Grid.GetColumn(Column.GrantNumber);
            Assert.That(col.Count, Is.EqualTo(2));
            Assert.That(col, Does.Contain(grantNumber));
            Assert.That(col, Does.Contain(grantNumberN));
        }

        [Test]
        [Priority(2)]
        public void IsoSplitInPendingStatus_TC32478()
        {
            var award = AwardFactory.CreateISO(EquityHolder.Id);
            award.SharesGranted = 101101;
            award = ApiClient.CreateAndGetAward(award, false);

            var profile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
            profile.Load();
            var alert = GrantDetailsActions.Iso422Adjustment().ProcessAdjustment();
            Assert.That(alert.MessageText, Is.EqualTo("Shares have been appropriately allocated to conform to IRC Section 422 vesting limits."));
        }

        [Test]
        [Priority(2)]
        public void IsoSplit_TC15817()
        {
            var isoGrantNumber = GetNextName();
            var nqsoGrantNumber = isoGrantNumber + "N";

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a new ISO grant with 100000 shares
            var newGrantPage = NewGrantParticipant.Reload().Select(equityHolder.EquityHolderCode).Next();
            var isoDetailsSection = newGrantPage.SelectIsoGrantType();
            isoDetailsSection.EnterSharesGranted("100000");
            isoDetailsSection.EnterGrantPrice(price);
            newGrantPage.EnterGrantDate(grantDate);
            newGrantPage.SelectPlan(planName);
            newGrantPage.SelectVestingTemplate(vest);
            newGrantPage.GrantPackageCode = TestData.GrantLabel.RankAndFileLabel;
            var confirmNewGrantPage = newGrantPage.Next();

            // A warning about IRC 422(d) non-compliance should appear
            var alert = new Alert(Driver).ExpectingWarning().Load();
            Assert.That(confirmNewGrantPage.Grantees.First().ErrorMessage, Is.EqualTo("Some or all shares must be converted to NQSOs per IRS rule 422(d)."));

            // Confirm grant creation
            confirmNewGrantPage.Validate().Create();

            // Activate the grant
            var filter = new Dictionary<string, string[]>() { { Column.ParticipantId, new[] { equityHolder.EquityHolderCode } } };
            GrantsList.Load();
            GrantsList.Select(filter);
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            // Open the Grant Details page, modify fields, and save
            var grantDetailsPage = GrantsList.OpenFirst(filter);
            grantDetailsPage.EnterGrantNumber(isoGrantNumber);
            grantDetailsPage.AllowEarlyExercise.Select();
            grantDetailsPage.RequireExerciseApproval.Select();
            grantDetailsPage.SelectAmortizeExpenseFrom(ExpenseStartType.VestingStartDate);
            GrantDetailsActions.SaveExpectingWarning();

            // Process adjustment
            alert = GrantDetailsActions.Iso422Adjustment().ProcessAdjustment();
            Assert.That(alert.MessageText, Is.EqualTo("Shares have been appropriately allocated to conform to IRC Section 422 vesting limits."));

            // Open the complementary NQSO grant
            GrantsList.Load();
            GrantsList.FilterByGrantNumber(nqsoGrantNumber);
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            GrantsList.Open(0);

            // "Allow Early Exercise" and "Require Ecercise Approval" must be inherited from the original grant
            Assert.True(grantDetailsPage.AllowEarlyExercise.Selected);
            Assert.True(grantDetailsPage.RequireExerciseApproval.Selected);

            // Grant Package Code must be the same as in the original grant
            Assert.That(grantDetailsPage.GrantPackage, Is.EqualTo(TestData.GrantLabel.RankAndFileLabel));

            // Amortize Expense From must be "Grant Date" (unlike in the original grant)
            Assert.That(grantDetailsPage.AmortizeExpenseFromAsEnum, Is.EqualTo(ExpenseStartType.GrantDate));
        }

        [Test]
        [Priority(1)]
        public void OutOfOrderDeletionAfterIsoSplit_TC31249()
        {
            var isoGrantNumber = GetNextName();
            var nqsoGrantNumber = isoGrantNumber + "N";
            var grantDate = DateTime.Today.AddYears(-1);
            var grantPrice = 50;
            var sharesGranted = 125000;
            var remainingSharesGranted = 100000 / grantPrice;

            // Create a temporary security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(grantDate.AddDays(3), 7, grantPrice);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a new ISO grant with 100000 shares
            var newGrantPage = NewGrantParticipant.Reload().Select(equityHolder.EquityHolderCode).Next();
            var isoDetailsSection = newGrantPage.SelectIsoGrantType();
            isoDetailsSection.EnterSharesGranted(sharesGranted);
            isoDetailsSection.EnterGrantPrice(grantPrice);
            newGrantPage.EnterGrantDate(grantDate);
            newGrantPage.SelectPlan(plan.PlanName);
            newGrantPage.SelectVestingTemplate(vest);
            newGrantPage.GrantPackageCode = TestData.GrantLabel.RankAndFileLabel;
            var confirmNewGrantPage = newGrantPage.Next();

            // A warning about IRC 422(d) non-compliance should appear
            var alert = new Alert(Driver).ExpectingWarning().Load();
            Assert.That(confirmNewGrantPage.Grantees.First().ErrorMessage, Is.EqualTo("Some or all shares must be converted to NQSOs per IRS rule 422(d)."));

            // Confirm grant creation
            confirmNewGrantPage.Validate().Create();

            // Activate the grant
            var filter = new Dictionary<string, string[]>() { { Column.ParticipantId, new[] { equityHolder.EquityHolderCode } } };
            GrantsList.Load();
            GrantsList.Select(filter);
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            // Open the Grant Details page and change Grant Number
            var grantDetailsPage = GrantsList.OpenFirst(filter);
            grantDetailsPage.EnterGrantNumber(isoGrantNumber);
            GrantDetailsActions.SaveExpectingWarning();

            // Process adjustment
            alert = GrantDetailsActions.Iso422Adjustment().ProcessAdjustment();
            Assert.That(alert.MessageText, Is.EqualTo("Shares have been appropriately allocated to conform to IRC Section 422 vesting limits."));

            // Shares Granted should be in the format of <Remaining Shares Granted> / <Original Shares Granted>
            Assert.That(grantDetailsPage.SharesGrantedAndOriginalSharesGrantedAsDecimals, Is.EqualTo(new[] { remainingSharesGranted, sharesGranted }));

            // Open the Grant List page and find the two grants
            GrantsList.Load();
            GrantsList.FilterReset().FilterByParticipantId(equityHolder.EquityHolderCode);

            // It must me impossible to delete the ISO first
            GrantsList.Grid.SelectAllWhereEquals(Column.GrantNumber, isoGrantNumber);
            Assert.False(GrantsListActions.Load().DeleteSelectedEnabled);

            // Delete NQSO, and then ISO
            GrantsList.Grid.DeselectAll();
            GrantsList.Grid.SelectAllWhereEquals(Column.GrantNumber, nqsoGrantNumber);
            GrantsListActions.DeleteSelectedAndConfirm();
            GrantsList.Grid.SelectAllWhereEquals(Column.GrantNumber, isoGrantNumber);
            GrantsListActions.DeleteSelectedAndConfirm();
        }

        [Test]
        [Priority(1)]
        public void ShouldNotConvertToNQSOAfterTermination_TC32852()
        {
            var isoGrantNumber = GetNextName();
            var nqsoGrantNumber = isoGrantNumber + "N";
            var grantDate = new DateTime(2015, 8, 1);
            var grantPrice = 50;
            var sharesGranted = 10000;
            var vestingTemplate = TestData.VestingTemplateName.Cliff;
            var exercise1Date = new DateTime(2018, 1, 2);
            var exercise2Date = new DateTime(2018, 1, 4);
            var relationshipDate = new DateTime(2018, 1, 5);
            var terminationDate = DateTime.Today.AddYears(2);

            // Create a temporary security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(grantDate.AddDays(30), 60, grantPrice);
            security.AddMarketPrices(exercise1Date.AddDays(30), 60, grantPrice);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a new ISO grant with 100000 shares
            var newGrantPage = NewGrantParticipant.Reload().Select(equityHolder.EquityHolderCode).Next();
            var isoDetailsSection = newGrantPage.SelectIsoGrantType();
            isoDetailsSection.EnterSharesGranted(sharesGranted);
            isoDetailsSection.EnterGrantPrice(grantPrice);
            newGrantPage.EnterGrantDate(grantDate);
            newGrantPage.SelectPlan(plan.PlanName);
            newGrantPage.SelectVestingTemplate(vestingTemplate);
            //newGrantPage.GrantPackageCode = AdministrationTestData.RankAndFileLabel;
            var confirmNewGrantPage = newGrantPage.Next();

            // A warning about IRC 422(d) non-compliance should appear
            var alert = new Alert(Driver).ExpectingWarning().Load();
            Assert.That(confirmNewGrantPage.Grantees.First().ErrorMessage,
                Is.EqualTo("Some or all shares must be converted to NQSOs per IRS rule 422(d)."));

            // Confirm grant creation
            confirmNewGrantPage.Validate().Create();

            // Activate the grant
            var filter = new Dictionary<string, string[]>() {
                { Column.ParticipantId, new[] { equityHolder.EquityHolderCode } } };
            GrantsList.Load();
            GrantsList.Select(filter);
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            // Open the Grant Details page and change Grant Number
            var grantDetailsPage = GrantsList.OpenFirst(filter);
            grantDetailsPage.EnterGrantNumber(isoGrantNumber);
            GrantDetailsActions.SaveExpectingWarning();

            // Process adjustment
            alert = GrantDetailsActions.Iso422Adjustment().ProcessAdjustment();
            Assert.That(alert.MessageText,
                Is.EqualTo("Shares have been appropriately allocated to conform to IRC Section 422 vesting limits."));

            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            var iso = NewOptionExercisePage.Items.Single(x => x.GrantNumber == isoGrantNumber && x.AwardType == AwardType.ISO);
            iso.Select();
            NewOptionExercisePage.SaveExercise(exercise1Date, iso.SharesExercisableAsDecimal, ExerciseStatus.Modeled, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);

            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            var nqso = NewOptionExercisePage.Items.Single(x => x.GrantNumber == nqsoGrantNumber && x.AwardType == AwardType.NQSO);
            nqso.Select();
            NewOptionExercisePage.SaveExercise(exercise2Date, nqso.SharesExercisableAsDecimal, ExerciseStatus.Modeled, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);

            var participantDetails = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);

            // change the employee to a non employee
            participantDetails.Load();
            participantDetails.SelectRelationship(EquityHolderRelationship.NonEmployee);
            participantDetails.EnterRelationshipAsOf(relationshipDate);
            ParticipantDetailsActions.SaveExpectingConfirm(); // Get a message that any ISO Grants after the date of the change will be converted. 

            var isoGrantFilter = new Dictionary<string, string[]>() {
                { Column.GrantNumber, new[] { isoGrantNumber } },
                { Column.GrantType, new[] { AwardType.ISO.GetDescription() } }
            };

            GrantsList.Load();
            GrantsList.Grid.FilterReset(isoGrantFilter);
            var row = GrantsList.Grid.GetRow(0);
            Assert.That(row[Column.GrantNumber], Is.EqualTo(isoGrantNumber));
            Assert.That(row[Column.GrantType], Is.EqualTo(AwardType.ISO.GetDescription()));

            // Enter a termination date in the future 
            participantDetails.Load();
            participantDetails.Terminate(terminationDate, TermReason.Voluntary);

            GrantsList.Load();
            GrantsList.Grid.FilterReset(isoGrantFilter);
            row = GrantsList.Grid.GetRow(0);
            Assert.That(row[Column.GrantNumber], Is.EqualTo(isoGrantNumber));
            Assert.That(row[Column.GrantType], Is.EqualTo(AwardType.ISO.GetDescription()));

            // Enter a termination date as of current date
            participantDetails.Load();
            participantDetails.SelectTerminationType(TermReason.Voluntary);
            participantDetails.EnterStatusAsOf(DateTime.Today);
            participantDetails.Actions.Save();

            GrantsList.Load();
            GrantsList.Grid.FilterReset(isoGrantFilter);
            row = GrantsList.Grid.GetRow(0);
            Assert.That(row[Column.GrantNumber], Is.EqualTo(isoGrantNumber));
            Assert.That(row[Column.GrantType], Is.EqualTo(AwardType.ISO.GetDescription()));
        }

        [Category(TestCategory.NonTdaPortal)]
        [TestCase(31254, false)]
        [TestCase(32855, true)]
        [Priority(2)]
        public void ModifyingGrantAfterIsoSplit(int tc, bool acceptanceRequired)
        {
            var isoGrantNumber = GetNextName();
            var nqsoGrantNumber = isoGrantNumber + "N";
            var portalPassword = "Password11";
            var grantActionSetup = acceptanceRequired ? GrantActionSetup.AcceptanceRequired : GrantActionSetup.AcceptanceRequested;
            var grantPackageCode = TestData.GrantPackageCode.Officers;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            foreach (var d in plan.FairMarketValueDefinitions)
            {
                d.PriceDay = PriceDay.TransactionDay;
                d.ExchangeClosedRule = ExchangeClosedRule.NextBusinessDayAfter;
                d.Basis = FMVBasis.Close;
            }
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a new ISO grant with 100000 shares
            var newGrantPage = NewGrantParticipant.Reload().Select(equityHolder.EquityHolderCode).Next();
            var isoDetailsSection = newGrantPage.SelectIsoGrantType();
            isoDetailsSection.EnterSharesGranted("100000");
            isoDetailsSection.EnterGrantPrice(price);
            newGrantPage.EnterGrantDate(grantDate);
            newGrantPage.SelectPlan(planName);
            newGrantPage.SelectVestingTemplate(vest);
            newGrantPage.GrantPackageCode = grantPackageCode;
            newGrantPage.GrantActionSetup = grantActionSetup.GetDescription();
            var confirmNewGrantPage = newGrantPage.Next();
            var alert = new Alert(Driver).ExpectingWarning().Load();
            confirmNewGrantPage.Validate().Create();

            // Activate the grant
            GrantsList.Load();
            GrantsList.FilterReset();
            GrantsList.SelectFirst(Column.ParticipantId, equityHolder.EquityHolderCode);
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            // Open the profile page
            GrantsList.Load();
            GrantsList.FilterReset();
            var grantProfilePage = GrantsList.OpenFirst(Column.ParticipantId, equityHolder.EquityHolderCode);

            // Change Grant Number and save
            grantProfilePage.EnterGrantNumber(isoGrantNumber);
            GrantDetailsActions.SaveExpectingWarning();

            // Process adjustment
            alert = GrantDetailsActions.Iso422Adjustment().ProcessAdjustment();
            Assert.That(alert.MessageText, Is.EqualTo("Shares have been appropriately allocated to conform to IRC Section 422 vesting limits."));

            // Release the ISO grant for the participant to accept
            OnlineGrantCommunications.Load().ReleaseGrantsInPackageForViewing(grantPackageCode, isoGrantNumber);

            // Accept on behalf of the participant
            if (acceptanceRequired)
            {
                var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
                ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();

                var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
                portal.LoginPage.Load();
                portal.Portfolio.Load().Accept(isoGrantNumber, equityHolder.LastName);
                //portal.Portfolio.Load().Accept(nqsoGrantNumber, equityHolder.LastName);
            }

            // Open the original grant and modify fields
            GrantsList.Load();
            GrantsList.FilterReset();
            grantProfilePage = GrantsList.OpenFirst(Column.GrantNumber, isoGrantNumber);
            var newGrantNumber = GetNextName();
            var newExpenseStart = grantProfilePage.AmortizeExpenseFromAsEnum == ExpenseStartType.GrantDate ? ExpenseStartType.VestingStartDate : ExpenseStartType.GrantDate;
            var newAccountingMethod = grantProfilePage.AccountingMethod == "Fixed" ? "Variable" : "Fixed";
            var newPlanName = plan.PlanName;
            var newOptionExpirationDate = grantProfilePage.OptionExpirationDateAsDateTime.AddMonths(2);
            grantProfilePage.EnterGrantNumber(newGrantNumber);
            grantProfilePage.SelectPlan(newPlanName);
            grantProfilePage.EnterOptionExpirationDate(newOptionExpirationDate);
            grantProfilePage.SelectAccountingMethod(newAccountingMethod);
            grantProfilePage.SelectAmortizeExpenseFrom(newExpenseStart);
            grantProfilePage.IsoTaxAsNqso.Select();

            // Save and refresh
            GrantDetailsActions.Save();
            Driver.Navigate().Refresh();
            grantProfilePage.Load();

            // Check that the fields are saved
            Assert.That(grantProfilePage.GrantNumber, Is.EqualTo(newGrantNumber));
            Assert.That(grantProfilePage.Plan, Is.EqualTo(newPlanName));
            Assert.That(grantProfilePage.OptionExpirationDateAsDateTime, Is.EqualTo(newOptionExpirationDate));
            Assert.That(grantProfilePage.AccountingMethod, Is.EqualTo(newAccountingMethod));
            Assert.That(grantProfilePage.AmortizeExpenseFromAsEnum, Is.EqualTo(newExpenseStart));
            Assert.True(grantProfilePage.IsoTaxAsNqso.Selected);

            // Open the complementary NQSO grant, modify fields, and save
            GrantsList.Load();
            GrantsList.FilterReset();
            grantProfilePage = GrantsList.OpenFirst(Column.GrantNumber, nqsoGrantNumber);
            newGrantNumber = GetNextName();
            newExpenseStart = grantProfilePage.AmortizeExpenseFromAsEnum == ExpenseStartType.GrantDate ? ExpenseStartType.VestingStartDate : ExpenseStartType.GrantDate;
            newAccountingMethod = grantProfilePage.AccountingMethod == "Fixed" ? "Variable" : "Fixed";
            newPlanName = TestData.PlanName.AwardPlan;
            newOptionExpirationDate = grantProfilePage.OptionExpirationDateAsDateTime.AddMonths(2);
            grantProfilePage.EnterGrantNumber(newGrantNumber);
            grantProfilePage.SelectPlan(newPlanName);
            grantProfilePage.EnterOptionExpirationDate(newOptionExpirationDate);
            grantProfilePage.SelectAccountingMethod(newAccountingMethod);
            grantProfilePage.SelectAmortizeExpenseFrom(newExpenseStart);
            grantProfilePage.SaveAndRefresh();

            // Check that the fields are saved
            Assert.That(grantProfilePage.GrantNumber, Is.EqualTo(newGrantNumber));
            Assert.That(grantProfilePage.Plan, Is.EqualTo(newPlanName));
            Assert.That(grantProfilePage.OptionExpirationDateAsDateTime, Is.EqualTo(newOptionExpirationDate));
            Assert.That(grantProfilePage.AccountingMethod, Is.EqualTo(newAccountingMethod));
            Assert.That(grantProfilePage.AmortizeExpenseFromAsEnum, Is.EqualTo(newExpenseStart));
        }

        [Test]
        [Priority(1)]
        public void ModifyingIsoWithZeroSharesAfterSplit_TC31072()
        {
            var grantDate1 = new DateTime(2016, 2, 1);
            var grantDate2 = new DateTime(2016, 3, 1);
            var marketPrice = 50;
            var sharesGranted1 = 100000;
            var sharesGranted2 = 112255;

            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(grantDate1.AddDays(60), 90, marketPrice);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a non-compliant ISO grant
            var newGrantPage = NewGrantParticipant.Reload().Select(equityHolder.EquityHolderCode).Next();
            var isoDetailsSection = newGrantPage.SelectIsoGrantType();
            isoDetailsSection.EnterSharesGranted(sharesGranted1);
            isoDetailsSection.EnterGrantPrice(marketPrice);
            newGrantPage.EnterGrantDate(grantDate1);
            newGrantPage.SelectPlan(plan.PlanName);
            newGrantPage.SelectVestingTemplate(TestData.VestingTemplateName.OneYear);
            newGrantPage.Next().Validate().Create();

            // Complete an IRC 422 adjustment
            GrantsList.FilterReset();
            GrantsList.OpenByParticipantId(equityHolder.EquityHolderCode);
            GrantDetailsActions.Iso422Adjustment().ProcessAdjustment();

            // Create another non-compliant ISO grant
            newGrantPage = NewGrantParticipant.Reload().Select(equityHolder.EquityHolderCode).Next();
            isoDetailsSection = newGrantPage.SelectIsoGrantType();
            isoDetailsSection.EnterSharesGranted(sharesGranted2);
            isoDetailsSection.EnterGrantPrice(marketPrice);
            newGrantPage.EnterGrantDate(grantDate1);
            newGrantPage.SelectPlan(plan.PlanName);
            newGrantPage.SelectVestingTemplate(TestData.VestingTemplateName.OneYear);
            newGrantPage.Next().Validate().Create();

            // Complete an IRC 422 adjustment
            GrantsList.Grid.FilterReset(Column.ParticipantId, equityHolder.EquityHolderCode);
            GrantsList.Grid.FilterBy(Column.SharesGranted, sharesGranted2.ToString());
            var grantDetailsPage = GrantsList.Open(0);
            GrantDetailsActions.Iso422Adjustment().ProcessAdjustment();

            // The new number of shares shoul be "0 / 112,255"
            Assert.That(grantDetailsPage.SharesGrantedAndOriginalSharesGrantedAsDecimals, Is.EqualTo(new[] { 0, sharesGranted2 }));

            // Grant should save without error
            var newGrantNumber = GetNextName();
            grantDetailsPage.EnterGrantNumber(newGrantNumber);
            GrantDetailsActions.Save();
            Assert.That(grantDetailsPage.GrantNumber, Is.EqualTo(newGrantNumber));
        }

        [Test]
        public void DeletingGrantForParticipantWithIRC422NonCompliance()
        {
            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an IRC 422 non-compliant ISO grant vesting in 2016
            var newGrantDetailsPage = NewGrantParticipant.Reload()
                .Select(equityHolder.EquityHolderCode)
                .Next()
                .EnterGrantDate(new DateTime(2016, 5, 5))
                .SelectPlan(TestData.PlanName.OptionPlan);
            newGrantDetailsPage.SelectIsoGrantType().EnterGrantPrice(50);
            newGrantDetailsPage.EnterSharesGranted(100000);
            newGrantDetailsPage.SelectVestingTemplate(TestData.VestingTemplateName.OneMonth);
            newGrantDetailsPage.Next().Validate().Create();

            // Create an NQSO grant vesting in 2018
            newGrantDetailsPage = NewGrantParticipant.Load()
                .Select(equityHolder.EquityHolderCode)
                .Next()
                .EnterGrantDate(new DateTime(2018, 5, 5))
                .SelectPlan(TestData.PlanName.OptionPlan);
            newGrantDetailsPage.SelectNqsoGrantType().EnterGrantPrice(50);
            newGrantDetailsPage.EnterSharesGranted(50);
            newGrantDetailsPage.SelectVestingTemplate(TestData.VestingTemplateName.OneMonth);
            newGrantDetailsPage.Next().Create();

            // Try to delete the NQSO grant
            GrantsList.Load();
            GrantsList.Grid.FilterReset(Column.ParticipantId, equityHolder.EquityHolderCode);
            var selected = GrantsList.Grid.SelectAllWhereEquals(Column.GrantType, AwardType.NQSO.GetDescription());
            Assert.That(selected, Is.EqualTo(1));
            GrantsListActions.DeleteSelected().Ok();

            // The alert must be a successful one
            Driver.WaitForDiabloSpinner();
            Alert.WaitSpinning(Driver);
            var alert = new Alert(Driver).Load();
            Assume.That(alert.MessageText, Does.Not.Contain("Error while saving"), "Bug 36904: Unable to delete a grant that belongs to a participant with unrelated IRC 422 non-compliant ISO");
            Assert.That(alert.IsSuccess);
        }

        [Test]
        public void IsoPriceBelowMarketPrice()
        {
            var grantDate = DateTime.Today.AddYears(-2);
            var grantPrice = 75;
            var marketPrice = 76;

            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(grantDate.AddDays(60), 90, marketPrice);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an ISO grant
            var newGrantPage = NewGrantParticipant.Reload().Select(equityHolder.EquityHolderCode).Next();
            var isoDetailsSection = newGrantPage.SelectIsoGrantType();
            isoDetailsSection.EnterSharesGranted(10);
            isoDetailsSection.EnterGrantPrice(grantPrice);
            newGrantPage.EnterGrantDate(grantDate);
            newGrantPage.SelectPlan(plan.PlanName);
            newGrantPage.SelectVestingTemplate(TestData.VestingTemplateName.OneYear);

            var confirmationPage = newGrantPage.Next();
            Assert.That(confirmationPage.Grantees.Single().ErrorMessage, Is.EqualTo("Grant price cannot be less than Fair Market Value per IRS rule 422(b)."));
            confirmationPage.Validate().Create();
        }

        [Test]
        public void IsoPriceEqualToMarketPrice()
        {
            var grantDate = DateTime.Today.AddYears(-2);
            var marketPrice = 51;

            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(grantDate.AddDays(60), 90, marketPrice);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an ISO grant            
            var newGrantPage = NewGrantParticipant.Reload().Select(equityHolder.EquityHolderCode).Next();
            var isoDetailsSection = newGrantPage.SelectIsoGrantType();
            isoDetailsSection.EnterSharesGranted(10);
            isoDetailsSection.EnterGrantPrice(marketPrice);
            newGrantPage.EnterGrantDate(grantDate);
            newGrantPage.SelectPlan(plan.PlanName);
            newGrantPage.SelectVestingTemplate(TestData.VestingTemplateName.OneYear);
            newGrantPage.Next().Create();
        }

        [Test]
        public void IsoPriceTenPercentShareholderRule()
        {
            var grantDate = DateTime.Today.AddYears(-2);
            var marketPrice = 200;
            var minimumGrantPrice = marketPrice * 1.1m;

            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(grantDate.AddDays(60), 90, marketPrice);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a 10% shareholder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.EquityHolderCompanyInfo.OwnershipPercent = 11;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an ISO grant
            var newGrantPage = NewGrantParticipant.Reload().Select(equityHolder.EquityHolderCode).Next();
            var isoDetailsSection = newGrantPage.SelectIsoGrantType();
            isoDetailsSection.EnterSharesGranted(10);
            isoDetailsSection.EnterGrantPrice(minimumGrantPrice - 1);
            newGrantPage.EnterGrantDate(grantDate);
            newGrantPage.SelectPlan(plan.PlanName);
            newGrantPage.SelectVestingTemplate(TestData.VestingTemplateName.OneYear);

            var confirmationPage = newGrantPage.Next();
            Assert.That(confirmationPage.Grantees.Single().ErrorMessage, Is.EqualTo("ISO grant price has been adjusted for 10% owner."));
            confirmationPage./*Validate().*/Create();
        }

        [Test]
        [Priority(2)]
        public void IsoValidationWithMultipleParticipants_TC44726()
        {
            var grantDate = DateTime.Today.AddYears(-1);
            var grantPrice = 75;
            var equityHolderCodePrefix = GetNextName();

            // Create a temporary security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(grantDate.AddDays(3), 7, grantPrice);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            // Create four temporary participants
            var equityHolders = new EquityHolder[4];
            for (var equityHolderIndex = 0; equityHolderIndex < 4; ++equityHolderIndex)
            {
                equityHolders[equityHolderIndex] = EquityHolderFactory.CreateEquityHolder(CompanyId, equityHolderCodePrefix + equityHolderIndex);
                equityHolders[equityHolderIndex].Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolders[equityHolderIndex]);
            }

            // Try to grant 100000 shares to each participant
            var newGrantPage = NewGrantParticipant.Reload().SelectMultipleBySubstring(equityHolderCodePrefix).Next();
            newGrantPage.SelectIsoGrantType();
            newGrantPage.SelectPlan(plan.PlanName).EnterGrantDate(grantDate).SelectVestingTemplate(TestData.VestingTemplateName.Cliff);
            newGrantPage.FillGrantDetails(AwardType.ISO, 100000, grantPrice);
            var confirmNewGrantPage = newGrantPage.Next();

            // Warnings about IRC 422(d) non-compliance should appear
            Assert.That(confirmNewGrantPage.Grantees.Select(x => x.ErrorMessage),
                Has.Exactly(4).Items.And.All.EqualTo("Some or all shares must be converted to NQSOs per IRS rule 422(d)."));

            // Go back and change the number of shares to a compliant one
            newGrantPage = confirmNewGrantPage.Back();
            newGrantPage.EnterSharesGranted(1000);
            confirmNewGrantPage = newGrantPage.Next();

            // There shouldn't be any warnings now
            Assert.That(confirmNewGrantPage.Grantees.Select(x => x.ErrorMessage),
                Has.Exactly(4).Items.And.All.Empty);

            // Go back and change the price to one below the market price
            newGrantPage = confirmNewGrantPage.Back();
            newGrantPage.EnterGrantPrice(grantPrice - 1);
            confirmNewGrantPage = newGrantPage.Next();

            // Warnings about non-compliant price should appear
            Assert.That(confirmNewGrantPage.Grantees.Select(x => x.ErrorMessage),
                Has.Exactly(4).Items.And.All.EqualTo("Grant price cannot be less than Fair Market Value per IRS rule 422(b)."));

            // Go back and change the number of shares back to 100000
            newGrantPage = confirmNewGrantPage.Back();
            newGrantPage.EnterSharesGranted(100000);
            confirmNewGrantPage = newGrantPage.Next();

            // Both warnings about the price and warnings the number of shares should appear
            Assert.That(confirmNewGrantPage.Grantees.Select(x => x.ErrorMessage),
                Has.Exactly(4).Items.And.All.EqualTo("Some or all shares must be converted to NQSOs per IRS rule 422(d).  Grant price cannot be less than Fair Market Value per IRS rule 422(b)."));
        }
    }
}
