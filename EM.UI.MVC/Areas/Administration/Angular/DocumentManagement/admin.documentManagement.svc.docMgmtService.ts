namespace admin.documentManagement {
    export interface IDocumentManagementService {
        createPackage: (packageId: number, docPackage: any) => ng.IPromise<any>;
        searchParticipants: (pageSize: any, pageNum: any, asOfDate: any, filters: any) => ng.IPromise<any>;
        getPptOptions: () => ng.IPromise<any>;
        getParticipantAddress: (equityHolderId: any, asOfDate: any, addressType: any) => ng.IPromise<any>;
        getDocumentOptionDefaults: () => ng.IPromise<any>;
        getGrantPackageCodes: () => ng.IPromise<any>;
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

            public searchParticipants(pageSize, pageNum, asOfDate, filters) {
                var promise = this.docMgmtGatewaySvc.getParticipantListPromise(pageSize, pageNum, asOfDate, filters);
                return promise;
            }

            public getPptOptions () {
                var promise = this.docMgmtGatewaySvc.getPptOptions();
                return promise;
            }

            public getDocumentOptionDefaults () {
                var optionsPromise = this.docMgmtGatewaySvc.getDocumentOptionDefaults();
                return optionsPromise;
            };

            public getParticipantAddress(equityHolderId, asOfDate, addressType) {
                var promise = this.docMgmtGatewaySvc.getParticipantAddress(equityHolderId, asOfDate, addressType);
                return promise;
            }

            public getGrantPackageCodes() {
                return this.docMgmtGatewaySvc.getGrantPackageCodes();
            }
        }
    })();
}
