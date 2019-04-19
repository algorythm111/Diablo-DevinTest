using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Communication.OGC;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;

namespace EM.Tests.UI.Admin.Transactions
{
    public class SecurityIssuance : BaseDiabloTest
    {
        private Security Security;
        private EquityHolder EquityHolder;
        private SecurityTransaction SecurityTransaction;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddYears(-3), DateTime.Today.AddYears(3));
            var securityId = FixtureTemporaryEntities.CreateSecurity(security);
            Security = ApiClient.GetSecurity(securityId);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderId = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
            EquityHolder = ApiClient.GetEquityHolder(equityHolderId);

            var securityTransaction = TransactionFactory.CreateSecurityTransaction(EquityHolder, Security);
            var securityTransactionId = FixtureTemporaryEntities.CreateSecurityTransactions(securityTransaction);
            SecurityTransaction = ApiClient.GetSecurityTransaction(securityTransactionId);
        }

        [Test]
        // Bug 32288:UX - Table filters not working on the Select Security Owner page with too many participants
        public void CreateEditSecurityCertificate_TC30849()
        {
            var sharePrice = 1m;
            var sharesIssued = 100;
            var newSharePrice = 1.5m;
            var newCertificateNumber = StaticRandom.GetIntAsString(100000, 100000000);
            var code = EquityHolder.EquityHolderCode;

            var page = NewSecurityTransactionOwner.Reload();
            page.Grid.FilterReset(NewSecurityTransactionOwner.Column.ParticipantId, new[] { code });
            var selected = page.Grid.SelectAllWhereEquals(NewSecurityTransactionOwner.Column.ParticipantId, code);
            Assume.That(selected, Is.EqualTo(1), "Bug 32288: UX - Table filters not working on the Select Security Owner page with too many participants");

            var details = NewSecurityTransactionTabBar.CompleteDetails();
            details.SelectSecurityIssued(TestData.SecurityName.OptionShares);
            details.EnterIssueDate(DateTime.Today);
            details.EnterSharePrice(sharePrice);
            details.EnterSharesIssued(sharesIssued);
            var certificateNumber = details.CertificateNumber;

            var alert = NewSecurityTransactionActions.TrySave();
            if (alert.IsError && alert.MessageText == "Certificate numbers must be unique")
            {
                Assert.Inconclusive("Bug 33797: UX - Unable to create two security issuances in parallel");
            }
            Assert.That(alert.IsSuccess);

            var transaction = SecurityTransactionsList.Load().FilterByAndOpen(SecurityTransactionsList.Column.CertificateNumber, certificateNumber);
            Assert.That(transaction.CertificateNumber, Is.EqualTo(certificateNumber));

            transaction.EnterCertificateNumber(newCertificateNumber);
            transaction.EnterSharePrice(newSharePrice);

            var list = SecurityTransactionDetailsActions.SaveAndExit();
            transaction = list.FilterByAndOpen(SecurityTransactionsList.Column.CertificateNumber, newCertificateNumber);
            Assert.That(transaction.CertificateNumber, Is.EqualTo(newCertificateNumber));
        }

        [Test]
        [Priority(1)]
        public void CannotRepurchaseAlreadyRepurchasedSecurityCertificate_TC31284()
        {
            var certificateNumber = ((int)SecurityTransaction.CertificateNumber).ToString();
            var securityName = Security.SecurityName.ToString();

            var grid = SecurityTransactionsList.Load().Grid;

            var filters = new Dictionary<string, string[]>()
            {
                {SecurityTransactionsList.Column.CertificateNumber, new[] { certificateNumber } },
                {SecurityTransactionsList.Column.Security, new[] { securityName } },
            };

            grid.FilterReset(filters);
            grid.SelectAllWhereEquals(SecurityTransactionsList.Column.CertificateNumber, certificateNumber);
            var page = SecurityTransactionsListActions.RepurchaseSelectedShares();
            page.EnterPurchaseDate(DateTime.Today).EnterRepurchasePrice("1").EnterSharesToRepurchase("1");
            SecurityTransactionsRepurchaseSharesActions.ProcessRepurchase();

            grid = SecurityTransactionsList.Load().Grid;
            grid.FilterReset(filters);
            grid.SelectAllWhereEquals(SecurityTransactionsList.Column.CertificateNumber, certificateNumber);
            SecurityTransactionsListActions.Load();
            Assert.False(SecurityTransactionsListActions.RepurchaseSelectedSharesEnabled);
        }

        [TestCase(false)]
        [TestCase(true)]
        [Priority(2)]
        public void ProcessingRepurchase_TC15854_TC15855(bool partial)
        {
            var sharesGranted = 200;
            var sharesToRepurchase = partial ? 45 : sharesGranted;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process Vest With Release
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Find the transaction in list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            SecurityTransactionsList.Grid.SelectAllWhere(SecurityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);

            // Remember the number of treasury shares before repurchase
            Security = ApiClient.GetSecurity(Security.Id);
            var sharesBeforeRepurchase = Security.TreasuryShares;

            // Process a repurchase
            var repurchasePage = SecurityTransactionsListActions.Load().RepurchaseSelectedShares();
            repurchasePage.EnterPurchaseDate(DateTime.Today);
            repurchasePage.EnterSharesToRepurchase(sharesToRepurchase);
            SecurityTransactionsRepurchaseSharesActions.ProcessRepurchase();

            // Check the number of treasury shares after repurchase
            Security = ApiClient.GetSecurity(Security.Id);
            var sharesAfterRepurchase = Security.TreasuryShares;
            Assert.That(sharesAfterRepurchase, Is.EqualTo(sharesBeforeRepurchase + sharesToRepurchase));

            // Find the original transaction in list and open it
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            SecurityTransactionsList.Grid.ClickRow(row => row[SecurityTransactionsList.Column.IssueType] == IssueType.RestrictedStock.GetDescription());

            // Status must be "Repurchased"
            var transactionPage = new SecurityTransactionDetails(Driver).Load();
            Assert.That(transactionPage.Status, Is.EqualTo(IssueStatus.Repurchased));

            // Find the repurchase transaction in list and open it
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            SecurityTransactionsList.Grid.ClickRow(row => row[SecurityTransactionsList.Column.IssueType] == IssueType.Purchase.GetDescription());

            // Verify status and the number of shares
            transactionPage = new SecurityTransactionDetails(Driver).Load();
            Assert.That(transactionPage.Status, Is.EqualTo(IssueStatus.Active));
            Assert.That(transactionPage.SharesIssued, Is.EqualTo(sharesToRepurchase));
        }

        [Test]
        [Priority(2)]
        public void DeletingRepurchase_TC15857()
        {
            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process Vest With Release
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Find the transaction in list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            SecurityTransactionsList.Grid.SelectAllWhere(SecurityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);

            // Process a repurchase
            var repurchasePage = SecurityTransactionsListActions.Load().RepurchaseSelectedShares();
            repurchasePage.EnterPurchaseDate(DateTime.Today);
            repurchasePage.EnterSharesToRepurchase(award.SharesGranted);
            SecurityTransactionsRepurchaseSharesActions.ProcessRepurchase();

            // Find the original transaction in list and open it
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            SecurityTransactionsList.Grid.ClickRow(row => row[SecurityTransactionsList.Column.IssueType] == IssueType.RestrictedStock.GetDescription());

            // Status must be "Repurchased"
            var transactionPage = new SecurityTransactionDetails(Driver).Load();
            Assert.That(transactionPage.Status, Is.EqualTo(IssueStatus.Repurchased));

            // Find the repurchase transaction in list and delete it
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            SecurityTransactionsList.Grid.SelectAllWhereEquals(SecurityTransactionsList.Column.IssueType, IssueType.Purchase.GetDescription());
            SecurityTransactionsListActions.Load().DeleteSelectedAndConfirm();

            // Find the original transaction in list and open it again
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            SecurityTransactionsList.Grid.ClickRow(row => row[SecurityTransactionsList.Column.IssueType] == IssueType.RestrictedStock.GetDescription());

            // Status must be "Active" now
            transactionPage = new SecurityTransactionDetails(Driver).Load();
            Assert.That(transactionPage.Status, Is.EqualTo(IssueStatus.Active));

            // Find the original transaction in list and repurchase it again
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            SecurityTransactionsList.Grid.FilterBy(SecurityTransactionsList.Column.IssueType, new[] { IssueType.RestrictedStock.GetDescription() });
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
            SecurityTransactionsList.Grid.SelectRow(0);
            repurchasePage = SecurityTransactionsListActions.Load().RepurchaseSelectedShares();
            repurchasePage.EnterPurchaseDate(DateTime.Today);
            repurchasePage.EnterSharesToRepurchase(award.SharesGranted);
            SecurityTransactionsRepurchaseSharesActions.ProcessRepurchase();
        }

        [Test]
        [Priority(2)]
        public void CreatingAndCancellingStockSale_TC15853()
        {
            var securityName = TestData.SecurityName.OptionShares;
            var issueDate = DateTime.Today;
            var sharePrice = 101;
            var sharesIssued = 100;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Start creating a security transaction
            SecurityTransactionsList.Reload();
            var newSecurityTransactionOwnerPage = SecurityTransactionsListActions.Load().NewSecurityIssuance();

            // Select a participant
            newSecurityTransactionOwnerPage.Grid.FilterReset(NewSecurityTransactionOwner.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            Assume.That(newSecurityTransactionOwnerPage.Grid.Count, Is.EqualTo(1),
                "Bug 33788:UX - Table filter on the New Security Transaction page doesn't work with more than 100 participants");
            newSecurityTransactionOwnerPage.Grid.SelectRow(0);

            // Enter the details and save the transaction
            var newSecurityTransactionDetailsPage = NewSecurityTransactionTabBar.CompleteDetails();
            newSecurityTransactionDetailsPage.SelectSecurityIssued(securityName);
            newSecurityTransactionDetailsPage.EnterIssueDate(issueDate);
            newSecurityTransactionDetailsPage.EnterSharePrice(sharePrice);
            newSecurityTransactionDetailsPage.EnterSharesIssued(sharesIssued);

            Assume.That(NewSecurityTransactionActions.Save, Throws.Nothing,
                "Bug 33797:UX - Unable to create two security issuances in parallel");

            // Find the transaction in list and cancel it
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
            SecurityTransactionsList.Grid.SelectRow(0);
            SecurityTransactionsListActions.Load().CancelSelected();

            // Open the transaction and check that the status is "Cancelled"
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            SecurityTransactionsList.Grid.ClickRow(0);
            var transactionPage = new SecurityTransactionDetails(Driver).Load();
            Assert.That(transactionPage.SecurityIssued, Is.EqualTo(securityName));
            Assert.That(transactionPage.SharePrice, Is.EqualTo(sharePrice));
            Assert.That(transactionPage.SharesIssued, Is.EqualTo(sharesIssued));
            Assert.That(transactionPage.Status, Is.EqualTo(IssueStatus.Cancelled));
        }

        [Test]
        [Priority(2)]
        public void TerminationAfterEarlyExercise_TC15858()
        {
            var awardDate = DateTime.Today.AddMonths(-6);
            var exerciseDate = DateTime.Today.AddMonths(-2);
            var terminationDate = DateTime.Today.AddMonths(-1);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateNQSO(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Make the award early exercisable
            award.PlanProvisionOverride.AllowEarlyExercise = true;
            ApiClient.UpdateAward(award);

            // Process an exercise
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            NewOptionExercisePage.Load().SaveExercise(exerciseDate, award.SharesGranted, ExerciseStatus.Settled, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);

            // Terminate the participant
            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load().Terminate(terminationDate, TermReason.Voluntary);

            // There must be two security transactions in the list: the original option exercise (repurchased) and a purchase (active)
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            var transactions = SecurityTransactionsList.Grid.GetData();
            Assert.That(transactions.Rows.Count, Is.EqualTo(2));
            var exerciseTransaction = transactions.AsEnumerable().Single(r => (string)r[SecurityTransactionsList.Column.IssueType] == IssueType.OptionExercise.GetDescription());
            var purchaseTransaction = transactions.AsEnumerable().Single(r => (string)r[SecurityTransactionsList.Column.IssueType] == IssueType.Purchase.GetDescription());
            Assert.That(exerciseTransaction[SecurityTransactionsList.Column.Status], Is.EqualTo(IssueStatus.Repurchased.GetDescription()));
            Assert.That(purchaseTransaction[SecurityTransactionsList.Column.Status], Is.EqualTo(IssueStatus.Active.GetDescription()));

            // Un-terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            var statusHistoryDialog = participantDetailsPage.Load().OpenStatusHistory();
            statusHistoryDialog.Items.Last().Delete();
            statusHistoryDialog.Save();

            // Now there must be a single security transaction in the list: the original option exercise (active)
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            Assume.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1), "Bug 29308:UX - IS4254 Deleting a termination is not reverting the security transaction");
            var transaction = SecurityTransactionsList.Grid.GetRow(0);
            Assert.That(transaction[SecurityTransactionsList.Column.Status], Is.EqualTo(IssueStatus.Active.GetDescription()));
            Assert.That(transaction[SecurityTransactionsList.Column.IssueType], Is.EqualTo(IssueType.OptionExercise.GetDescription()));
        }

        [Test]
        [Priority(2)]
        public void TerminationAfterTwoEarlyExercises_TC37601()
        {
            var awardDate = DateTime.Today.AddMonths(-42);
            var exerciseDate1 = DateTime.Today.AddMonths(-19);
            var exerciseDate2 = DateTime.Today.AddMonths(-16);
            var sharesGranted = 4000;
            var sharesVestedOnTermination = 2000;
            var sharesToExercise1 = 1500;
            var sharesToExercise2 = 1200;
            var terminationDate = DateTime.Today.AddMonths(-17);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateNQSO(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Make the award early exercisable
            award.PlanProvisionOverride.AllowEarlyExercise = true;
            ApiClient.UpdateAward(award);

            // Process an exercise
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            NewOptionExercisePage.Load().SaveExercise(exerciseDate1, sharesToExercise1, ExerciseStatus.Settled, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);

            // Process another exercise
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            NewOptionExercisePage.Load().SaveExercise(exerciseDate2, sharesToExercise2, ExerciseStatus.Settled, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);

            // Terminate the participant
            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load().Terminate(terminationDate, TermReason.Voluntary);

            // There must be 4 security transactions in the list: 
            // 1. The first option exercise (active)
            // 2. The second option exercise (repurchased)
            // 3. The part of the second exercise that remains after termination (active)
            // 4. The part of the second exercise repurchased on termination (active)
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            var transactions = SecurityTransactionsList.Grid.GetData().AsEnumerable();
            Assert.That(transactions, Has.Exactly(4).Items);
            Assert.Multiple(() =>
            {
                Assert.That(transactions, Has.One.Matches<DataRow>(r =>
                    r.EnumField<IssueType>(SecurityTransactionsList.Column.IssueType) == IssueType.OptionExercise &&
                    r.EnumField<IssueStatus>(SecurityTransactionsList.Column.Status) == IssueStatus.Active &&
                    r.DecimalField(SecurityTransactionsList.Column.SharesIssued) == sharesToExercise1
                ));
                Assert.That(transactions, Has.One.Matches<DataRow>(r =>
                    r.EnumField<IssueType>(SecurityTransactionsList.Column.IssueType) == IssueType.OptionExercise &&
                    r.EnumField<IssueStatus>(SecurityTransactionsList.Column.Status) == IssueStatus.Repurchased &&
                    r.DecimalField(SecurityTransactionsList.Column.SharesIssued) == sharesToExercise2
                ));
                Assert.That(transactions, Has.One.Matches<DataRow>(r =>
                    r.EnumField<IssueType>(SecurityTransactionsList.Column.IssueType) == IssueType.StockSale &&
                    r.EnumField<IssueStatus>(SecurityTransactionsList.Column.Status) == IssueStatus.Active &&
                    r.DecimalField(SecurityTransactionsList.Column.SharesIssued) == sharesVestedOnTermination - sharesToExercise1
                ));
                Assert.That(transactions, Has.One.Matches<DataRow>(r =>
                    r.EnumField<IssueType>(SecurityTransactionsList.Column.IssueType) == IssueType.Purchase &&
                    r.EnumField<IssueStatus>(SecurityTransactionsList.Column.Status) == IssueStatus.Active &&
                    r.DecimalField(SecurityTransactionsList.Column.SharesIssued) == sharesToExercise2 - (sharesVestedOnTermination - sharesToExercise1)
                ));
            });

            // Open the first transaction and check the Security Issuances section
            EquityTransactionsList.Load();
            EquityTransactionsList.Grid.FilterReset(EquityTransactionsList.Column.GrantNumber, new[] { award.AwardNumber });
            var transactionPage = EquityTransactionsList.OpenTransactionWhere(r => decimal.Parse(r[EquityTransactionsList.Column.EventShares], NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint) == sharesToExercise1);
            var securityIssuances = transactionPage.SecurityIssuanceRecords;
            Assert.That(securityIssuances, Has.Exactly(1).Items);
            Assert.That(securityIssuances.Single().IssueType, Is.EqualTo("Option Exercise"));
            Assert.That(securityIssuances.Single().IssuedShares, Is.EqualTo(sharesToExercise1));
            Assert.That(securityIssuances.Single().TransferredStatus, Is.EqualTo("Active"));

            // Open the second transaction and check the Security Issuances section
            EquityTransactionsList.Load();
            EquityTransactionsList.Grid.FilterReset(EquityTransactionsList.Column.GrantNumber, new[] { award.AwardNumber });
            transactionPage = EquityTransactionsList.OpenTransactionWhere(r => decimal.Parse(r[EquityTransactionsList.Column.EventShares], NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint) == sharesToExercise2);
            securityIssuances = transactionPage.SecurityIssuanceRecords;
            Assert.That(securityIssuances, Has.Exactly(3).Items);
            Assert.Multiple(() =>
            {
                Assert.That(securityIssuances, Has.One.Matches<SecurityIssuanceRecord>(r =>
                    r.IssueType == "Option Exercise" &&
                    r.IssuedShares == sharesToExercise2 &&
                    r.TransferredStatus == "Repurchased"
                ));
                Assert.That(securityIssuances, Has.One.Matches<SecurityIssuanceRecord>(r =>
                    r.IssueType == "Purchase" &&
                    r.IssuedShares == sharesToExercise2 - (sharesVestedOnTermination - sharesToExercise1) &&
                    r.TransferredStatus == "Active"
                ));
                Assert.That(securityIssuances, Has.One.Matches<SecurityIssuanceRecord>(r =>
                    r.IssueType == "Stock Sale" &&
                    r.IssuedShares == sharesVestedOnTermination - sharesToExercise1 &&
                    r.TransferredStatus == "Active"
                ));
            });
        }

        [Test]
        [Priority(1)]
        public void PartialRepurchaseOfEarlyExercisedSharesOnTermination_TC33951()
        {
            var hireDate = new DateTime(2014, 8, 1);
            var awardDate = new DateTime(2016, 9, 1);
            var exerciseDate = new DateTime(2017, 10, 1);
            var terminationDate = new DateTime(2017, 11, 1);
            var sharesToGrant = 50000;
            var sharesToExercise = 30000;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateNQSO(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesToGrant;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Make the award early exercisable
            award.PlanProvisionOverride.AllowEarlyExercise = true;
            ApiClient.UpdateAward(award);

            // Process an exercise
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            NewOptionExercisePage.Load().SaveExercise(exerciseDate, sharesToExercise, ExerciseStatus.Settled, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);

            // Terminate the participant
            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load().Terminate(terminationDate, TermReason.Voluntary);

            // There must be three security transactions in the list: 
            // - The original option exercise of 30000 shares (on the exercise date, repurchased)
            // - A purchase of 17500 shares (on the termination date, active)
            // - A stock sale of 12500 shares (on the termination date, active)
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            var transactions = SecurityTransactionsList.Grid.GetData();
            Assert.That(transactions.Rows.Count, Is.EqualTo(3));
            var exerciseTransaction = transactions.AsEnumerable().Single(r => (string)r[SecurityTransactionsList.Column.IssueType] == IssueType.OptionExercise.GetDescription());
            var purchaseTransaction = transactions.AsEnumerable().Single(r => (string)r[SecurityTransactionsList.Column.IssueType] == IssueType.Purchase.GetDescription());
            var stockSaleTransaction = transactions.AsEnumerable().Single(r => (string)r[SecurityTransactionsList.Column.IssueType] == IssueType.StockSale.GetDescription());
            Assert.That(exerciseTransaction[SecurityTransactionsList.Column.Status], Is.EqualTo(IssueStatus.Repurchased.GetDescription()));
            Assert.That(purchaseTransaction[SecurityTransactionsList.Column.Status], Is.EqualTo(IssueStatus.Active.GetDescription()));
            Assert.That(stockSaleTransaction[SecurityTransactionsList.Column.Status], Is.EqualTo(IssueStatus.Active.GetDescription()));
            Assert.That(DiabloHelper.ParseDate((string)exerciseTransaction[SecurityTransactionsList.Column.IssueDate]), Is.EqualTo(exerciseDate));
            Assert.That(DiabloHelper.ParseDate((string)purchaseTransaction[SecurityTransactionsList.Column.IssueDate]), Is.EqualTo(terminationDate));
            Assert.That(DiabloHelper.ParseDate((string)stockSaleTransaction[SecurityTransactionsList.Column.IssueDate]), Is.EqualTo(terminationDate));
        }

        [Test]
        [Priority(2)]
        public void SecurityMultipleTransfer_TC15856()
        {
            // Create 3 participants
            var equityHolder1 = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder1.EquityHolderCode = equityHolder1.FirstName + GetNextName();
            equityHolder1.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder1);
            var equityHolder2 = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder2.EquityHolderCode = equityHolder2.FirstName + GetNextName();
            equityHolder2.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder2);
            var equityHolder3 = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder3.EquityHolderCode = equityHolder3.FirstName + GetNextName();
            equityHolder3.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder3);

            // Create an award for the first participant and release it
            var award = AwardFactory.CreateRSA(equityHolder1.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Find the security transaction in list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder1.EquityHolderCode });
            SecurityTransactionsList.Grid.SelectRow(0);

            // Transfer shares to the other two participants
            var transferPage = SecurityTransactionsListActions.TransferSelectedShares();
            transferPage.EnterTransferDate(DateTime.Today);
            transferPage.AddParticipantWithShares(equityHolder2.EquityHolderCode, 25);
            transferPage.AddParticipantWithShares(equityHolder3.EquityHolderCode, 7.35m);
            transferPage.Actions.ProcessSecurityTransfer();

            // Security transaction list must contain two transactions for the first participant: an active one and a transferred one
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder1.EquityHolderCode });
            var expectedStatuses = new[] { IssueStatus.Transferred.GetDescription(), IssueStatus.Active.GetDescription() };
            var statuses = SecurityTransactionsList.Grid.GetData().AsEnumerable().Select(r => (string)r[SecurityTransactionsList.Column.Status]);
            Assert.That(statuses, Is.EquivalentTo(expectedStatuses));

            // Find the transfer to the second participant and check its type and status
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder2.EquityHolderCode });
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
            Assert.That(SecurityTransactionsList.Grid.GetRow(0)[SecurityTransactionsList.Column.IssueType], Is.EqualTo(IssueType.TransferredShares.GetDescription()));
            Assert.That(SecurityTransactionsList.Grid.GetRow(0)[SecurityTransactionsList.Column.Status], Is.EqualTo(IssueStatus.Active.GetDescription()));

            // Find the transfer to the third participant and check its type and status
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder3.EquityHolderCode });
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
            Assert.That(SecurityTransactionsList.Grid.GetRow(0)[SecurityTransactionsList.Column.IssueType], Is.EqualTo(IssueType.TransferredShares.GetDescription()));
            Assert.That(SecurityTransactionsList.Grid.GetRow(0)[SecurityTransactionsList.Column.Status], Is.EqualTo(IssueStatus.Active.GetDescription()));
        }

        [Test]
        [Priority(2)]
        public void DeletingEquityTransactionShouldDeleteSecurityTransaction_TC24315()
        {
            var awardType = AwardType.RSU;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process Vest With Release
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // The security transaction list must contain a single transaction for the participant
            SecurityTransactionsList.Load().FilterByParticipant(equityHolder.EquityHolderCode);
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
            Assert.That(SecurityTransactionsList.Grid.GetRow(0)[SecurityTransactionsList.Column.Status], Is.EqualTo(IssueStatus.Active.GetDescription()));

            // Delete the release transaction
            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByGrantNumber(award.AwardNumber);
            EquityTransactionsList.Grid.SelectRow(0);
            EquityTransactionsList.Actions.DeleteSelectedAndConfirm();

            // Now the security transaction list must contain no transactions for the participant
            SecurityTransactionsList.Load().FilterByParticipant(equityHolder.EquityHolderCode);
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(1)]
        public void PartialTransfer_TC32414()
        {
            const int sharesIssued = 100;
            const int sharesTransferred = 65;

            // Create two participants
            var equityHolder1 = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder1.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder1);
            var equityHolder2 = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder2.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder2);

            // Give an award to the first participant
            var award = AwardFactory.CreateRSA(equityHolder1.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesIssued;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Find the security transaction in list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder1.EquityHolderCode });
            SecurityTransactionsList.Grid.SelectRow(0);

            // Transfer shares to the second participant
            var transferPage = SecurityTransactionsListActions.TransferSelectedShares();
            transferPage.EnterTransferDate(DateTime.Today);
            transferPage.AddParticipantWithShares(equityHolder2.EquityHolderCode, sharesTransferred);
            transferPage.Actions.ProcessSecurityTransfer();

            // Run the report and verify numbers of shares owned by each participant
            using (var reportData = ReportsManager.RunCsv(ReportsEnum.OwnershipPercentSummaryReport))
            {
                var row1 = reportData.AsEnumerable().Single(r => (string)r["Owner ID"] == equityHolder1.EquityHolderCode);
                var row2 = reportData.AsEnumerable().Single(r => (string)r["Owner ID"] == equityHolder2.EquityHolderCode);
                var sharesOwnedByEquityHolder1 = decimal.Parse((string)row1["Vested/Owned Option Shares"]);
                var sharesOwnedByEquityHolder2 = decimal.Parse((string)row2["Vested/Owned Option Shares"]);
                Assume.That(sharesOwnedByEquityHolder1, Is.EqualTo(sharesIssued - sharesTransferred), "Bug 36312: Ownership Percent Summary Report doesn't take repurchased RSA shares into account");
                Assert.That(sharesOwnedByEquityHolder2, Is.EqualTo(sharesTransferred));
            }

            // Run the report as of date before transfer and verify the numbers of shares owned
            var report = ReportsManager.Load(ReportsEnum.OwnershipPercentSummaryReport);
            report.SelectReportType(ReportResponseFormat.Csv);
            report.EnterReportToDate(DateTime.Today.AddDays(-3));
            using (var reportData = DiabloHelper.CsvToDataTable(report.Actions.RunStandardExpectingDownload()))
            {
                var row1 = reportData.AsEnumerable().Single(r => (string)r["Owner ID"] == equityHolder1.EquityHolderCode);
                var sharesOwnedByEquityHolder1 = decimal.Parse((string)row1["Vested/Owned Option Shares"]);
                Assert.That(sharesOwnedByEquityHolder1, Is.EqualTo(sharesIssued));
                var row2 = reportData.AsEnumerable().Where(r => (string)r["Owner ID"] == equityHolder2.EquityHolderCode);
                Assert.That(row2, Is.Empty);
            }
        }

        [Test]
        [Priority(1)]
        public void PartialRepurchase_TC32071()
        {
            const int sharesIssued = 100;
            const int sharesRepurchased = 65;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Give an award to the participant
            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesIssued;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Find the security transaction in list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            SecurityTransactionsList.Grid.SelectRow(0);

            // Repurchase some of the shares
            var repurchasePage = SecurityTransactionsListActions.RepurchaseSelectedShares();
            repurchasePage.EnterPurchaseDate(DateTime.Today).EnterRepurchasePrice(50).EnterSharesToRepurchase(sharesRepurchased);
            SecurityTransactionsRepurchaseSharesActions.ProcessRepurchase();

            // Run the ownership report and verify the number of shares owned by the participant
            using (var reportData = ReportsManager.RunCsv(ReportsEnum.OwnershipPercentSummaryReport))
            {
                var row = reportData.AsEnumerable().Single(r => (string)r["Owner ID"] == equityHolder.EquityHolderCode);
                var sharesOwnedByEquityHolder = decimal.Parse((string)row["Vested/Owned Option Shares"]);
                Assume.That(sharesOwnedByEquityHolder, Is.EqualTo(sharesIssued - sharesRepurchased), "Bug 36312: Ownership Percent Summary Report doesn't take repurchased RSA shares into account");
            }

            // Run the security transaction report and check that it contains three transactions for the participant:
            // 1. The original one (Repurchased, with a cancellation date)
            // 2. A purchase one (Active, with the number of shares purchased)
            // 3. A stock sale one (Active, with the number of shares purchase left)
            using (var reportData = ReportsManager.RunCsv(ReportsEnum.SecurityTransactionList))
            {
                var participantRows = reportData.AsEnumerable().
                    Where(row => (string)row["EQUITYHOLDERCODE"] == equityHolder.EquityHolderCode).
                    Select(row => new
                    {
                        IssueType = (string)row["ISSUETYPE"],
                        Status = (string)row["STATUS"],
                        CancellationDate = string.IsNullOrWhiteSpace((string)row["CANCELLATIONDATE"]) ? (DateTime?)null : DiabloHelper.ParseDate((string)row["CANCELLATIONDATE"]),
                        Shares = decimal.Parse((string)row["NUMBEROFSHARES"])
                    });
                Assert.That(participantRows, Has.Exactly(3).Items);

                // Verify values in the original transaction
                var originalTransactionRow = participantRows.Single(r => r.IssueType == "Restricted Stock");
                Assert.That(originalTransactionRow.Status, Is.EqualTo("Repurchased"));
                Assert.That(originalTransactionRow.CancellationDate, Is.EqualTo(DateTime.Today));
                Assert.That(originalTransactionRow.Shares, Is.EqualTo(sharesIssued));

                // Verify values in the purchase transaction
                var purchaseTransactionRow = participantRows.Single(r => r.IssueType == "Purchase");
                Assert.That(purchaseTransactionRow.Status, Is.EqualTo("Active"));
                Assert.That(purchaseTransactionRow.CancellationDate, Is.Null);
                Assert.That(purchaseTransactionRow.Shares, Is.EqualTo(sharesRepurchased));

                // Verify values in the stock sale transaction
                var stockSaleTransactionRow = participantRows.Single(r => r.IssueType == "Stock Sale");
                Assert.That(stockSaleTransactionRow.Status, Is.EqualTo("Active"));
                Assert.That(stockSaleTransactionRow.CancellationDate, Is.Null);
                Assert.That(stockSaleTransactionRow.Shares, Is.EqualTo(sharesIssued - sharesRepurchased));
            }
        }

        [Test]
        [Priority(2)]
        public void DontAlowToRepurchaseAlreadyRepurchased_TC31284()
        {
            const int sharesIssued = 100;
            const int sharesRepurchased = 65;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Give an award to the participant
            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesIssued;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Find the security transaction in list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            SecurityTransactionsList.Grid.SelectRow(0);

            // Repurchase some of the shares
            var repurchasePage = SecurityTransactionsListActions.RepurchaseSelectedShares();
            repurchasePage.EnterPurchaseDate(DateTime.Today).EnterRepurchasePrice(50).EnterSharesToRepurchase(sharesRepurchased);
            SecurityTransactionsRepurchaseSharesActions.ProcessRepurchase();

            // Find the otiginal security transaction in list and make sure it's not repurchaseable
            SecurityTransactionsList.Load();
            SecurityTransactionsList.FilterByParticipantAndType(equityHolder.EquityHolderCode, IssueType.RestrictedStock);
            SecurityTransactionsList.Grid.SelectRow(0);
            Assert.That(SecurityTransactionsRepurchaseSharesActions.ProcessRepurchaseDisplayed, Is.False);
        }

        [Test]
        [Priority(1)]
        public void CancellationDateForSecurityTransaction_TC31103()
        {
            var cancellationDate = DateTime.Today.AddDays(-7);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Give an award to the participant
            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Find the security transaction in list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            SecurityTransactionsList.Grid.SelectRow(0);

            // Cancel the security transaction
            SecurityTransactionsListActions.CancelSelected(cancellationDate);

            // Find the security transaction in list and open it
            SecurityTransactionsList.Load();
            SecurityTransactionsList.FilterByParticipantAndType(equityHolder.EquityHolderCode, IssueType.RestrictedStock);
            var transactionPage = SecurityTransactionsList.Open(0);

            // Verify the cancellation date
            Assert.That(transactionPage.CancellationDate, Is.EqualTo(cancellationDate));
        }

        [Test]
        [Priority(1)]
        public void TransferDividendShares_TC31839()
        {
            var awardType = AwardType.RSA;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id /*TestData.SecurityId.OptionShares*/);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant for the initial transaction
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a recipient for transfer
            var equityHolder2 = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder2.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder2);

            // Create an award
            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a dividend
            var dividend = new Dividend
            {
                Identifier = GetNextName(),
                DividendOrDividendEquivalent = DividendOrDividendEquivalent.Dividend,
                RecordDate = award.VestingStartDate.AddMonths(1),
                PaymentDate = award.VestingStartDate.AddMonths(1),
                DeclarationDate = award.VestingStartDate.AddMonths(1),
                AppliesTo = DividendAppliesTo.Grant,
                StockOptionPlanId = plan.Id,
                PlanName = plan.PlanName,
                RestrictedStockTypeCode = awardType,
                PaymentMethod = DividendEquivalentType.Stock,
                TaxableCompFMV = 15,
                CalculationMethod = CalculationMethod.CashPerShare,
                PaymentAmountPerUnit = 1.25m,
                CalculationPrice = CalculationPrice.FMVForPurchaseDate,
                FmvForRecordDate = 15,
            };
            dividend.Transactions = ApiClient.GetDividendPreview(dividend);
            TestTemporaryEntities.CreateDividend(dividend);

            // Release the shares
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Find the dividend transaction in the security transaction list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.FilterByParticipantAndType(equityHolder.EquityHolderCode, IssueType.Dividend);
            SecurityTransactionsList.Grid.SelectRow(0);

            // Open the share transfer page
            var transferPage = SecurityTransactionsListActions.TransferSelectedShares();
            transferPage.EnterTransferDate(DateTime.Today);

            // Try to transfer more shares than available and check that an error message apeears
            transferPage.AddParticipantWithShares(equityHolder2.EquityHolderCode, transferPage.SharesIssued + 1);
            var alert = transferPage.Actions.ProcessSecurityTransferExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Shares transfer total cannot exceed shares Issued"));

            // Transfer 1 share
            transferPage.Items.Last().EnterSharesToTransfer(1);
            transferPage.Actions.ProcessSecurityTransfer();

            // The security transaction list must contain 4 transactions now:
            // 1. Restricted Stock transaction (active)
            // 2. Original dividend transaction (transferred)
            // 3. New dividend transaction with remaining shares (active)
            // 4. Transfer to the second participant (active)
            SecurityTransactionsList.Load();
            SecurityTransactionsList.FilterByParticipantAndType(equityHolder.EquityHolderCode, IssueType.RestrictedStock);
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
            Assert.That(SecurityTransactionsList.Grid.GetRow(0)[SecurityTransactionsList.Column.Status], Is.EqualTo(IssueStatus.Active.GetDescription()));

            SecurityTransactionsList.FilterByParticipantAndType(equityHolder.EquityHolderCode, IssueType.Dividend);
            var dididendTransactionStatuses = SecurityTransactionsList.Grid.GetData().AsEnumerable().Select(r => (string)r[SecurityTransactionsList.Column.Status]);
            Assert.That(dididendTransactionStatuses, Is.EquivalentTo(new[] { IssueStatus.Active.GetDescription(), IssueStatus.Transferred.GetDescription() }));

            SecurityTransactionsList.FilterByParticipantAndType(equityHolder2.EquityHolderCode, IssueType.TransferredShares);
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
            Assert.That(SecurityTransactionsList.Grid.GetRow(0)[SecurityTransactionsList.Column.Status], Is.EqualTo(IssueStatus.Active.GetDescription()));
        }

        [Test]
        [Priority(1)]
        public void NoSecondCertificateAfterResetGrantActionStatus_TC31076()
        {
            var awardType = AwardType.RSA;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award with Officers as Grant Package Code
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, null, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = TestData.GrantPackageCode.Officers;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequired;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Release the award for acceptance
            OnlineGrantCommunications.Reload().ReleaseGrantsInPackageForViewing(TestData.GrantPackageCode.Officers, award.AwardNumber);

            // Accept the award
            var awardProfilePage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            awardProfilePage.SelectGrantActionStatus(GrantActionStatus.Accepted);
            awardProfilePage.SaveAndRefresh();

            // Reset Grant Action Status for the award
            OnlineGrantCommunications.Load().SelectGrantPackageCode(TestData.GrantPackageCode.Officers);
            OnlineGrantCommunications.Grid.FilterBy(OnlineGrantCommunications.Column.GrantNumber, new[] { award.AwardNumber });
            Assert.That(OnlineGrantCommunications.Grid.Count, Is.EqualTo(1));
            OnlineGrantCommunications.Grid.SelectRow(0);
            OnlineGrantCommunications.ResetSelectedGrantStatus();

            // Open the Transactions page for the award and check that there is only one security transaction
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(awardTransactionsPage.SecurityTransactionsGrid.Count, Is.EqualTo(1));
        }

        [Priority(1)]
        [Test]
        public void DeletingTaxEventShouldDeleteSecurityTransactions_TC32055()
        {
            // Create a participant located in California (to ensure there will be taxes)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.ResidentialAddress.Country = "United States";
            equityHolder.ResidentialAddress.State = "California";
            equityHolder.ResidentialAddress.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an RSA award with vested shares
            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award.SharesGranted = 350;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            // Process Vest with Release
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // The security transaction list must contain 3 transactions: 
            // 1. A repurchased Restricted Stock transaction for the shares before taxes
            // 2. An active Restricted Stock transaction for the shares after taxes
            // 3. An active Purchase transaction for the shares withheld for taxes
            SecurityTransactionsList.Load().FilterByParticipant(equityHolder.EquityHolderCode);
            var transactions = SecurityTransactionsList.Grid.GetData().AsEnumerable().Select(row => new
            {
                IssueType = ((string)row[SecurityTransactionsList.Column.IssueType]).GetValueFromDescription<IssueType>(),
                Status = ((string)row[SecurityTransactionsList.Column.Status]).GetValueFromDescription<IssueStatus>()
            });
            Assert.That(transactions, Has.Exactly(3).Items);
            Assert.That(transactions, Does.Contain(new { IssueType = IssueType.RestrictedStock, Status = IssueStatus.Active }));
            Assert.That(transactions, Does.Contain(new { IssueType = IssueType.RestrictedStock, Status = IssueStatus.Repurchased }));
            Assert.That(transactions, Does.Contain(new { IssueType = IssueType.Purchase, Status = IssueStatus.Active }));

            // Delete the release transaction
            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByGrantNumber(award.AwardNumber);
            EquityTransactionsList.Grid.SelectRow(0);
            EquityTransactionsList.Actions.DeleteSelectedAndConfirm();

            // Now the security transaction list must contain only the original transaction
            SecurityTransactionsList.Load().FilterByParticipant(equityHolder.EquityHolderCode);
            transactions = SecurityTransactionsList.Grid.GetData().AsEnumerable().Select(row => new
            {
                IssueType = ((string)row[SecurityTransactionsList.Column.IssueType]).GetValueFromDescription<IssueType>(),
                Status = ((string)row[SecurityTransactionsList.Column.Status]).GetValueFromDescription<IssueStatus>()
            });
            Assert.That(transactions, Has.Exactly(1).Items);
            Assert.That(transactions, Does.Contain(new { IssueType = IssueType.RestrictedStock, Status = IssueStatus.Active }));
        }

        [Test]
        [Priority(1)]
        public void SharesWithheldForTaxesShouldBeAddedToTreasury_TC32075()
        {
            var awardDate = new DateTime(2018, 1, 11);
            var sharesGranted = 280;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant located in California (to ensure there will be taxes)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.ResidentialAddress.Country = "United States";
            equityHolder.ResidentialAddress.State = "California";
            equityHolder.ResidentialAddress.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award and choose Withhold to Cover as payment method
            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            // Add market prices to the security
            var price = new MarketPrice
            {
                HighPrice = 37,
                LowPrice = 37,
                ClosePrice = 37,
                PriceDate = award.VestingStopDate.Value.AddDays(-1)
            };
            ApiClient.CreateMarketPrice(Security.Id, price);

            // Process Vest With Release
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Open the release transaction and make sure some shares have been withheld
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            var sharesWithheld = transactionPage.SharesWithheldForTaxesAsInt;
            Assert.That(sharesWithheld, Is.GreaterThan(0));

            // Find the security transaction in list
            //SecurityTransactionsList.Load().FilterByParticipantAndType(equityHolder.EquityHolderCode, IssueType.Purchase);
            //Assume.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1), "Bug 32036:UX - IS4542 Security List Page Filters not working properly");

            // Run the Common Stock Outstanding report
            using (var csv = ReportsManager.RunCsv(ReportsEnum.CommonStockOutstanding))
            {
                var rows = csv.AsEnumerable().Where(r => ((string)r["SECURITYNAME"]).StartsWith(Security.SecurityName)).ToList();
                // Find the row for the withholding transaction
                Assert.That(rows.Select(r => r.StringField("REPURCHASES")), Does.Contain(sharesWithheld.ToString()));
                var withholdingRowIndex = rows.FindIndex(r => (string)r["REPURCHASES"] == (sharesWithheld).ToString());
                Assert.That(withholdingRowIndex, Is.GreaterThanOrEqualTo(1));
                // Verify the difference between treasury shares in that row and the previous row
                var treasuryBeforeWithholding = decimal.Parse((string)rows[withholdingRowIndex - 1]["TREASURYSHARES"], NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);
                var treasuryAfterWithholding = decimal.Parse((string)rows[withholdingRowIndex]["TREASURYSHARES"], NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);
                Assert.That(treasuryAfterWithholding - treasuryBeforeWithholding, Is.EqualTo(sharesWithheld));
            }
        }

        [Test]
        [Priority(1)]
        public void ChangingNumberOfSharesWithheldForTaxes_TC31869()
        {
            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant located in California (to ensure there will be taxes)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.ResidentialAddress.Country = "United States";
            equityHolder.ResidentialAddress.State = "California";
            equityHolder.ResidentialAddress.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a PSUM award
            var award = AwardFactory.CreatePSUM(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award.SharesGranted = 350;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            // Process Vest with Release
            ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Multiplier, PerformanceEventType.VestWithRelease, 100);

            // Open the release transaction and remember the number of shares
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            var sharesIssued = transactionPage.NetSharesIssuedAsInt;
            var sharesWithheld = transactionPage.SharesWithheldAsInt;
            Assert.That(sharesIssued, Is.GreaterThan(0));
            Assert.That(sharesWithheld, Is.GreaterThan(0));

            // Open the security transaction and verify the number of shares issued
            var securityTransactionPage = SecurityTransactionsList.Load().FilterByParticipantAndType(equityHolder.EquityHolderCode, IssueType.RestrictedStock).Open(0);
            Assert.That(securityTransactionPage.SharesIssued, Is.EqualTo(sharesIssued));

            // Open the release transaction again and add more taxes
            transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            transactionPage.AddTaxItem(TestData.TaxItem.Federal, TaxItemType.Rate, 5);
            transactionPage.Actions.Save();
            var newSharesIssued = transactionPage.NetSharesIssuedAsInt;
            var newSharesWithheld = transactionPage.SharesWithheldAsInt;
            Assert.That(newSharesIssued, Is.GreaterThan(0));
            Assert.That(newSharesWithheld, Is.GreaterThan(0));
            Assert.That(newSharesIssued, Is.LessThan(sharesIssued));
            Assert.That(newSharesWithheld, Is.GreaterThan(sharesWithheld));

            // Open the security transaction and check that the number of shares has increased
            securityTransactionPage = SecurityTransactionsList.Load().FilterByParticipantAndType(equityHolder.EquityHolderCode, IssueType.RestrictedStock).Open(0);
            Assert.That(securityTransactionPage.SharesIssued, Is.EqualTo(newSharesIssued));

            // Open the release transaction and delete a tax item
            transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            transactionPage.TaxItems.Single(x => x.Item == TestData.TaxItem.Federal).Delete();
            transactionPage.Actions.Save();
            Assert.That(transactionPage.NetSharesIssuedAsInt, Is.EqualTo(sharesIssued));
            Assert.That(transactionPage.SharesWithheldAsInt, Is.EqualTo(sharesWithheld));

            // Open the security transaction and check that the number of shares has changed back
            securityTransactionPage = SecurityTransactionsList.Load().FilterByParticipantAndType(equityHolder.EquityHolderCode, IssueType.RestrictedStock).Open(0);
            Assert.That(securityTransactionPage.SharesIssued, Is.EqualTo(sharesIssued));
        }

        [Test]
        [Priority(2)]
        public void SaveAndExitFromSecurityTransactionDetail_TC22254()
        {
            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Give an award to the participant
            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithRelease, award.Id, award.AwardNumber, DateTime.Today).CheckSuccess();

            // Find the security transaction in list and open it
            SecurityTransactionsList.Load();
            var securityTransactionPage = SecurityTransactionsList.FilterByAndOpen(SecurityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);

            // Click "Save and Exit" expecting no error
            securityTransactionPage.Actions.SaveAndExit();
        }

        [Test]
        [Priority(2)]
        public void CreatingSecurityIssuancesWithSameNumberAndDifferentPrefixes_TC36586()
        {
            var prefix = "ABC";
            var certificateNumber = StaticRandom.GetInt(10000000, 100000000).ToString();

            // Create a security with a prefix
            var security1 = SecurityFactory.CreateSecurity(CompanyId);
            security1.SecurityName = GetNextName();
            security1.CertificatePrefix = prefix;
            security1.Id = TestTemporaryEntities.CreateSecurity(security1);

            // Create a security without prefix
            var security2 = SecurityFactory.CreateSecurity(CompanyId);
            security2.SecurityName = GetNextName();
            security2.Id = TestTemporaryEntities.CreateSecurity(security2);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a security issuance for the security with a prefix
            SecurityTransactionsList.Load();
            var newSecurityTransactionOwnerPage = SecurityTransactionsListActions.Load().NewSecurityIssuance();

            newSecurityTransactionOwnerPage.Grid.FilterReset(NewSecurityTransactionOwner.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            Assume.That(newSecurityTransactionOwnerPage.Grid.Count, Is.EqualTo(1),
                "Bug 33788:UX - Table filter on the New Security Transaction page doesn't work with more than 100 participants");
            newSecurityTransactionOwnerPage.Grid.SelectRow(0);

            var newSecurityTransactionDetailsPage = NewSecurityTransactionTabBar.CompleteDetails();
            newSecurityTransactionDetailsPage.SelectSecurityIssued(security1.SecurityName);
            newSecurityTransactionDetailsPage.EnterIssueDate(DateTime.Today);
            newSecurityTransactionDetailsPage.EnterSharePrice(50);
            newSecurityTransactionDetailsPage.EnterSharesIssued(50);
            newSecurityTransactionDetailsPage.EnterCertificateNumber(certificateNumber);
            NewSecurityTransactionActions.Save();

            // Create a security issuance for the security without prefix
            SecurityTransactionsList.Load();
            newSecurityTransactionOwnerPage = SecurityTransactionsListActions.Load().NewSecurityIssuance();

            newSecurityTransactionOwnerPage.Grid.FilterReset(NewSecurityTransactionOwner.Column.ParticipantId, new[] { equityHolder.EquityHolderCode });
            Assume.That(newSecurityTransactionOwnerPage.Grid.Count, Is.EqualTo(1),
                "Bug 33788:UX - Table filter on the New Security Transaction page doesn't work with more than 100 participants");
            newSecurityTransactionOwnerPage.Grid.SelectRow(0);

            newSecurityTransactionDetailsPage = NewSecurityTransactionTabBar.CompleteDetails();
            newSecurityTransactionDetailsPage.SelectSecurityIssued(security2.SecurityName);
            newSecurityTransactionDetailsPage.EnterIssueDate(DateTime.Today);
            newSecurityTransactionDetailsPage.EnterSharePrice(50);
            newSecurityTransactionDetailsPage.EnterSharesIssued(50);
            newSecurityTransactionDetailsPage.EnterCertificateNumber(certificateNumber);
            NewSecurityTransactionActions.Save();

            // Find both certificates in the list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset();
            SecurityTransactionsList.Grid.FilterBy(SecurityTransactionsList.Column.CertificateNumber, certificateNumber);
            var certificateNumbersInGrid = SecurityTransactionsList.Grid.GetColumn(SecurityTransactionsList.Column.CertificateNumber);
            Assert.That(certificateNumbersInGrid, Is.EquivalentTo(new[] { certificateNumber, prefix + certificateNumber }));
        }

        [Test]
        [Priority(2)]
        public void SecurityIssuanceWithPrefix_TC37602()
        {
            var prefix = "Xyz";
            var certificateNumber = StaticRandom.GetInt(10000000, 100000000).ToString();

            // Create a security with a prefix
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.CertificatePrefix = prefix;
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a security issuance for the security
            SecurityTransactionsList.Load();
            var newSecurityTransactionOwnerPage = SecurityTransactionsListActions.Load().NewSecurityIssuance();

            // Select a participant
            newSecurityTransactionOwnerPage.Grid.FilterReset();
            newSecurityTransactionOwnerPage.Grid.FilterBy(NewSecurityTransactionOwner.Column.ParticipantId, TestData.EquityHolderCode.Aveers);
            Assume.That(newSecurityTransactionOwnerPage.Grid.Count, Is.EqualTo(1),
                "Bug 33788:UX - Table filter on the New Security Transaction page doesn't work with more than 100 participants");
            newSecurityTransactionOwnerPage.Grid.SelectRow(0);

            // Once a security is selected, the prefix field should be populated
            var newSecurityTransactionDetailsPage = NewSecurityTransactionTabBar.CompleteDetails();
            newSecurityTransactionDetailsPage.SelectSecurityIssued(security.SecurityName);
            Assert.That(newSecurityTransactionDetailsPage.CertificatePrefix, Is.EqualTo(prefix));

            // Fill the remaining fields and save
            newSecurityTransactionDetailsPage.EnterIssueDate(DateTime.Today);
            newSecurityTransactionDetailsPage.EnterSharePrice(50);
            newSecurityTransactionDetailsPage.EnterSharesIssued(50);
            newSecurityTransactionDetailsPage.EnterCertificateNumber(certificateNumber);
            NewSecurityTransactionActions.Save();

            // Find the certificate in the list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset();
            SecurityTransactionsList.Grid.FilterBy(SecurityTransactionsList.Column.CertificateNumber, certificateNumber);
            var certificateNumbersInGrid = SecurityTransactionsList.Grid.GetColumn(SecurityTransactionsList.Column.CertificateNumber);
            Assert.That(certificateNumbersInGrid, Is.EquivalentTo(new[] { prefix + certificateNumber }));
        }

        [Test]
        [Priority(1)]
        public void SecurityTransferToNonEmployeeInOwnershipPercentSummary_TC30595()
        {
            var sharesToGrant = 333;
            var sharesToTransferToEmployee = 50;
            var sharesToTransferToNonEmployee = 72;

            // Create 3 participants
            var equityHolderSource = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolderSource.Id = TestTemporaryEntities.CreateEquityHolder(equityHolderSource);
            var equityHolderTargetEmployee = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolderTargetEmployee.EquityHolderCompanyInfo.HireDate = new DateTime(2017, 12, 1);
            equityHolderTargetEmployee.Id = TestTemporaryEntities.CreateEquityHolder(equityHolderTargetEmployee);
            var equityHolderTargetNonEmployee = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolderTargetNonEmployee.EquityHolderCompanyInfo.HireDate = new DateTime(2017, 11, 1);
            equityHolderTargetNonEmployee.EquityHolderCompanyInfo.Relationship = EquityHolderRelationship.NonEmployee;
            equityHolderTargetNonEmployee.Id = TestTemporaryEntities.CreateEquityHolder(equityHolderTargetNonEmployee);

            // Create an award for the first participant and release it
            var award = AwardFactory.CreateRSA(equityHolderSource.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, DateTime.Today.AddYears(-1));
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesToGrant;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            ApiClient.ProcessAllRestrictedAwardEvents(TaxEventType.VestWithRelease, award.AwardNumber);

            // Find the security transaction in list
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolderSource.EquityHolderCode });
            SecurityTransactionsList.Grid.SelectRow(0);

            // Transfer shares to the other two participants
            var transferPage = SecurityTransactionsListActions.TransferSelectedShares();
            transferPage.EnterTransferDate(DateTime.Today);
            transferPage.AddParticipantWithShares(equityHolderTargetEmployee.EquityHolderCode, sharesToTransferToEmployee);
            transferPage.AddParticipantWithShares(equityHolderTargetNonEmployee.EquityHolderCode, sharesToTransferToNonEmployee);
            transferPage.Actions.ProcessSecurityTransfer();

            // Run the report and verify numbers of shares owned by each participant
            using (var reportData = ReportsManager.RunCsv(ReportsEnum.OwnershipPercentSummaryReport))
            {
                var rowSource = reportData.AsEnumerable().Single(r => r.StringField("Owner ID") == equityHolderSource.EquityHolderCode);
                var rowTargetEmployee = reportData.AsEnumerable().Single(r => r.StringField("Owner ID") == equityHolderTargetEmployee.EquityHolderCode);
                var rowTargetNonEmployee = reportData.AsEnumerable().Single(r => r.StringField("Owner ID") == equityHolderTargetNonEmployee.EquityHolderCode);
                var sharesOwnedBySource = rowSource.DecimalField("Vested/Owned Option Shares");
                var sharesOwnedByTargetEmployee = rowTargetEmployee.DecimalField("Vested/Owned Option Shares");
                var sharesOwnedByTargetNonEmployee = rowTargetNonEmployee.DecimalField("Vested/Owned Option Shares");
                Assert.That(sharesOwnedBySource, Is.EqualTo(sharesToGrant - sharesToTransferToEmployee - sharesToTransferToNonEmployee));
                Assert.That(sharesOwnedByTargetEmployee, Is.EqualTo(sharesToTransferToEmployee));
                Assert.That(sharesOwnedByTargetNonEmployee, Is.EqualTo(sharesToTransferToNonEmployee));
            }
        }
    }
}
