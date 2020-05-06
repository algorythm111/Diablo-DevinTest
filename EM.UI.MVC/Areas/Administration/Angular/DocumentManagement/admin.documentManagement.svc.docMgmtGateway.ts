namespace admin.documentManagement {
    export interface IDocumentManagementGateway {
        createPackage: (packageId: number, docPackage: any) => ng.IPromise<any>;
    }

    (function () {
        angular.module('admin.documentManagement')
            .service('docMgmtGatewaySvc', ["gatewaySvc", (gatewaySvc) => new DocumentManagementGateway(gatewaySvc)]);

        class DocumentManagementGateway implements IDocumentManagementGateway {
            constructor(private gatewaySvc: any) { }

           public createPackage(packageId, docPackage) {
                var apiResource = this.gatewaySvc.createPostWithMultipleFiles('/em/api/documentmanagement/:packageId/upload', { packageId: packageId });
                var postPromise = apiResource.set(docPackage).$promise;
                return postPromise;
            }
        }

    })();
}