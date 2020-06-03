namespace admin.documentManagement.documentPackages {
    (function () {
        angular.module("admin.documentManagement.documentPackages")
            .service("admin.documentManagement.documentPackages.documentPackageService", [
                "admin.documentManagement.documentPackages.documentPackageGateway",
                "admin.documentmanagement.documentPackages.enumDetailLookup",
                "$q",
                (gateway, enumDetailLookup, $q) => new documentPackageService(gateway, enumDetailLookup, $q)]);

        class documentPackageService implements IDocumentPackageService {
            constructor(private gateway: IDocumentPackageGateway,
                private enumDetailLookup: IEnumDetailsProvider,
                private $q: ng.IQService) {

            }
            getPackageSummary(packageId: number): angular.IHttpPromise<IPackageDto> {
                return this.gateway.getPackageSummary(packageId);
            }
            deletePackage(id: number): angular.IPromise<util.interfaces.ISaveResult> {
                return this.gateway.deletePackage(id);
            }
            getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: settings.company.dtos.ISort): angular.IHttpPromise<IPackageDto[]> {
                var defer = this.$q.defer<ng.IHttpResponse<IPackageDto[]>>();
                var promise = this.gateway.getPackages(pageSize, page, filter, sort);
                promise.then(r => {
                    r.data.forEach(d => {
                        d.lastModDateTime = new Date(d.lastModDateTime);
                        d.linkedTypeDetails = d.linkedType == null ? null : this.enumDetailLookup.PackageLinkedTypeLookup[d.linkedType];
                        d.packageTypeDetails = d.packageType == null ? null : this.enumDetailLookup.PackageTypeLookup[d.packageType];
                        d.statusDetails = d.status == null ? null : this.enumDetailLookup.PackageStatusLookup[d.status];
                    });

                    defer.resolve(r);
                }).catch(e => defer.reject(e));
                return defer.promise;
            }
        }
    })();
}
