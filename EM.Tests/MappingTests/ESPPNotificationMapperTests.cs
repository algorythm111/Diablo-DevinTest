using System;
using AutoMapper;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Workflow;
using EM.DTO.ESPP;
using EM.DTO.Workflow;
using EM.Tests.Fixtures;
using Xunit;

namespace EM.Tests.MappingTests
{
    public class ESPPNotificationMapperTests 
    {
        public ESPPNotificationMapperTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void ToESPPNotificationPreferenceDTOMappingTest()
        {
            var pref = new ESPPNotificationPreference
            {
                NotificationPreferenceId = 1,
                CompanyId = 123,
                RoleId = (decimal)RoleEnum.ESPP_Plan_Admin,
                NotificationsEnabled = true,
                DefaultFromAddress = "test@email.com",
                EnableSendToParticipant = true,
                EnableSendToRole = true,
                EnableSendToEmail = true
            };

            var dto = Mapper.Map<ESPPNotificationPreferenceDTO>(pref);
            Assert.Equal(pref.NotificationPreferenceId, dto.NotificationPreferenceId);
            Assert.Equal(pref.CompanyId, dto.CompanyId);
            Assert.Equal(pref.RoleId, dto.RoleId);
            Assert.Equal(pref.NotificationsEnabled, dto.NotificationsEnabled);
            Assert.Equal(pref.DefaultFromAddress, dto.DefaultFromAddress);
            Assert.Equal(pref.EnableSendToParticipant, dto.EnableSendToParticipant);
            Assert.Equal(pref.EnableSendToRole, dto.EnableSendToRole);
            Assert.Equal(pref.EnableSendToEmail, dto.EnableSendToEmail);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void FromESPPNotificationPreferenceDTOMappingTest()
        {
            var dto = new ESPPNotificationPreferenceDTO
            {
                NotificationPreferenceId = 1,
                CompanyId = 123,
                RoleId = 23,
                NotificationsEnabled = true,
                DefaultFromAddress = "test@email.com",
                EnableSendToParticipant = true,
                EnableSendToRole = true,
                EnableSendToEmail = true
            };

            var pref = Mapper.Map<ESPPNotificationPreference>(dto);
            Assert.Equal(pref.NotificationPreferenceId, dto.NotificationPreferenceId);
            Assert.Equal(pref.CompanyId, dto.CompanyId);
            Assert.Equal(pref.RoleId, dto.RoleId);
            Assert.Equal(pref.NotificationsEnabled, dto.NotificationsEnabled);
            Assert.Equal(pref.DefaultFromAddress, dto.DefaultFromAddress);
            Assert.Equal(pref.EnableSendToParticipant, dto.EnableSendToParticipant);
            Assert.Equal(pref.EnableSendToRole, dto.EnableSendToRole);
            Assert.Equal(pref.EnableSendToEmail, dto.EnableSendToEmail);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void ToWorkflowEmailDTOMappingTest()
        {
            var pref = new WorkflowEmail
            {
                EmailID = 1,
                EmailTo = "to@email.com",
                EmailFrom = "from@email.com",
                EmailSubject = "Test Email Subject",
                StatusCode = "A",
                LastAttempt = null,
                LastModDateTime = DateTime.Now
            };

            var dto = Mapper.Map<WorkflowEmailDTO>(pref);
            Assert.Equal(pref.EmailID, dto.EmailID);
            Assert.Equal(pref.EmailTo, dto.EmailTo);
            Assert.Equal(pref.EmailFrom, dto.EmailFrom);
            Assert.Equal(pref.EmailSubject, dto.EmailSubject);
            Assert.Equal(pref.StatusCode, dto.StatusCode);
            Assert.Equal(pref.LastAttempt, dto.LastAttempt);
            Assert.Equal(pref.LastModDateTime, dto.LastModDateTime);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "UnitTest")]
        public void FromWorkflowEmailDTOMappingTest()
        {
            var dto = new WorkflowEmailDTO
            {
                EmailID = 1,
                EmailTo = "to@email.com",
                EmailFrom = "from@email.com",
                EmailSubject = "Test Email Subject",
                StatusCode = "A",
                LastAttempt = null,
                LastModDateTime = DateTime.Now
            };

            var pref = Mapper.Map<WorkflowEmail>(dto);
            Assert.Equal(pref.EmailID, dto.EmailID);
            Assert.Equal(pref.EmailTo, dto.EmailTo);
            Assert.Equal(pref.EmailFrom, dto.EmailFrom);
            Assert.Equal(pref.EmailSubject, dto.EmailSubject);
            Assert.Equal(pref.StatusCode, dto.StatusCode);
            Assert.Equal(pref.LastAttempt, dto.LastAttempt);
            Assert.Equal(pref.LastModDateTime, dto.LastModDateTime);
        }
    }

}
