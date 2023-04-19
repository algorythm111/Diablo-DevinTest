namespace admin.documentManagement.documentPackages {

    export class DocumentPackageGateway {

        static readonly $inject = ["gatewaySvc"];

        constructor(private readonly gatewaySvc: GatewayService) { }

        public getPackageSummary(id: number): angular.IHttpPromise<IPackageDto> {
            const url = "/em/api/documentmanagement/packages/:id/summary";
            const resource = this.gatewaySvc.createResourceWithParams(url, { id: id });
            return resource.query().$promise;
        }

        public deletePackage(id: number): ng.IPromise<ISaveResult> {
            const url = "/em/api/documentmanagement/packages/:id";
            const resource = this.gatewaySvc.createResourceWithParams(url, { id: id });
            return resource.delete().$promise;
        }

        public clonePackage(id: number): ng.IPromise<ISaveResult> {
            const url = "/em/api/documentmanagement/packages/:id/clone";
            const resource = this.gatewaySvc.createResourceWithParams(url, { id: id });
            return resource.set().$promise;
        }

        public releasePackages(packageIds: number[]): ng.IPromise<ISaveResult> {
            const url = "/em/api/documentmanagement/package/release";
            const resource = this.gatewaySvc.createResource(url);
            return resource.set(packageIds).$promise;
        }

        public remindPackages(packageIds: number[]): ng.IPromise<ISaveResult> {
            const url = "/em/api/documentmanagement/packages/remind";
            const resource = this.gatewaySvc.createResource(url);
            return resource.set(packageIds).$promise;
        }

        public getPackages(pageSize: number, page: number, filter: IPackagetDtoFilter, sort: uic.types.ISort): angular.IHttpPromise<IPackageDto[]> {
            const url = "/em/api/documentmanagement/packages";
            const params = {
                pageSize: pageSize,
                page: page,
                filters: filter,
                sort: sort
            };
            const resource = this.gatewaySvc.createResourceWithParams(url, params);
            return resource.query().$promise;
        }

        public getDocumentLibraryList(pageSize: number, page: number, filter: IEnvelopeDocumentLibraryFilter, sort: uic.types.ISort): angular.IHttpPromise<IEnvelopeDocumentLibraryDto[]> {
            const url = "/em/api/documentmanagement/documentList";
            const params = {
                pageSize: pageSize,
                page: page,
                filters: filter,
                sort: sort
            };
            const resource = this.gatewaySvc.createResourceWithParams(url, params);
            return resource.query().$promise;
        }
    }

    (() => {
        angular.module("admin.documentManagement.documentPackages")
            .service("admin.documentManagement.documentPackages.documentPackageGateway", DocumentPackageGateway);
    })();
}
