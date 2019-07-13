using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using SecurityTransactionsList = EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs.SecurityTransactionsList;

namespace EM.Tests.UI.Admin.Transactions
{
    public class Warrants : BaseDiabloTest
    {
        string equityHolderCode = TestData.EquityHolderCode.Lcalresien;
        string equityHolderLastName = TestData.EquityHolderName.Calresien;
        string securityName = TestData.SecurityName.OptionShares;

        int shares;

        [SetUp]
        public void SetUp()
        {
            shares = StaticRandom.GetInt(100, 1000);
        }

        [TearDown]
        public void TearDown()
        {
            var warrants = ApiClient.GetWarrants().Where(x =>
                x.UnderlyingSecurityName == securityName &&
                x.NumberOfShares == shares &&
                x.OwnerName.Contains(equityHolderLastName)
            );

            foreach (var warrant in warrants)
            {
                ApiClient.DeleteWarrant(warrant.Id).CheckSuccess();
            }
        }

        [Test]
        [Priority(2)]
        public void WarrantCreate_TC15859()
        {
            var number = 42;
            var sharePrice = 42;
            var issueDate = DateTime.Today;
            var expirationDate = DateTime.Today;

            var list = NewWarrant.Load()
                .Create(equityHolderCode, securityName, number, sharePrice, shares, issueDate, expirationDate);
            list.Filter(equityHolderLastName, securityName, shares.ToString());
            Assert.AreEqual(1, list.Grid.Count);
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

            var list = NewWarrant.Load()
                .Create(equityHolderCode, securityName, number, sharePrice, shares, issueDate, expirationDate);
            list.Filter(equityHolderLastName, securityName, shares.ToString());
            Assert.AreEqual(1, list.Grid.Count);

            Warrants.Grid.SelectAll();
            WarrantsListActions.DeleteSelectedAndConfirm();

            DashboardPage.Load();
            Warrants.Load().Filter(equityHolderLastName, securityName, shares.ToString());
            Assert.AreEqual(0, list.Grid.Count);
        }

        [Test]
        [Priority(2)]
        public void WarrantExercise_TC15861()
        {
            var number = 42;
            var sharePrice = 42;
            var issueDate = DateTime.Today;
            var expirationDate = issueDate.AddYears(1);

            var list = NewWarrant.Load()
                .Create(equityHolderCode, securityName, number, sharePrice, shares, issueDate, expirationDate);
            var detail = list.OpenWarrant(equityHolderLastName, securityName, shares.ToString());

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

            var list = NewWarrant.Load().Create(equityHolderCode, securityName, number, sharePrice, shares, issueDate, expirationDate);
            list.OpenWarrant(equityHolderLastName, securityName, shares.ToString());
            var warrantDetailPage = WarrantDetailsActions.ExerciseWarrant().EnterExpirationDate(expirationDate).Save();
            var certificateNumber = warrantDetailPage.CertificateNumber;
            Assert.That(certificateNumber, Is.Not.Empty);

            var transactionDetailPage = SecurityTransactionsList.Load().FilterAndOpen(SecurityTransactionsList.Column.CertificateNumber, certificateNumber);
            transactionDetailPage.EnterSharePrice(newSharePrice);
            SecurityTransactionDetailsActions.SaveAndExit();

            transactionDetailPage = SecurityTransactionsList.Load().FilterAndOpen(SecurityTransactionsList.Column.CertificateNumber, certificateNumber);
            Assert.AreEqual(newSharePrice, transactionDetailPage.SharePrice);
        }
    }
}
