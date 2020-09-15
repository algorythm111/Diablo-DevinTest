declare namespace admin.documentManagement.documentPackages {
    export interface IDocumentPackageService {
        deletePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
        getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: uic.types.ISort): ng.IHttpPromise<IPackageDto[]>;
        getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto>;
        clonePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
        getDocumentLibraryList(pageSize: number, page: number, filter: IEnvelopeDocumentLibraryFilter, sort: uic.types.ISort): ng.IHttpPromise<IEnvelopeDocumentLibraryDto[]>;
    }

    export interface IDocumentPackageGateway {
        deletePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
        getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: uic.types.ISort): ng.IHttpPromise<IPackageDto[]>;
        getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto>;
        clonePackage(id: number): ng.IPromise<util.interfaces.ISaveResult>;
        getDocumentLibraryList(pageSize: number, page: number, filter: IEnvelopeDocumentLibraryFilter, sort: uic.types.ISort): ng.IHttpPromise<IEnvelopeDocumentLibraryDto[]>;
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

    export interface IEnvelopeDocumentLibraryDto {
        id: number;
        category: string;
        documentCode: string;
        documentFriendlyName: string;
        recipientLinkType: documentManagement.recipients.RecipientLinkType;
        recipientLinkTypeDetail: IEnumDetail<documentManagement.recipients.RecipientLinkType>;
        attachedIdentifier: string;
        attachedTo: string;
        envelopeId: number;
        packageId: number;
        packageType: documentManagement.documentPackages.PackageType;
        packageTypeDetail: IEnumDetail<documentManagement.documentPackages.PackageType>;
        packageName: string;
        envelopeCode: string;
        envelopeStatus: documentManagement.documentEnvelopes.EnvelopeStatus;
        envelopeStatusDetail: IEnumDetail<documentManagement.documentEnvelopes.EnvelopeStatus>;
        envelopeStatusDate: string | Date;
        download: string;
        view: string;
    }

    export interface IEnvelopeDocumentLibraryFilter {
        category: string[];
        documentCode: string[];
        documentFriendlyName: string[];
        attachedIdentifier: string[];
        packageType: documentManagement.documentPackages.PackageType[];
        packageName: string[];
        envelopeCode: string[];
        envelopeStatus: documentManagement.documentEnvelopes.EnvelopeStatus[];
        envelopeStatusDate: (string | Date)[];
    }
}
