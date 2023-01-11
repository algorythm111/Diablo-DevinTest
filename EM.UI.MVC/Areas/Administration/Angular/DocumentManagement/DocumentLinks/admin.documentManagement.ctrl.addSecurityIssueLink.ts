namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddSecurityIssueLinkController', [
            "$uibModalInstance",
            "docMgmtSvc",
            "uiAlertsService",
            "admin.documentmanagement.documentPackages.enumDetailLookup",
            "packageId",
            "packageType",
            ($uibModalInstance, docMgmtSvc, uiAlertsService, enumDetailLookup, packageId, packageType) =>
                new DocumentManagementAddSecurityIssueLinkController($uibModalInstance, docMgmtSvc, uiAlertsService, enumDetailLookup, packageId, packageType)]);

        class DocumentManagementAddSecurityIssueLinkController implements ng.IController {
            vm: {
                securityIssueSelectedRows: admin.Transactions.ISecurityIssue[]
            };
            actions: {
                closeModal: () => void,
                addSelectedSecurityIssues: () => void,
            };

            constructor(
                private $uibModalInstance: any,
                private docMgmtSvc: DocumentManagementService,
                private uiAlertsService: uic.UiAlertsService,
                private enumDetailLookup: admin.documentManagement.documentPackages.IEnumDetailsProvider,
                private packageId: number,
                private packageType: string
            ) {

                this.actions = {
                    addSelectedSecurityIssues: this.addSelectedSecurityIssues.bind(this),
                    closeModal: this.closeModal.bind(this),
                };
                this.vm = {
                    securityIssueSelectedRows: [],
                }

                if (this.packageId == null) {
                    this.packageId = 0;
                }
            }
            private closeModal() {
                this.$uibModalInstance.close();
            }

            private addSelectedSecurityIssues() {
                if (this.packageType === admin.documentManagement.documentPackages.PackageType.CertificateRepresentation) {
                    this.docMgmtSvc.validateLinkedSecurityIssues(this.packageId, this.packageType, this.vm.securityIssueSelectedRows)
                        .then(result => {
                            this.uiAlertsService.clearAlerts();
                            if (result.data.length === 0) {
                                this.$uibModalInstance.close(this.vm.securityIssueSelectedRows);
                            } else {
                                this.uiAlertsService.addNewAlert({
                                    type: "danger",
                                    message: "The following security Issue link(s) are already linked to an existing " + this.enumDetailLookup.PackageTypeLookup[this.packageType].description + ": " + result.data.join(', ')
                                });
                            }
                        })
                        .catch(error => {
                            this.uiAlertsService.createErrorAlert("Error validating security Issue link(s)");
                        });
                } else {
                    this.$uibModalInstance.close(this.vm.securityIssueSelectedRows);
                }
            };

        }
    })();
}