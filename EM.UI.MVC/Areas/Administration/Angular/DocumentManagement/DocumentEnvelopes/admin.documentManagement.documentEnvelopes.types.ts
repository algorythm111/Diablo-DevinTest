namespace admin.documentManagement.documentEnvelopes {
    export const enum EnvelopeStatus {
        Invalid = "Invalid",
        Pending = "Pending",
        Processing = "Processing",
        Released = "Released",
        WaitingForOthers = "WaitingForOthers",
        Completed = "Completed",
        Declined = "Declined",
        Error = "Error",
        Voided = "Voided"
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
        Voided = "Voided ",
        RecipientValidationError = "RecipientValidationError",
        Error = "Error",
        RecipientError = "RecipientError"
    }

    export const enum EnvelopeMessageType {
        UnknownError = "UnknownError"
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

    export interface IDocumentEnvelopeService {
        getEnvelopeDetails(packageId: number, entityId: number, linkType: recipients.RecipientLinkType): ng.IHttpPromise<IEnvelopeDetailDto>;
        getEnvelopeDocuments(packageId: number, entityId: number, linkType: recipients.RecipientLinkType): ng.IHttpPromise<IEnvelopeDocumentDto[]>;
        getEnvelopeRecipients(packageId: number, entityId: number, linkType: recipients.RecipientLinkType): ng.IHttpPromise<IEnvelopeRecipientDto[]>;
        getEnvelopeEvents(packageId: number, entityId: number, linkType: recipients.RecipientLinkType): ng.IHttpPromise<IEnvelopeEventDto[]>;

        getLinkedEquityHolderSummaries(id: number, pageSize: number, page: number, filter: ILinkedEquityHolderSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedEquityHolderSummaryDto[]>;
        releaseEquityHolderEnvelopes(id: number, equityHolders: ILinkedEquityHolderSummaryDto[]): ng.IPromise<ISaveResult>;

        getLinkedGrantSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantSummaryDto[]>;
        releaseGrantEnvelopes(packageId: number, grants: ILinkedGrantSummaryDto[]): ng.IPromise<ISaveResult>;

        getLinkedPlanSummaries(id: number, pageSize: number, page: number, filter: ILinkedPlanSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedPlanSummaryDto[]>;
        releasePlanEnvelopes(packageId: number, grants: ILinkedPlanSummaryDto[]): ng.IPromise<ISaveResult>;

        getLinkedGrantPackageCodeSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantPackageCodeSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantPackageCodeSummaryDto[]>;
        releaseGrantPackageCodeEnvelopes(packageId: number, grants: ILinkedGrantPackageCodeSummaryDto[]): ng.IPromise<ISaveResult>;
    }

    export interface IDocumentEnvelopeGateway {
        getEnvelopeDetails(packageId: number, entityId: number, linkType: number): ng.IHttpPromise<IEnvelopeDetailDto>;
        getEnvelopeDocuments(packageId: number, entityId: number, linkType: number): ng.IHttpPromise<IEnvelopeDocumentDto[]>;
        getEnvelopeRecipients(packageId: number, entityId: number, linkType: number): ng.IHttpPromise<IEnvelopeRecipientDto[]>;
        getEnvelopeEvents(packageId: number, entityId: number, linkType: number): ng.IHttpPromise<IEnvelopeEventDto[]>;

        getLinkedEquityHolderSummaries(id: number, pageSize: number, page: number, filter: ILinkedEquityHolderSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedEquityHolderSummaryDto[]>;
        releaseEquityHolderEnvelopes(id: number, equityHolders: ILinkedEquityHolderSummaryDto[]): ng.IPromise<ISaveResult>;

        getLinkedGrantSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantSummaryDto[]>;
        releaseGrantEnvelopes(packageId: number, grants: ILinkedGrantSummaryDto[]): ng.IPromise<ISaveResult>;

        getLinkedPlanSummaries(id: number, pageSize: number, page: number, filter: ILinkedPlanSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedPlanSummaryDto[]>;
        releasePlanEnvelopes(packageId: number, grants: ILinkedPlanSummaryDto[]): ng.IPromise<ISaveResult>;

        getLinkedGrantPackageCodeSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantPackageCodeSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantPackageCodeSummaryDto[]>;
        releaseGrantPackageCodeEnvelopes(packageId: number, grants: ILinkedGrantPackageCodeSummaryDto[]): ng.IPromise<ISaveResult>;
    }

    export interface IEnvelopeDetailDto {
        envelopeCode: string;
        envelopeStatus: string;
        envelopeStatusDetail: IEnumDetail<EnvelopeStatus>;
        statusDate: string | Date;
        createdDate: string | Date;
        linkType: string;
        linkTypeDetail: IEnumDetail<recipients.RecipientLinkType>;
        releaseDate: string | Date;
    }

    export interface IEnvelopeDocumentDto {
        name: string;
        documentCode: string;
        category: string;
    }

    export interface IEnvelopeRecipientDto {
        signOrder: number;
        displayName: string;
        email: string;
        type: string;
        equityHolderCode: string;
        signerRole: string;
        signerRoleDetail: IEnumDetail<recipients.SignerRole>;
        status: string;
        statusDetail: IEnumDetail<EnvelopeRecipientStatus>;
        statusDate: string | Date
    }

    export interface IEnvelopeEventDto {
        envelopeRecipientId: number;
        eventType: string;
        eventTypeDetail: IEnumDetail<EnvelopeEventType>;
        message: string;
        messageType: string;
        messageTypeDetail: IEnumDetail<EnvelopeMessageType>;
        notificationQueueId: number;
        performedBy: string;
        timeStamp: string | Date;
    }

    export interface ILinkedRecipientSummaryDto {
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
        status: EnvelopeStatus[];
        statusDate: string[];
        displayName: string[];
        equityHolderCode: string[];
        envelopeCode: string[];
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
        planName: string;
    }

    export interface ILinkedGrantSummaryFilter extends ILinkedRecipientSummaryFilterDto {
        grantDate: string[];
        grantNumber: string[];
        grantPackageCode: string[];
        grantStatus: string[];
        grantType: string[];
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

}