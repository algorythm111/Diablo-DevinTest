namespace admin.documentManagement {

    class DocumentManagementAddSecurityIssueLinkController implements ng.IController {

        securityIssueSelectedRows: admin.Transactions.ISecurityIssue[] = [];
        excludedIds: Array<number>;

        static readonly $inject = [
            "$uibModalInstance",
            "docMgmtSvc",
            "uiAlertsService",
            "admin.documentmanagement.documentPackages.enumDetailLookup",
            "packageId",
            "packageType",
            "packageLinks",
        ];

        constructor(
            private $uibModalInstance: any,
            private docMgmtSvc: DocumentManagementService,
            private uiAlertsService: uic.UiAlertsService,
            private enumDetailLookup: admin.documentManagement.documentPackages.IEnumDetailsProvider,
            private packageId: number,
            private packageType: string,
            private packageLinks: Array<any>
        ) {
            if (this.packageId == null) {
                this.packageId = 0;
            }
            this.excludedIds = this.packageLinks.map(x => x.entityId);
        }

        public closeModal() {
            this.$uibModalInstance.close();
        }

        public addSelectedSecurityIssues() {
            if (this.packageType === admin.documentManagement.documentPackages.PackageType.CertificateRepresentation) {
                this.docMgmtSvc.validateLinkedSecurityIssues(this.packageId, this.packageType, this.securityIssueSelectedRows)
                    .then(result => {
                        this.uiAlertsService.clearAlerts();
                        if (result.data.length === 0) {
                            this.$uibModalInstance.close(this.securityIssueSelectedRows);
                        } else {
                            this.uiAlertsService.danger("The following security Issue link(s) are already linked to an existing " + this.enumDetailLookup.PackageTypeLookup[this.packageType].description + ": " + result.data.join(', '));
                        }
                    })
                    .catch(error => {
                        this.uiAlertsService.danger("Error validating security Issue link(s)");
                    });
            } else {
                this.$uibModalInstance.close(this.securityIssueSelectedRows);
            }
        }
    }

    (function () {
        angular.module('admin.documentManagement')
            .controller('adminDocMgmtAddSecurityIssueLinkController', DocumentManagementAddSecurityIssueLinkController);
    })();
}