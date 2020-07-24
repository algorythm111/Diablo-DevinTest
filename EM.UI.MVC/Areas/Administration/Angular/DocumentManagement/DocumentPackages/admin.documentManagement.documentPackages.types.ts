declare namespace admin.documentManagement.documentPackages {
    export interface IDocumentPackageService {
        deletePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
        getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: uic.types.ISort): ng.IHttpPromise<IPackageDto[]>;
        getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto>;

        getLinkedEquityHolderSummaries(id: number, pageSize: number, page: number, filter: ILinkedEquityHolderSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedEquityHolderSummaryDto[]>;
        releaseEquityHolderEnvelopes(id: number, equityHolders: ILinkedEquityHolderSummaryDto[]): ng.IPromise<ISaveResult>;

        getLinkedGrantSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantSummaryDto[]>;
        releaseGrantEnvelopes(packageId: number, grants: ILinkedGrantSummaryDto[]): ng.IPromise<ISaveResult>;

        getLinkedPlanSummaries(id: number, pageSize: number, page: number, filter: ILinkedPlanSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedPlanSummaryDto[]>;
        releasePlanEnvelopes(packageId: number, grants: ILinkedPlanSummaryDto[]): ng.IPromise<ISaveResult>;

        getLinkedGrantPackageCodeSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantPackageCodeSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantPackageCodeSummaryDto[]>;
        releaseGrantPackageCodeEnvelopes(packageId: number, grants: ILinkedGrantPackageCodeSummaryDto[]): ng.IPromise<ISaveResult>;
    }

    export interface IDocumentPackageGateway {
        deletePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
        getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: uic.types.ISort): ng.IHttpPromise<IPackageDto[]>;
        getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto>;

        getLinkedEquityHolderSummaries(id: number, pageSize: number, page: number, filter: ILinkedEquityHolderSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedEquityHolderSummaryDto[]>;
        releaseEquityHolderEnvelopes(id: number, equityHolders: ILinkedEquityHolderSummaryDto[]): ng.IPromise<ISaveResult>;

        getLinkedGrantSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantSummaryDto[]>;
        releaseGrantEnvelopes(packageId: number, grants: ILinkedGrantSummaryDto[]): ng.IPromise<ISaveResult>;

        getLinkedPlanSummaries(id: number, pageSize: number, page: number, filter: ILinkedPlanSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedPlanSummaryDto[]>;
        releasePlanEnvelopes(packageId: number, grants: ILinkedPlanSummaryDto[]): ng.IPromise<ISaveResult>;

        getLinkedGrantPackageCodeSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantPackageCodeSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantPackageCodeSummaryDto[]>;
        releaseGrantPackageCodeEnvelopes(packageId: number, grants: ILinkedGrantPackageCodeSummaryDto[]): ng.IPromise<ISaveResult>;
    }

    export interface IPackagetDtoFilter {
        name: string[];
        packageType: PackageType[];
        status: PackageStatus[];
        totalCompleted: number[];
        totalReleased: number[];
        linkedType: recipients.RecipientDynamicType[];
        totalErrors: number[];
        effectiveDate: Date[];
    }

    export interface IPackageBaseDto {
        id: number;
        description: string;
        name: string;
        packageType: string;
        lastModDateTime: string | Date;
        lastModUserId: number;
        effectiveDate: string | Date;
        publicToParticipantPortal: boolean;
    }

    export interface IPackageDto extends IPackageBaseDto {
        status: string;
        totalCompleted: number;
        totalReleased: number;
        linkedType: string;
        totalErrors: number;

        packageTypeDetails: IEnumDetail<PackageType>;
        statusDetails: IEnumDetail<PackageStatus>;
        linkedTypeDetails: IEnumDetail<recipients.RecipientDynamicType>;
    }

    export interface IPackageDetailDto extends IPackageBaseDto {
        documents: IDocument[],
        recipients: admin.documentManagement.recipients.ISigner[],
        setSigningOrder: boolean
    }

    export interface ILinkedRecipientSummaryDto {
        entityId: number;
        status: documentEnvelopes.EnvelopeStatus;
        statusEnumDetail: IEnumDetail<documentEnvelopes.EnvelopeStatus>;
        statusDate: string | Date;
        displayName: string;
        equityHolderCode: string;
        envelopeCode: string;
    }

    export interface ILinkedRecipientSummaryFilterDto {
        status: documentEnvelopes.EnvelopeStatus[];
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

    export interface IEnumDetailsProvider {
        PackageTypeLookup: {
            [key: string]: IEnumDetail<PackageType>
        };

        PackageStatusLookup: {
            [key: string]: IEnumDetail<PackageStatus>
        }
    }
}
