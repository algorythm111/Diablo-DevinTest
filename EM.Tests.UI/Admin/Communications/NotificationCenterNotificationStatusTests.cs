using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Notifications.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Communication.NotificationCenter;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;


namespace EM.Tests.UI.Admin.Communications
{
    [Category(TestCategory.TdaOnly)]
    class NotificationCenterNotificationStatusTests : BaseTdaDiabloTest
    {

        [SetUp]
        public void SetUp()
        {
            Assert.That(Db.FeatureRepository.IsFeatureEnabled(TestData.Feature.OnBoarding, CompanyId).Enabled, Is.True, "OnBoarding feature is disabled for the company " + CompanyName);
        }

        [Test]
        [Priority(2)]
        public void NotificationStatusListFilterByFirstName_TC46579()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare an outstanding shares 
            OutstandingShare(AwardType.ISO, equityHolder.Id);

            //Db.UpdateWorkflowQueue();
            Db.NotificationRepository.QueueItemsForProcessing();

            //Go to the UI
            var notificationStatus = NotificationStatus.Reload();
            NotificationStatus.Grid.FilterReset(NotificationStatus.Column.FirstName, equityHolder.FirstName);
            var columnValue = notificationStatus.Grid.GetColumn(NotificationStatus.Column.FirstName);

            Assert.That(columnValue.Count, Is.GreaterThan(0));
            Assert.That(columnValue, Is.All.EqualTo(equityHolder.FirstName.Trim()).IgnoreCase);
        }

        [Test]
        [Priority(2)]
        public void NotificationStatusListFilterByLastName_TC46579()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare an outstanding shares 
            OutstandingShare(AwardType.ISO, equityHolder.Id);

            //Db.UpdateWorkflowQueue();
            Db.NotificationRepository.QueueItemsForProcessing();

            //Go to the UI
            var notificationStatus = NotificationStatus.Reload();
            NotificationStatus.Grid.FilterReset(NotificationStatus.Column.LastName, equityHolder.LastName);
            var columnValue = notificationStatus.Grid.GetColumn(NotificationStatus.Column.LastName);

            Assert.That(columnValue.Count, Is.EqualTo(1));
            Assert.That(columnValue, Is.All.EqualTo(equityHolder.LastName.Trim()).IgnoreCase);
        }

        [Test]
        [Priority(2)]
        public void NotificationStatusListFilterByEmail_TC46579()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare an outstanding shares 
            OutstandingShare(AwardType.ISO, equityHolder.Id);

            //Db.UpdateWorkflowQueue();
            Db.NotificationRepository.QueueItemsForProcessing();

            //Go to the UI
            var notificationStatus = NotificationStatus.Reload();
            NotificationStatus.Grid.FilterReset(NotificationStatus.Column.EmailAddress, equityHolder.EmailAddress);

            var columnValue = notificationStatus.Grid.GetColumn(NotificationStatus.Column.EmailAddress);

            Assert.That(columnValue.Count, Is.EqualTo(1));
            Assert.That(columnValue, Is.All.EqualTo(equityHolder.EmailAddress.Trim()).IgnoreCase);
        }

        [Test]
        [Priority(2)]
        public void NotificationStatusListFilterByStatus_TC46579()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateOnboardingEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Prepare an outstanding shares 
            OutstandingShare(AwardType.ISO, equityHolder.Id);

            //Db.UpdateWorkflowQueue();
            Db.NotificationRepository.QueueItemsForProcessing();

            var EmailStatus = NotificationQueueState.Queued;

            //Go to the UI
            var notificationStatus = NotificationStatus.Reload();
            NotificationStatus.Grid.FilterReset(NotificationStatus.Column.EmailStatus, EmailStatus.GetDescription());

            var columnValue = notificationStatus.Grid.GetColumnOfEnums<NotificationQueueState>(NotificationStatus.Column.EmailStatus);

            Assert.That(columnValue.Count, Is.GreaterThan(0));
            Assert.That(columnValue, Is.All.EqualTo(EmailStatus));
        }
    }
}
