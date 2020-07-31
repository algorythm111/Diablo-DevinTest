namespace admin.documentManagement.documentPackages {
    (function () {
        angular.module("admin.documentManagement.documentPackages")
            .service("admin.documentManagement.documentPackages.documentPackageGateway", [
                "gatewaySvc",
                (gatewaySvc) => new documentPackageGateway(gatewaySvc)]);

        class documentPackageGateway implements IDocumentPackageGateway {
            constructor(private gatewaySvc: any) { }

            getLinkedPlanSummaries(id: number, pageSize: number, page: number, filter: ILinkedPlanSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedPlanSummaryDto[]> {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/documentmanagement/packages/:id/linkedPlans", {
                        id: id,
                        pageSize: pageSize,
                        page: page,
                        filters: filter,
                        sort: sort
                    })
                    .query()
                    .$promise;
            }

            releasePlanEnvelopes(packageId: number, grants: ILinkedPlanSummaryDto[]): angular.IPromise<ISaveResult> {
                return this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/packages/" + packageId + "/releaseplans")
                    .set(grants)
                    .$promise;
            }

            getLinkedGrantSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantSummaryDto[]> {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/documentmanagement/packages/:id/linkedAwards", {
                        id: id,
                        pageSize: pageSize,
                        page: page,
                        filters: filter,
                        sort: sort
                    })
                    .query()
                    .$promise;
            }

            getLinkedGrantPackageCodeSummaries(id: number, pageSize: number, page: number, filter: ILinkedGrantPackageCodeSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedGrantPackageCodeSummaryDto[]> {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/documentmanagement/packages/:id/linkedGrantPackageCodes", {
                        id: id,
                        pageSize: pageSize,
                        page: page,
                        filters: filter,
                        sort: sort
                    })
                    .query()
                    .$promise;
            }

            getLinkedEquityHolderSummaries(id: number, pageSize: number, page: number, filter: ILinkedEquityHolderSummaryFilter, sort: uic.types.ISort): angular.IHttpPromise<ILinkedEquityHolderSummaryDto[]> {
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

            releaseGrantEnvelopes(packageId: number, linkedAwards: ILinkedGrantSummaryDto[]): angular.IPromise<ISaveResult> {
                return this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/packages/" + packageId + "/releasegrants")
                    .set(linkedAwards)
                    .$promise;
            }

            releaseGrantPackageCodeEnvelopes(packageId: number, linkedAwards: ILinkedGrantPackageCodeSummaryDto[]): angular.IPromise<ISaveResult> {
                return this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/packages/" + packageId + "/releasegrantPackageCodes")
                    .set(linkedAwards)
                    .$promise;
            }

            releaseEquityHolderEnvelopes(packageId: number, equityHolders: ILinkedEquityHolderSummaryDto[]): angular.IPromise<ISaveResult> {
                return this.gatewaySvc.createResourceWithParams("/em/api/documentmanagement/packages/" + packageId + "/releaseequityholders")
                    .set(equityHolders)
                    .$promise;
            }
        }
    })();
}
