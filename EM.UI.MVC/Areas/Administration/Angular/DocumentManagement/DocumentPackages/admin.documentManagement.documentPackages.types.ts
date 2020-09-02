declare namespace admin.documentManagement.documentPackages {
    export interface IDocumentPackageService {
        deletePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
        getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: uic.types.ISort): ng.IHttpPromise<IPackageDto[]>;
        getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto>;
        clonePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
    }

    export interface IDocumentPackageGateway {
        deletePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
        getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: uic.types.ISort): ng.IHttpPromise<IPackageDto[]>;
        getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto>;
        clonePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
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

    export interface IEnumDetailsProvider {
        PackageTypeLookup: {
            [key: string]: IEnumDetail<PackageType>
        };

        PackageStatusLookup: {
            [key: string]: IEnumDetail<PackageStatus>
        }
    }
}
