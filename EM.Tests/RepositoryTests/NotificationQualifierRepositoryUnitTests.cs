using EM.BusinessLogic.PartnerIntegration;
using EM.Entities;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Helpers;
using EM.Entities.Repositories;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class NotificationQualifierRepositoryUnitTests
    {
        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(1, 1, true)]
        [InlineData(1, null, false)]
        public void GetQualifiedEquityHolderIdsTest(decimal typeTemplateId, int? partnerId, bool expected)
        {
            Partner partner = partnerId.HasValue ? new Partner() { CompanyId = 1, Id = partnerId.Value } : null;
            var equityHolderIds_SpGetValidParticipants = new List<decimal>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
            var equityHolderIds_WithNotificationQueueRecordsNotInFailed = new List<decimal>() { 3, 4, 14, 16 };
            var equityHolderIds_WithAccountNumbers = new List<decimal>() { 3, 4, 5, 14, 16, 20 };
            var queueState = (Code: "Failed", Id: 5M);
            var typeTemplateType = (Code: "OnBoardingIntro", Id: 1M);

            var notificationQualifierDal = Substitute.For<INotificationQualifierDal>();
            notificationQualifierDal.GetEquityHolderIdsWithNotificationQueueRecordsNotInGivenState(Arg.Any<decimal>(), Arg.Any<decimal>()).Returns(x =>
            {
                var id = (decimal)x[1];
                return queueState.Id == id ? equityHolderIds_WithNotificationQueueRecordsNotInFailed : throw new InvalidOperationException($"Unsupported notification queue state ID: {id}");
            });
            notificationQualifierDal.GetEquityHolderIds_PkgNotification_SpGetValidParticipants(Arg.Any<decimal>(), Arg.Any<string>()).Returns(x =>
            {
                var code = x[1] as string;
                return typeTemplateType.Code.Equals(code, StringComparison.OrdinalIgnoreCase) ? equityHolderIds_SpGetValidParticipants : throw new InvalidOperationException($"Unsupported notification type code: {code ?? "null"}");
            });
            notificationQualifierDal.GetNotificationQueueSateId(Arg.Any<string>()).Returns(x =>
            {
                var code = x[0] as string;
                return queueState.Code.Equals(code, StringComparison.OrdinalIgnoreCase) ? queueState.Id : throw new InvalidOperationException($"Unsupported notification queue state: {code ?? "null"}");
            });
            notificationQualifierDal.GetNotificationTypeTemplateTypeCode(Arg.Any<decimal>()).Returns(x =>
            {
                var id = (decimal)x[0];
                return typeTemplateType.Id == id ? typeTemplateType.Code : throw new InvalidOperationException($"Unsupported notification type template ID: {id}");
            });
            notificationQualifierDal.GetParticipantAdvisorAccountNumber(Arg.Any<decimal>(), Arg.Any<decimal>()).Returns(x =>
            {
                var equityHolderId = (decimal)x[0];
                return equityHolderIds_WithAccountNumbers.Contains(equityHolderId) ? new byte[] { 0x30 } : null;
            });
            var repo = CreateNotificationQualifierRepoMock(notificationQualifierDal: notificationQualifierDal);

            var expectedSet = new List<decimal>() { 1, 2, 6, 7, 8, 9, 10, 11, 12, 13, 15, 17, 18, 19 };
            var resultSet = repo.GetQualifiedEquityHolderIds(1, typeTemplateId, DateTime.Today, partner);

            var actual = new HashSet<decimal>(resultSet.Select(x => x.EquityHolderId)).SetEquals(expectedSet);
            Assert.Equal(expected, actual);
        }

        private NotificationQualifierRepository CreateNotificationQualifierRepoMock(INotificationQualifierDal notificationQualifierDal = null, IOracleContext oracleContext = null)
        {
            return Substitute.For<NotificationQualifierRepository>(new AwardEnumTranslator(), new NotificationEnumTranslator(),
                notificationQualifierDal, oracleContext, new WorkflowEnumTranslator());
        }
    }
}
