using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Notifications.Enums;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class CommunicationRepositoryTests : BaseTest
    {

        #region ogc test
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetDocumentList()
        {
            var companyId = 153774;
            var grantpackageCodeId = 924261; // sourceid in table
            var grantPackage = CommunicationRepository.GetGrantPackageDetails(companyId, grantpackageCodeId);
            Assert.NotNull(grantPackage);
            Assert.NotNull(grantPackage.Documents);
            Assert.True(grantPackage.Documents.Any());

            grantpackageCodeId = 1043245; // sourceid in table
            grantPackage = CommunicationRepository.GetGrantPackageDetails(companyId, grantpackageCodeId);
            Assert.NotNull(grantPackage);
            Assert.NotNull(grantPackage.Documents);
            Assert.True(grantPackage.Documents.Any());

            grantpackageCodeId = 1043247; // sourceid in table
            grantPackage = CommunicationRepository.GetGrantPackageDetails(companyId, grantpackageCodeId);
            Assert.NotNull(grantPackage);
            Assert.NotNull(grantPackage.Documents);
            Assert.True(grantPackage.Documents.Any());

            // empty document
            grantpackageCodeId = 1043248; // sourceid in table
            grantPackage = CommunicationRepository.GetGrantPackageDetails(companyId, grantpackageCodeId);
            Assert.NotNull(grantPackage);
            Assert.NotNull(grantPackage.Documents);
            Assert.True(!grantPackage.Documents.Any());
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void updateGrantPackageForOptionTest()
        {
            var companyId = 153774;
            var grantId = 7370788;
            var specialInstructionsCode = 1; // bypass
            var actionStatusCode = 2; // accepted
            var userId = 139135; // ENGR

            try
            {
                var saveResult = CommunicationRepository.ResetStockOptionStatus(companyId, userId, grantId);
                Assert.Equal(true, saveResult.Successful);
                var grant = AwardRepository.GetStockOption(companyId, grantId);
                Assert.Equal(GrantActionStatus.Pending, grant.GrantActionStatus);
                var updateResult = CommunicationRepository.UpdateGrantActionStatusForOption(grantId, companyId,
                    specialInstructionsCode, actionStatusCode, userId);
                Assert.Equal(true, updateResult.Successful);
                grant = AwardRepository.GetStockOption(companyId, grantId);
                Assert.Equal(GrantActionStatus.Accepted, grant.GrantActionStatus);

            }
            finally
            {
                // nothing needed to be deleted
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void updateGrantPackageForRSTest()
        {
            var companyId = 153774;
            var grantId = 5068735;
            var specialInstructionsCode = 1; // bypass
            var actionStatusCode = 2; // accepted
            var userId = 139135; // ENGR

            try
            {
                var saveResult = CommunicationRepository.ResetRestrictedAwardStatus(companyId, userId, grantId);
                Assert.Equal(true, saveResult.Successful);
                var grant = AwardRepository.GetRestrictedAward(companyId, grantId);
                Assert.Equal(GrantActionStatus.Pending, grant.GrantActionStatus);
                var updateResult = CommunicationRepository.UpdateGrantActionStatusForRs(grantId, companyId,
                    specialInstructionsCode, actionStatusCode, userId);
                Assert.Equal(true, updateResult.Successful);
                grant = AwardRepository.GetRestrictedAward(companyId, grantId);
                Assert.Equal(GrantActionStatus.Accepted, grant.GrantActionStatus);

            }
            finally
            {
                // nothing needed to be deleted
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetGrantPackageResponseForOption()
        {
            var companyId = 153774;
            var grantId = 7630609;

            try
            {
                var grantPackageResponse = CommunicationRepository.GetGrantPackageResponseForOption(companyId, grantId);
                Assert.NotNull(grantPackageResponse);
                Assert.NotNull(grantPackageResponse.GrantActionStatus);
                Assert.NotNull(grantPackageResponse.GrantActionStatusChangedBy);
                Assert.NotNull(grantPackageResponse.GrantActionStatusChangedByDate);

            }
            finally
            {
                // nothing needed to be deleted
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetGrantPackageResponseForRs()
        {
            var companyId = 153774;
            var grantId = 5127944;

            try
            {
                var grantPackageResponse = CommunicationRepository.GetGrantPackageResponseForRs(companyId, grantId);
                Assert.NotNull(grantPackageResponse);
                Assert.NotNull(grantPackageResponse.GrantActionStatus);
                Assert.NotNull(grantPackageResponse.GrantActionStatusChangedBy);
                Assert.NotNull(grantPackageResponse.GrantActionStatusChangedByDate);

            }
            finally
            {
                // nothing needed to be deleted
            }
        }
        #endregion ogc test

        #region notification center test
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetNotificationCenterOptionsTest()
        {
            var companyId = 153774;
            var options = CommunicationRepository.GetNotificationCenterOptions(companyId);
            Assert.NotNull(options);
            Assert.NotNull(options.WorkflowItems);
            Assert.True(options.WorkflowItems.Any());
            Assert.NotNull(options.Roles);
            Assert.True(options.Roles.Any());
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetNotificationsTest()
        {
            var companyId = 153774;
            var notifications = CommunicationRepository.GetNotifications(companyId);
            Assert.NotNull(notifications);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetNotificationPreferenceTest()
        {
            var companyId = 153774;
            var preference = CommunicationRepository.GetNotificationPreference(companyId);
            Assert.NotNull(preference);
        }

        //[Fact]
        //public void GetNotificationMessagesTest()
        //{
        //    var companyId = 106371;
        //    var messages = CommunicationRepository.GetNotificationMessages(companyId, 10, 1);
        //    Assert.NotNull(messages);
        //    Assert.True(messages.Any());
        //}

        //[Fact]
        //public void GetNotificationMessageTest()
        //{
        //    var companyId = 106371;
        //    var message = CommunicationRepository.GetNotificationMessage(companyId, 52550);
        //    Assert.NotNull(message);
        //}

        //[Fact]
        //public void SaveNewNotificationMessageTest()
        //{
        //    var companyId = 153561; //QA-LegoTeam2
        //    var userId = SessionScaffolder.GetUserId("ENGR");
        //    var gen = new NotificationCenterDataGenerator();
        //    var message = gen.CreateDummyNotificationMessage(companyId);
        //    int notificationId = 0;

        //    try
        //    {
        //        var result = CommunicationRepository.SaveNotificationMessage(message, companyId, userId);
        //        Assert.NotNull(result);
        //        Assert.NotNull(result.CreatedIds);
        //        Assert.True(result.CreatedIds.Any());
        //        notificationId = result.CreatedIds.First();


        //        var bo = CommunicationRepository.GetNotificationMessage(companyId, notificationId);
        //        Assert.NotNull(bo);
        //        Assert.Equal(message.FromAddress, bo.FromAddress);
        //        Assert.Equal(message.Subject, bo.Subject);
        //        Assert.Equal(message.Message, bo.Message);
        //        Assert.Equal(message.UseSystemMessage, bo.UseSystemMessage);
        //        Assert.Equal(message.DaysBeforeEvent, bo.DaysBeforeEvent);
        //        Assert.True(bo.DisableDaysBeforeEvent);
        //        Assert.False(bo.DisableSystemMessage);
        //        Assert.NotNull(bo.WorkflowItem);
        //        Assert.Equal(message.WorkflowItem.Id, bo.WorkflowItem.Id);
        //        Assert.Equal(message.WorkflowItem.ItemCodeTypeId, bo.WorkflowItem.ItemCodeTypeId);
        //        Assert.Equal(message.WorkflowItem.CodeDescription, bo.WorkflowItem.CodeDescription);
        //        Assert.Equal(message.WorkflowItem.SystemMessageHandler, bo.WorkflowItem.SystemMessageHandler);
        //    }
        //    finally
        //    {
        //        CommunicationRepository.DeleteNotificationMessage(companyId, notificationId);
        //    }
        //}

        //[Fact]
        //public void SaveExistingNotificationMessageTest()
        //{
        //    var companyId = 153561; //QA-LegoTeam2
        //    var userId = SessionScaffolder.GetUserId("ENGR");
        //    var gen = new NotificationCenterDataGenerator();
        //    var message = gen.CreateDummyNotificationMessage(companyId);
        //    int notificationId = 0;

        //    try
        //    {
        //        var result = CommunicationRepository.SaveNotificationMessage(message, companyId, userId);
        //        Assert.NotNull(result);
        //        Assert.NotNull(result.CreatedIds);
        //        Assert.True(result.CreatedIds.Any());
        //        notificationId = result.CreatedIds.First();


        //        var bo = CommunicationRepository.GetNotificationMessage(companyId, notificationId);

        //        bo.FromAddress = "james@bond.com";
        //        bo.Subject = "spy007";
        //        bo.Message = "I am bond. James Bond.";
        //        bo.WorkflowItem.Id = 1204;

        //        CommunicationRepository.SaveNotificationMessage(bo, companyId, userId);

        //        var bo1 = CommunicationRepository.GetNotificationMessage(companyId, notificationId);
        //        Assert.NotNull(bo);
        //        Assert.Equal("james@bond.com", bo1.FromAddress);
        //        Assert.Equal("spy007", bo1.Subject);
        //        Assert.Equal("I am bond. James Bond.", bo1.Message);
        //        Assert.Equal(message.UseSystemMessage, bo1.UseSystemMessage);
        //        Assert.Equal(message.DaysBeforeEvent, bo1.DaysBeforeEvent);
        //        Assert.False(bo1.DisableDaysBeforeEvent);
        //        Assert.True(bo1.DisableSystemMessage);
        //        Assert.NotNull(bo1.WorkflowItem);
        //        Assert.Equal(1204, bo1.WorkflowItem.Id);
        //        Assert.Equal(2, bo1.WorkflowItem.ItemCodeTypeId);
        //        Assert.Equal("Certificate expiration occurs within specified number of days.", bo1.WorkflowItem.CodeDescription);
        //        Assert.Null(bo1.WorkflowItem.SystemMessageHandler);
        //    }
        //    finally
        //    {
        //        CommunicationRepository.DeleteNotificationMessage(companyId, notificationId);
        //    }
        //}
        #endregion notification center test



        [Theory]
        [Trait("TestCategory", "IntegrationTest")]
        [InlineData(157670, "Production QA Automation Document Management", NotificationGroupCode.DocumentManagementFeature)]
        [InlineData(152943, "QA-TDA BOOMI QA TEST", NotificationGroupCode.OnBoarding, NotificationGroupCode.OnBoardingFeature)]
        [InlineData(108791, "QA-Test 2", NotificationGroupCode.OnBoarding, NotificationGroupCode.OnBoardingFeature, NotificationGroupCode.PreClearanceFeature)]
        public void GetNotificationTemplates(int companyId, string companyName, params NotificationGroupCode[] codes)
        {
            var templates = CommunicationRepository.GetNotificationTemplates(companyId);
            Assert.NotEmpty(templates);

            foreach (var template in templates)
            {
                // Assert.NotEmpty(template.Groups);
                Assert.Subset(new HashSet<NotificationGroupCode>(codes), new HashSet<NotificationGroupCode>(template.Groups));
            }
        }
    }
}