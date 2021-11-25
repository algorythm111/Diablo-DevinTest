namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller("adminDocMgmtAddTransactionLinkController", [
            "uiAlertsService",
            "$uibModalInstance",
            "maxCount",
            (uiAlertsService, $uibModalInstance, maxCount) => new DocumentManagementAddTransactionDocumentLinkController(uiAlertsService, $uibModalInstance, maxCount)
        ]);

        class DocumentManagementAddTransactionDocumentLinkController implements ng.IController {
            vm: {
                selectedTransactions: admin.Transactions.ITransactionEvent[],
                closeModal: () => void,
                addTransactions: () => void
            }

            constructor(
                private uiAlertsService: uic.UiAlertsService,
                private $uibModalInstance: ng.ui.bootstrap.IModalServiceInstance,
                private maxCount: number
            ) {
                this.vm = {
                    selectedTransactions: [],
                    addTransactions: this.addSelectedTransactions.bind(this),
                    closeModal: this.closeModal.bind(this)
                }
            }

            private closeModal(): void {
                this.uiAlertsService.clearAlerts();
                this.$uibModalInstance.close();
            }

            private addSelectedTransactions(): void {
                this.uiAlertsService.clearAlerts();
                if (this.maxCount !== null && this.vm.selectedTransactions.length > this.maxCount) {
                    this.uiAlertsService.addNewAlert({
                        message: "Can only select " + this.maxCount + " Transaction(s)",
                        type: "warning"
                    });
                    return;
                }
                this.$uibModalInstance.close(this.vm.selectedTransactions);
            }
        }
    })();
}