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

namespace EM.Entities.Repositories
{
    public class DocumentManagementNotificationRepository : IDocumentManagementNotificationRepository
    {
        private readonly IOracleContext _oracleContext;
        private readonly INotificationDal _notificationDal;
        private readonly IFeatureDal _featureDal;

        public DocumentManagementNotificationRepository(
            IOracleContext oracleContext,
            INotificationDal notificationDal,
            IFeatureDal featureDal)
        {
            _oracleContext = oracleContext;
            _notificationDal = notificationDal;
            _featureDal = featureDal;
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
                    .Select(x => new { NotificiationQueue = x, EnvelopeRecipient = _oracleContext.DOCUMENT_ENVELOPE_RECIPIENTS.FirstOrDefault(x1 => x1.DOCUMENTENVELOPERECIPIENTID == x.ENTITYID) })
                    .Single();

                _oracleContext.DOCUMENT_ENVELOPE_EVENTS.Add(new Documents.DOCUMENT_ENVELOPE_EVENT()
                {
                    BS__EMS_ROLE = null,
                    BS__EMS_USER = null,
                    DOCUMENTENVELOPEEVENTID = _oracleContext.GetSequence("seq_document_envelope_event").GetNextVal(),
                    DOCUMENTENVELOPEID = record.EnvelopeRecipient.DOCUMENTENVELOPEID,
                    DOCUMENTENVELOPERECIPIENTID = record.EnvelopeRecipient.DOCUMENTENVELOPEID,
                    DOCUMENT_ENVELOPE = null,
                    DOCUMENT_ENVELOPE_MESSAGE = null,
                    DOCUMENT_ENVELOPE_RECIPIENT = null,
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

        [Transaction]
        public bool HasDocumentManagementNotification(INotificationWebHookBodyReader bodyReader)
        {
            IQueryable<Features.EMS_FEATURE> docManagementFeature = _featureDal.GetFeature(FeatureCode.DocumentManagement);
            foreach (INotificationWebHookEventReader @event in bodyReader.GetNotificationWebHookEventReaders())
            {
                if (_notificationDal.GetNotificationQueueByNotificationId(@event.GetNotificationId())
                    .Select(x => x.NOTIFICATION_TYPE_TEMPLATE)
                    .Select(x => x.NOTIFICATION_TYPE)
                    .SelectMany(x => x.NOTIFICATION_TYPE_GROUPS)
                    .Select(x => x.NOTIFICATION_GROUP)
                    .Where(x => x.NotificationGroupType == NotificationGroupType.Feature)
                    .Join(docManagementFeature, x1 => x1.ENTITYID, x2 => x2.FEATUREID, (x1, x2) => x1)
                    .Any())
                {
                    return true;
                }
            }
            return false;
        }
    }
}
