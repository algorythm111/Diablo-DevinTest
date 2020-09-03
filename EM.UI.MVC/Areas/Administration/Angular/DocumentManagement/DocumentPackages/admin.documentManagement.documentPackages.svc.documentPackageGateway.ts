namespace admin.documentManagement.documentPackages {
    (function () {
        angular.module("admin.documentManagement.documentPackages")
            .service("admin.documentManagement.documentPackages.documentPackageGateway", [
                "gatewaySvc",
                (gatewaySvc) => new documentPackageGateway(gatewaySvc)]);

        class documentPackageGateway implements IDocumentPackageGateway {
            constructor(private gatewaySvc: any) { }

            getPackageSummary(id: number): angular.IHttpPromise<IPackageDto> {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/documentmanagement/packages/" + id + "/summary")
                    .query()
                    .$promise;
            }

            deletePackage(id: number): angular.IPromise<util.interfaces.ISaveResult> {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/documentmanagement/packages/" + id)
                    .delete()
                    .$promise;
            }

            clonePackage(id: number): angular.IPromise<util.interfaces.ISaveResult> {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/documentmanagement/packages/" + id + "/clone")
                    .set()
                    .$promise;
            }

            getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: uic.types.ISort): angular.IHttpPromise<IPackageDto[]> {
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

            getDocumentLibraryList(pageSize: number, page: number, filter: IEnvelopeDocumentLibraryFilter, sort: uic.types.ISort): angular.IHttpPromise<IEnvelopeDocumentLibraryDto[]> {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/documentmanagement/documentList", {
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
