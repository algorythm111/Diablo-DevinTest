declare namespace admin.documentManagement.documentPackages {
    export interface IDocumentPackageService {
        deletePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
        getLinkedEquityHolderSummaries(id: number, pageSize: number, page: number, filter: ILinkedEquityHolderSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedEquityHolderSummaryDto[]>;
        getLinkedGrantSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantSummaryDto[]>;
        getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: uic.types.ISort): ng.IHttpPromise<IPackageDto[]>;
        getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto>;
        releaseEquityHolderEnvelopes(id: number, equityHolders: ILinkedEquityHolderSummaryDto[]): ng.IPromise<ISaveResult>;
        releaseGrantEnvelopes(packageId: number, grants: ILinkedGrantSummaryDto[]): ng.IPromise<ISaveResult>;
    }

    export interface IDocumentPackageGateway {
        deletePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
        getLinkedEquityHolderSummaries(id: number, pageSize: number, page: number, filter: ILinkedEquityHolderSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedEquityHolderSummaryDto[]>;
        getLinkedGrantSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantSummaryDto[]>;
        getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: uic.types.ISort): ng.IHttpPromise<IPackageDto[]>;
        getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto>;
        releaseEquityHolderEnvelopes(id: number, equityHolders: ILinkedEquityHolderSummaryDto[]): ng.IPromise<ISaveResult>;
        releaseGrantEnvelopes(packageId: number, grants: ILinkedGrantSummaryDto[]): ng.IPromise<ISaveResult>;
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
        status: documentEnvelopes.EnvelopeStatus;
        statusEnumDetail: IEnumDetail<documentEnvelopes.EnvelopeStatus>;
        statusDate: string | Date;
        displayName: string;
        equityHolderCode: string;
    }

    export interface ILinkedEquityHolderSummaryFilter {
        status: documentEnvelopes.EnvelopeStatus[];
        statusDate: string[];
        equityHolderCode: string[];
        relationshipToCompany: admin.part.services.EquityHolderRelationship[];
        equityHolderStatus: admin.part.services.EquityHolderStatus[];
        hireDate: string[];
        terminationDate: string[];
        jobTitle: string[];
        department: string[];
        experienceGroup: string[];
        subsidiary: string[];
        displayName: string[];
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

    export interface ILinkedGrantSummaryDto extends ILinkedRecipientSummaryDto {
        grantNumber: string;
        grantType: string;
        awardDate: string | Date;
        grantStatus: string;
        planName: string;
        grantPackageCode: string;
    }

    export interface ILinkedGrantSummaryFilter {
        status: documentEnvelopes.EnvelopeStatus[];
        statusDate: string[];
        displayName: string[];
        equityHolderCode: string[];
        awardNumber: string[];
        awardType: string[];
        awardDate: string[];
        awardStatus: string[];
        planName: string[];
        grantPackageCode: string[];
    }

    export interface IEnumDetailsProvider {
        PackageTypeLookup: {
            [key: string]: IEnumDetail<PackageType>
        };

        PackageStatusLookup: {
            [key: string]: IEnumDetail<PackageStatus>
        }
    }
}
