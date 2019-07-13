using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.TransactionDetails;

namespace EM.Tests.UI.Roles
{
    public abstract class RolesBaseTest : BaseDiabloTest
    {
        protected ParticipantDetailsProfile ParticipantDetails;
        protected GrantDetailsProfile GrantDetails;
        protected SecurityDetailsGeneral SecurityDetails;
        protected PlanDetailsGeneral PlanDetails;

        protected TransactionDetails ExerciseDetails;
        protected TransactionDetails RsEvent;
        protected TransactionDetails PerformanceEvent => lazyPerformanceEvent.Value;
        protected SecurityTransactionDetails SecurityTransactionDetails;
        protected WarrantDetails WarrantDetails;

        private Lazy<TransactionDetails> lazyPerformanceEvent;

        protected RolesBaseTest(LoginRole role, bool writeAccess = true)
            : base(role, writeAccess)
        { }

        [OneTimeSetUp]
        public void __rolesBaseTest_OneTimSetUp()
        {
            var roles = ApiClient.GetRoles();
            Assume.That(roles.Select(r => r.Name), Does.Contain(Role), "Missing role");
        }

        [SetUp]
        public void __rolesBaseTest_SetUp()
        {
            new DashboardPage(Driver, output, SecuredPage).Load();

            ParticipantDetails = new ParticipantDetailsProfile(Driver, output, TestData.EquityHolderId.Lcalresien.ToString(), SecuredPage);
            GrantDetails = new GrantDetailsProfile(Driver, output, "NQSO", TestData.NqsoGrantId, SecuredPage);
            SecurityDetails = new SecurityDetailsGeneral(Driver, output, TestData.SecurityId.OptionShares, SecuredPage);
            PlanDetails = new PlanDetailsGeneral(Driver, output, TestData.PlanId.OptionPlan.ToString(), SecuredPage);

            ExerciseDetails = new TransactionDetails(Driver, output, SecuredPage, TestData.NqsoTransactionId, TransactionDetailsType.Detail);
            RsEvent = new TransactionDetails(Driver, output, SecuredPage, TestData.RsEventId, TransactionDetailsType.RSEvent);
            SecurityTransactionDetails = new SecurityTransactionDetails(Driver, output, SecuredPage, TestData.SecurityTransactionId);
            WarrantDetails = new WarrantDetails(Driver, output, SecuredPage, TestData.WarrantId);

            lazyPerformanceEvent = new Lazy<TransactionDetails>(GetPerformanceEvent);
        }

        private TransactionDetails GetPerformanceEvent()
        {
            // Create award
            var performanceAward = AwardFactory.CreatePSSM();
            performanceAward.AwardNumber = GetNextName();
            performanceAward = FixtureTemporaryEntities.CreateAndGetAward(performanceAward, true);

            // Find process inerim
            var model = ApiClient.GetPerformanceAwards(new ProcessPerfAwardFilters()
            {
                PerformanceFactor = 100,
                PerformanceModel = PerformanceAwardType.Multiplier,
                PerformanceEventType = PerformanceEventType.VestWithRelease,
                VestBeginDate = new DateTime(1990, 1, 1),
                VestEndDate = DateTime.Now.AddDays(7),
                GrantTypes = new List<AwardType>() { performanceAward.AwardType }
            });
            model.Awards = model.Awards.Where(x => x.AwardNumber == performanceAward.AwardNumber).ToList();

            // process
            ApiClient.ProcessPerformanceEvents(model, PerformanceEventType.VestWithRelease, 100).CheckSuccess();

            //Fild transaction
            var filters = new Dictionary<string, List<string>>() { { "grantId", new List<string> { performanceAward.Id.ToString() } } };
            var exercisesAndEvents = ApiClient.GetExercisesAndEvents(filters);
            var perfEvent = exercisesAndEvents.Single(x => x.GrantNumber == performanceAward.AwardNumber);

            return new TransactionDetails(Driver, output, SecuredPage, perfEvent.Id.ToString(), TransactionDetailsType.PerformanceEvent).Load();
        }
    }
}