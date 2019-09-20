using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Securities.Enums;
using System.Globalization;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.BusinessLogic.Plans.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;

namespace EM.Tests.UI.Admin.Transactions.SeedCapital
{
    public class SeedCapitalIssuances : BaseDiabloTest
    {
        [TestCase(44690, SecurityType.Safe, 1, GrantActionSetup.None)]
        [TestCase(44690, SecurityType.Safe, 2, GrantActionSetup.Acknowledgement)]
        [TestCase(44690, SecurityType.Safe, 3, GrantActionSetup.AcceptanceRequested)]
        [TestCase(44690, SecurityType.Safe, 4, GrantActionSetup.AcceptanceRequired)]
        [TestCase(44691, SecurityType.ConvertibleDebt, 1, GrantActionSetup.None)]
        [TestCase(44691, SecurityType.ConvertibleDebt, 2, GrantActionSetup.Acknowledgement)]
        [TestCase(44691, SecurityType.ConvertibleDebt, 3, GrantActionSetup.AcceptanceRequested)]
        [TestCase(44691, SecurityType.ConvertibleDebt, 4, GrantActionSetup.AcceptanceRequired)]
        public void CreateSeedCapitalIssuance(int tc, SecurityType securityType, int principalIssued, GrantActionSetup grantActionSetup)
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assert.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var issueDate = DateTime.Today.AddMonths(-12);
            var conversionSecurity = TestData.SecurityName.OptionShares;
            var interestRate = 5.5m;
            var interestStartDate = DateTime.Today.AddMonths(-6);
            var discount = 3.25m;
            var valuationCap = 800;

            var grantPackageCodeLookup = LookupFactory.CreateLookup(LookupCategory.GrantPackageCode, GetNextName(), GetNextName());
            grantPackageCodeLookup.Id = TestTemporaryEntities.CreateLookup(grantPackageCodeLookup);

            var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, securityType, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            SeedCapitalTransactionsList.Load();
            var newIssuanceParticipant = SeedCapitalTransactionsList.Actions.NewSeedCapitalIssuance();

            newIssuanceParticipant.Select(equityHolder.EquityHolderCode);
            var newIssuanceDetail = newIssuanceParticipant.Next();

            newIssuanceDetail.SelectSecurity(seedCapital.SecurityName);
            newIssuanceDetail.EnterIssueDate(issueDate);
            newIssuanceDetail.EnterPrincipalIssued(principalIssued);
            newIssuanceDetail.SelectConversionSecurity(conversionSecurity);
            if (securityType == SecurityType.ConvertibleDebt)
            {
                newIssuanceDetail.EnterInterestRate(interestRate);
                newIssuanceDetail.EnterInterestStartDate(interestStartDate);
            }
            newIssuanceDetail.EnterDiscountPercentage(discount);
            newIssuanceDetail.EnterValuationCap(valuationCap);
            newIssuanceDetail.SelectGrantActionSetupCode(grantActionSetup);
            newIssuanceDetail.SelectGrantPackageCode(grantPackageCodeLookup.Value);
            var newIssuanceConfirm = newIssuanceDetail.Next();

            var item = newIssuanceConfirm.Items.Single();
            Assert.That(item.Name, Is.EqualTo(equityHolder.DisplayName));
            Assert.That(item.IssueDate, Is.EqualTo(issueDate));
            Assert.That(item.PrincipalIssued, Is.EqualTo(principalIssued));
            Assert.That(item.DiscountPercentage, Is.EqualTo(discount));
            if (securityType == SecurityType.ConvertibleDebt)
                Assert.That(item.InterestRate, Is.EqualTo(interestRate));
            Assert.That(item.ErrorInfo, Is.Empty);
            newIssuanceConfirm.Create();

            SeedCapitalTransactionsList.Load();
            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(1));
            var row = SeedCapitalTransactionsList.Grid.GetData().Rows[0];
            Assert.That(row.StringField(SeedCapitalTransactionsList.Column.Name), Is.EqualTo(equityHolder.DisplayName.Trim()));
            Assert.That(row.StringField(SeedCapitalTransactionsList.Column.ParticipantId), Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(row.DecimalField(SeedCapitalTransactionsList.Column.PrincipalIssued), Is.EqualTo(principalIssued));
            Assert.That(row.DateField(SeedCapitalTransactionsList.Column.IssueDate), Is.EqualTo(issueDate));
            if (securityType == SecurityType.ConvertibleDebt)
            {
                Assert.That(decimal.Parse(row.StringField(SeedCapitalTransactionsList.Column.InterestRate).Replace("%", ""), NumberStyles.AllowDecimalPoint), Is.EqualTo(interestRate));
                Assert.That(row.DateField(SeedCapitalTransactionsList.Column.InterestStartDate), Is.EqualTo(interestStartDate));
            }
            Assert.That(row.EnumField<SeedCapitalSecurityIssueStatus>(SeedCapitalTransactionsList.Column.IssueStatus), Is.EqualTo(SeedCapitalSecurityIssueStatus.Pending));
            Assert.That(row.StringField(SeedCapitalTransactionsList.Column.ConversionSecurity), Is.EqualTo(conversionSecurity));
            Assert.That(row.StringField(SeedCapitalTransactionsList.Column.SecurityName), Is.EqualTo(seedCapital.SecurityName));
            var issuanceDetail = SeedCapitalTransactionsList.Open(0);

            var issuanceId = issuanceDetail.Id;
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteSeedCapitalTransaction(issuanceId));

            Assert.That(issuanceDetail.ParticipantName, Is.EqualTo(equityHolder.DisplayName.Trim()));
            Assert.That(issuanceDetail.ParticipantId, Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(issuanceDetail.PrincipalIssued, Is.EqualTo(principalIssued));
            Assert.That(issuanceDetail.DateIssued, Is.EqualTo(issueDate));
            Assert.That(issuanceDetail.ConversionSecurity, Is.EqualTo(conversionSecurity));
            if (securityType == SecurityType.ConvertibleDebt)
            {
                Assert.That(issuanceDetail.InterestRate, Is.EqualTo(interestRate));
                Assert.That(issuanceDetail.InterestStartDate, Is.EqualTo(interestStartDate));
            }
            Assert.That(issuanceDetail.SecurityName, Is.EqualTo(seedCapital.SecurityName));
            Assert.That(issuanceDetail.DiscountPercentage, Is.EqualTo(discount));
            Assert.That(issuanceDetail.ValuationCap, Is.EqualTo(valuationCap));
        }

        [TestCase(SecurityType.ConvertibleDebt)]
        [TestCase(SecurityType.Safe)]
        public void UpdateSeedCapitalIssuance(SecurityType securityType)
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assert.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var issueDate = DateTime.Today.AddMonths(-12);
            var boardApprovalDate = DateTime.Today.AddMonths(-15);
            var principalIssued = 7;
            var conversionSecurity = TestData.SecurityName.OptionShares;
            var interestRate = 5.5m;
            var interestStartDate = DateTime.Today.AddMonths(-6);
            var discount = 3.25m;
            var valuationCap = 800;

            var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, securityType, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var issuance = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, equityHolder.Id, GetNextName());
            issuance.Id = TestTemporaryEntities.CreateSeedCapitalIssuance(issuance);

            var issuanceDetail = new SeedCapitalTransactionDetail(Driver, issuance.Id, SecuredPage).Load();
            issuanceDetail.EnterDateIssued(issueDate);
            issuanceDetail.EnterBoardApprovalDate(boardApprovalDate);
            issuanceDetail.EnterPrincipalIssued(principalIssued);
            issuanceDetail.SelectConversionSecurity(conversionSecurity);
            if (securityType == SecurityType.ConvertibleDebt)
            {
                issuanceDetail.EnterInterestRate(interestRate);
                issuanceDetail.EnterInterestStartDate(interestStartDate);
            }
            issuanceDetail.EnterDiscountPercentage(discount);
            issuanceDetail.EnterValuationCap(valuationCap);
            issuanceDetail.Actions.Save();

            SeedCapitalTransactionsList.Load();
            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(1));
            var row = SeedCapitalTransactionsList.Grid.GetData().Rows[0];
            Assert.That(row.StringField(SeedCapitalTransactionsList.Column.Name), Is.EqualTo(equityHolder.DisplayName.Trim()));
            Assert.That(row.StringField(SeedCapitalTransactionsList.Column.ParticipantId), Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(row.DecimalField(SeedCapitalTransactionsList.Column.PrincipalIssued), Is.EqualTo(principalIssued));
            Assert.That(row.DateField(SeedCapitalTransactionsList.Column.IssueDate), Is.EqualTo(issueDate));
            if (securityType == SecurityType.ConvertibleDebt)
            {
                Assert.That(row.DateField(SeedCapitalTransactionsList.Column.InterestStartDate), Is.EqualTo(interestStartDate));
                Assert.That(decimal.Parse(row.StringField(SeedCapitalTransactionsList.Column.InterestRate).Replace("%", ""), NumberStyles.AllowDecimalPoint), Is.EqualTo(interestRate));
            }
            else
            {
                Assert.That(row.StringField(SeedCapitalTransactionsList.Column.InterestStartDate), Is.Empty);
                Assert.That(row.StringField(SeedCapitalTransactionsList.Column.InterestRate), Is.Empty);
            }
            Assert.That(row.EnumField<SeedCapitalSecurityIssueStatus>(SeedCapitalTransactionsList.Column.IssueStatus), Is.EqualTo(SeedCapitalSecurityIssueStatus.Pending));
            Assert.That(row.StringField(SeedCapitalTransactionsList.Column.ConversionSecurity), Is.EqualTo(conversionSecurity));
            Assert.That(row.StringField(SeedCapitalTransactionsList.Column.SecurityName), Is.EqualTo(seedCapital.SecurityName));
            issuanceDetail = SeedCapitalTransactionsList.Open(0);

            Assert.That(issuanceDetail.ParticipantName, Is.EqualTo(equityHolder.DisplayName.Trim()));
            Assert.That(issuanceDetail.ParticipantId, Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(issuanceDetail.PrincipalIssued, Is.EqualTo(principalIssued));
            Assert.That(issuanceDetail.DateIssued, Is.EqualTo(issueDate));
            Assert.That(issuanceDetail.BoardApprovalDate, Is.EqualTo(boardApprovalDate));
            if (securityType == SecurityType.ConvertibleDebt)
            {
                Assert.That(issuanceDetail.InterestStartDate, Is.EqualTo(interestStartDate));
                Assert.That(issuanceDetail.InterestRate, Is.EqualTo(interestRate));
            }
            Assert.That(issuanceDetail.ConversionSecurity, Is.EqualTo(conversionSecurity));
            Assert.That(issuanceDetail.SecurityName, Is.EqualTo(seedCapital.SecurityName));
            Assert.That(issuanceDetail.DiscountPercentage, Is.EqualTo(discount));
            Assert.That(issuanceDetail.ValuationCap, Is.EqualTo(valuationCap));
        }

        [TestCase(SecurityType.ConvertibleDebt)]
        [TestCase(SecurityType.Safe)]
        public void ActivateSeedCapitalIssuance(SecurityType securityType)
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assert.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, securityType, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var issuance = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, equityHolder.Id, GetNextName());
            issuance.Id = TestTemporaryEntities.CreateSeedCapitalIssuance(issuance);

            SeedCapitalTransactionsList.Reload();
            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(1));
            Assert.That(SeedCapitalTransactionsList.Grid.GetColumnOfEnums<SeedCapitalSecurityIssueStatus>(SeedCapitalTransactionsList.Column.IssueStatus).Single(),
                Is.EqualTo(SeedCapitalSecurityIssueStatus.Pending));
            SeedCapitalTransactionsList.Grid.SelectRow(0);
            SeedCapitalTransactionsList.Actions.ActivateSelectedPendingAndConfirm();

            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SeedCapitalTransactionsList.Grid.GetColumnOfEnums<SeedCapitalSecurityIssueStatus>(SeedCapitalTransactionsList.Column.IssueStatus).Single(),
                Is.EqualTo(SeedCapitalSecurityIssueStatus.Active));
        }

        [TestCase(SecurityType.ConvertibleDebt)]
        [TestCase(SecurityType.Safe)]
        public void SeedCapitalConvertToStock(SecurityType securityType)
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assert.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, securityType, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var issuance = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, equityHolder.Id, GetNextName());
            issuance.Id = TestTemporaryEntities.CreateSeedCapitalIssuance(issuance);

            SeedCapitalTransactionsList.Reload();
            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(1));
            SeedCapitalTransactionsList.Grid.SelectRow(0);
            SeedCapitalTransactionsList.Actions.ActivateSelectedPendingAndConfirm();

            var newSeedCapitalConversionIssuance = SeedCapitalTransactionsList.Actions.ConvertToStock();
            newSeedCapitalConversionIssuance.SelectByParticipantCode(equityHolder.EquityHolderCode);

            var newSeedCapitalConversionDetails = newSeedCapitalConversionIssuance.Next();
            Assert.That(newSeedCapitalConversionDetails.Items, Has.One.Items);
            Assert.That(newSeedCapitalConversionDetails.Items.Single().Name, Is.EqualTo(equityHolder.DisplayName));
            Assert.That(newSeedCapitalConversionDetails.Items.Single().SeedCapitalNumber, Is.EqualTo(seedCapital.SeedCapitalStartingNumber));
            Assert.That(newSeedCapitalConversionDetails.Items.Single().PricePerShare, Is.EqualTo(issuance.ConversionPrice));
            Assert.That(newSeedCapitalConversionDetails.Items.Single().AdditionalConversionCost, Is.EqualTo(issuance.AdditionalConversionCost));
            Assert.That(newSeedCapitalConversionDetails.Items.Single().ConversionSecurity, Is.EqualTo(TestData.SecurityName.AwardShares));
            newSeedCapitalConversionDetails.Items.Single().EnterConversionDate(DateTime.Today);
            newSeedCapitalConversionDetails.Items.Single().EnterApprovalDate(DateTime.Today);

            var newSeedCapitalConversionConfirm = newSeedCapitalConversionDetails.Next();
            Assert.That(newSeedCapitalConversionConfirm.Items, Has.One.Items);
            Assert.That(newSeedCapitalConversionConfirm.Items.Single().EquityHolderName, Is.EqualTo(equityHolder.DisplayName));
            Assert.That(newSeedCapitalConversionConfirm.Items.Single().SeedCapitalNumber, Is.EqualTo(seedCapital.SeedCapitalStartingNumber));
            Assert.That(newSeedCapitalConversionConfirm.Items.Single().Principal, Is.EqualTo(issuance.PrincipalIssued));
            Assert.That(newSeedCapitalConversionConfirm.Items.Single().DiscountPurchasePrice, Is.EqualTo(issuance.ConversionPrice * (1 - issuance.DiscountPercentage / 100m)));
            var numShares = newSeedCapitalConversionConfirm.Items.Single().ConversionShares;

            var securityTransactionList = newSeedCapitalConversionConfirm.Convert();
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteSeedCapitalConversion(issuance.Id));

            //securityTransactionList.FilterByParticipantAndType(equityHolder.EquityHolderCode, IssueType.ConversionSecurity);
            securityTransactionList.FilterByParticipant(equityHolder.EquityHolderCode);
            var securityTransactionPage = securityTransactionList.Open(0);
            Assert.That(securityTransactionPage.SecurityIssued, Is.EqualTo(TestData.SecurityName.AwardShares));
            Assert.That(securityTransactionPage.IssueDate, Is.EqualTo(DateTime.Today));
            Assert.That(securityTransactionPage.IssueType, Is.EqualTo(IssueType.ConversionSecurity));
            Assert.That(securityTransactionPage.SharesIssued, Is.EqualTo(numShares));

            var issuancePage = new SeedCapitalTransactionDetail(Driver, issuance.Id, SecuredPage).Load();
            Assert.That(issuancePage.EventDate, Is.EqualTo(DateTime.Today));
            Assert.That(issuancePage.IssueType, Is.EqualTo(IssueType.ConversionSecurity));
            Assert.That(issuancePage.ConversionSecurity, Is.EqualTo(TestData.SecurityName.AwardShares));
            Assert.That(issuancePage.TotalSharesConverted, Is.EqualTo(numShares));
        }

        [TestCase(SecurityType.ConvertibleDebt, false)]
        [TestCase(SecurityType.Safe, true)]
        public void DeleteSeedCapitalIssuance(SecurityType securityType, bool activate)
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assert.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, securityType, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var issuance = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, equityHolder.Id, GetNextName());
            issuance.Id = ApiClient.CreateSeedCapitalTransaction(issuance).CreatedId();

            if (activate)
            {
                SeedCapitalTransactionsList.Reload();
                SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
                Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(1));
                SeedCapitalTransactionsList.Grid.SelectRow(0);
                SeedCapitalTransactionsList.Actions.ActivateSelectedPendingAndConfirm();
            }

            SeedCapitalTransactionsList.Reload();
            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(1));
            SeedCapitalTransactionsList.Grid.SelectRow(0);
            SeedCapitalTransactionsList.Actions.DeleteSelectedAndConfirm();

            SeedCapitalTransactionsList.Reload();
            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(0));
        }

        [TestCase(SecurityType.ConvertibleDebt)]
        [TestCase(SecurityType.Safe)]
        public void DeletingConvertedSeedCapitalIssuance(SecurityType securityType)
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assert.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, securityType, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var issuance = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, equityHolder.Id, GetNextName());
            issuance.Id = ApiClient.CreateSeedCapitalTransaction(issuance).CreatedId();
            ApiClient.ActivateSeedCapitalTransaction(issuance.Id);

            var conversion = SeedCapitalFactory.CreateSeedCapitalConversion(issuance, seedCapital);
            conversion.Id = ApiClient.CreateSeedCapitalConversion(conversion).CreatedIds.Last();

            SecurityTransactionsList.Reload();
            SecurityTransactionsList.FilterByParticipant(equityHolder.EquityHolderCode);
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));

            SeedCapitalTransactionsList.Reload();
            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(1));
            SeedCapitalTransactionsList.Grid.SelectRow(0);
            SeedCapitalTransactionsList.Actions.DeleteSelectedAndConfirm();

            SeedCapitalTransactionsList.Reload();
            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(0));

            SecurityTransactionsList.Reload();
            SecurityTransactionsList.FilterByParticipant(equityHolder.EquityHolderCode);
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(0));
        }

        [TestCase(SecurityType.ConvertibleDebt)]
        [TestCase(SecurityType.Safe)]
        public void ReverseSeedCapitalConversion(SecurityType securityType)
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assert.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, securityType, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var issuance = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, equityHolder.Id, GetNextName());
            issuance.Id = ApiClient.CreateSeedCapitalTransaction(issuance).CreatedId();
            ApiClient.ActivateSeedCapitalTransaction(issuance.Id);

            var conversion = SeedCapitalFactory.CreateSeedCapitalConversion(issuance, seedCapital);
            conversion.Id = ApiClient.CreateSeedCapitalConversion(conversion).CreatedIds.Last();

            var issuancePage = new SeedCapitalTransactionDetail(Driver, issuance.Id, SecuredPage).Load();
            Assert.That(issuancePage.IssueType, Is.EqualTo(IssueType.ConversionSecurity));

            SecurityTransactionsList.Reload();
            SecurityTransactionsList.FilterByParticipant(equityHolder.EquityHolderCode);
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(1));

            SeedCapitalTransactionsList.Reload();
            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(1));
            Assert.That(SeedCapitalTransactionsList.Grid.GetColumnOfEnums<SeedCapitalSecurityIssueStatus>(SeedCapitalTransactionsList.Column.IssueStatus).Single(),
                Is.EqualTo(SeedCapitalSecurityIssueStatus.Converted));
            SeedCapitalTransactionsList.Grid.SelectRow(0);
            SeedCapitalTransactionsList.Actions.ReverseConversionAndConfirm();

            SeedCapitalTransactionsList.Reload();
            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(1));
            Assert.That(SeedCapitalTransactionsList.Grid.GetColumnOfEnums<SeedCapitalSecurityIssueStatus>(SeedCapitalTransactionsList.Column.IssueStatus).Single(),
                Is.EqualTo(SeedCapitalSecurityIssueStatus.Active));

            issuancePage = SeedCapitalTransactionsList.Open(0);
            Assert.That(issuancePage.IssueType, Is.Null);

            SecurityTransactionsList.Reload();
            SecurityTransactionsList.FilterByParticipant(equityHolder.EquityHolderCode);
            Assert.That(SecurityTransactionsList.Grid.Count, Is.EqualTo(0));
        }

        [TestCase(SecurityType.ConvertibleDebt)]
        [TestCase(SecurityType.Safe)]
        public void CreateAndReverseMultipleSeedCapitalConversions(SecurityType securityType)
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assert.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var equityHolderNamePrefix = GetNextName();

            var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, securityType, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var equityHolder1 = EquityHolderFactory.CreateEquityHolder(CompanyId, equityHolderNamePrefix + "A");
            equityHolder1.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder1);

            var equityHolder2 = EquityHolderFactory.CreateEquityHolder(CompanyId, equityHolderNamePrefix + "B");
            equityHolder2.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder2);

            // Create two seed capital issuances for two different equity holders
            var issuance1 = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, equityHolder1.Id, GetNextName());
            issuance1.Id = TestTemporaryEntities.CreateSeedCapitalIssuance(issuance1);

            var issuance2 = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, equityHolder2.Id, GetNextName());
            issuance2.Id = TestTemporaryEntities.CreateSeedCapitalIssuance(issuance2);

            // Activate the issuances 
            SeedCapitalTransactionsList.Reload();
            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolderNamePrefix);
            Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(2));
            SeedCapitalTransactionsList.Grid.SelectAll();
            SeedCapitalTransactionsList.Actions.ActivateSelectedPendingAndConfirm();

            // Select both issuances and convert them to stock
            var newSeedCapitalConversionIssuance = SeedCapitalTransactionsList.Actions.ConvertToStock();
            newSeedCapitalConversionIssuance.SelectByParticipantCode(equityHolder1.EquityHolderCode, equityHolder2.EquityHolderCode);

            var newSeedCapitalConversionDetails = newSeedCapitalConversionIssuance.Next();
            Assert.That(newSeedCapitalConversionDetails.Items, Has.Exactly(2).Items);
            Assert.That(newSeedCapitalConversionDetails.Items.Select(x => x.Name), Is.EquivalentTo(new[] { equityHolder1.DisplayName, equityHolder2.DisplayName }));
            newSeedCapitalConversionDetails.Items[0].EnterConversionDate(DateTime.Today);
            newSeedCapitalConversionDetails.Items[1].EnterConversionDate(DateTime.Today);

            var newSeedCapitalConversionConfirm = newSeedCapitalConversionDetails.Next();
            Assert.That(newSeedCapitalConversionConfirm.Items, Has.Exactly(2).Items);
            Assert.That(newSeedCapitalConversionConfirm.Items.Select(x => x.EquityHolderName), Is.EquivalentTo(new[] { equityHolder1.DisplayName, equityHolder2.DisplayName }));

            // There should be two conversions in the security transaction list
            var securityTransactionList = newSeedCapitalConversionConfirm.Convert();
            securityTransactionList.FilterByParticipant(equityHolderNamePrefix);
            Assert.That(securityTransactionList.Grid.Count, Is.EqualTo(2));
            Assert.That(securityTransactionList.Grid.GetColumnOfEnums<IssueType>(SecurityTransactionsList.Column.IssueType),
                Has.All.EqualTo(IssueType.ConversionSecurity));

            // Issuance statuses should change to Converted
            SeedCapitalTransactionsList.Reload();
            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolderNamePrefix);
            Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(2));
            Assert.That(SeedCapitalTransactionsList.Grid.GetColumnOfEnums<SeedCapitalSecurityIssueStatus>(SeedCapitalTransactionsList.Column.IssueStatus),
                Has.All.EqualTo(SeedCapitalSecurityIssueStatus.Converted));

            // Select both issuances and reverse the conversion
            SeedCapitalTransactionsList.Grid.SelectAll();
            SeedCapitalTransactionsList.Actions.ReverseConversionAndConfirm();

            // Issuance statuses should change back to Active
            SeedCapitalTransactionsList.Grid.FilterReset(SeedCapitalTransactionsList.Column.ParticipantId, equityHolderNamePrefix);
            Assert.That(SeedCapitalTransactionsList.Grid.Count, Is.EqualTo(2));
            Assert.That(SeedCapitalTransactionsList.Grid.GetColumnOfEnums<SeedCapitalSecurityIssueStatus>(SeedCapitalTransactionsList.Column.IssueStatus),
                Has.All.EqualTo(SeedCapitalSecurityIssueStatus.Active));

            // Security transactions should be deleted
            SecurityTransactionsList.Reload();
            SecurityTransactionsList.FilterByParticipant(equityHolderNamePrefix);
            Assert.That(SecurityTransactionsList.Grid.Count, Is.Zero);
        }

        public enum SeedCapitalCashPaymentKind
        {
            Accrued,
            Amount,
            Percentage
        }

        [TestCase(SeedCapitalCashPaymentKind.Accrued)]
        [TestCase(SeedCapitalCashPaymentKind.Amount)]
        [TestCase(SeedCapitalCashPaymentKind.Percentage)]
        public void ProcessSeedCapitalCashPayment(SeedCapitalCashPaymentKind paymentKind)
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assert.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var paymentDate = DateTime.Today;
            var paymentAmount = 555;
            var paymentPercentage = 22;

            var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, SecurityType.ConvertibleDebt, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var issuance = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, equityHolder.Id, GetNextName());
            issuance.InterestPaymentMethod = InterestPaymentMethodType.PaidInCash;
            issuance.Id = TestTemporaryEntities.CreateSeedCapitalIssuance(issuance);

            issuance = ApiClient.GetSeedCapitalTransaction(issuance.Id);
            var interestAccrued = issuance.InterestAccruedToDate;
            var expectedInterestPaid =
                paymentKind == SeedCapitalCashPaymentKind.Accrued ? interestAccrued :
                paymentKind == SeedCapitalCashPaymentKind.Amount ? paymentAmount :
                interestAccrued * paymentPercentage / 100m;

            ApiClient.ActivateSeedCapitalTransaction(issuance.Id);

            var processCashRepaymentsPage = SeedCapitalTransactionsList.Load().Actions.Payments().Actions.ProcessCashRepayments();
            processCashRepaymentsPage.EnterPaymentDate(paymentDate);
            if (paymentKind == SeedCapitalCashPaymentKind.Accrued)
                processCashRepaymentsPage.PayCurrentInterestAccrued.Select();
            else
            {
                processCashRepaymentsPage.PayPartialInterest.Select();
                if (paymentKind == SeedCapitalCashPaymentKind.Amount)
                    processCashRepaymentsPage.EnterPartialInterestFixedAmount(paymentAmount);
                else
                    processCashRepaymentsPage.EnterPartialInterestPercentageAmount(paymentPercentage);
            }

            processCashRepaymentsPage.Grid.FilterReset(SeedCapitalTransactionsCreatePayments.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(processCashRepaymentsPage.Grid.Count, Is.EqualTo(1));
            var issuanceRow = processCashRepaymentsPage.Rows.Single();
            Assert.That(issuanceRow.Name, Is.EqualTo(equityHolder.DisplayName.Trim()));
            Assert.That(issuanceRow.ParticipantId, Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(issuanceRow.SeedCapitalId, Is.EqualTo(issuance.SeedCapitalIdNumber));
            Assert.That(issuanceRow.IssueDate, Is.EqualTo(issuance.DateIssued));
            Assert.That(issuanceRow.InterestAccrued, Is.EqualTo(interestAccrued).Within(0.01));
            Assert.That(issuanceRow.InterestStartDate, Is.EqualTo(issuance.InterestStartDate));
            Assert.That(issuanceRow.SecurityName, Is.EqualTo(seedCapital.SecurityName));
            Assert.That(issuanceRow.ConversionSecurity, Is.EqualTo(TestData.SecurityName.AwardShares));
            Assert.That(issuanceRow.InterestRate, Is.EqualTo(issuanceRow.InterestRate));

            processCashRepaymentsPage.Grid.SelectAll();
            var paymentsPage = processCashRepaymentsPage.SubmitPayments();

            paymentsPage.Grid.FilterReset(SeedCapitalTransactionsCreatePayments.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(paymentsPage.Grid.Count, Is.EqualTo(1));
            var paymentRow = paymentsPage.Rows.Single();
            Assert.That(paymentRow.Name, Is.EqualTo(equityHolder.DisplayName.Trim()));
            Assert.That(paymentRow.ParticipantId, Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(paymentRow.SeedCapitalId, Is.EqualTo(issuance.SeedCapitalIdNumber));
            Assert.That(paymentRow.PaymentDate, Is.EqualTo(paymentDate));
            Assert.That(paymentRow.PaymentAmount, Is.EqualTo(expectedInterestPaid).Within(0.01));
            Assert.That(paymentRow.InterestPaidInCash, Is.EqualTo(expectedInterestPaid).Within(0.01));

            var issuancePage = new SeedCapitalTransactionDetail(Driver, issuance.Id, SecuredPage).Load();
            Assert.That(issuancePage.InterestPaymentAmount, Is.EqualTo(expectedInterestPaid).Within(0.01));
            Assert.That(issuancePage.InterestAccruedToDate, Is.EqualTo(interestAccrued - expectedInterestPaid).Within(0.01));
        }

        [Test]
        public void DeleteSeedCapitalCashPayment()
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assert.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var paymentDate = DateTime.Today;
            var paymentPercentage = 35;

            var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, SecurityType.ConvertibleDebt, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var issuance = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, equityHolder.Id, GetNextName());
            issuance.InterestPaymentMethod = InterestPaymentMethodType.PaidInCash;
            issuance.Id = TestTemporaryEntities.CreateSeedCapitalIssuance(issuance);

            issuance = ApiClient.GetSeedCapitalTransaction(issuance.Id);
            var interestAccrued = issuance.InterestAccruedToDate;
            var expectedInterestPaid = interestAccrued * paymentPercentage / 100m;

            ApiClient.ActivateSeedCapitalTransaction(issuance.Id);

            var payments = SeedCapitalFactory.CreateNewSeedCapitalPaymentsForPercentage(CompanyId, paymentDate, paymentPercentage, issuance.Id);
            ApiClient.CreateSeedCapitalPayments(payments);

            var issuancePage = new SeedCapitalTransactionDetail(Driver, issuance.Id, SecuredPage).Load();
            Assert.That(issuancePage.InterestPaymentAmount, Is.EqualTo(expectedInterestPaid).Within(0.01));
            Assert.That(issuancePage.InterestAccruedToDate, Is.EqualTo(interestAccrued - expectedInterestPaid).Within(0.01));

            var paymentsPage = new SeedCapitalTransactionsPayments(Driver, SecuredPage).Load();
            paymentsPage.Grid.FilterReset(SeedCapitalTransactionsPayments.Column.ParticipantId, equityHolder.EquityHolderCode);
            Assert.That(paymentsPage.Grid.Count, Is.EqualTo(1));
            paymentsPage.Grid.SelectRow(0);
            paymentsPage.Actions.DeleteSelectedPaymentsAndConfirm();

            issuancePage = new SeedCapitalTransactionDetail(Driver, issuance.Id, SecuredPage).Load();
            Assert.That(issuancePage.InterestPaymentAmount, Is.EqualTo(0).Within(0.01));
            Assert.That(issuancePage.InterestAccruedToDate, Is.EqualTo(interestAccrued).Within(0.01));
        }

        [TestCase(SecurityType.ConvertibleDebt)]
        public void SeedCapitalConvertToStockAfterCashPayment(SecurityType securityType)
        {
            var seedCapitalEnabled = Db.GetSchemaProperty(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema, "ENABLE_SEED_CAPITAL").Equals("ON", StringComparison.InvariantCultureIgnoreCase);
            Assert.That(seedCapitalEnabled, "This test is only valid when ENABLE_SEED_CAPITAL = ON");

            var paymentDate = DateTime.Today;

            var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, securityType, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var issuance = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, equityHolder.Id, GetNextName());
            issuance.InterestPaymentMethod = InterestPaymentMethodType.PaidInCash;
            issuance.Id = TestTemporaryEntities.CreateSeedCapitalIssuance(issuance);

            ApiClient.ActivateSeedCapitalTransaction(issuance.Id);

            var payments = SeedCapitalFactory.CreateNewSeedCapitalPaymentsForInterestAccrued(CompanyId, paymentDate, issuance.Id);
            ApiClient.CreateSeedCapitalPayments(payments);

            SeedCapitalTransactionsList.Reload();
            var newSeedCapitalConversionIssuance = SeedCapitalTransactionsList.Actions.ConvertToStock();
            newSeedCapitalConversionIssuance.SelectByParticipantCode(equityHolder.EquityHolderCode);
            Assert.That(newSeedCapitalConversionIssuance.Grid.GetColumnOfDecimals(NewSeedCapitalConversionIssuance.Column.InterestAccrued).Single(), Is.Zero);

            var newSeedCapitalConversionDetails = newSeedCapitalConversionIssuance.Next();
            Assert.That(newSeedCapitalConversionDetails.Items, Has.One.Items);
            newSeedCapitalConversionDetails.Items.Single().EnterConversionDate(DateTime.Today);
            newSeedCapitalConversionDetails.Items.Single().EnterApprovalDate(DateTime.Today);

            var newSeedCapitalConversionConfirm = newSeedCapitalConversionDetails.Next();
            Assert.That(newSeedCapitalConversionConfirm.Items, Has.One.Items);
            Assert.That(newSeedCapitalConversionConfirm.Items.Single().Principal, Is.EqualTo(issuance.PrincipalIssued));
            Assert.That(newSeedCapitalConversionConfirm.Items.Single().ConversionInterest, Is.Zero);

            var issuancePage = new SeedCapitalTransactionDetail(Driver, issuance.Id, SecuredPage).Load();
            Assert.That(issuancePage.InterestAccruedToDate, Is.Zero);
            Assert.That(issuancePage.InterestConverted, Is.Zero);
        }
    }
}
