namespace admin.documentManagement {

    @Inject("docMgmtGatewaySvc")
    export class DocumentManagementService {
        constructor(private docMgmtGatewaySvc: DocumentManagementGateway) { }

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
        }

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

    (function () {
        angular.module('admin.documentManagement').service('docMgmtSvc', DocumentManagementService);
    })();
}
