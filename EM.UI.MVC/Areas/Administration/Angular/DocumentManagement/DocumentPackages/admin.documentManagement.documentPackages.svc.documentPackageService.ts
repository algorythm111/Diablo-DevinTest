namespace admin.documentManagement.documentPackages {

    export class DocumentPackageService {

        static readonly $inject = [
            "admin.documentManagement.documentPackages.documentPackageGateway",
            "admin.documentmanagement.documentPackages.enumDetailLookup",
            "admin.documentmanagement.contactinfo.enumDetailLookup",
            "$q",
        ];

        constructor(
            private gateway: DocumentPackageGateway,
            private enumDetailLookup: IEnumDetailsProvider,
            private recipientEnumDetailLookup: recipients.IEnumDetailsProvider,
            private $q: ng.IQService
        ) { }

        public getPackageSummary(packageId: number) {
            const defer = this.$q.defer<ng.IHttpResponse<IPackageDto>>();
            const promise = this.gateway.getPackageSummary(packageId);
            promise.then(response => {
                this.setAdditionalFields(response.data);
                defer.resolve(response);
            }).catch(e => defer.reject(e));
            return defer.promise;
        }

        public deletePackage(id: number) {
            return this.gateway.deletePackage(id);
        }

        public getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: uic.types.ISort) {
            const defer = this.$q.defer<ng.IHttpResponse<IPackageDto[]>>();
            const promise = this.gateway.getPackages(pageSize, page, filter, sort);
            promise.then(r => {
                r.data.forEach(d => this.setAdditionalFields(d));
                defer.resolve(r);
            }).catch(e => defer.reject(e));
            return defer.promise;
        }

        public clonePackage(id: number) {
            return this.gateway.clonePackage(id);
        }

        public releasePackages(packageIds: number[]) {
            return this.gateway.releasePackages(packageIds);
        }

        public remindPackages(packageIds: number[]) {
            return this.gateway.remindPackages(packageIds);
        }

        public getDocumentLibraryList(pageSize: number, page: number, filter: IEnvelopeDocumentLibraryFilter, sort: uic.types.ISort) {
            return this.gateway.getDocumentLibraryList(pageSize, page, filter, sort);
        }

        private setAdditionalFields(packageDto: IPackageDto) {
            packageDto.lastModDateTime = new Date(packageDto.lastModDateTime);
            packageDto.linkedTypeDetails = packageDto.linkedType == null ? null : this.recipientEnumDetailLookup.RecepientDynamicTypeLookup[packageDto.linkedType];
            packageDto.packageTypeDetails = packageDto.packageType == null ? null : this.enumDetailLookup.PackageTypeLookup[packageDto.packageType];
            packageDto.statusDetails = packageDto.status == null ? null : this.enumDetailLookup.PackageStatusLookup[packageDto.status];
            packageDto.effectiveDate = packageDto.effectiveDate == null ? null : new Date(packageDto.effectiveDate);
        }
    }

    (() => {
        angular.module("admin.documentManagement.documentPackages")
            .service("admin.documentManagement.documentPackages.documentPackageService", DocumentPackageService);
    })();
}
