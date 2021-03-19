namespace EM.DTO.Documents.Enums
{
    public enum EnvelopeEventType
    {
        Created = 1,
        Queued,
        Released,
        NotificationQueueIdCreated,
        RecipientViewed,
        RecipientSigned,
        RecipientApproved,
        RecipientDeclined,
        Completed,
        DeletedAtVendor,
        Voided,
        RecipientValidationError,
        Error,
        RecipientError,
        Migration,
        NotificationQueueWebhookEvent,
    }
}
