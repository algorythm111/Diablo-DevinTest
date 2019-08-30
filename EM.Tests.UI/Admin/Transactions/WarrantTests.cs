using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class WarrantTests : BaseDiabloTest
    {
        private const string securityName = TestData.SecurityName.OptionShares;
        private const int securityId = TestData.SecurityId.OptionShares;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Test]
        [Priority(2)]
        public void WarrantCreate_TC15859()
        {
            var number = 42;
            var sharePrice = 42;
            var issueDate = DateTime.Today;
            var expirationDate = DateTime.Today;
            var shares = StaticRandom.GetInt(100, 1000);

            NewWarrant.Reload();
            Warrants list = null;
            try
            {
                list = NewWarrant.Create(equityHolder.EquityHolderCode, securityName, number, sharePrice, shares, issueDate, expirationDate);
            }
            catch (EquityHolderNotFoundException)
            {
                Assume.That(false, "Bug 33790:UX - New Warrant participant list does not update from the server when filtering");
            }
            TestTemporaryEntities.QueueDisposal(c => DeleteWarrant(c, securityName, shares, equityHolder));
            list.Filter(equityHolder.LastName, securityName, shares.ToString());
            Assert.That(list.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        [Priority(2)]
        // Bug 33394:UX - Deleting a warrant does not remove is from list page until refresh
        public void WarrantDelete_TC15860()
        {
            var number = 42;
            var sharePrice = 42;
            var issueDate = DateTime.Today;
            var expirationDate = DateTime.Today;
            var shares = StaticRandom.GetInt(100, 1000);

            var warrant = TransactionFactory.CreateWarrant(equityHolder, securityId, number);
            warrant.SharePrice = sharePrice;
            warrant.NumberOfShares = shares;
            warrant.IssueDate = issueDate;
            warrant.ExpirationDate = expirationDate;
            warrant.Id = ApiClient.CreateWarrant(warrant).CheckSuccess().CreatedIds.Single();

            Warrants.Reload();
            Warrants.Filter(equityHolder.LastName, securityName, shares.ToString());
            Assert.That(Warrants.Grid.Count, Is.EqualTo(1));

            Warrants.Grid.SelectAll();
            WarrantsListActions.DeleteSelectedAndConfirm();

            Warrants.Reload();
            Warrants.Filter(equityHolder.LastName, securityName, shares.ToString());
            Assert.That(Warrants.Grid.Count, Is.Zero);
        }

        [Test]
        [Priority(2)]
        public void WarrantExercise_TC15861()
        {
            var number = 42;
            var sharePrice = 42;
            var issueDate = DateTime.Today;
            var expirationDate = issueDate.AddYears(1);
            var shares = StaticRandom.GetInt(100, 1000);

            NewWarrant.Reload();
            Warrants list = null;
            try
            {
                list = NewWarrant.Create(equityHolder.EquityHolderCode, securityName, number, sharePrice, shares, issueDate, expirationDate);
            }
            catch (EquityHolderNotFoundException)
            {
                Assume.That(false, "Bug 33790:UX - New Warrant participant list does not update from the server when filtering");
            }
            TestTemporaryEntities.QueueDisposal(c => DeleteWarrant(c, securityName, shares, equityHolder));
            var detail = list.OpenWarrant(equityHolder.LastName, securityName, shares.ToString());

            detail = WarrantDetailsActions.ExerciseWarrant().EnterExpirationDate(issueDate).Save();
            Assert.That(detail.WarrantNumber, Is.EqualTo(number.ToString()));
            Assert.That(detail.WarrantStatusAsEnum, Is.EqualTo(WarrantStatus.Exercised));
            Assert.False(WarrantDetailsActions.Load().ExerciseWarrantEnabled, "ExerciseWarrantEnabled");
        }

        [Test]
        [Priority(2)]
        public void WarrantEditExercise_TC20742()
        {
            var number = 42;
            var sharePrice = 42;
            var newSharePrice = 55;
            var issueDate = DateTime.Today;
            var expirationDate = issueDate.AddYears(1);
            var shares = StaticRandom.GetInt(100, 1000);

            NewWarrant.Reload();
            Warrants list = null;
            try
            {
                list = NewWarrant.Create(equityHolder.EquityHolderCode, securityName, number, sharePrice, shares, issueDate, expirationDate);
            }
            catch (EquityHolderNotFoundException)
            {
                Assume.That(false, "Bug 33790:UX - New Warrant participant list does not update from the server when filtering");
            }
            TestTemporaryEntities.QueueDisposal(c => DeleteWarrant(c, securityName, shares, equityHolder));
            list.OpenWarrant(equityHolder.LastName, securityName, shares.ToString());
            var warrantDetailPage = WarrantDetailsActions.ExerciseWarrant().EnterExpirationDate(expirationDate).Save();
            var certificateNumber = warrantDetailPage.CertificateNumber;
            Assert.That(certificateNumber, Is.Not.Empty);

            var transactionDetailPage = SecurityTransactionsList.Load().FilterByAndOpen(SecurityTransactionsList.Column.CertificateNumber, certificateNumber);
            transactionDetailPage.EnterSharePrice(newSharePrice);
            SecurityTransactionDetailsActions.SaveAndExit();

            transactionDetailPage = SecurityTransactionsList.Load().FilterByAndOpen(SecurityTransactionsList.Column.CertificateNumber, certificateNumber);
            Assert.That(transactionDetailPage.SharePrice, Is.EqualTo(newSharePrice));
        }

        [Test]
        public void WarrantCreateFractionalShares()
        {
            var number = StaticRandom.GetInt(1000, 10000000);
            var shares = StaticRandom.GetDecimal(100, 1000);

            NewWarrant.Reload();
            try
            {
                NewWarrant.Create(equityHolder.EquityHolderCode, securityName, number, 35, shares, DateTime.Today, DateTime.Today);
            }
            catch (EquityHolderNotFoundException)
            {
                Assert.Inconclusive("Bug 33790: UX - New Warrant participant list does not update from the server when filtering");
                throw;
            }
            TestTemporaryEntities.QueueDisposal(c => DeleteWarrant(c, securityName, shares, equityHolder));

            Warrants.Load();
            Warrants.Filter(equityHolder.LastName, securityName, shares.ToString());
            Assert.That(Warrants.Grid.Count, Is.EqualTo(1));
            Assert.That(Warrants.Grid.GetData().Rows[0].DecimalField(Warrants.Column.Shares), Is.EqualTo(shares).Within(1e-3));

            var warrantDetailPage = Warrants.OpenWarrant(0);
            Assert.That(warrantDetailPage.NumberOfSharesAsDecimal, Is.EqualTo(shares).Within(1e-8));
        }

        [Test]
        public void WarrantEditFractionalShares()
        {
            var number = StaticRandom.GetInt(1000, 10000000);
            var shares = StaticRandom.GetDecimal(100, 1000);

            var warrant = TransactionFactory.CreateWarrant(equityHolder, TestData.SecurityId.OptionShares, number);
            warrant.Id = TestTemporaryEntities.CreateWarrant(warrant);

            var warrantDetailPage = new WarrantDetails(Driver, warrant.Id, SecuredPage).Load();
            warrantDetailPage.EnterNumberOfShares(shares);
            warrantDetailPage.Actions.Save();

            warrantDetailPage.Reload();
            Assert.That(warrantDetailPage.NumberOfSharesAsDecimal, Is.EqualTo(shares).Within(1e-8));
        }

        private static ISaveResult DeleteWarrant(WebApiClient apiClient, string securityName, decimal shares, EquityHolder equityHolder)
        {
            var warrants = apiClient.GetWarrants().Where(x =>
                x.UnderlyingSecurityName == securityName &&
                x.NumberOfShares == shares &&
                x.OwnerName.Contains(equityHolder.LastName)
            );

            return apiClient.DeleteWarrant(warrants.Single().Id).CheckSuccess();
        }
    }
}
