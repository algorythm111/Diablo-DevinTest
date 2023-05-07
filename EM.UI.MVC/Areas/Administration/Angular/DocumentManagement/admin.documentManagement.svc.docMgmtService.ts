namespace admin.documentManagement {

    export class DocumentManagementService {

        static readonly $inject = ["docMgmtGatewaySvc", "gatewaySvc"];

        constructor(
            private docMgmtGatewaySvc: DocumentManagementGateway,
            private gatewaySvc: GatewayService,
        ) { }

        public getSecurities() {
            return this.docMgmtGatewaySvc.getSecurities();
        }

        public getGrantPackageCodes(packageType: documentPackages.PackageType) {
            return this.docMgmtGatewaySvc.getGrantPackageCodes(packageType);
        }

        public getPlans() {
            return this.docMgmtGatewaySvc.getPlans();
        }

        public createPackage(docPackage) {
            return this.docMgmtGatewaySvc.createPackage(docPackage);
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

        public searchParticipants(pageSize: number, pageNum: number, asOfDate: Date, filters: uic.types.IFilters) {
            const promise = this.docMgmtGatewaySvc.getParticipantListPromise(pageSize, pageNum, asOfDate, filters);
            return promise;
        }

        public getPptOptions() {
            var promise = this.docMgmtGatewaySvc.getPptOptions();
            return promise;
        }

        public getPackageOptions(): ng.IPromise<PackageOptions> {
            var promise = this.docMgmtGatewaySvc.getPackageOptions().then((result) => {
                return {
                    beneficiaries: this.gatewaySvc.propToArray(result.data.beneficiaries),
                    categories: result.data.categories,
                    jobTitles: this.gatewaySvc.propToArray(result.data.jobTitles),
                    distributionGroups: this.gatewaySvc.propToArray(result.data.distributionGroups),
                } as PackageOptions;
            });
            return promise;
        }

        public getParticipantAddress(equityHolderId: number, asOfDate: Date, addressType) {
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

        public deleteRecipient(id: number) {
            var promise = this.docMgmtGatewaySvc.deleteRecipient(id);
            return promise;
        }

        public deleteLinks(ids: number[]) {
            var promise = this.docMgmtGatewaySvc.deleteLinks(ids)
            return promise;
        }
    }

    (() => {
        angular.module('admin.documentManagement').service('docMgmtSvc', DocumentManagementService);
    })();
}
