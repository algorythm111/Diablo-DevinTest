using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Workflow;
using EM.Tests.UI.Model.Diablo.Administration.Communication;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Communications
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class NotificationCenter : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void TurnOnNotification_TC16193()
        {
            var page = NotificationsDashboard.Reload();
            page.MasterCheck.Select();
            page.Save();
            Assert.True(page.MasterCheck.Selected);

            page.MasterCheck.Deselect();
            page.Save();
            Assert.False(page.MasterCheck.Selected);
        }

        [Test]
        [Priority(2)]
        public void CustomNotificationCreateNew_TC16191()
        {
            var notificationEvent = "BDBI Failure";
            var fromEmail = "easiadmin@certent.com";
            var subject = GetNextName();
            var message = GetNextName();

            CustomNotifications.Load();
            var modal = CustomNotifications.Actions.NewCustomNotification();
            modal.SelectNotificationEvent(notificationEvent);
            modal.EnterFromAddress(fromEmail);
            modal.EnterSubject(subject);
            modal.EnterMessage(message);
            modal.SelectsSendNotificationToParticipant();
            modal.Save();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteNotificationMessage(fromEmail, message, subject));

            var filter = new Dictionary<string, string[]>()
            {
                { CustomNotifications.Column.NotificationEvent, new [] { notificationEvent } },
                { CustomNotifications.Column.From, new [] { fromEmail } },
                { CustomNotifications.Column.Subject, new [] { subject } },
                { CustomNotifications.Column.Message, new [] { message } },
            };

            CustomNotifications.Grid.FilterReset(filter);
            Assert.That(CustomNotifications.Grid, Has.Count.AtLeast(1));
        }

        [Test]
        [Priority(2)]
        public void CustomNotificationCreateMultiple_TC16192()
        {
            var notificationEvent = "BDBI Failure";
            var fromEmail = "easiadmin@certent.com";
            var subjectPrefix = GetNextName() + "-";
            var subject1 = subjectPrefix + StaticRandom.GetString();
            var message1 = GetNextName();
            var subject2 = subjectPrefix + StaticRandom.GetString();
            var message2 = GetNextName();

            CustomNotifications.Load();
            var modal = CustomNotifications.Actions.NewCustomNotification();
            modal.SaveNotificationToParticipant(notificationEvent, fromEmail, subject1, message1);
            TestTemporaryEntities.QueueDisposal(c => c.DeleteNotificationMessage(fromEmail, message1, subject1));

            modal = CustomNotifications.Actions.NewCustomNotification();
            modal.SaveNotificationToParticipant(notificationEvent, fromEmail, subject2, message2);
            TestTemporaryEntities.QueueDisposal(c => c.DeleteNotificationMessage(fromEmail, message2, subject2));

            var filter = new Dictionary<string, string[]>()
            {
                { CustomNotifications.Column.NotificationEvent, new [] { notificationEvent } },
                { CustomNotifications.Column.From, new [] { fromEmail } },
                { CustomNotifications.Column.Subject, new [] { subjectPrefix } },
            };

            CustomNotifications.Grid.FilterReset(filter);
            Assert.That(CustomNotifications.Grid, Has.Count.EqualTo(2));
            Assert.That(CustomNotifications.Grid.GetColumn(CustomNotifications.Column.Subject), Is.EquivalentTo(new[] { subject1, subject2 }));
            Assert.That(CustomNotifications.Grid.GetColumn(CustomNotifications.Column.Message), Is.EquivalentTo(new[] { message1, message2 }));
        }

        [Test]
        public void CustomNotificationDeleteExisting()
        {
            var notification = new Notification()
            {
                FromAddress = "fromaddressemail@sdfdsf.com",
                Message = GetNextName(),
                NotificationEmailAddress = "",
                RoleId = 2,
                RoleName = "",
                Subject = GetNextName(),
                WorkflowItem = new WorkflowItem()
                {
                    CodeDescription = "",
                    Id = 1203, // BDBI Failure
                }
            };

            ApiClient.SaveNotificationMessage(notification).CheckSuccess();

            var filter = new Dictionary<string, string[]>()
            {
                { CustomNotifications.Column.From, new [] { notification.FromAddress } },
                { CustomNotifications.Column.Subject, new [] { notification.Subject } },
                { CustomNotifications.Column.Message, new [] { notification.Message } },
            };

            CustomNotifications.Reload();
            CustomNotifications.Grid.FilterReset(filter);
            var selected = CustomNotifications.Grid.SelectAllWhereEquals(CustomNotifications.Column.Subject, notification.Subject);
            Assert.That(selected, Is.EqualTo(1));
            CustomNotifications.Actions.DeleteSelectedAndConfirm();

            CustomNotifications.Reload();
            CustomNotifications.Grid.FilterReset(filter);
            Assert.That(CustomNotifications.Grid.Count, Is.Zero);
        }

        [Test]
        [Priority(2)]
        public void SendingCustomNotificationToParticipant_TC16193()
        {
            var notificationEvent = "Option Granted";
            var fromEmail = "easiadmin@certent.com";
            var subject = GetNextName();
            var message = GetNextName();

            Db.EnsureActiveSmtpServer();

            // Enable notifications for creation of options
            NotificationsDashboard.Reload();
            NotificationsDashboard.MasterCheck.Select();
            NotificationsDashboard.OptionCreationNotificationCheck.Select();
            NotificationsDashboard.Save();

            // Create a custom notification sent to the participant when an option is granted
            CustomNotifications.Load();
            var modal = CustomNotifications.Actions.NewCustomNotification();
            modal.SelectNotificationEvent(notificationEvent);
            modal.EnterFromAddress(fromEmail);
            modal.EnterSubject(subject);
            modal.EnterMessage(message);
            modal.SelectsSendNotificationToParticipant();
            modal.Save();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteNotificationMessage(fromEmail, message, subject));

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.EmailAddress = GetNextName() + "@example.com";
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateNQSO(equityHolder.Id, FixtureEntityBin.Plan.BusinessObject.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id);
            award.AwardNumber = GetNextName();
            award.GrantPrice = 2;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Update the email queue
            Db.UpdateWorkflowQueue();

            // Check whether the notification has appeared in the queue
            var emails = Db.GetWorkflowEmails(CompanyId, equityHolder.EmailAddress, subject);
            Assert.That(emails, Is.Not.Empty);
        }

        [TestCase(0)]
        [TestCase(50)]
        [Priority(2)]
        public void DontSendFutureVestingNotificationsForCancelledAwards_TC30852(decimal performanceFactor)
        {
            var notificationEvent = "RS Future Taxable Event";
            var fromEmail = "easiadmin@certent.com";
            var subject = GetNextName();
            var message = GetNextName();

            Db.EnsureActiveSmtpServer();

            // Enable notifications for future taxable events
            NotificationsDashboard.Load();
            NotificationsDashboard.MasterCheck.Select();
            NotificationsDashboard.NextTaxableEventNotificationCheck.Select();
            NotificationsDashboard.Save();

            // Create a custom notification sent to the participant 5 days before vesting
            CustomNotifications.Load();
            var modal = CustomNotifications.Actions.NewCustomNotification();
            modal.SelectNotificationEvent(notificationEvent);
            modal.EnterDaysBeforeEventToNotify(5);
            modal.EnterFromAddress(fromEmail);
            modal.EnterSubject(subject);
            modal.EnterMessage(message);
            modal.SelectsSendNotificationToParticipant();
            modal.Save();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteNotificationMessage(fromEmail, message, subject));

            // Create a one-year vesting template
            var vestingTemplate = VestingTemplateFactory.CreateSingleSegment(CommonDateType.Years, 1, VestFrequency.OnceAtEnd, GetNextName());
            vestingTemplate.Id = ApiClient.SaveVestingTemplate(vestingTemplate, false).CheckSuccess().CreatedIds.Single();
            
            //Create a performance cycle
            var cycle = PerformanceCycleFactory.CreatePerformanceCycleOneYear(FixtureEntityBin.Plan.BusinessObject, GetNextName());
            cycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.EmailAddress = GetNextName() + "@example.com";
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreatePSUB(equityHolder.Id, FixtureEntityBin.Plan.BusinessObject.Id, vestingTemplate.Id, cycle.Id, DateTime.Today.AddYears(-1).AddDays(4));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.MinimumPerformanceFactor = 0;
            award.MaximumPerformanceFactor = 200;
            ApiClient.UpdateAward(award);

            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, performanceFactor);

            // Update the email queue
            Db.UpdateWorkflowQueue();

            // Check whether the notification has appeared in the queue
            var emails = Db.GetWorkflowEmails(CompanyId, equityHolder.EmailAddress, subject);
            if (performanceFactor == 0)
                Assert.That(emails, Is.Empty);
            else
                Assert.That(emails, Is.Not.Empty);
        }

        [Category(TestCategory.Smoke)]
        [Test]
        [Priority(2)]
        public void ActivationNotificationsTabNotDisplayedTest_TC45868()
        {
            NotificationsDashboard.Reload();
            var tabDisplayed = NotificationCenterTabBar.ActivationNotificationsDisplayed;

            Assert.That(tabDisplayed, Is.False);
        }

        [Category(TestCategory.Smoke)]
        [Test]
        [Priority(2)]
        public void NotificationStatusTabNotDisplayedTest_TC45868()
        {
            NotificationsDashboard.Reload();
            var tabDisplayed = NotificationCenterTabBar.NotificationStatusDisplayed;

            Assert.That(tabDisplayed, Is.False);
        }
    }
}
