using EM.BusinessLogic.Notifications;
using EM.DTO.Documents.Enums;
using EM.Entities;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Notifications;
using EM.Entities.Repositories;
using EM.Utilities;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Xunit;

namespace EM.Tests.EntityTests.Repositories
{
    public class DocumentManagementNotificationRepositoryTest
    {
        [Trait("TestCategory", "UnitTest")]
        public class HandleNotificationWebhook
        {
            [Fact]
            public void Should_Not_Throw_If_No_Notification_Id()
            {
                // Arrange
                INotificationWebHookBodyReader notificationWebHookBodyReader = Substitute.For<INotificationWebHookBodyReader>();
                INotificationWebHookEventReader notificationWebHookEventReader = Substitute.For<INotificationWebHookEventReader>();

                notificationWebHookBodyReader.GetNotificationWebHookEventReaders().Returns(new List<INotificationWebHookEventReader>() { notificationWebHookEventReader });
                notificationWebHookEventReader.GetNotificationId().Returns(null as string);

                // Act
                DocumentManagementNotificationRepository uut = DocumentManagementNotificationRepositoryTest.CreateUUT();
                Action act = () => uut.HandleNotificationWebhook(notificationWebHookBodyReader);

                // Assert
                // Implicit assertion: For any meaningful work to be done, oracleContext must not be null. Since it is null in this case
                // it would throw if test case was not successful.
                act.Should().NotThrow();
            }

            [Theory]
            [InlineData(null)]
            [InlineData(NotificationWebhookEventType.Blocked)]
            [InlineData(NotificationWebhookEventType.Deferred)]
            [InlineData(NotificationWebhookEventType.Delivered)]
            [InlineData(NotificationWebhookEventType.Dropped)]
            [InlineData(NotificationWebhookEventType.Processed)]
            public void Should_Not_Handle_Non_Bounce(NotificationWebhookEventType? notificationWebhookEventType)
            {
                // Arrange
                string notificationId = "googly eyes";
                INotificationWebHookBodyReader notificationWebHookBodyReader = Substitute.For<INotificationWebHookBodyReader>();
                INotificationWebHookEventReader notificationWebHookEventReader = Substitute.For<INotificationWebHookEventReader>();

                notificationWebHookBodyReader.GetNotificationWebHookEventReaders().Returns(new List<INotificationWebHookEventReader>() { notificationWebHookEventReader });
                notificationWebHookEventReader.GetNotificationId().Returns(notificationId);
                notificationWebHookEventReader.GetEventType().Returns(notificationWebhookEventType);

                // Act
                DocumentManagementNotificationRepository uut = DocumentManagementNotificationRepositoryTest.CreateUUT();
                Action act = () => uut.HandleNotificationWebhook(notificationWebHookBodyReader);

                // Assert
                // Implicit assertion: For any meaningful work to be done, oracleContext must not be null. Since it is null in this case
                // it would throw if test case was not successful.
                act.Should().NotThrow();
            }

            [Fact]
            public void Should_Handle_Bounce_Event()
            {
                // Arrange
                string notificationId = "googly eyes";
                var documentEnvelopeRecipient = new DOCUMENT_ENVELOPE_RECIPIENT()
                {
                    DOCUMENTENVELOPERECIPIENTID = 1,
                };
                var notificationQueue = new NOTIFICATION_QUEUE()
                {
                    ENTITYID = documentEnvelopeRecipient.DOCUMENTENVELOPERECIPIENTID
                };
                int sequenceStart = 1;

                INotificationWebHookBodyReader notificationWebHookBodyReader = Substitute.For<INotificationWebHookBodyReader>();
                INotificationWebHookEventReader notificationWebHookEventReader = Substitute.For<INotificationWebHookEventReader>();
                INotificationDal notificationDal = Substitute.For<INotificationDal>();
                IDocumentManagementDal documentManagementDal = Substitute.For<IDocumentManagementDal>();
                IOracleContext oracleContext = Substitute.For<IOracleContext>();

                notificationWebHookBodyReader.GetNotificationWebHookEventReaders().Returns(new List<INotificationWebHookEventReader>() { notificationWebHookEventReader });
                notificationWebHookEventReader.GetNotificationId().Returns(notificationId);
                notificationWebHookEventReader.GetEventType().Returns(NotificationWebhookEventType.Bounce);

                notificationDal.GetNotificationQueueByNotificationId(notificationId).Returns(new List<NOTIFICATION_QUEUE>() { notificationQueue }.AsQueryable());
                documentManagementDal.GetEnvelopeRecipient(documentEnvelopeRecipient.DOCUMENTENVELOPERECIPIENTID)
                    .Returns(new List<DOCUMENT_ENVELOPE_RECIPIENT>() { documentEnvelopeRecipient }.AsQueryable());

                oracleContext.WithMockData(x => x.DOCUMENT_ENVELOPE_EVENTS, new List<DOCUMENT_ENVELOPE_EVENT>());
                oracleContext.WithMockSequence("seq_document_envelope_event", sequenceStart);

                // Act
                DocumentManagementNotificationRepository uut = DocumentManagementNotificationRepositoryTest.CreateUUT(oracleContext: oracleContext, notificationDal: notificationDal, documentManagementDal: documentManagementDal);
                Action act = () => uut.HandleNotificationWebhook(notificationWebHookBodyReader);

                // Assert
                // Implicit assertion: For any meaningful work to be done, oracleContext must not be null. Since it is null in this case
                // it would throw if test case was not successful.
                act.Should().NotThrow();
                oracleContext.DOCUMENT_ENVELOPE_EVENTS.Should().ContainSingle()
                    .Which
                    .Should()
                    .BeEquivalentTo(new DOCUMENT_ENVELOPE_EVENT()
                    {
                        BS__EMS_ROLE = null,
                        BS__EMS_USER = null,
                        DOCUMENTENVELOPEEVENTID = sequenceStart,
                        DOCUMENTENVELOPEID = documentEnvelopeRecipient.DOCUMENTENVELOPEID,
                        DOCUMENTENVELOPERECIPIENTID = documentEnvelopeRecipient.DOCUMENTENVELOPERECIPIENTID,
                        DOCUMENT_ENVELOPE = null,
                        DOCUMENT_ENVELOPE_MESSAGE = null,
                        DOCUMENT_ENVELOPE_RECIPIENT = documentEnvelopeRecipient,
                        EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                        EnvelopeEventType = EnvelopeEventType.NotificationQueueWebhookEvent,
                        EnvelopeMessageType = EnvelopeMessageType.NotificationQueueWebhookEventBounced,
                        NOTIFICATIONQUEUEID = notificationQueue.QUEUEID,
                        NOTIFICATION_QUEUE = notificationQueue,
                        PERFORMEDBY = ConstantProvider.SystemUserName,
                        ROLEID = null,
                        TIMESTAMP = DateTimeOffset.Now,
                        USERID = null,
                        USER_MESSAGE = null
                    }, c => c.Excluding(x => x.TIMESTAMP)); ;
            }
        }

        public static DocumentManagementNotificationRepository CreateUUT(IOracleContext oracleContext = null,
            INotificationDal notificationDal = null,
            IDocumentManagementDal documentManagementDal = null)
        {
            return new DocumentManagementNotificationRepository(oracleContext, notificationDal, documentManagementDal, Substitute.For<ILogger<DocumentManagementNotificationRepository>>());
        }
    }
}
