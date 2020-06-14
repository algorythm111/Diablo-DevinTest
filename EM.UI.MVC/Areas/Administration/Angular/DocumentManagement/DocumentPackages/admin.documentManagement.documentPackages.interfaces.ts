declare namespace admin.documentManagement.documentPackages {
    export interface IDocumentPackageService {
        getLinkedEquityHolderSummaries(id: number, pageSize: number, page: number, filter: ILinkedEquityHolderSummaryFilter, sort: settings.company.dtos.ISort): angular.IHttpPromise<ILinkedEquityHolderSummaryDto[]>;
        getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto>;
        getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: settings.company.dtos.ISort): ng.IHttpPromise<IPackageDto[]>;
        deletePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
    }

    export interface IDocumentPackageGateway {
        getLinkedEquityHolderSummaries(id: number, pageSize: number, page: number, filter: ILinkedEquityHolderSummaryFilter, sort: settings.company.dtos.ISort): angular.IHttpPromise<ILinkedEquityHolderSummaryDto[]>;
        getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto>;
        getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: settings.company.dtos.ISort): ng.IHttpPromise<IPackageDto[]>;
        deletePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
    }

    export interface IPackagetDtoFilter {
        name: string[];
        packageType: PackageType[];
        status: PackageStatus[];
        totalCompleted: number[];
        totalReleased: number[];
        linkedType: recipients.RecipientDynamicType[];
        templateDocumentCounts: number[];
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
        templateDocumentCounts: number;
        totalErrors: number;

        packageTypeDetails: recipients.IEnumDetail<PackageType>;
        statusDetails: recipients.IEnumDetail<PackageStatus>;
        linkedTypeDetails: recipients.IEnumDetail<recipients.RecipientDynamicType>;
    }

    export interface IPackageDetailDto extends IPackageBaseDto {
        documents: IDocument[],
        recipients: admin.documentManagement.recipients.ISigner[],
        setSigningOrder: boolean
    }

    export interface ILinkedEquityHolderSummaryFilter {

    }

    export interface ILinkedRecipientSummaryDto {
        status: EnvelopeStatus;
        statusDate: string;
    }

    export interface ILinkedEquityHolderSummaryDto extends ILinkedRecipientSummaryDto {
        firstName: string;
        equityHolderCode: string;
        relationship: string;
        equityHolderStatus: string;
        hireDate: Date | string;
        terminiationDate: Date | string;
        jobTitle: string;
        department: string;
        experienceGroup: string;
        subsidiary: string;
        displayName: string;
    }

    export interface IEnumDetailsProvider {
        PackageTypeLookup: {
            [key: string]: recipients.IEnumDetail<PackageType>
        };

        PackageStatusLookup: {
            [key: string]: recipients.IEnumDetail<PackageStatus>
        }
    }
}
