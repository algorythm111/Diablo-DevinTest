namespace admin.documentManagement.documentEnvelopes {
    export const enum EnvelopeStatus {
        Uploaded = "Uploaded",
        Invalid = "Invalid",
        Pending = "Pending",
        Created = "Created",
        Released = "Released",
        WaitingForOthers = "WaitingForOthers",
        Completed = "Completed",
        Declined = "Declined",
        Error = "Error",
        Voided = "Voided",
        Processing = "Processing",
    }

    export const enum EnvelopeRecipientStatus {
        Pending = "Pending",
        Released = "Released",
        Viewed = "Viewed",
        Completed = "Completed",
        Declined = "Declined",
        Error = "Error",
    }

    export const enum EnvelopeEventType {
        Created = "Created",
        Queued = "Queued",
        Released = "Released",
        NotificationQueueIdCreated = "NotificationQueueIdCreated",
        RecipientViewed = "RecipientViewed",
        RecipientSigned = "RecipientSigned",
        RecipientApproved = "RecipientApproved",
        RecipientDeclined = "RecipientDeclined",
        Completed = "Completed",
        DeletedAtVendor = "DeletedAtVendor",
        Voided = "Voided",
        RecipientValidationError = "RecipientValidationError",
        Error = "Error",
        RecipientError = "RecipientError",
        Migration = "Migration",
        NotificationQueueWebhookEvent = "NotificationQueueWebhookEvent"
    }

    export const enum EnvelopeMessageType {
        UnknownError = "UnknownError",
        NotificationQueueError = "NotificationQueueError",
        NotificationQueueWebhookEventBounced = "NotificationQueueWebhookEventBounced",
    }

    export interface IEnumProvider {
        envelopeStatus: {
            [key: string]: IEnumDetail<EnvelopeStatus>
        };
        envelopeRecipientStatus: {
            [key: string]: IEnumDetail<EnvelopeRecipientStatus>
        };
        eventType: {
            [key: string]: IEnumDetail<EnvelopeEventType>
        };
        messageType: {
            [key: string]: IEnumDetail<EnvelopeMessageType>
        };
    }

    export interface IEnvelopeValidationDto {
        recipientIndex: number;
        signOrder: number;
        displayName: string;
        recipientRole: recipients.SignerRole;
        validationMessage: string;
        isCheckboxRemoved?: boolean;
    }

    export interface IEnvelopeDetailDto {
        packageId: number;
        packageName: string;
        entityId: number;
        envelopeCode: string;
        envelopeStatus: string;
        envelopeStatusDetail: IEnumDetail<EnvelopeStatus>;
        statusDate: string | Date;
        createdDate: string | Date;
        linkType: string;
        linkTypeDetail: IEnumDetail<recipients.RecipientLinkType>;
        releaseDate: string | Date;
        linkToCode: string;
        awardType: string;
        vendorAccessURL: string;
    }

    export interface IEnvelopeDocumentDto {
        id: number;
        docId: number;
        name: string;
        documentCode: string;
        category: string;
        isViewing: boolean;
        isDownloading: boolean;
    }

    export interface IEnvelopeRecipientDto {
        recipientIndex: number;
        displayName: string;
        email: string;
        equityHolderCode: string;
        signerRole: string;
        signerRoleDetail: IEnumDetail<recipients.SignerRole>;
        status: string;
        statusDetail: IEnumDetail<EnvelopeRecipientStatus>;
        statusDate: string | Date
    }

    export interface IEnvelopeEventDto {
        eventType: string;
        eventTypeDetail: IEnumDetail<EnvelopeEventType>;
        message: string;
        performedBy: string;
        timeStamp: string | Date;
        envelopeRecipientId: number;
        notificationQueueId: number;
        notificationTemplateCode: string;
    }

    export interface ILinkedRecipientSummaryDto {
        envelopeId: number;
        entityId: number;
        status: EnvelopeStatus;
        statusEnumDetail: IEnumDetail<EnvelopeStatus>;
        statusDate: string | Date;
        displayName: string;
        equityHolderCode: string;
        envelopeCode: string;
        linkType: string;
        linkTypeEnumDetail: IEnumDetail<recipients.RecipientLinkType>
    }

    export interface ILinkedRecipientSummaryFilterDto {
        entityId: number[];
        status: EnvelopeStatus[];
        statusDate: string[];
        displayName: string[];
        equityHolderCode: string[];
        envelopeCode: string[];
        envelopeId: number[];
        linkType: recipients.RecipientLinkType[];
    }

    export interface ILinkedEquityHolderSummaryDto extends ILinkedRecipientSummaryDto {
        relationshipToCompany: admin.part.services.EquityHolderRelationship;
        relationshipToCompanyEnumDetail: IEnumDetail<admin.part.services.EquityHolderRelationship>;
        equityHolderStatus: admin.part.services.EquityHolderStatus;
        equityHolderStatusEnumDetail: IEnumDetail<admin.part.services.EquityHolderStatus>;
        hireDate: string;
        terminationDate: string;
        jobTitle: string;
        department: string;
        experienceGroup: string;
        subsidiary: string;
    }

    export interface ILinkedEquityHolderSummaryFilter extends ILinkedRecipientSummaryFilterDto {
        relationshipToCompany: admin.part.services.EquityHolderRelationship[];
        equityHolderStatus: admin.part.services.EquityHolderStatus[];
        hireDate: string[];
        terminationDate: string[];
        jobTitle: string[];
        department: string[];
        experienceGroup: string[];
        subsidiary: string[];
    }

    export interface ILinkedGrantSummaryDto extends ILinkedRecipientSummaryDto {
        grantDate: string | Date;
        grantNumber: string;
        grantPackageCode: string;
        grantStatus: string;
        grantType: string;
        planId: number;
        planName: string;
        planSequenceNumber: number;
    }

    export interface ILinkedGrantSummaryFilter extends ILinkedRecipientSummaryFilterDto {
        grantDate: string[];
        grantNumber: string[];
        grantPackageCode: string[];
        grantStatus: string[];
        grantType: string[];
        planId: number;
        planName: string[];
    }

    export interface ILinkedPlanSummaryDto extends ILinkedGrantSummaryDto {
        sequenceNumber: number;
    }

    export interface ILinkedPlanSummaryFilter extends ILinkedGrantSummaryFilter {
        sequenceNumber: string[];
    }

    export interface ILinkedGrantPackageCodeSummaryDto extends ILinkedGrantSummaryDto { }
    export interface ILinkedGrantPackageCodeSummaryFilter extends ILinkedGrantSummaryFilter { }

    export interface ILinkedDistributionGroupSummaryDto extends ILinkedRecipientSummaryDto {
        title: string;
        companyName: string;
    }
    export interface ILinkedDistributionGroupSummaryFilter extends ILinkedRecipientSummaryFilterDto {
        title: string[];
        companyName: string[];
    }

    export interface ILinkedTransactionSummaryDto extends ILinkedGrantSummaryDto {
        transactionType: admin.transactions.services.TransactionType;
        transactionTypeDetail: IEnumDetail<admin.transactions.services.TransactionType>;
        transactionStatus: admin.transactions.services.TransactionStatus;
        transactionStatusDetail: IEnumDetail<admin.transactions.services.TransactionStatus>;
        transactionDate: string | Date;
        transactionShares: number;
        transactionSequenceNumber: number;
        transactionId: number;

    }
    export interface ILinkedTransactionSummaryFilterDto extends ILinkedGrantSummaryFilter {
        transactionType: string[];
        transactionStatus: string[];
        transactionDate: string[];
        transactionShares: number[];
        transactionSequenceNumber: number[];
    }

    export interface ILinkedSeedCapitalAcceptanceGrantPackageCodeSummaryDto extends ILinkedRecipientSummaryDto {
        grantActionSetup: string;
        grantActionSetupDetail: IEnumDetail<admin.grants.GrantActionSetup>;
        grantPackageCode: string;
        issueDate: string | Date;
        securityName: string;
        debtIssued: number;
        conversionSecurityName: string;
        debtIdNumber: string;
    }

    export interface ILinkedSeedCapitalAcceptanceGrantPackageCodeSummaryFilterDto extends ILinkedRecipientSummaryFilterDto {
        grantActionSetup: string[];
        grantPackageCode: string[];
        issueDate: string[];
        securityName: string[];
        debtIssued: number[];
        conversionSecurityName: string[];
        debtIdNumber: string[];
    }
}