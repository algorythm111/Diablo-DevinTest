namespace admin.documentManagement.documentPackages {
    (function () {
        angular.module("admin.documentManagement.documentPackages")
            .service("admin.documentManagement.documentPackages.documentPackageGateway", [
                "gatewaySvc",
                (gatewaySvc) => new documentPackageGateway(gatewaySvc)]);

        class documentPackageGateway implements IDocumentPackageGateway {
            constructor(private gatewaySvc: any) { }
            getLinkedEquityHolderSummaries(id: number, pageSize: number, page: number, filter: ILinkedEquityHolderSummaryFilter, sort: settings.company.dtos.ISort): angular.IHttpPromise<ILinkedEquityHolderSummaryDto[]> {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/documentmanagement/packages/:id/linkedEquityHolders", {
                        id: id,
                        pageSize: pageSize,
                        page: page,
                        filters: filter,
                        sort: sort
                    })
                    .query()
                    .$promise;
            }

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
            getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: settings.company.dtos.ISort): angular.IHttpPromise<IPackageDto[]> {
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
