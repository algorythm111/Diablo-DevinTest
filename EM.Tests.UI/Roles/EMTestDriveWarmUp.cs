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
using EM.Tests.Core.Enums;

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
            FixtureEntityBin.EquityHolder.ParticipantDetailsProfile.Load();
        }

        [Test]
        public void EquityHolderEmployment()
        {
            FixtureEntityBin.EquityHolder.ParticipantDetailsEmpl.Load();
        }

        [Test]
        public void EquityHolderContact()
        {
            FixtureEntityBin.EquityHolder.ParticipantDetailsContact.Load();
        }

        [Test]
        public void EquityHolderTaxWithholding()
        {
            FixtureEntityBin.EquityHolder.ParticipantDetailsTax.Load();
        }

        [Test]
        public void EquityHolderTaxCompensation()
        {
            FixtureEntityBin.EquityHolder.ParticipantDetailsCompensation.Load();
        }
    }

    public class EMTestDriveWarmUpGrant : EMTestDriveWarmUp
    {
        [Test]
        public void GrantDetailsProfile()
        {
            FixtureEntityBin.Iso.GrantDetailsProfile.Load();
        }

        [Test]
        public void GrantDetailsVestingSchedule()
        {
            FixtureEntityBin.Iso.GrantDetailsVestingSchedule.Load();
        }

        [Test]
        public void GrantDetailsOverrides()
        {
            FixtureEntityBin.Iso.GrantDetailsOverrides.Load();
        }

        [Test]
        public void GrantDetailsTransactions()
        {
            FixtureEntityBin.Iso.GrantDetailsTransactions.Load();
        }

        [Test]
        public void GrantDetailsCancellations()
        {
            FixtureEntityBin.Iso.GrantDetailsCancellations.Load();
        }
    }

    public class EMTestDriveWarmUpTransaction : EMTestDriveWarmUp
    {
        [Test]
        public void TransactionDetails()
        {
            FixtureEntityBin.IsoExercise.TransactionDetails.Load();
        }

        [Test]
        public void ExerciseOrderDetails()
        {
            FixtureEntityBin.IsoExercise.ExerciseOrderDetails.Load();
        }
    }

    public class EMTestDriveWarmUpSecurity : EMTestDriveWarmUp
    {
        [Test]
        public void SecurityDetailGeneral()
        {
            FixtureEntityBin.Security.SecurityDetailGeneral.Load();
        }

        [Test]
        public void SecurityDetailPrices()
        {
            FixtureEntityBin.Security.SecurityDetailPrices.Load();
        }

        [Test]
        public void SecurityDetailAuthorizedShares()
        {
            FixtureEntityBin.Security.SecurityDetailAuthorizedShares.Load();
        }

        [Test]
        public void SecurityDetailSplits()
        {
            FixtureEntityBin.Security.SecurityDetailSplits.Load();
        }

        [Test]
        public void SecurityDetailBlackoutPeriods()
        {
            FixtureEntityBin.Security.SecurityDetailBlackoutPeriods.Load();
        }
    }


    public class EMTestDriveWarmUpPlan : EMTestDriveWarmUp
    {
        [Test]
        public void PlanDetailsGeneral()
        {
            FixtureEntityBin.Plan.PlanDetailsGeneral.Load();
        }

        [Test]
        public void PlanDetailsAccounting()
        {
            FixtureEntityBin.Plan.PlanDetailsAccounting.Load();
        }

        [Test]
        public void PlanDetailsFmv()
        {
            FixtureEntityBin.Plan.PlanDetailsFmv.Load();
        }

        [Test]
        public void PlanDetailsRounding()
        {
            FixtureEntityBin.Plan.PlanDetailsRounding.Load();
        }

        [Test]
        public void PlanDetailsDividendEquivalents()
        {
            FixtureEntityBin.Plan.PlanDetailsDividendEquivalents.Load();
        }

        [Test]
        public void PlanDetailsTransactions()
        {
            FixtureEntityBin.Plan.PlanDetailsTransactions.Load();
        }

        [Test]
        public void PlanDetailsTermination()
        {
            FixtureEntityBin.Plan.PlanDetailsTermination.Load();
        }
    }
}
