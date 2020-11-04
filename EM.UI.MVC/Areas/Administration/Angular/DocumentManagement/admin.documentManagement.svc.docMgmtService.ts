namespace admin.documentManagement {
    export interface IDocumentManagementService {
        createPackage: (packageId: number, docPackage: any) => ng.IPromise<any>;
        updatePackage: (packageId: number, docPackage: any) => ng.IPromise<any>;
        getPackageTemplate: (packageId: number) => ng.IPromise<any>;
        getLinkedEquityHolders: (packageId: number) => ng.IPromise<any>;
        getLinkedPlans: (packageId: number) => ng.IPromise<any>;
        getLinkedGrants: (packageId: number) => ng.IPromise<any>;
        getLinkedDistributionGroup: (packageId: number) => ng.IPromise<any>;
        getLinkedGrantPackageCodes: (packageId: number) => ng.IPromise<any>;
        getLinkedSecurities: (packageId: number) => ng.IPromise<any>;
        getLinkedSecurityIssues: (packageId: number) => ng.IPromise<any>;
        getLinkedTransactions: (packageId: number) => ng.IHttpPromise<any>;
        searchParticipants: (pageSize: any, pageNum: any, asOfDate: any, filters: any) => ng.IPromise<any>;
        getPptOptions: () => ng.IPromise<any>;
        getParticipantAddress: (equityHolderId: any, asOfDate: any, addressType: any) => ng.IPromise<any>;
        getDocumentOptionDefaults: () => ng.IPromise<any>;
        getSecurityList: () => ng.IPromise<any>;
        validateLinkedGrantPackageCodes: (packageId: number, packageType: string, grantCodes: any[]) => ng.IPromise<any>;
        validateLinkedPlans: (packageId: number, packageType: string, plans: any[]) => ng.IPromise<any>;
        validateLinkedSecurities: (packageId: number, packageType: string, securities: any[]) => ng.IPromise<any>;
        validateLinkedSecurityIssues: (packageId: number, packageType: string, securityIssues: any[]) => ng.IPromise<any>;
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
                return promise;
            }

            public getLinkedPlans(packageId) {
                var promise = this.docMgmtGatewaySvc.getLinkedPlans(packageId);
                return promise;
            }

            public getLinkedGrants(packageId) {
                var promise = this.docMgmtGatewaySvc.getLinkedGrants(packageId);
                return promise;
            }

            public getLinkedGrantPackageCodes(packageId) {
                var promise = this.docMgmtGatewaySvc.getLinkedGrantPackageCodes(packageId);
                return promise;
            }

            public getLinkedDistributionGroup(packageId) {
                var promise = this.docMgmtGatewaySvc.getLinkedDistributionGroup(packageId);
                return promise;
            }

            public getLinkedSecurities(packageId) {
                var promise = this.docMgmtGatewaySvc.getLinkedSecurities(packageId);
                return promise;
            }

            public getLinkedSecurityIssues(packageId) {
                var promise = this.docMgmtGatewaySvc.getLinkedSecurityIssues(packageId);
                return promise;
            }

            public getLinkedTransactions(packageId: number): ng.IHttpPromise<recipients.ILink[]> {
                let promise = this.docMgmtGatewaySvc.getLinkedTransactions(packageId);
                promise.then(r => r.data.forEach(data => {
                    if (data.transaction.isEvent) {
                        data.transaction.transactionListType = data.transaction.awardType && data.transaction.awardType[0] === 'P' || data.transaction.awardType === 'CPSU'
                            ? "Performance Event"
                            : "RS Event";
                        if (data.transaction.awardType === 'PIU' && data.transaction.transactionType === 'PIU Repurchase') {
                            data.transaction.transactionListType = 'PIU Repurchase';
                        }
                        if (data.transaction.awardType === 'PIU' && data.transaction.transactionType !== 'PIU Repurchase') {
                            data.transaction.transactionListType = data.transaction.isPiuPerformance ? "PPIU Event" : "PIU Event";
                        }
                    } else {
                        data.transaction.transactionListType = "Stock Option Exercise";
                    }
                }));

                return promise;
            }

            public validateLinkedGrantPackageCodes(packageId, packageType, grantCodes) {
                var promise = this.docMgmtGatewaySvc.validateLinkedGrantPackageCodes(packageId, packageType, grantCodes);
                return promise;
            }

            public validateLinkedPlans(packageId, packageType, plans) {
                var promise = this.docMgmtGatewaySvc.validateLinkedPlans(packageId, packageType, plans);
                return promise;
            }

            public validateLinkedSecurities(packageId, packageType, securities) {
                var promise = this.docMgmtGatewaySvc.validateLinkedSecurities(packageId, packageType, securities);
                return promise;
            }

            public validateLinkedSecurityIssues(packageId, packageType, securityIssues) {
                var promise = this.docMgmtGatewaySvc.validateLinkedSecurityIssues(packageId, packageType, securityIssues);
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

            public getSecurityList() {
                var promise = this.docMgmtGatewaySvc.getSecurityList();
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
