namespace admin.documentManagement {
    export interface IDocumentManagementService {
        createPackage: (packageId: number, docPackage: any) => ng.IPromise<any>;
    }

    (function () {
        angular.module('admin.documentManagement').service('docMgmtSvc', [
            "docMgmtGatewaySvc",
            (docMgmtGatewaySvc) => new DocumentManagementService(docMgmtGatewaySvc)
        ]);

        class DocumentManagementService implements IDocumentManagementService {
            constructor(private docMgmtGatewaySvc: IDocumentManagementGateway) { }

            public createPackage(packageId, docPackage) {
                return this.docMgmtGatewaySvc.createPackage(packageId, docPackage);
            }
        }
    })();
}
