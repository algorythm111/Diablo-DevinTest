namespace admin.documentManagement.documentPackages {
    (function () {
        angular.module("admin.documentManagement.documentPackages")
            .service("admin.documentManagement.documentPackages.documentPackageService", [
                "admin.documentManagement.documentPackages.documentPackageGateway",
                "admin.documentmanagement.documentPackages.enumDetailLookup",
                "admin.documentmanagement.contactinfo.enumDetailLookup",
                "admin.documentManagement.documentEnvelopes.enumProvider",
                "$q",
                (gateway, enumDetailLookup, recepientEnumDetailLookup, envelopeEnumProvider, $q) =>
                    new documentPackageService(gateway, enumDetailLookup, recepientEnumDetailLookup, envelopeEnumProvider, $q)]);

        class documentPackageService implements IDocumentPackageService {
            constructor(private gateway: IDocumentPackageGateway,
                private enumDetailLookup: IEnumDetailsProvider,
                private recipientEnumDetailLookup: recipients.IEnumDetailsProvider,
                private envelopeDetailLookup: documentEnvelopes.IEnumProvider,
                private $q: ng.IQService) { }

            getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto> {
                let defer = this.$q.defer<ng.IHttpResponse<IPackageDto>>();
                let promise = this.gateway.getPackageSummary(packageId);
                promise.then(response => {
                    this.setAdditionalFields(response.data);
                    defer.resolve(response);
                })
                return defer.promise;
            }

            deletePackage(id: number): angular.IPromise<util.interfaces.ISaveResult> {
                return this.gateway.deletePackage(id);
            }

            getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: uic.types.ISort): angular.IHttpPromise<IPackageDto[]> {
                let defer = this.$q.defer<ng.IHttpResponse<IPackageDto[]>>();
                let promise = this.gateway.getPackages(pageSize, page, filter, sort);
                promise.then(r => {
                    r.data.forEach(d => this.setAdditionalFields(d));
                    defer.resolve(r);
                }).catch(e => defer.reject(e));
                return defer.promise;
            }
            
            clonePackage(id: number): angular.IPromise<util.interfaces.ISaveResult> {
                return this.gateway.clonePackage(id);
            }

            getDocumentLibraryList(pageSize: number, page: number, filter: IEnvelopeDocumentLibraryFilter, sort: uic.types.ISort): angular.IHttpPromise<IEnvelopeDocumentLibraryDto[]> {
                var promise = this.gateway.getDocumentLibraryList(pageSize, page, filter, sort);
                promise.then(r => r.data.forEach(d => {
                    d.envelopeStatusDetail = this.envelopeDetailLookup.envelopeStatus[d.envelopeStatus];
                    d.packageTypeDetail = this.enumDetailLookup.PackageTypeLookup[d.packageType];
                    d.recipientLinkTypeDetail = this.recipientEnumDetailLookup.RecipientLinkType[d.recipientLinkType];
                    d.attachedTo = d.recipientLinkTypeDetail.description + ": " + d.attachedIdentifier;
                }));
                return promise;
            }

            private setAdditionalFields(packageDto: IPackageDto) {
                packageDto.lastModDateTime = new Date(packageDto.lastModDateTime);
                packageDto.linkedTypeDetails = packageDto.linkedType == null ? null : this.recipientEnumDetailLookup.RecepientDynamicTypeLookup[packageDto.linkedType];
                packageDto.packageTypeDetails = packageDto.packageType == null ? null : this.enumDetailLookup.PackageTypeLookup[packageDto.packageType];
                packageDto.statusDetails = packageDto.status == null ? null : this.enumDetailLookup.PackageStatusLookup[packageDto.status];
            }
        }
    })();
}
