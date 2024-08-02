using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Certent.EM.Logging;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Merge;
using EM.BusinessLogic.Merge.Tags;
using EM.BusinessLogic.Notifications;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.PartnerIntegration;
using Hangfire;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ILogger<NotificationService> logger;
        private readonly ISchemaPropertiesRepository schemaPropertiesRepository;
        private readonly INotificationRepository notificationRepository;
        private readonly IPartnerIntegrationRepository partnerIntegrationRepository;
        private readonly IMergeService mergeService;
        private readonly IEmailService _emailService;

        public NotificationService(
            ILogger<NotificationService> logger,
            INotificationRepository notificationRepository,
            ISchemaPropertiesRepository schemaPropertiesRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository,
            IMergeService mergeService,
            IEmailService emailService
            )
        {
            this.logger = logger;
            this.schemaPropertiesRepository = schemaPropertiesRepository;
            this.notificationRepository = notificationRepository;
            this.partnerIntegrationRepository = partnerIntegrationRepository;
            this.mergeService = mergeService;
            _emailService = emailService;
        }

        [Transaction]
        public ISaveResult QuickSendNotification(int equityHolderId, int typeTemplateId, bool isManual, DateTime? sendAfter)
        {
            var result = notificationRepository.QuickSendNotification(equityHolderId, typeTemplateId, isManual, sendAfter);

            BackgroundJob.Enqueue<INotificationService>(s => s.ProcessNotificationQueueItems(result.CreatedIds));

            return result;
        }

        [Transaction]
        public void ProcessNotificationQueueItems(List<int> queueIds)
        {
            ProcessNotificationQueueItemsAsync(queueIds).Wait();
        }

        [Transaction]
        public async Task ProcessNotificationQueueItemsAsync(List<int> queueIds)
        {
            var cache = new Dictionary<
                (decimal companyId, decimal typeTemplateId),
                (Configuration config, bool featureEnabled, Dictionary<string, string> partnerDictionary)>();

            foreach (var id in queueIds)
            {
                await ProcessNotificationQueueItemAsync(id, cache);
            }
        }

        [Trace]
        private async Task ProcessNotificationQueueItemAsync(
            decimal queueId,
            Dictionary<
                (decimal companyId, decimal typeTemplateId),
                (Configuration config, bool featureEnabled, Dictionary<string, string> partnerDictionary)> cache)
        {
            using (logger.CreateContext(cb => cb.WithProperty("NotificationQueueId", queueId)))
            {
                try
                {
                    logger.LogDebug("Processing notification {NotificationQueueId}", queueId);

                    var entity = notificationRepository.GetEntityData(queueId);

                    if (entity == null)
                    {
                        logger.LogError("Queue entity data not found (Queue ID: {QueueId}).", queueId);
                        notificationRepository.LogQueueItemProcessingFailure(queueId);
                        return;
                    }

                    if (entity.QueueStateId != notificationRepository.GetNotificationQueueStateId(NotificationQueueState.Processing)
                        && entity.QueueStateId != notificationRepository.GetNotificationQueueStateId(NotificationQueueState.Immediate))
                    {
                        logger.LogWarning("Incorrect queue state encountered. Skipping record and leaving current state intact (Queue ID: {QueueId}, State ID: {QueueStateId}).",
                            queueId, entity.QueueStateId);
                        return;
                    }

                    if (!entity.CompanyId.HasValue)
                    {
                        logger.LogError("Unable to determine the company ID from the queue record (Queue ID: {QueueId}).", queueId);
                        notificationRepository.LogQueueItemProcessingFailure(queueId);
                        return;
                    }

                    // Caching of company & partner level data across multiple queue records
                    if (!cache.ContainsKey((entity.CompanyId.Value, entity.TypeTemplateId)))
                    {
                        partnerIntegrationRepository.TryGetNotificationPartnerId(entity.TypeTemplateId, out Partner typeTemplatePartner);
                        var featureIds = notificationRepository.GetTypeTemplateFeatureIds(entity.TypeTemplateId);
                        bool enabled = true;
                        foreach (var featureId in featureIds)
                        {
                            if (!notificationRepository.IsFeatureEnabled(entity.CompanyId.Value, featureId, typeTemplatePartner, entity.CompanyDedicatedFixBroker))
                            {
                                enabled = false;
                                break;
                            }
                        }
                        var dictionary = typeTemplatePartner == null ? null : partnerIntegrationRepository.GetPartnerDictionary(typeTemplatePartner.Id);
                        cache.Add((entity.CompanyId.Value, entity.TypeTemplateId),
                            (notificationRepository.GetNotificationConfiguration(entity.CompanyId.Value, typeTemplatePartner?.Id, dictionary), enabled, dictionary));
                    }
                    (Configuration config, bool featureEnabled, Dictionary<string, string> partnerDictionary)
                        = cache[(entity.CompanyId.Value, entity.TypeTemplateId)];


                    if (!featureEnabled)
                    {
                        logger.LogWarning("The feature associated to the notification is disabled for the company (Company ID: {CompanyId}, Queue ID: {QueueId}).",
                            entity.CompanyId.Value, queueId);
                        notificationRepository.LogQueueItemProcessingFailure(queueId);
                    }

                    if (!notificationRepository.GetCertentTrackingIdForOutboundEmail(queueId, out string id))
                    {
                        notificationRepository.LogQueueItemProcessingFailure(queueId);
                        return;
                    }

                    var mergeContext = mergeService.CreateMergeContext()
                        .WithCompanyContactId((int?)entity.CompanyContactId)
                        .WithCompanyId((int?)entity.CompanyId)
                        .WithEquityHolderId((int?)entity.EquityHolderId)
                        .WithExerciseId((int?)entity.ExerciseId)
                        .WithNotificationQueueId((int?)queueId)
                        .WithRsAwardId((int?)entity.RsAwardId)
                        .WithSecurityTransactionId((int?)entity.SecurityIssueId)
                        .WithSeedCapitalIssueId((int?)entity.SeedCapitalSecurityIssueId)
                        .WithStockOptionId((int?)entity.StockOptionId)
                        .WithDocumentPackageId((int?)entity.DocumentPackageId)
                        .WithDocumentEnvelopeId((int?)entity.DocumentEnvelopeId)
                        .WithDocumentEnvelopeRecipientId((int?)entity.DocumentEnvelopeRecipientId)
                        .WithPartnerDictionary(partnerDictionary)
                        .Overriding<EmailAddressTag>(entity.EmailAddress)
                        .Overriding<FirstNameTag>(entity.FirstName)
                        .Overriding<LastNameTag>(entity.LastName)
                        .Overriding<PhoneTag>(entity.Phone)
                        .Overriding<SigningSessionLinkTag>(entity.SigningSessionLink);

                    var merge = new Merger(mergeContext);

                    // Handle signing session link
                    if (merge.GetMergeTokens(entity.Body, nameof(entity.SigningSessionLink)).Any()
                        || merge.GetMergeTokens(entity.Subject, nameof(entity.SigningSessionLink)).Any())
                    {
                        if (string.IsNullOrWhiteSpace(entity.SigningSessionLink))
                        {
                            logger.LogError("Required replacement value for merge tag {MergeTagName} not found (Queue ID: {QueueId}).", nameof(entity.SigningSessionLink), queueId);
                            notificationRepository.LogQueueItemProcessingFailure(queueId);
                            return;
                        }
                    }

                    var recipients = notificationRepository.GetRecipients(entity);

                    var renderedEmail = new RenderedEmail()
                    {
                        Subject = merge.Text(entity.Subject),
                        Body = merge.Email(entity.Body, out IList<EmailAttachment> attachments),
                        Attachments = attachments,
                        Tos = recipients.Select(x => new MailAddress(x)).ToList(),
                    }
                    .AddBccAddress(config.BccEmail)
                    .WithFromAddress(config.SenderEmail, config.SenderName)
                    .WithId(id);

                    var sendResult = await _emailService.SendEmailAsync(renderedEmail);
                    if (!sendResult)
                    {
                        logger.LogError("Vendor send mail method returned a failure response (Queue ID: {QueueId}).", queueId);
                        notificationRepository.LogQueueItemProcessingFailure(queueId);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Unable to process notification (Queue ID: {QueueId}).", queueId);
                    notificationRepository.LogQueueItemProcessingFailure(queueId);
                    return;
                }

                notificationRepository.LogEmailProviderAcceptance(queueId);
            }
        }
    }
}
