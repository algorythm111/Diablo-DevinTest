namespace admin.documentManagement.documentEnvelopes {
    (function () {
        let enumProvider: IEnumProvider = {
            envelopeStatus: {
                [EnvelopeStatus.Completed]: {
                    description: "Completed",
                    enum: EnvelopeStatus.Completed
                },
                [EnvelopeStatus.Declined]: {
                    description: "Declined",
                    enum: EnvelopeStatus.Declined
                },
                [EnvelopeStatus.Error]: {
                    description: "Error",
                    enum: EnvelopeStatus.Error
                },
                [EnvelopeStatus.Invalid]: {
                    description: "Invalid",
                    enum: EnvelopeStatus.Invalid
                },
                [EnvelopeStatus.Pending]: {
                    description: "Pending",
                    enum: EnvelopeStatus.Pending
                },
                [EnvelopeStatus.Processing]: {
                    description: "Processing",
                    enum: EnvelopeStatus.Processing
                },
                [EnvelopeStatus.Released]: {
                    description: "Released",
                    enum: EnvelopeStatus.Released
                },
                [EnvelopeStatus.Voided]: {
                    description: "Voided",
                    enum: EnvelopeStatus.Voided
                },
                [EnvelopeStatus.WaitingForOthers]: {
                    description: "Waiting For Others",
                    enum: EnvelopeStatus.WaitingForOthers
                },
                [EnvelopeStatus.Uploaded]: {
                    description: "Uploaded",
                    enum: EnvelopeStatus.Uploaded
                },
                [EnvelopeStatus.Releasing]: {
                    description: "Releasing",
                    enum: EnvelopeStatus.Releasing
                },
                [EnvelopeStatus.Queued]: {
                    description: "Queued",
                    enum: EnvelopeStatus.Queued
                },
            },
            envelopeRecipientStatus: {
                [EnvelopeRecipientStatus.Completed]: {
                    description: "Completed",
                    enum: EnvelopeRecipientStatus.Completed
                },
                [EnvelopeRecipientStatus.Declined]: {
                    description: "Declined",
                    enum: EnvelopeRecipientStatus.Declined
                },
                [EnvelopeRecipientStatus.Error]: {
                    description: "Error",
                    enum: EnvelopeRecipientStatus.Error
                },
                [EnvelopeRecipientStatus.Pending]: {
                    description: "Pending",
                    enum: EnvelopeRecipientStatus.Pending
                },
                [EnvelopeRecipientStatus.Released]: {
                    description: "Released",
                    enum: EnvelopeRecipientStatus.Released
                },
                [EnvelopeRecipientStatus.Viewed]: {
                    description: "Viewed",
                    enum: EnvelopeRecipientStatus.Viewed
                },
            },
            eventType: {
                [EnvelopeEventType.Completed]: {
                    description: "Envelope Completed",
                    enum: EnvelopeEventType.Completed
                },
                [EnvelopeEventType.Created]: {
                    description: "Envelope Created",
                    enum: EnvelopeEventType.Created
                },
                [EnvelopeEventType.DeletedAtVendor]: {
                    description: "Envelope Deleted at Vendor",
                    enum: EnvelopeEventType.DeletedAtVendor
                },
                [EnvelopeEventType.Error]: {
                    description: "Envelope Error",
                    enum: EnvelopeEventType.Error
                },
                [EnvelopeEventType.NotificationQueueIdCreated]: {
                    description: "Notification Queued",
                    enum: EnvelopeEventType.NotificationQueueIdCreated
                },
                [EnvelopeEventType.Queued]: {
                    description: "Envelope Queued",
                    enum: EnvelopeEventType.Queued
                },
                [EnvelopeEventType.RecipientApproved]: {
                    description: "Recipient Approved",
                    enum: EnvelopeEventType.RecipientApproved
                },
                [EnvelopeEventType.RecipientDeclined]: {
                    description: "Recipient Declined",
                    enum: EnvelopeEventType.RecipientDeclined
                },
                [EnvelopeEventType.RecipientError]: {
                    description: "Recipient Error",
                    enum: EnvelopeEventType.RecipientError
                },
                [EnvelopeEventType.RecipientSigned]: {
                    description: "Recipient Signed",
                    enum: EnvelopeEventType.RecipientSigned
                },
                [EnvelopeEventType.RecipientValidationError]: {
                    description: "Recipient Validation Error",
                    enum: EnvelopeEventType.RecipientValidationError
                },
                [EnvelopeEventType.RecipientViewed]: {
                    description: "Recipient Viewed",
                    enum: EnvelopeEventType.RecipientViewed
                },
                [EnvelopeEventType.Released]: {
                    description: "Envelope Released",
                    enum: EnvelopeEventType.Released
                },
                [EnvelopeEventType.Voided]: {
                    description: "Envelope Voided",
                    enum: EnvelopeEventType.Voided
                },
                [EnvelopeEventType.Migration]: {
                    description: "Envelope Migrated",
                    enum: EnvelopeEventType.Migration
                },
                [EnvelopeEventType.NotificationQueueWebhookEvent]: {
                    description: "Notification Queue Event",
                    enum: EnvelopeEventType.NotificationQueueWebhookEvent
                }
            },
            messageType: {
                [EnvelopeMessageType.UnknownError]: {
                    description: "Unknown Error",
                    enum: EnvelopeMessageType.UnknownError
                }
            }
        };

        angular.module("admin.documentManagement.documentEnvelopes")
            .value("admin.documentManagement.documentEnvelopes.enumProvider", enumProvider);
    })();
}