namespace admin.documentManagement {
    export interface IDocumentManagementService {
        createPackage: (packageId: number, docPackage: any) => ng.IPromise<any>;
        updatePackage: (packageId: number, docPackage: any) => ng.IPromise<any>;
        getPackageTemplate: (packageId: number) => ng.IPromise<any>;
        getLinkedEquityHolders: (packageId: number) => ng.IHttpPromise<ILinkDetailDTO<ILinkedEquityHolderDetail>[]>;
        getLinkedPlans: (packageId: number) => ng.IHttpPromise<ILinkDetailDTO<ILinkedEquityHolderDetail>[]>;
        getLinkedGrants: (packageId: number) => ng.IHttpPromise<ILinkDetailDTO<ILinkedEquityHolderDetail>[]>;
        getLinkedDistributionGroup: (packageId: number) => ng.IHttpPromise<settings.utilities.lookups.services.ILookupValueDto>;
        getLinkedGrantPackageCodes: (packageId: number) => ng.IHttpPromise<ILinkDetailDTO<ILinkedGrantPackageCodeDetail>[]>;
        searchParticipants: (pageSize: any, pageNum: any, asOfDate: any, filters: any) => ng.IPromise<any>;
        getPptOptions: () => ng.IPromise<any>;
        getParticipantAddress: (equityHolderId: any, asOfDate: any, addressType: any) => ng.IPromise<any>;
        getDocumentOptionDefaults: () => ng.IPromise<any>;
        deleteDocument: (id: number) => ng.IPromise<any>;
        deleteRecipient: (id: number, deleteAll: boolean) => ng.IPromise<any>;
        deleteLinks: (id: number[], deleteAll: boolean) => ng.IPromise<any>;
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

            public updatePackage(packageId, docPackage) {
                return this.docMgmtGatewaySvc.updatePackage(packageId, docPackage);
            }

            public getPackageTemplate(packageId) {
                var promise = this.docMgmtGatewaySvc.getPackageTemplate(packageId);
                return promise;
            }

            public getLinkedEquityHolders(packageId) {
                var promise = this.docMgmtGatewaySvc.getLinkedEquityHolders(packageId);
                promise.then(p => p.data.forEach(d => { d.equityHolder = d.entity }));
                return promise;
            }

            public getLinkedPlans(packageId) {
                var promise = this.docMgmtGatewaySvc.getLinkedPlans(packageId);
                promise.then(p => p.data.forEach(d => { d.plan = d.entity }));
                return promise;
            }

            public getLinkedGrants(packageId) {
                var promise = this.docMgmtGatewaySvc.getLinkedGrants(packageId);
                promise.then(p => p.data.forEach(d => { d.grant = d.entity }));
                return promise;
            }

            public getLinkedGrantPackageCodes(packageId) {
                var promise = this.docMgmtGatewaySvc.getLinkedGrantPackageCodes(packageId);
                promise.then(p => p.data.forEach(d => { d.grantPackageCode = d.entity }));
                return promise;
            }

            public getLinkedDistributionGroup(packageId) {
                var promise = this.docMgmtGatewaySvc.getLinkedDistributionGroup(packageId);
                return promise;
            }

            public searchParticipants(pageSize, pageNum, asOfDate, filters) {
                var promise = this.docMgmtGatewaySvc.getParticipantListPromise(pageSize, pageNum, asOfDate, filters);
                return promise;
            }

            public getPptOptions() {
                var promise = this.docMgmtGatewaySvc.getPptOptions();
                return promise;
            }

            public getDocumentOptionDefaults() {
                var optionsPromise = this.docMgmtGatewaySvc.getDocumentOptionDefaults();
                return optionsPromise;
            };

            public getParticipantAddress(equityHolderId, asOfDate, addressType) {
                var promise = this.docMgmtGatewaySvc.getParticipantAddress(equityHolderId, asOfDate, addressType);
                return promise;
            }

            public deleteDocument(id: number) {
                var promise = this.docMgmtGatewaySvc.deleteDocument(id);
                return promise;
            }

            public deleteRecipient(id: number, deleteAll: boolean) {
                var promise = this.docMgmtGatewaySvc.deleteRecipient(id, deleteAll);
                return promise;
            }

            public deleteLinks(ids: number[], deleteAll: boolean) {
                var promise = this.docMgmtGatewaySvc.deleteLinks(ids, deleteAll)
                return promise;
            }
        }
    })();
}
