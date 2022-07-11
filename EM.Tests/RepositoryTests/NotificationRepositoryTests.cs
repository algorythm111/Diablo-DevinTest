using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.TokenStore.Enums;
using EM.Utilities.Extensions;
using System;
using System.Linq;
using EM.BusinessLogic.Notifications;
using Xunit;
using System.Collections.Generic;
using EM.Entities.Notifications;
using EM.BusinessLogic.PartnerIntegration;
using System.Threading.Tasks;

namespace EM.Tests.RepositoryTests
{
    public class NotificationRepositoryTests : BaseTest
    {
        //[Fact]
        //public void GetEmailTemplateByNotificationTypeCodeReturnsTemplate()
        //{
        //    var template = NotificationRepository.GetEmailTemplateByNotificationType(NotificationTypeCode.OnBoarding);
        //    Assert.NotNull(template);
        //}

        //[Fact]
        //public void GetEmailTemplateByTemplateCodeReturnsTemplate()
        //{
        //    var template = NotificationRepository.GetEmailTemplateByTemplateCode(NotificationTemplateType.OnBoardingInitial);
        //    Assert.NotNull(template);
        //}

        //[Fact]
        //public void RenderEmailTemplateRendersTemplate()
        //{
        //    //arrange
        //    var template = new EmailTemplate()
        //    {
        //        SubjectTemplate = "Welcome to certent, [[name]]",
        //        BodyTemplate = "Hello, welcome to certent [[name]]. Your [[company]] has chosen us for their needs!"
        //    };

        //    Dictionary<string, string> replacementDictionary = new Dictionary<string,string>()
        //    {
        //        {"name","steven" },
        //        {"company", "xyz corp" }
        //    };

        //    //act
        //    var RenderedEmail = NotificationRepository.RenderEmailTemplate(template, replacementDictionary);

        //    //assert
        //    Assert.Contains("steven", RenderedEmail.Subject);
        //    Assert.DoesNotContain("[[name]]", RenderedEmail.Subject);
        //    Assert.Contains("xyz corp", RenderedEmail.Body);
        //    Assert.DoesNotContain("[[company]]", RenderedEmail.Body);
        //}

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCertentTrackingIdForOutboundEmailReturnsDictionary()
        {
            //Act
            Dictionary<string, string> certentIdentifierDictionary = NotificationRepository.GetCertentTrackingIdForOutboundEmail(1);

            //Assert
            Assert.Contains("certentNotificationId", certentIdentifierDictionary.Keys);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ProcessNotificationQueueItemAsyncTest()
        {
            var notificationQueueId = 1020782;
            NotificationService.ProcessNotificationQueueItemsAsync(new List<int>() { notificationQueueId }).Wait();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public async void ProcessManyNotificationQueueItems()
        {
            var queueIds = Enumerable.Range(0, 10).Select(i =>
                NotificationRepository.QueueNewNotification(
                    typeTemplateId: 1001, // On-boarding Introduction Notification
                    notificationQueueType: NotificationQueueType.EquityHolderId,
                    entityId: 4380744, // EquityHolderId
                    queueState: NotificationQueueState.Processing,
                    isManual: false,
                    sendAfter: null))
                .Select(i => i.ToInt())
                .ToList();

            await Database.SaveChangesAsync();
            await NotificationService.ProcessNotificationQueueItemsAsync(queueIds);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AttemptNotificationTokenTest()
        {
            var invalid = new NotificationToken()
            {
                EntityId = 3425905,
                NotificationQueueType = NotificationQueueType.EquityHolderId,
                NotificationTypeCode = (NotificationTypeCode)12,
                TokenValue = "  "
            };
            var validationResult = invalid.Validate();
            Assert.False(invalid.IsValid);

            var notificationToken = new NotificationToken()
            {
                EntityId = 3425905,
                NotificationQueueType = NotificationQueueType.EquityHolderId,
                NotificationTypeCode = NotificationTypeCode.OnBoardingIntro,
                TokenValue = "6edc7f9730b22f72250ad6376aed8219221f20eb959e7b4c26f2e569f1bf9618"
            };
            validationResult = notificationToken.Validate();
            Assert.True(notificationToken.IsValid);
            var result = NotificationRepository.AttemptNotificationToken(notificationToken);
            Assert.NotNull(result);
            Assert.True(result.Successful);
        }

        [Theory]
        [Trait("TestCategory", "IntegrationTest")]
        [InlineData(0, 0, null, false)]
        [InlineData(0, 0, 0, false)]
        [InlineData(-1, -1, -1, false)]
        [InlineData(152943, 0, null, false)]
        [InlineData(152943, 0, 0, false)]
        [InlineData(152943, -1, -1, false)]
        [InlineData(152943, 4381205, null, false)]
        [InlineData(152943, 4381205, 0, false)]
        [InlineData(152943, 4381205, -1, false)]
        public void IsParticipantOnboardingEligibleTest(int companyId, int equityHolderId, int? brokerId, bool expected)
        {
            string message = null;
            var actual = NotificationRepository.IsParticipantOnboardingEligible(companyId, equityHolderId, brokerId, out message);
            Assert.Equal(expected, actual);
            if (!actual)
            {
                Assert.False(string.IsNullOrWhiteSpace(message));
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void QueueItemsForProcessingTest()
        {
            NotificationRepository.QueueItemsForProcessing();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChangeQueueStatusOfItemsReadyToBeProcessedTest()
        {
            NotificationRepository.ChangeQueueStatusOfItemsReadyToBeProcessed();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ProcessNotificationQueueItemsTest()
        {
            NotificationBackgroundJobs.ProcessNotificationQueueItems();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void QueueNotificationsTest()
        {
            var result = NotificationRepository.QueueNotifications(
                new List<(decimal, decimal)>() { (155330, 4081281) },
                new Partner()
                {
                    ApiClientId = "partnerApiTda",
                    DefaultAdvisorId = 3259608,
                    CompanyId = 101845,
                    CompanyType = BusinessLogic.Companies.Enums.CompanyType.Broker,
                    Id = 10,
                    SsoProviderId = 101845,
                    UserId = 4123672
                },
                NotificationTypeCode.SharesDeposited,
                false);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void QueuePreclearanceNotifications()
        {
            var companyId = 108791;
            var notiInfos = new[]
            {
                (NotificationTypeCode.PreclearanceProcessed, NotificationQueueType.EquityHolderId, 4176061m)
            };

            NotificationRepository.QueueNotificationNoSchedule(companyId, notiInfos);
            NotificationBackgroundJobs.ProcessNotificationQueueItems();
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ProcessPreclearanceSOANotification()
        {
            var companyId = 108791m;
            var requestId = 1000108m;
            var notiInfos = new[]
            {
                (NotificationTypeCode.PreclearanceRequested, NotificationQueueType.PreclearanceRequestId, requestId)
            };

            NotificationRepository.QueueNotificationNoSchedule(companyId, notiInfos);
            NotificationBackgroundJobs.ProcessNotificationQueueItems();
        }
    }
}
