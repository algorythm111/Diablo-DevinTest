using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications;
using EM.BusinessLogic.Notifications.Enums;
using EM.DTO.Documents.Enums;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Notifications;
using EM.Utilities;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace EM.Entities.Repositories
{
    public class DocumentManagementNotificationRepository : IDocumentManagementNotificationRepository
    {
        private readonly IOracleContext _oracleContext;
        private readonly INotificationDal _notificationDal;
        private readonly IDocumentManagementDal _documentManagementDal;
        private readonly ILogger<DocumentManagementNotificationRepository> _logger;

        public DocumentManagementNotificationRepository(
            IOracleContext oracleContext,
            INotificationDal notificationDal,
            IDocumentManagementDal documentManagementDal,
            ILogger<DocumentManagementNotificationRepository> logger)
        {
            _oracleContext = oracleContext;
            _notificationDal = notificationDal;
            _documentManagementDal = documentManagementDal;
            _logger = logger;
        }

        [Transaction]
        public void HandleNotificationWebhook(INotificationWebHookBodyReader bodyReader)
        {
            foreach (INotificationWebHookEventReader @event in bodyReader.GetNotificationWebHookEventReaders())
            {
                var notificationId = @event.GetNotificationId();
                if (string.IsNullOrEmpty(notificationId))
                {
                    continue;
                }

                NotificationWebhookEventType? eventType = @event.GetEventType();
                if (eventType != NotificationWebhookEventType.Bounce)
                {
                    continue;
                }
               
                var record = _notificationDal.GetNotificationQueueByNotificationId(notificationId)
                    .Select(x => new { NotificiationQueue = x, EnvelopeRecipient = _documentManagementDal.GetEnvelopeRecipient(x.ENTITYID).FirstOrDefault() })
                    .Single();
                
                _logger.LogDebug("Envelope processed: NotificationQueueId: {NotificationQueueId}, EnvelopeId: {EnvelopeId}, EnvelopeRecipientId: {EnvelopeRecipientId}", record.NotificiationQueue.QUEUEID, record.EnvelopeRecipient.DOCUMENTENVELOPEID, record.EnvelopeRecipient.DOCUMENTENVELOPERECIPIENTID);

                _oracleContext.DOCUMENT_ENVELOPE_EVENTS.Add(new Documents.DOCUMENT_ENVELOPE_EVENT()
                {
                    BS__EMS_ROLE = null,
                    BS__EMS_USER = null,
                    DOCUMENTENVELOPEEVENTID = _oracleContext.GetSequence("seq_document_envelope_event").GetNextVal(),
                    DOCUMENTENVELOPEID = record.EnvelopeRecipient.DOCUMENTENVELOPEID,
                    DOCUMENTENVELOPERECIPIENTID = record.EnvelopeRecipient.DOCUMENTENVELOPERECIPIENTID,
                    DOCUMENT_ENVELOPE = null,
                    DOCUMENT_ENVELOPE_MESSAGE = null,
                    DOCUMENT_ENVELOPE_RECIPIENT = record.EnvelopeRecipient,
                    EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                    EnvelopeEventType = EnvelopeEventType.NotificationQueueWebhookEvent,
                    EnvelopeMessageType = GetEnvelopeMessageType(eventType), // Resolve: Could break this out to be by SendGrid event (processed, dropped, deferred, bounced, delivered)
                    NOTIFICATIONQUEUEID = record.NotificiationQueue.QUEUEID,
                    NOTIFICATION_QUEUE = record.NotificiationQueue,
                    PERFORMEDBY = ConstantProvider.SystemUserName,
                    ROLEID = null,
                    TIMESTAMP = DateTimeOffset.Now,
                    USERID = null,
                    USER_MESSAGE = GetUserMessage(eventType)
                });
                _oracleContext.SaveChanges();
            }

            EnvelopeMessageType? GetEnvelopeMessageType(NotificationWebhookEventType? notificationWebhookEvent)
            {
                switch (notificationWebhookEvent)
                {
                    case NotificationWebhookEventType.Bounce: return EnvelopeMessageType.NotificationQueueWebhookEventBounced;
                    default: return null;
                }
            }

            string GetUserMessage(NotificationWebhookEventType? notificationWebhookEvent)
            {
                switch (notificationWebhookEvent)
                {
                    case NotificationWebhookEventType.Blocked: return null;
                    case NotificationWebhookEventType.Bounce: return null;
                    case NotificationWebhookEventType.Deferred: return null;
                    case NotificationWebhookEventType.Delivered: return null;
                    case NotificationWebhookEventType.Dropped: return null;
                    case NotificationWebhookEventType.Processed: return null;
                    default: return null;
                }
            }
        }
    }
}
