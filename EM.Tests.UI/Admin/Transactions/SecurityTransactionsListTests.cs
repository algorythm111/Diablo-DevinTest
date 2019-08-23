using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class SecurityTransactionsListTests : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void SecurityTransactionListFilterByName_TC16259()
        {
            var name = ApiClient.GetEquityHolder(TestData.EquityHolderId.Cchewbaca).LastName;

            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.NAME, name);
            var column = SecurityTransactionsList.Grid.GetColumn(SecurityTransactionsList.Column.NAME);
            Assert.That(column, Is.All.Contains(name));
        }

        [Test]
        [Priority(2)]
        public void SecurityTransactionListFilterByIssueType_TC16261()
        {
            SecurityTransactionsList.Load();
            var filter = SecurityTransactionsList.Grid.GetFilter(SecurityTransactionsList.Column.IssueType);
            foreach (var value in filter.Options)
            {
                SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.IssueType, value);
                var column = SecurityTransactionsList.Grid.GetColumn(SecurityTransactionsList.Column.IssueType);
                Assert.That(column, Is.All.EqualTo(value));
            }
        }

        [Test]
        [Priority(2)]
        public void SecurityTransactionListRemoveFilter_TC16262()
        {
            var equityHolderCode = TestData.EquityHolderCode.Cchewbaca;

            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, equityHolderCode);
            var row = SecurityTransactionsList.Grid.GetRow(0);
            var certNumber = row[SecurityTransactionsList.Column.CertificateNumber];
            var issueType = row[SecurityTransactionsList.Column.IssueType];
            var sharesIssued = row[SecurityTransactionsList.Column.SharesIssued];

            var filter = new Dictionary<string, string[]>()
            {
                { SecurityTransactionsList.Column.ParticipantId, new [] { equityHolderCode } },
                { SecurityTransactionsList.Column.CertificateNumber, new [] { certNumber } },
                { SecurityTransactionsList.Column.IssueType, new [] { issueType } },
                { SecurityTransactionsList.Column.SharesIssued, new [] { sharesIssued } },
            };
            SecurityTransactionsList.Grid.FilterReset(filter);

            Assert.Multiple(() =>
            {
                Assert.That(SecurityTransactionsList.Grid.GetColumn(SecurityTransactionsList.Column.ParticipantId), Is.All.EqualTo(equityHolderCode));
                Assert.That(SecurityTransactionsList.Grid.GetColumn(SecurityTransactionsList.Column.CertificateNumber), Is.All.EqualTo(certNumber));
                Assert.That(SecurityTransactionsList.Grid.GetColumn(SecurityTransactionsList.Column.IssueType), Is.All.EqualTo(issueType));
                Assert.That(SecurityTransactionsList.Grid.GetColumn(SecurityTransactionsList.Column.SharesIssued), Is.All.EqualTo(sharesIssued));
            });

            SecurityTransactionsList.Grid.FilterReset();

            Assert.Multiple(() =>
            {
                Assert.That(SecurityTransactionsList.Grid.GetColumn(SecurityTransactionsList.Column.ParticipantId), Is.All.Some.Not.EqualTo(equityHolderCode));
                Assert.That(SecurityTransactionsList.Grid.GetColumn(SecurityTransactionsList.Column.CertificateNumber), Is.All.Some.Not.EqualTo(certNumber));
                Assert.That(SecurityTransactionsList.Grid.GetColumn(SecurityTransactionsList.Column.IssueType), Is.All.Some.Not.EqualTo(issueType));
                Assert.That(SecurityTransactionsList.Grid.GetColumn(SecurityTransactionsList.Column.SharesIssued), Is.All.Some.Not.EqualTo(sharesIssued));
            });
        }

        [Test]
        [Priority(2)]
        public void SecurityTransactionListSelectAll_TC16263()
        {
            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.SelectAll();
            Assert.That(SecurityTransactionsList.Grid.IsAllSelected);
            for (int i = 0; i < SecurityTransactionsList.Grid.Count; i++)
            {
                Assert.That(SecurityTransactionsList.Grid.IsRowSelected(i));
            }

            SecurityTransactionsList.Grid.DeselectAll();
            Assert.That(SecurityTransactionsList.Grid.IsAllSelected, Is.False);
            for (int i = 0; i < SecurityTransactionsList.Grid.Count; i++)
            {
                Assert.That(SecurityTransactionsList.Grid.IsRowSelected(i), Is.False);
            }
        }

        [Test]
        [Priority(2)]
        public void SecurityTransactionCancelMultiple_TC16263()
        {
            const int transactionNumber = 3;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var securityTransactions = Enumerable.Range(0, transactionNumber).Select(i =>
            {
                var securityTransaction = TransactionFactory.CreateSecurityTransaction(equityHolder, security);
                securityTransaction.Id = TestTemporaryEntities.CreateSecurityTransactions(securityTransaction);
                return securityTransaction;
            }).ToList();

            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SecurityTransactionsList.Grid, Has.Count.EqualTo(transactionNumber));
            SecurityTransactionsList.Grid.SelectAllWhereEquals(SecurityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            SecurityTransactionsListActions.CancelSelected(DateTime.Today);

            foreach (var securityTransaction in securityTransactions)
            {
                var securityTransactionDetail = new SecurityTransactionDetails(Driver, SecuredPage, securityTransaction.Id.ToString());
                securityTransactionDetail.Load();
                Assert.That(securityTransactionDetail.Status, Is.EqualTo(IssueStatus.Cancelled));
            }
        }

        [Test]
        [Priority(2)]
        public void SecurityTransactionDeleteMultiple_TC16263()
        {
            const int transactionNumber = 3;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var securityTransactions = Enumerable.Range(0, transactionNumber).Select(i =>
            {
                var securityTransaction = TransactionFactory.CreateSecurityTransaction(equityHolder, security);
                var result = ApiClient.CreateSecurityTransaction(securityTransaction).CheckSuccess();
                securityTransaction.Id = result.CreatedIds.Single();
                return securityTransaction;
            }).ToList();

            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SecurityTransactionsList.Grid, Has.Count.EqualTo(transactionNumber));
            SecurityTransactionsList.Grid.SelectAllWhereEquals(SecurityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            SecurityTransactionsListActions.DeleteSelectedAndConfirm();

            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SecurityTransactionsList.Grid, Has.Count.Zero);
        }

        [Test]
        [Priority(2)]
        public void SecurityTransactionFilterByCertificateNumberAlphaCharacters_TC31474()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.CertificatePrefix = StaticRandom.GetString().Substring(0, 5).ToUpper();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var securityTransaction = TransactionFactory.CreateSecurityTransaction(equityHolder, security);
            securityTransaction.Id = TestTemporaryEntities.CreateSecurityTransactions(securityTransaction);

            var column = SecurityTransactionsList.Column.CertificateNumber;

            SecurityTransactionsList.Reload();
            SecurityTransactionsList.Grid.FilterReset(column, security.CertificatePrefix);
            Assert.That(SecurityTransactionsList.Grid, Has.Count.AtLeast(1));
            Assert.That(SecurityTransactionsList.Grid.GetColumn(column), Is.All.StartWith(security.CertificatePrefix));
        }

        [Priority(2)]
        [TestCase(31837, "CERTIFICATE NUMBER", "Treasury")]
        public void SecurityTransactionFilter(int TC, string column, string data)
        {
            var grid = SecurityTransactionsList.Load().Grid;
            grid.FilterReset(column, data);
            var filtered = grid.GetColumn(column);
            Assert.That(filtered, Is.Not.Empty);
            Assert.That(filtered, Is.All.EqualTo(data));
        }

        [Test]
        [Priority(1)]
        public void SecurityTransactionListFilterById_TC31841()
        {
            var codePart1 = StaticRandom.GetDigits(6);
            var codePart2 = StaticRandom.GetUppercaseLatinLetters(6);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.EquityHolderCode = codePart1 + codePart2;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            SecurityTransactionsList.Reload();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, codePart1);
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));

            SecurityTransactionsList.Reload();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, codePart2);
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));
        }
    }
}
