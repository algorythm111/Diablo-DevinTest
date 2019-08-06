using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Communication;
using EM.Tests.UI.Model.Diablo.Administration.Communication.DocumentLibrary;
using EM.Tests.UI.Model.Diablo.Administration.Communication.OGC;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.Model.Diablo.Administration.Status;
using EM.Tests.UI.Model.Diablo.Administration.Status.Orders;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.Model.Diablo.Settings.Company;
using EM.Tests.UI.Model.Diablo.Settings.Plans;
using EM.Tests.UI.Model.Diablo.Settings.Securities;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.ImporterTemplates;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.VestingTemplates;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using EM.BusinessLogic.Awards.Enums;
using EM.Tests.Core.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.TransactionDetails;

namespace EM.Tests.UI.Roles
{
    [Category(TestCategory.SelfTest)]
    public class EMTestDriveWarmUp : BaseDiabloTest
    {
        private const string COMPANY_NAME = "Accutera Solutions";
        private const int COMPANY_ID = 154370;

        public EMTestDriveWarmUp()
            : base(LoginRole.EmTestDrive, true, COMPANY_NAME, COMPANY_ID)
        {
        }

        protected void LoadPage(Type pageType)
        {
            var page = (ILoadableComponent)Activator.CreateInstance(pageType, Driver, SecuredPage);
            page.Load();
        }
    }

    public class EMTestDriveWarmUpPagesA : EMTestDriveWarmUp
    {
        [TestCase(typeof(DashboardPage))]
        [TestCase(typeof(ParticipantsList))]
        [TestCase(typeof(GrantsList))]

        // Admin > Transactions
        [TestCase(typeof(EquityTransactionsList))]
        [TestCase(typeof(SecurityTransactionsList))]
        [TestCase(typeof(Warrants))]
        [TestCase(typeof(DividendsAndDeusSummary))]
        [TestCase(typeof(DividendsAndDeusDetail))]
        [TestCase(typeof(BankingCycleEvents))]
        //[TestCase(typeof(PnqVestingEvents))]

        // Admin > Status
        [TestCase(typeof(ExerciseApprovals))]
        [TestCase(typeof(UploadStatus))]
        [TestCase(typeof(Section16EventLog))]
        [TestCase(typeof(Orders))]
        public void LoadPageTest(Type pageType)
        {
            LoadPage(pageType);
        }
    }

    public class EMTestDriveWarmUpPagesB : EMTestDriveWarmUp
    {
        // Admin > Communications
        //[TestCase(typeof(DocumentLibrary))]
        //[TestCase(typeof(NotificationsDashboard))]
        //[TestCase(typeof(CustomNotifications))]
        //[TestCase(typeof(OnlineGrantCommunications))]

        // Reports > Run Reports
        [TestCase(typeof(ReportsList))]

        // Reports > Batch Reporting
        [TestCase(typeof(BatchList))]
        [TestCase(typeof(BatchQueue))]

        // Settings > Company
        [TestCase(typeof(CompanyGeneral))]
        [TestCase(typeof(CompanyBrokers))]
        [TestCase(typeof(CompanyConfigurePortal))]

        // Settings > Securities
        [TestCase(typeof(SecuritiesList))]

        // Settings > Plans
        [TestCase(typeof(PlansList))]
        public void LoadPageTest(Type pageType)
        {
            LoadPage(pageType);
        }
    }

    public class EMTestDriveWarmUpPagesC : EMTestDriveWarmUp
    {
        // Settings > Accounting
        [TestCase(typeof(EM.Tests.UI.Model.Diablo.Settings.Accounting.AccountingSetup))]
        [TestCase(typeof(FiscalPeriodSetup))]
        [TestCase(typeof(CorporateTaxEntities))]
        [TestCase(typeof(EstimatedForfeitures))]
        [TestCase(typeof(ValuationAssumptions))]
        [TestCase(typeof(PerformanceSettings))]
        //[TestCase(typeof(AccountingModeling))]

        // Settings > Utilities
        //[TestCase(typeof(UserAccountsList))]
        [TestCase(typeof(LookupTablesList))]
        [TestCase(typeof(TaxItemsList))]
        [TestCase(typeof(VestingTemplatesList))]
        [TestCase(typeof(PerformanceCyclesList))]
        [TestCase(typeof(ImporterTemplatesPage))]
        public void LoadPageTest(Type pageType)
        {
            LoadPage(pageType);
        }
    }

    public class EMTestDriveWarmUpParticipant : EMTestDriveWarmUp
    {
        [Test]
        public void EquityHolderProfile()
        {
            new ParticipantDetailsProfile(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
        }

        [Test]
        public void EquityHolderEmployment()
        {
            new ParticipantDetailsEmpl(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
        }

        [Test]
        public void EquityHolderContact()
        {
            new ParticipantDetailsContact(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
        }

        [Test]
        public void EquityHolderTaxWithholding()
        {
            new ParticipantDetailsTax(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
        }

        [Test]
        public void EquityHolderTaxCompensation()
        {
            new ParticipantDetailsCompensation(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
        }
    }

    public class EMTestDriveWarmUpGrant : EMTestDriveWarmUp
    {
        [Test]
        public void GrantDetailsProfile()
        {
            new GrantDetailsProfile(Driver, AwardType.ISO, FixtureEntityBin.Iso.Id, SecuredPage).Load();
        }

        [Test]
        public void GrantDetailsVestingSchedule()
        {
            new GrantDetailsVestingSchedule(Driver, AwardType.ISO, FixtureEntityBin.Iso.Id, SecuredPage).Load();
        }

        [Test]
        public void GrantDetailsOverrides()
        {
            new GrantDetailsOverrides(Driver, AwardType.ISO, FixtureEntityBin.Iso.Id, SecuredPage).Load();
        }

        [Test]
        public void GrantDetailsTransactions()
        {
            new GrantDetailsTransactions(Driver, AwardType.ISO, FixtureEntityBin.Iso.Id, SecuredPage).Load();
        }

        [Test]
        public void GrantDetailsCancellations()
        {
            new GrantDetailsCancellations(Driver, AwardType.ISO, FixtureEntityBin.Iso.Id, SecuredPage).Load();
        }
    }

    public class EMTestDriveWarmUpTransaction : EMTestDriveWarmUp
    {
        [Test]
        public void TransactionDetails()
        {
            new TransactionDetails(Driver, SecuredPage, FixtureEntityBin.IsoExercise.Id, TransactionDetailsType.Detail).Load();
        }

        [Test]
        public void ExerciseOrderDetails()
        {
            new ExerciseOrderDetails(Driver, FixtureEntityBin.IsoExercise.Id, SecuredPage).Load();
        }
    }

    public class EMTestDriveWarmUpSecurity : EMTestDriveWarmUp
    {
        [Test]
        public void SecurityDetailGeneral()
        {
            new SecurityDetailGeneral(Driver, FixtureEntityBin.Security.Id, SecuredPage).Load();
        }

        [Test]
        public void SecurityDetailPrices()
        {
            new SecurityDetailPrices(Driver, FixtureEntityBin.Security.Id, SecuredPage).Load();
        }

        [Test]
        public void SecurityDetailAuthorizedShares()
        {
            new SecurityDetailAuthorizedShares(Driver, FixtureEntityBin.Security.Id, SecuredPage).Load();
        }

        [Test]
        public void SecurityDetailSplits()
        {
            new SecurityDetailSplits(Driver, FixtureEntityBin.Security.Id, SecuredPage).Load();
        }

        [Test]
        public void SecurityDetailBlackoutPeriods()
        {
            new SecurityDetailBlackoutPeriods(Driver, FixtureEntityBin.Security.Id, SecuredPage).Load();
        }
    }


    public class EMTestDriveWarmUpPlan : EMTestDriveWarmUp
    {
        [Test]
        public void PlanDetailsGeneral()
        {
            new PlanDetailsGeneral(Driver, FixtureEntityBin.Plan.Id, SecuredPage).Load();
        }

        [Test]
        public void PlanDetailsAccounting()
        {
            new PlanDetailsAccounting(Driver, FixtureEntityBin.Plan.Id, SecuredPage).Load();
        }

        [Test]
        public void PlanDetailsFmv()
        {
            new PlanDetailsFmv(Driver, FixtureEntityBin.Plan.Id, SecuredPage).Load();
        }

        [Test]
        public void PlanDetailsRounding()
        {
            new PlanDetailsRounding(Driver, FixtureEntityBin.Plan.Id, SecuredPage).Load();
        }

        [Test]
        public void PlanDetailsDividendEquivalents()
        {
            new PlanDetailsDividendEquivalents(Driver, FixtureEntityBin.Plan.Id, SecuredPage).Load();
        }

        [Test]
        public void PlanDetailsTransactions()
        {
            new PlanDetailsTransactions(Driver, FixtureEntityBin.Plan.Id, SecuredPage).Load();
        }

        [Test]
        public void PlanDetailsTermination()
        {
            new PlanDetailsTermination(Driver, FixtureEntityBin.Plan.Id, SecuredPage).Load();
        }
    }
}
