namespace admin.documentManagement {

    @Inject("docMgmtGatewaySvc")
    export class DocumentManagementService {
        constructor(private docMgmtGatewaySvc: DocumentManagementGateway) { }

        public createPackage(packageId: number, docPackage) {
            return this.docMgmtGatewaySvc.createPackage(packageId, docPackage);
        }

        public updatePackage(packageId: number, docPackage) {
            return this.docMgmtGatewaySvc.updatePackage(packageId, docPackage);
        }

        public getPackageTemplate(packageId: number) {
            var promise = this.docMgmtGatewaySvc.getPackageTemplate(packageId);
            return promise;
        }

        public getLinkedEquityHolders(packageId: number) {
            var promise = this.docMgmtGatewaySvc.getLinkedEquityHolders(packageId);
            return promise;
        }

        public getLinkedPlans(packageId: number) {
            var promise = this.docMgmtGatewaySvc.getLinkedPlans(packageId);
            return promise;
        }

        public getLinkedGrants(packageId: number) {
            var promise = this.docMgmtGatewaySvc.getLinkedGrants(packageId);
            return promise;
        }

        public getLinkedGrantPackageCodes(packageId: number) {
            var promise = this.docMgmtGatewaySvc.getLinkedGrantPackageCodes(packageId);
            return promise;
        }

        public getLinkedBeneficiaries(packageId: number) {
            var promise = this.docMgmtGatewaySvc.getLinkedBeneficiaries(packageId);
            return promise;
        }

        public getLinkedDistributionGroup(packageId: number) {
            var promise = this.docMgmtGatewaySvc.getLinkedDistributionGroup(packageId);
            return promise;
        }

        public getLinkedSecurities(packageId: number) {
            var promise = this.docMgmtGatewaySvc.getLinkedSecurities(packageId);
            return promise;
        }

        public getLinkedSecurityIssues(packageId: number) {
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

        public validateLinkedGrantPackageCodes(packageId: number, packageType, grantCodes) {
            var promise = this.docMgmtGatewaySvc.validateLinkedGrantPackageCodes(packageId, packageType, grantCodes);
            return promise;
        }

        public validateLinkedPlans(packageId: number, packageType, plans) {
            var promise = this.docMgmtGatewaySvc.validateLinkedPlans(packageId, packageType, plans);
            return promise;
        }

        public validateLinkedSecurities(packageId: number, packageType, securities) {
            var promise = this.docMgmtGatewaySvc.validateLinkedSecurities(packageId, packageType, securities);
            return promise;
        }

        public validateLinkedSecurityIssues(packageId: number, packageType, securityIssues) {
            var promise = this.docMgmtGatewaySvc.validateLinkedSecurityIssues(packageId, packageType, securityIssues);
            return promise;
        }

        public searchParticipants(pageSize: number, pageNum: number, asOfDate, filters) {
            var promise = this.docMgmtGatewaySvc.getParticipantListPromise(pageSize, pageNum, asOfDate, filters);
            return promise;
        }

        public getPptOptions() {
            var promise = this.docMgmtGatewaySvc.getPptOptions();
            return promise;
        }

        public getPackageOptions() {
            var promise = this.docMgmtGatewaySvc.getPackageOptions().then((result) => {
                const beneficiaries = [];
                for (const key in result.data.beneficiaries) {
                    const value = result.data.beneficiaries[key];
                    beneficiaries.push({ id: Number(key), value: value });
                }
                result.data.beneficiaries = beneficiaries;
                return result;
            });
            return promise;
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
