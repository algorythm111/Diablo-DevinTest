namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddSecurityIssueLinkController', [
            "$uibModalInstance",
            ($uibModalInstance) =>
                new DocumentManagementAddSecurityIssueLinkController($uibModalInstance)]);

        class DocumentManagementAddSecurityIssueLinkController implements ng.IController {
            vm: {
                securityIssueSelectedRows: admin.Transactions.ISecurityIssue[]
            };
            actions: {
                closeModal: () => void,
                addSelectedSecurityIssues: () => void,
            };

            constructor(
                private $uibModalInstance: any) {

                this.actions = {
                    addSelectedSecurityIssues: this.addSelectedSecurityIssues.bind(this),
                    closeModal: this.closeModal.bind(this),
                };
                this.vm = {
                    securityIssueSelectedRows: [],
                }
            }
            private closeModal() {
                this.$uibModalInstance.close();
            }

            private addSelectedSecurityIssues() {
                this.$uibModalInstance.close(this.vm.securityIssueSelectedRows);
            };

        }
    })();
}