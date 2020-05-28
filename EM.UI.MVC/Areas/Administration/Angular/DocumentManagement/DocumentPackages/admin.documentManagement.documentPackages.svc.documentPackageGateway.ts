namespace admin.documentManagement.documentPackages {
    (function () {
        angular.module("admin.documentManagement.documentPackages")
            .service("admin.documentManagement.documentPackages.documentPackageGateway", [
                "gatewaySvc",
                (gatewaySvc) => new documentPackageGateway(gatewaySvc)]);

        class documentPackageGateway implements IDocumentPackageGateway {
            constructor(private gatewaySvc: any) { }
            getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: settings.company.dtos.ISort): angular.IHttpPromise<IPackageDto[]> {
                console.dir(filter);
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/documentmanagement/packages", {
                        pageSize: pageSize,
                        page: page,
                        filters: filter,
                        sort: sort
                    })
                    .query()
                    .$promise;
            }
        }
    })();
}
