declare namespace admin.documentManagement.documentPackages {
    export interface IDocumentPackageService {
        getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: settings.company.dtos.ISort): ng.IHttpPromise<IPackageDto[]>;
    }

    export interface IDocumentPackageGateway {
        getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: settings.company.dtos.ISort): ng.IHttpPromise<IPackageDto[]>;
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

    export interface IPackageDto {
        description: string;
        id: number;
        name: string;
        packageType: string;
        status: string;
        totalCompleted: number;
        totalReleased: number;
        linkedType: string;
        lastModDateTime: string | Date;
        lastModUserId: number;
        templateDocumentCounts: number;
        totalErrors: number;
        effectiveDate: string | Date;

        packageTypeDetails: recipients.IEnumDetail<PackageType>;
        statusDetails: recipients.IEnumDetail<PackageStatus>;
        linkedTypeDetails: recipients.IEnumDetail<PackageLinkedType>;
    }

    interface IPackageDetailDto {
        name: string,
        description: string,
        type: string,
        effectiveDate: Date,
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
