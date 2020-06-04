declare namespace admin.documentManagement.documentPackages {
    export interface IDocumentPackageService {
        getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto>;
        getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: settings.company.dtos.ISort): ng.IHttpPromise<IPackageDto[]>;
        deletePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
    }

    export interface IDocumentPackageGateway {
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
        linkedType: PackageLinkedType[];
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
        linkedTypeDetails: recipients.IEnumDetail<PackageLinkedType>;
    }

    export interface IPackageDetailDto extends IPackageBaseDto {
        documents: IDocument[],
        recipients: admin.documentManagement.recipients.ISigner[],
        docLinks: IDocumentLink[],
        setSigningOrder: boolean
    }

    export interface IEnumDetailsProvider {
        PackageTypeLookup: {
            [key: string]: recipients.IEnumDetail<PackageType>
        };

        PackageStatusLookup: {
            [key: string]: recipients.IEnumDetail<PackageStatus>
        }

        PackageLinkedTypeLookup: {
            [key: string]: recipients.IEnumDetail<PackageLinkedType>
        }
    }
}
